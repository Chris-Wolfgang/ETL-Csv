using System;
using System.Globalization;
using System.Reflection;
using System.Threading;
using Xunit.Sdk;

[assembly: Wolfgang.Etl.Csv.Tests.Unit.InvariantCulture]

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// Runs every test in the assembly under <see cref="CultureInfo.InvariantCulture"/>, so a test that
/// parses or formats numbers and dates gives the same result on any host. The library falls back to
/// the current culture when no <c>Culture</c> option is set, and a decimal-comma host (de-DE, fr-FR)
/// would otherwise read <c>9.99</c> as <c>999</c>. A test about culture sets the culture it needs
/// inside its own body, which takes precedence over this pin. The attribute keeps no state, so the
/// one instance xunit may share across parallel tests cannot restore one test's culture into another.
/// </summary>
[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Method)]
public sealed class InvariantCultureAttribute : BeforeAfterTestAttribute
{
    /// <inheritdoc/>
    public override void Before(MethodInfo methodUnderTest)
    {
        Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
        Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
    }
}
