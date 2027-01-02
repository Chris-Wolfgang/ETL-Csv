#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Runs the same checks as the Windows section of pr.yaml locally.

.DESCRIPTION
    Replicates the PR workflow's Windows stage locally so you can verify
    your changes will pass before pushing. Runs in order:
      1. Restore and build (Release)
      2. Run all tests across all target frameworks
      3. Generate coverage report and enforce threshold
      4. Run DevSkim security scan
      5. Run gitleaks secrets scan

.PARAMETER SkipTests
    Skip test execution (build only).

.PARAMETER SkipCoverage
    Skip coverage report generation and threshold enforcement.

.PARAMETER SkipSecurity
    Skip DevSkim and gitleaks scans.

.PARAMETER CoverageThreshold
    Minimum line coverage for PRODUCTION assemblies (anything under src/).
    Defaults to 95. Mirrors CODECOV_MINIMUM in pr.yaml.

.PARAMETER TestCoverageThreshold
    Minimum line coverage for TEST assemblies (anything under tests/).
    Defaults to 100 — test code that never executes has no purpose. Mirrors
    CODECOV_TEST_MINIMUM in pr.yaml.

.PARAMETER SkipChangelog
    Skip the changelog fragment check (scripts/changelog.ps1 check against origin/main).

.PARAMETER Labels
    Comma-separated PR labels passed to the changelog check; "no-changelog" waives the fragment.

.EXAMPLE
    pwsh ./scripts/build-pr.ps1
    pwsh ./scripts/build-pr.ps1 -SkipSecurity
    pwsh ./scripts/build-pr.ps1 -CoverageThreshold 80
#>
param(
    [switch]$SkipTests,
    [switch]$SkipCoverage,
    [switch]$SkipSecurity,
    [int]$CoverageThreshold = 95,
    [int]$TestCoverageThreshold = 100,
    [switch]$SkipChangelog,
    [string]$Labels = ''
)

$ErrorActionPreference = 'Stop'
$failed = @()
# Test assemblies that ran on a coverage-collecting TFM; each must show up in the coverage report.
$coverageRanAssemblies = @()

function Write-Step($message) {
    Write-Host ""
    Write-Host "==========================================" -ForegroundColor Cyan
    Write-Host $message -ForegroundColor Cyan
    Write-Host "==========================================" -ForegroundColor Cyan
}

function Write-Pass($message) {
    Write-Host $message -ForegroundColor Green
}

function Write-Fail($message) {
    Write-Host $message -ForegroundColor Red
}


# Restores the tools pinned in .config/dotnet-tools.json once per run. Local tools
# resolve through the repo's manifest, so nothing needs ~/.dotnet/tools on PATH.
$script:localToolsRestored = $false
function Restore-LocalTools {
    if ($script:localToolsRestored) { return $true }
    dotnet tool restore | Out-Host
    if ($LASTEXITCODE -ne 0) {
        Write-Fail "dotnet tool restore failed (see .config/dotnet-tools.json)"
        return $false
    }
    $script:localToolsRestored = $true
    return $true
}

# ============================================================================
# STEP 1: Restore and Build
# ============================================================================
Write-Step "Step 1: Restore and Build (Release)"

dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Fail "Restore failed"
    $failed += "Restore"
}
else {
    dotnet build --no-restore --configuration Release
    if ($LASTEXITCODE -ne 0) {
        Write-Fail "Build failed"
        $failed += "Build"
    }
    else {
        Write-Pass "Build succeeded"
    }
}

# ============================================================================
# STEP 2: Run Tests
# ============================================================================
if (-not $SkipTests -and $failed.Count -eq 0) {
    Write-Step "Step 2: Run Tests (all target frameworks)"

    # Results from an earlier run would be merged into this run's coverage report and could
    # hide or invent misses; start every run from a clean slate.
    foreach ($stale in @('TestResults', 'CoverageReport')) {
        if (Test-Path $stale) { Remove-Item $stale -Recurse -Force }
    }

    # Mirrors pr.yaml's Stage 2 TFM parity check (guard 3). Findings are
    # warnings (exit 0); a non-zero exit means the evaluation itself broke and
    # is a failure here exactly as it is in CI.
    if (Test-Path './scripts/tfm-parity.ps1') {
        & pwsh -NoProfile -File './scripts/tfm-parity.ps1'
        if ($LASTEXITCODE -ne 0) {
            Write-Fail "TFM parity guard failed to run (exit $LASTEXITCODE)"
            $failed += "TFM parity"
        }
    }

    $testProjects = @(Get-ChildItem -Path './tests' -Recurse -File -Include '*.csproj', '*.vbproj', '*.fsproj' -ErrorAction SilentlyContinue)

    if ($testProjects.Count -eq 0) {
        # If ./src has projects, fail — silent skip would diverge from CI's
        # strict gate. If neither ./src nor ./tests has projects (template-pack
        # / in-dev repos), the skip is legitimate.
        $srcHasProjects = @(Get-ChildItem -Path './src' -Recurse -File -Include '*.csproj','*.vbproj','*.fsproj' -ErrorAction SilentlyContinue).Count -gt 0
        if ($srcHasProjects) {
            Write-Fail "./tests has no test projects but ./src contains projects — refusing to silently skip the coverage gate."
            $failed += "Tests"
        }
        else {
            Write-Host "No test projects found in ./tests and no ./src projects — skipping (template-pack / in-dev shape)."
        }
    }
    else {
        foreach ($testProj in $testProjects) {
            Write-Host ""
            Write-Host "Testing: $($testProj.FullName)" -ForegroundColor White

            # Evaluate the TFMs through MSBuild exactly as pr.yaml does, so
            # values inherited from Directory.Build.props or set conditionally
            # are seen; a regex over the raw csproj misses both.
            $tfmRaw = (dotnet msbuild $testProj.FullName -noLogo -p:Configuration=Release -getProperty:TargetFrameworks 2>$null |
                Where-Object { $_ -and "$_".Trim() } | Select-Object -Last 1)
            if (-not $tfmRaw) {
                $tfmRaw = (dotnet msbuild $testProj.FullName -noLogo -p:Configuration=Release -getProperty:TargetFramework 2>$null |
                    Where-Object { $_ -and "$_".Trim() } | Select-Object -Last 1)
            }
            $tfmRaw = ("$tfmRaw" -replace '^TargetFrameworks?[=:]\s*', '') -replace '\s', ''

            if (-not $tfmRaw) {
                # pr.yaml fails a project whose TargetFrameworks cannot be evaluated; a skip here
                # used to end in "All tests passed" with nothing run.
                Write-Fail "  Could not evaluate TargetFramework(s) for $($testProj.Name)"
                $failed += "Tests ($($testProj.Name): no target frameworks)"
                break
            }

            $frameworks = @($tfmRaw -split ';' |
                Where-Object { $_ -match '^net(5\.0|6\.0|7\.0|8\.0|9\.0|10\.0|11\.0|462|47|471|472|48|481|coreapp3\.1)$' })

            if ($frameworks.Count -eq 0) {
                Write-Host "  No compatible frameworks — skipping" -ForegroundColor Yellow
                continue
            }

            # Only projects that really run tests: an AOT smoke executable or a
            # fixture under tests/ has nothing for the test adapter to execute and
            # would trip the zero-tests guard below. IsTestProject comes from
            # Microsoft.NET.Test.Sdk's props, imported per TFM after restore, so
            # check it per framework and fall back to the PackageReference itself
            # (mirrors scripts/tfm-parity.ps1). As in pr.yaml, the project is skipped
            # ONLY on an explicit <IsTestProject>false</IsTestProject>; a project under
            # tests/ with neither Test.Sdk nor the opt-out is a failure, so a test
            # project that lost its Test.Sdk reference cannot drop out silently.
            $isTestProject = $false
            $optedOut = $false
            $probeErr = [System.IO.Path]::GetTempFileName()
            foreach ($fw in $frameworks) {
                $isTest = (dotnet msbuild $testProj.FullName -noLogo -p:Configuration=Release "-p:TargetFramework=$fw" -getProperty:IsTestProject 2>>$probeErr |
                    Where-Object { $_ -and "$_".Trim() } | Select-Object -Last 1)
                $isTestValue = ("$isTest" -replace '^IsTestProject[=:]\s*', '').Trim()
                if ($isTestValue -ieq 'true') { $isTestProject = $true; break }
                if ($isTestValue -ieq 'false') { $optedOut = $true; break }
                $refs = (dotnet msbuild $testProj.FullName -noLogo -p:Configuration=Release "-p:TargetFramework=$fw" -getItem:PackageReference 2>>$probeErr | Out-String)
                if ($refs.Trim() -and ((ConvertFrom-Json $refs).Items.PackageReference | Where-Object { $_.Identity -ieq 'Microsoft.NET.Test.Sdk' })) { $isTestProject = $true; break }
            }
            if ($optedOut) {
                Remove-Item -LiteralPath $probeErr -ErrorAction SilentlyContinue
                Write-Host "  Opted out of dotnet test (<IsTestProject>false</IsTestProject>) — skipping" -ForegroundColor Yellow
                continue
            }
            if (-not $isTestProject) {
                Write-Fail "  $($testProj.Name) is not a test project (no IsTestProject / Microsoft.NET.Test.Sdk) and has no explicit <IsTestProject>false</IsTestProject> opt-out"
                Get-Content -LiteralPath $probeErr -ErrorAction SilentlyContinue | Write-Host
                Remove-Item -LiteralPath $probeErr -ErrorAction SilentlyContinue
                $failed += "Tests ($($testProj.Name): not a test project and no opt-out)"
                break
            }
            Remove-Item -LiteralPath $probeErr -ErrorAction SilentlyContinue

            Write-Host "  Frameworks: $($frameworks -join ', ')"

            foreach ($fw in $frameworks) {
                Write-Host "  Testing: $fw" -ForegroundColor Yellow

                $testArgs = @(
                    $testProj.FullName,
                    '--configuration', 'Release',
                    '--framework', $fw,
                    '--logger', 'console;verbosity=normal'
                )

                if ($fw -match '^net([5-9]|[1-9][0-9]+)\.') {
                    $m = [regex]::Match((Get-Content $testProj.FullName -Raw), '<AssemblyName>([^<]+)</AssemblyName>')
                    $coverageRanAssemblies += $(if ($m.Success) { $m.Groups[1].Value.Trim() } else { $testProj.BaseName })
                    $testArgs += '--collect:XPlat Code Coverage'
                    $testArgs += '--results-directory'
                    $testArgs += './TestResults'
                    if (Test-Path 'coverlet.runsettings') {
                        $testArgs += '--settings'
                        $testArgs += 'coverlet.runsettings'
                    }
                }

                # Mirrors pr.yaml's zero-tests-ran guard: `dotnet test` exits 0
                # when the runner finds NO tests, so check the summary too.
                $testLog = [System.IO.Path]::GetTempFileName()
                dotnet test @testArgs 2>&1 | Tee-Object -FilePath $testLog

                if ($LASTEXITCODE -ne 0) {
                    Write-Fail "  Tests failed for $fw"
                    $failed += "Tests ($fw)"
                    break
                }
                $testOutput = Get-Content $testLog -Raw
                Remove-Item $testLog -Force -ErrorAction SilentlyContinue
                # verbosity=normal prints "Total tests: N"; minimal (pr.yaml) prints "Total: N" — accept both.
                if ($testOutput -match 'No test is available' -or $testOutput -notmatch '(?i)total(?: tests)?:\s*[1-9][0-9]*') {
                    Write-Fail "  Zero tests ran for $fw — the test adapter found nothing to execute (missing/incompatible xunit.runner.visualstudio for this TFM?)"
                    $failed += "Tests (${fw}: zero ran)"
                    break
                }
            }

            if ($failed.Count -gt 0) { break }
        }

        if ($failed.Count -eq 0) {
            Write-Pass "All tests passed"
        }
    }
}

# ============================================================================
# STEP 3: Coverage Report and Threshold
# ============================================================================
if (-not $SkipTests -and -not $SkipCoverage -and $failed.Count -eq 0) {
    Write-Step "Step 3: Coverage Report (src ${CoverageThreshold}%, tests ${TestCoverageThreshold}%)"

    $coverageFiles = Get-ChildItem -Path TestResults -Recurse -Filter coverage.cobertura.xml -ErrorAction SilentlyContinue
    $ranAssemblies = @($coverageRanAssemblies | Select-Object -Unique)

    if (-not $coverageFiles) {
        if ($ranAssemblies.Count -gt 0) {
            # Mirrors pr.yaml Stage 1/2: tests ran on a coverage-collecting TFM but produced nothing.
            Write-Fail "Tests ran but produced no coverage files - the coverage gate cannot be evaluated"
            $failed += "Coverage"
        }
        else {
            Write-Host "No coverage files found and no test ran on a coverage-collecting TFM — skipping"
        }
    }
    else {
        # ReportGenerator is pinned in .config/dotnet-tools.json, exactly as pr.yaml
        # uses it. Run it as a local tool: no global install, no PATH dependency, so
        # it works from any shell or account that has `dotnet` on PATH.
        if (-not (Restore-LocalTools)) {
            $failed += "Coverage"
        }

        dotnet reportgenerator `
            -reports:"TestResults/**/coverage.cobertura.xml" `
            -targetdir:"CoverageReport" `
            -reporttypes:"Html;TextSummary;MarkdownSummaryGithub;CsvSummary"

        if (Test-Path "CoverageReport/Summary.txt") {
            Write-Host ""
            Get-Content "CoverageReport/Summary.txt"
            Write-Host ""

            # Assembly names produced by projects under tests/ — mirrors pr.yaml.
            # Identify test assemblies by LOCATION, never by name: shipped product
            # packages such as Wolfgang.Etl.TestKit contain "Test" and live in src/.
            $testAssemblies = @()
            if (Test-Path "tests") {
                Get-ChildItem -Path "tests" -Recurse -File -Include *.csproj,*.vbproj,*.fsproj | ForEach-Object {
                    $m = [regex]::Match((Get-Content $_.FullName -Raw), '<AssemblyName>([^<]+)</AssemblyName>')
                    $testAssemblies += $(if ($m.Success) { $m.Groups[1].Value.Trim() } else { $_.BaseName })
                }
            }

            $failedProjects = @()
            $matched = 0
            $reportedModules = @()
            foreach ($line in (Get-Content "CoverageReport/Summary.txt")) {
                # Anchor on `^(\S+)` — NOT `^\s*(\S+)`. The leading `\s*` used to
                # let ReportGenerator's indented per-class rows match, so individual
                # classes were gated as if they were projects (the same defect
                # pr.yaml's Stage 1 had via a bare `read -r`). Only assembly rows
                # are gated; an assembly only reaches 100% when every class does.
                if ($line -match '^(\S+)\s+(\d+(?:\.\d+)?)%\s*$' -and $line -notmatch '^Summary') {
                    $module = $Matches[1]
                    $percent = [int][math]::Floor([double]$Matches[2])
                    $matched++
                    $reportedModules += $module

                    $isTest    = $testAssemblies -contains $module
                    $applies   = if ($isTest) { $TestCoverageThreshold } else { $CoverageThreshold }

                    if ($percent -lt $applies) {
                        Write-Fail "  $module — ${percent}% (below ${applies}%)"
                        $failedProjects += "$module (${percent}%, needs ${applies}%)"
                    }
                    else {
                        Write-Pass "  $module — ${percent}%"
                    }
                }
            }

            # Mirrors pr.yaml Stage 2: every test assembly that ran with coverage must have a row.
            foreach ($asm in $ranAssemblies) {
                if ($reportedModules -notcontains $asm) {
                    Write-Fail "  $asm — no coverage data"
                    $failedProjects += "$asm (no coverage data)"
                }
            }

            if ($matched -eq 0) {
                # Mirror pr.yaml: a parser/format drift that matches zero modules
                # must fail loudly, not silently pass the gate.
                Write-Fail "Coverage parser matched 0 modules in Summary.txt — regex or report format is out of sync. Refusing to silently pass the gate."
                $failed += "Coverage"
            }
            elseif ($failedProjects.Count -gt 0) {
                Write-Fail "Coverage gate FAILED: $($failedProjects -join ', ')"
                $failed += "Coverage"
            }
            else {
                Write-Pass "Coverage gate passed"
            }
        }
        else {
            # Diverged from pr.yaml behavior in the past — that would let a local
            # "All checks passed" silently hide ReportGenerator failures while CI
            # rejected the same situation. Fail loudly here too, so local matches CI.
            Write-Fail "Coverage report not generated (CoverageReport/Summary.txt missing) — ReportGenerator likely failed."
            $failed += "Coverage"
        }
    }
}

# ============================================================================
# STEP 4: DevSkim Security Scan
# ============================================================================
if (-not $SkipSecurity) {
    Write-Step "Step 4: DevSkim Security Scan"

    # Pinned in .config/dotnet-tools.json and run as a local tool, as pr.yaml does.
    # A global `devskim` lookup used to fail silently when ~/.dotnet/tools was not on
    # PATH: analyze never ran, no results file was written, and the step reported
    # "No security issues found". Any failure to run is now a failure.
    $devskimRan = $false
    if (Restore-LocalTools) {
        dotnet devskim analyze `
            --source-code . `
            --file-format sarif `
            --output-file devskim-results.sarif `
            --ignore-rule-ids DS176209 `
            --ignore-globs "**/api/**,**/CoverageReport/**,**/TestResults/**,**/license-audit/url-license-mappings.json"
        # Mirror pr.yaml, where a non-zero exit fails the DevSkim step.
        $devskimExit = $LASTEXITCODE
        $devskimRan = ($devskimExit -eq 0)
    }

    # Same check as pr.yaml: every finding fails, whatever its severity, counted from the SARIF
    # so it does not depend on DevSkim's severity words (#825). A missing or unreadable results
    # file is a failure too.
    if (-not $devskimRan) {
        Write-Fail "DevSkim did not complete successfully (exit code $devskimExit)"
        $failed += "DevSkim"
    }
    elseif (-not (Test-Path "devskim-results.sarif")) {
        Write-Fail "DevSkim wrote no devskim-results.sarif, so the scan did not complete"
        $failed += "DevSkim"
    }
    else {
        try {
            $findings = @((Get-Content "devskim-results.sarif" -Raw | ConvertFrom-Json).runs | ForEach-Object { $_.results })
        }
        catch {
            $findings = $null
            Write-Fail "devskim-results.sarif is not valid SARIF: $($_.Exception.Message)"
            $failed += "DevSkim"
        }
        if ($null -ne $findings) {
            if ($findings.Count -gt 0) {
                foreach ($f in $findings) {
                    $loc = $f.locations[0].physicalLocation
                    Write-Host "$($loc.artifactLocation.uri):$($loc.region.startLine) [$($f.level)] $($f.ruleId) $($f.message.text)"
                }
                Write-Fail "DevSkim reported $($findings.Count) finding(s); any finding fails"
                $failed += "DevSkim"
            }
            else {
                Write-Pass "DevSkim reported no findings"
            }
        }
    }
    Remove-Item "devskim-results.sarif" -ErrorAction SilentlyContinue
}

# ============================================================================
# STEP 5: Gitleaks Secrets Scan
# ============================================================================
if (-not $SkipSecurity) {
    Write-Step "Step 5: Gitleaks Secrets Scan"

    $gitleaks = Get-Command gitleaks -ErrorAction SilentlyContinue
    if (-not $gitleaks) {
        Write-Host "gitleaks not found — installing..."
        # Keep in step with GITLEAKS_VERSION in .github/workflows/pr.yaml.
        $version = "8.30.1"
        # SHA-256 of each release archive (GitHub release asset digests). Keep in step with $version,
        # as pr.yaml pins GITLEAKS_SHA256 for linux_x64.
        $gitleaksSha256 = @{
            'windows_x64.zip'     = 'd29144deff3a68aa93ced33dddf84b7fdc26070add4aa0f4513094c8332afc4e'  # DevSkim: ignore DS173237 - release checksum, not a secret
            'darwin_x64.tar.gz'   = 'dfe101a4db2255fc85120ac7f3d25e4342c3c20cf749f2c20a18081af1952709'  # DevSkim: ignore DS173237 - release checksum, not a secret
            'darwin_arm64.tar.gz' = 'b40ab0ae55c505963e365f271a8d3846efbc170aa17f2607f13df610a9aeb6a5'  # DevSkim: ignore DS173237 - release checksum, not a secret
            'linux_x64.tar.gz'    = '551f6fc83ea457d62a0d98237cbad105af8d557003051f41f3e7ca7b3f2470eb'  # DevSkim: ignore DS173237 - release checksum, not a secret
            'linux_arm64.tar.gz'  = 'e4a487ee7ccd7d3a7f7ec08657610aa3606637dab924210b3aee62570fb4b080'  # DevSkim: ignore DS173237 - release checksum, not a secret
        }
        if ($IsWindows -or $env:OS -match 'Windows') {
            $archive = "gitleaks_${version}_windows_x64.zip"
            $url = "https://github.com/gitleaks/gitleaks/releases/download/v${version}/$archive"
            $dest = Join-Path $env:LOCALAPPDATA "gitleaks"
            New-Item -ItemType Directory -Force -Path $dest | Out-Null
            $zip = Join-Path $env:TEMP $archive
            # -UseBasicParsing: required on Windows PowerShell 5.1, where the
            # default parser uses the IE engine and throws on stock/minimal
            # Windows installs. PowerShell 7+ accepts it as a no-op.
            Invoke-WebRequest -Uri $url -OutFile $zip -UseBasicParsing
            $actual = (Get-FileHash -Path $zip -Algorithm SHA256).Hash.ToLowerInvariant()
            if ($actual -ne $gitleaksSha256['windows_x64.zip']) {
                Remove-Item $zip -ErrorAction SilentlyContinue
                throw "gitleaks archive checksum mismatch: expected $($gitleaksSha256['windows_x64.zip']), got $actual"
            }
            Expand-Archive -Path $zip -DestinationPath $dest -Force
            Remove-Item $zip -ErrorAction SilentlyContinue
            $env:PATH = "$dest;$env:PATH"
        }
        else {
            # gitleaks ships separate darwin / linux builds, and on both we
            # also have to pick between x64 and arm64 (Apple Silicon on macOS,
            # ARM64 dev boards / cloud VMs on Linux). Without this branch the
            # POSIX path would download the wrong-OS tarball or install an
            # incompatible binary. Comparing to the strongly-typed enum value
            # (rather than the string "Arm64") avoids implicit-conversion
            # surprises across PowerShell hosts.
            $arm64 = [System.Runtime.InteropServices.Architecture]::Arm64
            $arch = if ([System.Runtime.InteropServices.RuntimeInformation]::OSArchitecture -eq $arm64) { 'arm64' } else { 'x64' }
            if ($IsMacOS) {
                $archive = "gitleaks_${version}_darwin_${arch}.tar.gz"
            }
            else {
                $archive = "gitleaks_${version}_linux_${arch}.tar.gz"
            }
            $url = "https://github.com/gitleaks/gitleaks/releases/download/v${version}/$archive"
            # Install to a user-writable location instead of /usr/local/bin
            # (which would require sudo for most local dev shells). $HOME/.local/bin
            # is on PATH by default on most Linux distros and macOS; if not, prepend it.
            $localBin = Join-Path $HOME ".local/bin"
            New-Item -ItemType Directory -Force -Path $localBin | Out-Null
            # Use 'tar -f -' so extraction reads the gitleaks archive from
            # stdin. GNU tar without '-f' defaults to /dev/tape (or another
            # default depending on the TAPE env var), which can hang silently
            # in CI / fresh shells.
            # Download to a file and verify it before extracting (pr.yaml does the same with sha256sum).
            $tarball = Join-Path ([IO.Path]::GetTempPath()) $archive
            curl -sSfL -o $tarball $url
            if ($LASTEXITCODE -ne 0) { throw "gitleaks download failed (curl exit code $LASTEXITCODE)" }
            $key = $archive -replace "^gitleaks_${version}_", ''
            $actual = (Get-FileHash -Path $tarball -Algorithm SHA256).Hash.ToLowerInvariant()
            if ($actual -ne $gitleaksSha256[$key]) {
                Remove-Item $tarball -ErrorAction SilentlyContinue
                throw "gitleaks archive checksum mismatch: expected $($gitleaksSha256[$key]), got $actual"
            }
            tar -xz -f $tarball -C $localBin gitleaks
            if ($LASTEXITCODE -ne 0) { throw "gitleaks extraction failed (tar exit code $LASTEXITCODE)" }
            Remove-Item $tarball -ErrorAction SilentlyContinue
            if (-not ($env:PATH -split [IO.Path]::PathSeparator | Where-Object { $_ -eq $localBin })) {
                $env:PATH = "$localBin$([IO.Path]::PathSeparator)$env:PATH"
            }
        }
    }

    # `gitleaks git` (8.19+) replaces the deprecated `detect --source`.
    gitleaks git --verbose --redact .
    if ($LASTEXITCODE -ne 0) {
        Write-Fail "Gitleaks found secrets"
        $failed += "Gitleaks"
    }
    else {
        Write-Pass "No secrets detected"
    }
}

# ============================================================================
# STEP 6: Changelog fragment check (the same script pr.yaml runs)
# ============================================================================
if (-not $SkipChangelog) {
    Write-Step "Step 6: Changelog fragment check"

    # Compares against origin/main like CI; pass -Labels no-changelog for a PR that carries that label.
    & pwsh -NoProfile -File (Join-Path $PSScriptRoot 'changelog.ps1') check -Labels $Labels
    if ($LASTEXITCODE -ne 0) {
        Write-Fail "Changelog fragment check failed (add changelog/unreleased/<name>.md, or pass -Labels no-changelog)"
        $failed += "Changelog"
    }
    else {
        Write-Pass "Changelog fragment check passed"
    }
}

# ============================================================================
# Summary
# ============================================================================
Write-Host ""
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "SUMMARY" -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan

if ($failed.Count -gt 0) {
    Write-Fail "FAILED: $($failed -join ', ')"
    exit 1
}
else {
    Write-Pass "All checks passed"
    exit 0
}
