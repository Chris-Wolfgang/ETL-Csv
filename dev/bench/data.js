window.BENCHMARK_DATA = {
  "lastUpdate": 1798779810616,
  "repoUrl": "https://github.com/Chris-Wolfgang/ETL-Csv",
  "entries": {
    "BenchmarkDotNet": [
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "072df2b80cc026c10b36916bfd3bbee93c9f3f79",
          "message": "Merge pull request #16 from Chris-Wolfgang/initial-dev\n\nRelease 0.1.0: CsvExtractor<T> / CsvLoader<T> with parser-agnostic mapping",
          "timestamp": "2026-06-19T22:10:32-04:00",
          "tree_id": "e832d9925a18f74e4f8ccaa6299354c32d7ebadd",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/072df2b80cc026c10b36916bfd3bbee93c9f3f79"
        },
        "date": 1781921637035,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5046722.739583333,
            "unit": "ns",
            "range": "± 12260.880715080959"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 4751567.901041667,
            "unit": "ns",
            "range": "± 9617.964828018647"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1106617.8515625,
            "unit": "ns",
            "range": "± 144521.48091978196"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1555173.3619791667,
            "unit": "ns",
            "range": "± 115313.1666383202"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1403253.3268229167,
            "unit": "ns",
            "range": "± 112055.67292695708"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3815326.03125,
            "unit": "ns",
            "range": "± 2513.530102876026"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4929878.111979167,
            "unit": "ns",
            "range": "± 217858.8763656344"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4166321.8151041665,
            "unit": "ns",
            "range": "± 23856.16390484782"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 33152447.541666668,
            "unit": "ns",
            "range": "± 51627.833133115644"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 43790927.11111111,
            "unit": "ns",
            "range": "± 4125452.895826811"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 34332556.44444444,
            "unit": "ns",
            "range": "± 303320.97696843545"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2281697.6354166665,
            "unit": "ns",
            "range": "± 926371.3502843822"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 7709915.416666667,
            "unit": "ns",
            "range": "± 4703327.481250187"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 4916928.130208333,
            "unit": "ns",
            "range": "± 1409494.512396116"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4818776.606770833,
            "unit": "ns",
            "range": "± 16464.260001663122"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 7904374.755208333,
            "unit": "ns",
            "range": "± 1338990.401081619"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 11970453.635416666,
            "unit": "ns",
            "range": "± 2544785.137570072"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 37444926.77777778,
            "unit": "ns",
            "range": "± 4637384.595483597"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 94931386.66666667,
            "unit": "ns",
            "range": "± 24538248.546456523"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 77543064.66666667,
            "unit": "ns",
            "range": "± 14169004.65288269"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 384400.11442057294,
            "unit": "ns",
            "range": "± 239.72615825951956"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1173173.4361979167,
            "unit": "ns",
            "range": "± 31287.123378741522"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1508329.98828125,
            "unit": "ns",
            "range": "± 78749.7898931966"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4358046.622395833,
            "unit": "ns",
            "range": "± 22157.634403546475"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 34088233.51111111,
            "unit": "ns",
            "range": "± 119645.16590751476"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 324089939.8333333,
            "unit": "ns",
            "range": "± 280473.12785066117"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "1187515a9c169f20966303fe9f67cff9589b752f",
          "message": "Merge pull request #112 from Chris-Wolfgang/dependabot/github_actions/github-actions-91b150d450\n\nBump the github-actions group with 3 updates",
          "timestamp": "2026-06-20T09:10:04-04:00",
          "tree_id": "2ff48d3863013f4e01eb76a83ccc5df991962dbd",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/1187515a9c169f20966303fe9f67cff9589b752f"
        },
        "date": 1781961219801,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6485893.338541667,
            "unit": "ns",
            "range": "± 171293.26949457458"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6269279.223958333,
            "unit": "ns",
            "range": "± 11783.310084988017"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1325128.0221354167,
            "unit": "ns",
            "range": "± 73617.49766303274"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1726494.1276041667,
            "unit": "ns",
            "range": "± 146381.91293294085"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1647529.2161458333,
            "unit": "ns",
            "range": "± 25534.845448085984"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4900177.002604167,
            "unit": "ns",
            "range": "± 15883.931604052877"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6192342.5625,
            "unit": "ns",
            "range": "± 111450.81353555614"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5385167.200520833,
            "unit": "ns",
            "range": "± 114481.52220474948"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 42405750.666666664,
            "unit": "ns",
            "range": "± 193626.7033611515"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 59362292.5,
            "unit": "ns",
            "range": "± 3889839.196622856"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 43839949.02777778,
            "unit": "ns",
            "range": "± 981049.9166007075"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2402504.1692708335,
            "unit": "ns",
            "range": "± 142100.60871871174"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3352061.2994791665,
            "unit": "ns",
            "range": "± 805936.9559055154"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2683477.6770833335,
            "unit": "ns",
            "range": "± 176260.23216377414"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6230178.8984375,
            "unit": "ns",
            "range": "± 16291.553510572336"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8213403.848958333,
            "unit": "ns",
            "range": "± 737131.7813074075"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7172516.208333333,
            "unit": "ns",
            "range": "± 217702.16373706283"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 44072033.333333336,
            "unit": "ns",
            "range": "± 382969.56002446637"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 72565600.33333333,
            "unit": "ns",
            "range": "± 12944800.05363314"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 48378684.666666664,
            "unit": "ns",
            "range": "± 370863.54765465966"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 503062.98046875,
            "unit": "ns",
            "range": "± 8872.877662360728"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1465622.2955729167,
            "unit": "ns",
            "range": "± 16851.68763613238"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1867725.7994791667,
            "unit": "ns",
            "range": "± 21436.654823213863"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5510703.486979167,
            "unit": "ns",
            "range": "± 24805.968108692483"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 45275712.93939394,
            "unit": "ns",
            "range": "± 232677.2074760359"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 413712930,
            "unit": "ns",
            "range": "± 1061306.911938295"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "64ad5a93dd70ce582b4b930b862d8458d29acccb",
          "message": "Merge pull request #113 from Chris-Wolfgang/dependabot/nuget/dotnet-dependencies-8d32cd9afb\n\nBump the dotnet-dependencies group with 6 updates",
          "timestamp": "2026-06-20T12:14:52-04:00",
          "tree_id": "a7191ce8ac92dcc0fa0ca96785bdd66cfd24b1ca",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/64ad5a93dd70ce582b4b930b862d8458d29acccb"
        },
        "date": 1781972295151,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6620350.770833333,
            "unit": "ns",
            "range": "± 11232.705397483332"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6152669.377604167,
            "unit": "ns",
            "range": "± 43047.22620696137"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1243158.9075520833,
            "unit": "ns",
            "range": "± 56614.28798913404"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2631276.5911458335,
            "unit": "ns",
            "range": "± 1299292.3300873365"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 2219864.6119791665,
            "unit": "ns",
            "range": "± 934579.5315858965"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4948477.739583333,
            "unit": "ns",
            "range": "± 18967.06106810055"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8012560.177083333,
            "unit": "ns",
            "range": "± 642630.8459540973"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5413110.578125,
            "unit": "ns",
            "range": "± 25107.240985434775"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 42382503.222222224,
            "unit": "ns",
            "range": "± 379504.2317454774"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 63863475.42857143,
            "unit": "ns",
            "range": "± 2771264.8180314284"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 44923843.09090909,
            "unit": "ns",
            "range": "± 333851.41863631393"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2159886.6067708335,
            "unit": "ns",
            "range": "± 48353.49888997414"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3328205.0442708335,
            "unit": "ns",
            "range": "± 924531.2688512105"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3648508.0052083335,
            "unit": "ns",
            "range": "± 1430125.5300588985"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6103225.276041667,
            "unit": "ns",
            "range": "± 53192.82597360004"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8888787.385416666,
            "unit": "ns",
            "range": "± 1062553.1384043845"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 6595097.442708333,
            "unit": "ns",
            "range": "± 70210.92723776167"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 44920327.333333336,
            "unit": "ns",
            "range": "± 1441265.0119631307"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 71509935.33333333,
            "unit": "ns",
            "range": "± 12304739.097233078"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 75746435.66666667,
            "unit": "ns",
            "range": "± 25946755.77983402"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 572679.1494140625,
            "unit": "ns",
            "range": "± 25957.72713782533"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1501146.1100260417,
            "unit": "ns",
            "range": "± 59003.86726517667"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1969531.1588541667,
            "unit": "ns",
            "range": "± 63798.70853074535"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5609815.638020833,
            "unit": "ns",
            "range": "± 54578.753446886265"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 43848111.833333336,
            "unit": "ns",
            "range": "± 290628.15584718005"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 436462491,
            "unit": "ns",
            "range": "± 2510527.5980934766"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "49699333+dependabot[bot]@users.noreply.github.com",
            "name": "dependabot[bot]",
            "username": "dependabot[bot]"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "1875684f4b5dbfe3262bf9f7b8a70c971437d27c",
          "message": "Bump the dotnet-dependencies group with 5 updates\n\nBumps Meziantou.Analyzer from 3.0.105 to 3.0.115\nBumps Microsoft.VisualStudio.Threading.Analyzers from 17.14.15 to 18.7.23\nBumps Wolfgang.Etl.Abstractions from 0.13.0 to 0.14.1\nBumps Wolfgang.Etl.TestKit from 0.8.0 to 0.9.0\nBumps Wolfgang.Etl.TestKit.Xunit from 0.8.0 to 0.9.0\n\n---\nupdated-dependencies:\n- dependency-name: Meziantou.Analyzer\n  dependency-version: 3.0.115\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.VisualStudio.Threading.Analyzers\n  dependency-version: 18.7.23\n  dependency-type: direct:production\n  update-type: version-update:semver-major\n  dependency-group: dotnet-dependencies\n- dependency-name: Wolfgang.Etl.Abstractions\n  dependency-version: 0.14.1\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: Wolfgang.Etl.TestKit\n  dependency-version: 0.9.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: Wolfgang.Etl.TestKit.Xunit\n  dependency-version: 0.9.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n...\n\nSigned-off-by: dependabot[bot] <support@github.com>",
          "timestamp": "2026-06-27T13:49:24-04:00",
          "tree_id": "568f9809abf62d10a6b4aed85589ac4d7f94ee92",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/1875684f4b5dbfe3262bf9f7b8a70c971437d27c"
        },
        "date": 1782582778824,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7000119.369791667,
            "unit": "ns",
            "range": "± 17466.055451711378"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6205543.541666667,
            "unit": "ns",
            "range": "± 56075.81035930482"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1279457.7096354167,
            "unit": "ns",
            "range": "± 49111.70900187867"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2225267.0104166665,
            "unit": "ns",
            "range": "± 92759.85102635219"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1636012.2369791667,
            "unit": "ns",
            "range": "± 98470.4414033307"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5209733.2421875,
            "unit": "ns",
            "range": "± 14621.211200881202"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8448894.3125,
            "unit": "ns",
            "range": "± 596172.0557811081"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5662835.174479167,
            "unit": "ns",
            "range": "± 110477.552673205"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45068329.72727273,
            "unit": "ns",
            "range": "± 350509.0955599051"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 77407581.66666667,
            "unit": "ns",
            "range": "± 7102318.73297439"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 45975638.06060606,
            "unit": "ns",
            "range": "± 619736.4269202184"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2140463.1197916665,
            "unit": "ns",
            "range": "± 62889.870449929236"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3114731.0651041665,
            "unit": "ns",
            "range": "± 380864.46741862624"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2548631.3971354165,
            "unit": "ns",
            "range": "± 132596.24247146636"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6166156.348958333,
            "unit": "ns",
            "range": "± 16568.104134874447"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8243994.994791667,
            "unit": "ns",
            "range": "± 437495.4954157107"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7088400.34375,
            "unit": "ns",
            "range": "± 172766.09284927"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 43466120.166666664,
            "unit": "ns",
            "range": "± 432314.11771537235"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 70904225.5,
            "unit": "ns",
            "range": "± 12033963.448014665"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 67724734.5,
            "unit": "ns",
            "range": "± 25648318.104158424"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 581816.7275390625,
            "unit": "ns",
            "range": "± 31529.45082583492"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1511510.2565104167,
            "unit": "ns",
            "range": "± 28021.786546578336"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1895921.9856770833,
            "unit": "ns",
            "range": "± 24209.637437427784"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6329896.6953125,
            "unit": "ns",
            "range": "± 66161.18235341103"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 46954812.090909086,
            "unit": "ns",
            "range": "± 170365.56803688014"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 446131170.6666667,
            "unit": "ns",
            "range": "± 10552445.895989912"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "5cbc060737b7c41bd48b2cd75a650bdd5489df05",
          "message": "Merge pull request #125 from Chris-Wolfgang/vNext\n\nRelease 0.2.0: CsvLoader deadlock fix + governance docs + security infra",
          "timestamp": "2026-06-27T21:28:52-04:00",
          "tree_id": "b323b68211b2563d7bed745ceb647e05d17adc73",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/5cbc060737b7c41bd48b2cd75a650bdd5489df05"
        },
        "date": 1782610353149,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7148093.864583333,
            "unit": "ns",
            "range": "± 48714.04889670163"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6468743.403645833,
            "unit": "ns",
            "range": "± 30142.726504065577"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1452460.5807291667,
            "unit": "ns",
            "range": "± 46496.503407465905"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1745554.9518229167,
            "unit": "ns",
            "range": "± 88223.81300323535"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1870294.8984375,
            "unit": "ns",
            "range": "± 89806.01599969032"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5633016.098958333,
            "unit": "ns",
            "range": "± 53330.35403814151"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6956365.015625,
            "unit": "ns",
            "range": "± 544992.3066634131"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 6069336.630208333,
            "unit": "ns",
            "range": "± 36479.13115641462"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 47021430.27272727,
            "unit": "ns",
            "range": "± 165381.6908059249"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 54920419.370370366,
            "unit": "ns",
            "range": "± 1788106.4333890846"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 48057307.3939394,
            "unit": "ns",
            "range": "± 457146.50862892607"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2245927.2135416665,
            "unit": "ns",
            "range": "± 183101.88555497257"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3550372.1614583335,
            "unit": "ns",
            "range": "± 1285085.8156247607"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2602783.03515625,
            "unit": "ns",
            "range": "± 80884.31864505631"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6159230.760416667,
            "unit": "ns",
            "range": "± 11912.485232030329"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 7608156.557291667,
            "unit": "ns",
            "range": "± 185232.71214586313"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7281350.03125,
            "unit": "ns",
            "range": "± 474957.6841333072"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 47068724.55555555,
            "unit": "ns",
            "range": "± 2040353.9172644175"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 61852940.88888889,
            "unit": "ns",
            "range": "± 1779044.4760636815"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 48979082.666666664,
            "unit": "ns",
            "range": "± 2558957.973381895"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 388396.01953125,
            "unit": "ns",
            "range": "± 8531.874744705232"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1512606.2649739583,
            "unit": "ns",
            "range": "± 11217.125436984616"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 2074536.4557291667,
            "unit": "ns",
            "range": "± 11868.011017942656"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6172330.635416667,
            "unit": "ns",
            "range": "± 25705.24421066787"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 46584486.18181818,
            "unit": "ns",
            "range": "± 269240.79353357153"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 469691294.6666667,
            "unit": "ns",
            "range": "± 10086974.665667469"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "4894082ea1e9b9a39e3026a368d470f9e1114918",
          "message": "Merge pull request #136 from Chris-Wolfgang/dependabot/nuget/dotnet-dependencies-f91895ad07\n\nBump the dotnet-dependencies group with 8 updates",
          "timestamp": "2026-07-09T16:50:34-04:00",
          "tree_id": "69e48a69050df60461bdbd8fc53473b64c1fa0ad",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/4894082ea1e9b9a39e3026a368d470f9e1114918"
        },
        "date": 1783630468080,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6843577.322916667,
            "unit": "ns",
            "range": "± 14504.700790670444"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6270269.135416667,
            "unit": "ns",
            "range": "± 36184.552543014535"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1337914.7291666667,
            "unit": "ns",
            "range": "± 6893.326720581104"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1928393.6875,
            "unit": "ns",
            "range": "± 81544.33371993012"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1673047.7096354167,
            "unit": "ns",
            "range": "± 70152.60096506022"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5144048.6015625,
            "unit": "ns",
            "range": "± 16607.522283278366"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8435494.182291666,
            "unit": "ns",
            "range": "± 518004.94050852716"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5524031.872395833,
            "unit": "ns",
            "range": "± 65916.06454272586"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 43973791.05555555,
            "unit": "ns",
            "range": "± 116385.90373421417"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 77786933.38095237,
            "unit": "ns",
            "range": "± 7063802.621102282"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 45590632.90909091,
            "unit": "ns",
            "range": "± 1369436.511466748"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1930979.9661458333,
            "unit": "ns",
            "range": "± 2917.649351872771"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3391114.6041666665,
            "unit": "ns",
            "range": "± 1102941.2416752232"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3007608.4166666665,
            "unit": "ns",
            "range": "± 358617.0768007408"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5995623.825520833,
            "unit": "ns",
            "range": "± 63174.32656443174"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8682900.744791666,
            "unit": "ns",
            "range": "± 283217.9513170448"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 6542408.5234375,
            "unit": "ns",
            "range": "± 81905.8156290507"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 42376461.80555555,
            "unit": "ns",
            "range": "± 279073.7116882332"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 74920147.83333333,
            "unit": "ns",
            "range": "± 13894085.11980226"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 73078700.33333333,
            "unit": "ns",
            "range": "± 28647824.826385237"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 590705.0257161459,
            "unit": "ns",
            "range": "± 38923.839923088715"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1500930.3522135417,
            "unit": "ns",
            "range": "± 63739.496984815385"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1907227.3359375,
            "unit": "ns",
            "range": "± 16387.01316284286"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5811218.434895833,
            "unit": "ns",
            "range": "± 10323.223436109321"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 45872499.96969697,
            "unit": "ns",
            "range": "± 349462.03993969434"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 444186565.6666667,
            "unit": "ns",
            "range": "± 8511994.411136108"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "4fdd3ecfdc63e54dd11ee1a0fe8e174973cd6eac",
          "message": "Merge pull request #144 from Chris-Wolfgang/dependabot/github_actions/github-actions-b93e283e24\n\nBump the github-actions group with 2 updates",
          "timestamp": "2026-07-20T19:49:11-04:00",
          "tree_id": "091561b01c7d28b5e49b6ff244a2f911e10ecfb7",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/4fdd3ecfdc63e54dd11ee1a0fe8e174973cd6eac"
        },
        "date": 1784591568505,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6714274.330729167,
            "unit": "ns",
            "range": "± 54785.82488241842"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5948520.3828125,
            "unit": "ns",
            "range": "± 5590.464425534256"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1243712.96484375,
            "unit": "ns",
            "range": "± 48289.51995205108"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1720139.9375,
            "unit": "ns",
            "range": "± 74119.79956466782"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 2614271.4583333335,
            "unit": "ns",
            "range": "± 948117.4110547277"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5108303.255208333,
            "unit": "ns",
            "range": "± 22010.51978541214"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6353529.6015625,
            "unit": "ns",
            "range": "± 99672.16502353024"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5552486.84375,
            "unit": "ns",
            "range": "± 83148.12600402966"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 43425096.97222222,
            "unit": "ns",
            "range": "± 128681.65744986202"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 58340276.85185186,
            "unit": "ns",
            "range": "± 2661400.433891478"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 45010119.333333336,
            "unit": "ns",
            "range": "± 490300.7209443673"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2241934.1510416665,
            "unit": "ns",
            "range": "± 51466.13539641608"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3095462.4036458335,
            "unit": "ns",
            "range": "± 171564.49999239933"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2850274.2838541665,
            "unit": "ns",
            "range": "± 239441.98413927335"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6104335.638020833,
            "unit": "ns",
            "range": "± 11551.510148682217"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 7871487.963541667,
            "unit": "ns",
            "range": "± 529407.5288251984"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 6704179.377604167,
            "unit": "ns",
            "range": "± 143743.4021336873"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 43820849.88888889,
            "unit": "ns",
            "range": "± 348078.4124083294"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 72271377.83333333,
            "unit": "ns",
            "range": "± 12832220.64132417"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 52042970.333333336,
            "unit": "ns",
            "range": "± 2190831.797978586"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 515399.4580078125,
            "unit": "ns",
            "range": "± 17093.263971520642"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1505793.6419270833,
            "unit": "ns",
            "range": "± 25471.808876514933"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1909262.078125,
            "unit": "ns",
            "range": "± 42959.28808777312"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6107069.721354167,
            "unit": "ns",
            "range": "± 25929.361510881034"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 45246171.545454554,
            "unit": "ns",
            "range": "± 202547.09374209956"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 426391514,
            "unit": "ns",
            "range": "± 1726683.1355703338"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "e7483c414d40a18c18529a4a466051e337a959df",
          "message": "Merge pull request #146 from Chris-Wolfgang/vNext\n\nCSV pipeline extensions: CsvExtractor / CsvLoader over EtlPipeline (#14)",
          "timestamp": "2026-07-21T21:46:24-04:00",
          "tree_id": "3061f769ac3cae68df2e861c5ac723732be6a3d2",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/e7483c414d40a18c18529a4a466051e337a959df"
        },
        "date": 1784685004847,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7037601.442708333,
            "unit": "ns",
            "range": "± 54072.191035917"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6103811.557291667,
            "unit": "ns",
            "range": "± 38916.85398290224"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1254756.4453125,
            "unit": "ns",
            "range": "± 68223.88632775027"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2348206.2291666665,
            "unit": "ns",
            "range": "± 976754.102688059"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1641035.4895833333,
            "unit": "ns",
            "range": "± 144844.73348244798"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5072827.1328125,
            "unit": "ns",
            "range": "± 2887.446421141168"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8450888.734375,
            "unit": "ns",
            "range": "± 384446.6322780762"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5573888.455729167,
            "unit": "ns",
            "range": "± 112152.9900377746"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45877580.696969695,
            "unit": "ns",
            "range": "± 71280.42090364847"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 95907826,
            "unit": "ns",
            "range": "± 3347190.5945743513"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 48334413.666666664,
            "unit": "ns",
            "range": "± 360766.63465072477"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1957575.1497395833,
            "unit": "ns",
            "range": "± 16077.474540861997"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2970419.6744791665,
            "unit": "ns",
            "range": "± 253172.03557706374"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3300522.6276041665,
            "unit": "ns",
            "range": "± 866210.4061138453"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6213567.8828125,
            "unit": "ns",
            "range": "± 15040.413308980038"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9476063.21875,
            "unit": "ns",
            "range": "± 725737.6792521914"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 6654730.166666667,
            "unit": "ns",
            "range": "± 21906.046305692675"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 52159096.666666664,
            "unit": "ns",
            "range": "± 3865713.8161544735"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 84289948,
            "unit": "ns",
            "range": "± 20494419.9090945"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 67747917.16666667,
            "unit": "ns",
            "range": "± 25724766.846572965"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 575879.3704427084,
            "unit": "ns",
            "range": "± 15359.656438743645"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1580134.9563802083,
            "unit": "ns",
            "range": "± 6424.968211146678"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1970109.5859375,
            "unit": "ns",
            "range": "± 4588.696994162154"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5809210.106770833,
            "unit": "ns",
            "range": "± 40495.66953549718"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 47396402.94444444,
            "unit": "ns",
            "range": "± 561394.9396401669"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 430564656,
            "unit": "ns",
            "range": "± 802966.3768633155"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "931c32c4ac0bb40c9ac3ef6ae5f4b66f818d8a98",
          "message": "Merge pull request #155 from Chris-Wolfgang/dependabot/nuget/dotnet-dependencies-8f606db41f\n\nBump the dotnet-dependencies group with 3 updates",
          "timestamp": "2026-07-27T21:30:42-04:00",
          "tree_id": "d9390334ff5ed1491fbbb65614adb86cca944d73",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/931c32c4ac0bb40c9ac3ef6ae5f4b66f818d8a98"
        },
        "date": 1785202469075,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6680983.747395833,
            "unit": "ns",
            "range": "± 11514.308104498747"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6083802.114583333,
            "unit": "ns",
            "range": "± 5789.998302533698"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1299063.9752604167,
            "unit": "ns",
            "range": "± 88898.23083187979"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1726921.8333333333,
            "unit": "ns",
            "range": "± 92290.81185955416"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1623280.2526041667,
            "unit": "ns",
            "range": "± 115793.24119777248"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5098836.486979167,
            "unit": "ns",
            "range": "± 15514.058349437355"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6603271.270833333,
            "unit": "ns",
            "range": "± 363242.8392472707"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5584224.611979167,
            "unit": "ns",
            "range": "± 75951.65139413116"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 44227692.86111111,
            "unit": "ns",
            "range": "± 211951.53693877632"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 60570650.291666664,
            "unit": "ns",
            "range": "± 4596890.938938825"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 45919489.90909091,
            "unit": "ns",
            "range": "± 442812.3393605105"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2054148.3893229167,
            "unit": "ns",
            "range": "± 2687.0137186565034"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3268526.6458333335,
            "unit": "ns",
            "range": "± 260861.51244468303"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3207069.8255208335,
            "unit": "ns",
            "range": "± 765278.2548638139"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6152290.0859375,
            "unit": "ns",
            "range": "± 26647.710672865247"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8347666.463541667,
            "unit": "ns",
            "range": "± 518806.9930752366"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 6762964.21875,
            "unit": "ns",
            "range": "± 24811.622534547696"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 44932403.88888889,
            "unit": "ns",
            "range": "± 489781.47451018443"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 79197917.33333333,
            "unit": "ns",
            "range": "± 1490078.9372988208"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 48791648.666666664,
            "unit": "ns",
            "range": "± 964703.5542306938"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 509673.6728515625,
            "unit": "ns",
            "range": "± 12197.275697684618"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1513288.3046875,
            "unit": "ns",
            "range": "± 16302.623291966951"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 2041560.3880208333,
            "unit": "ns",
            "range": "± 6426.751684516592"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6194542.682291667,
            "unit": "ns",
            "range": "± 15899.048210524103"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 46521914.15151515,
            "unit": "ns",
            "range": "± 132327.61319278763"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 430296749.3333333,
            "unit": "ns",
            "range": "± 1138336.3009802215"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "4324420dd7d19ac43b0a6c5a196fc98ef94b11db",
          "message": "Merge pull request #178 from Chris-Wolfgang/vNext-plus\n\nRelease 0.3.0",
          "timestamp": "2026-08-08T08:22:48-04:00",
          "tree_id": "d5e7fb31b693f07280cc04beda274019e9a1adab",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/4324420dd7d19ac43b0a6c5a196fc98ef94b11db"
        },
        "date": 1786192005089,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7050211.518229167,
            "unit": "ns",
            "range": "± 11097.044354589883"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6105011.2265625,
            "unit": "ns",
            "range": "± 13653.584771399863"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1215645.4381510417,
            "unit": "ns",
            "range": "± 7301.437570855371"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2103506.734375,
            "unit": "ns",
            "range": "± 100407.7843757556"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1670002.0638020833,
            "unit": "ns",
            "range": "± 93677.32557704802"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5337930.786458333,
            "unit": "ns",
            "range": "± 31011.567286750404"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 7722487.052083333,
            "unit": "ns",
            "range": "± 756317.4340053803"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5631433.182291667,
            "unit": "ns",
            "range": "± 76631.52708676753"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45320233.81818181,
            "unit": "ns",
            "range": "± 110569.47794636006"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 74569630.75,
            "unit": "ns",
            "range": "± 2970338.242853957"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 47605592.45454546,
            "unit": "ns",
            "range": "± 649578.4393310725"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1946683.0221354167,
            "unit": "ns",
            "range": "± 5743.099324958919"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3536817.3333333335,
            "unit": "ns",
            "range": "± 161310.0871877995"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3013696.3098958335,
            "unit": "ns",
            "range": "± 308694.84079154336"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6298622.90625,
            "unit": "ns",
            "range": "± 101613.73741756365"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8356821.557291667,
            "unit": "ns",
            "range": "± 656440.1613233745"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7132194.947916667,
            "unit": "ns",
            "range": "± 208853.07952399828"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 42369396.02777778,
            "unit": "ns",
            "range": "± 144449.29357160412"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 91660220,
            "unit": "ns",
            "range": "± 23896959.127859574"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 48822658.166666664,
            "unit": "ns",
            "range": "± 425457.75173991517"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 609024.4388020834,
            "unit": "ns",
            "range": "± 9108.922824960757"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1522943.634765625,
            "unit": "ns",
            "range": "± 50835.20625595955"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 2045073.9166666667,
            "unit": "ns",
            "range": "± 22115.277320829446"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6009075.4140625,
            "unit": "ns",
            "range": "± 30643.074983653263"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 46211112.93939394,
            "unit": "ns",
            "range": "± 208411.0847376062"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 444559983.6666667,
            "unit": "ns",
            "range": "± 4394832.200857086"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "8645ac2751e52620dc0e2a3f7badd0f3cc8dffad",
          "message": "Merge pull request #189 from Chris-Wolfgang/vNext\n\nRelease 0.4.0",
          "timestamp": "2026-08-09T19:29:09-04:00",
          "tree_id": "5b6b437ad0b705e952d77932e1e11298da24d6ef",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/8645ac2751e52620dc0e2a3f7badd0f3cc8dffad"
        },
        "date": 1786318369978,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6977607.6171875,
            "unit": "ns",
            "range": "± 61019.07200889807"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6102827.21875,
            "unit": "ns",
            "range": "± 50539.349917710024"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1212297.2610677083,
            "unit": "ns",
            "range": "± 5846.296839713014"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1740045.1028645833,
            "unit": "ns",
            "range": "± 154256.83622614306"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1657240.8111979167,
            "unit": "ns",
            "range": "± 47024.14190495013"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5268321.7109375,
            "unit": "ns",
            "range": "± 53651.3212915583"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 7073222.255208333,
            "unit": "ns",
            "range": "± 653511.6091975234"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5626022.489583333,
            "unit": "ns",
            "range": "± 19300.6261812044"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45041151.88888889,
            "unit": "ns",
            "range": "± 1293058.9946826184"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 58821893.25,
            "unit": "ns",
            "range": "± 4661780.696297908"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 46386620.48484849,
            "unit": "ns",
            "range": "± 768834.6693971314"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2262608.796875,
            "unit": "ns",
            "range": "± 60683.69788821327"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3940680.4296875,
            "unit": "ns",
            "range": "± 1444366.2348411235"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3075071.515625,
            "unit": "ns",
            "range": "± 411641.0369358898"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6348972.541666667,
            "unit": "ns",
            "range": "± 107424.57972940402"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8154899.526041667,
            "unit": "ns",
            "range": "± 668882.9277820351"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 6740626.817708333,
            "unit": "ns",
            "range": "± 85643.7103142872"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 47160706.88888889,
            "unit": "ns",
            "range": "± 4103385.386720555"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 60974338.11111111,
            "unit": "ns",
            "range": "± 4162873.395625834"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 49704321.44444445,
            "unit": "ns",
            "range": "± 2031931.468094152"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 498804.2783203125,
            "unit": "ns",
            "range": "± 19628.741363753616"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1483290.8033854167,
            "unit": "ns",
            "range": "± 23169.438110336847"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1954672.0794270833,
            "unit": "ns",
            "range": "± 40369.722623945396"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5876850.953125,
            "unit": "ns",
            "range": "± 38669.0798486071"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 45987028.63636363,
            "unit": "ns",
            "range": "± 169666.25469125627"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 432147074.3333333,
            "unit": "ns",
            "range": "± 531464.421983573"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "81b49f2ea93e5f57710d3749bc0a4fdce92ac7fd",
          "message": "Merge pull request #191 from Chris-Wolfgang/chore/packagevalidation-baseline-0.4.0\n\nbuild: bump PackageValidation baseline to 0.4.0",
          "timestamp": "2026-08-09T21:27:12-04:00",
          "tree_id": "ca30fd74fa37422d9f407376b0f9b04e7ebe85ca",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/81b49f2ea93e5f57710d3749bc0a4fdce92ac7fd"
        },
        "date": 1786325443764,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6345414.1640625,
            "unit": "ns",
            "range": "± 66222.84127854771"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5895707.0703125,
            "unit": "ns",
            "range": "± 20417.673026346343"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1314686.6848958333,
            "unit": "ns",
            "range": "± 62372.52368696809"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2742538.6770833335,
            "unit": "ns",
            "range": "± 1353714.504998328"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1792459.0494791667,
            "unit": "ns",
            "range": "± 108888.96291248492"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4635011.854166667,
            "unit": "ns",
            "range": "± 18210.507465657258"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 5852962.765625,
            "unit": "ns",
            "range": "± 112963.68424263498"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5598675.604166667,
            "unit": "ns",
            "range": "± 35616.39665694852"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 38341696,
            "unit": "ns",
            "range": "± 95385.159122909"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 50109753.666666664,
            "unit": "ns",
            "range": "± 2830979.709790293"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 40691309.25,
            "unit": "ns",
            "range": "± 942261.7235885316"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1939869.0416666667,
            "unit": "ns",
            "range": "± 12028.077746873172"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 6327433.729166667,
            "unit": "ns",
            "range": "± 2016661.9601930124"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 4929507.072916667,
            "unit": "ns",
            "range": "± 634217.1380991208"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5953070.794270833,
            "unit": "ns",
            "range": "± 22768.352086702253"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 31001670.944444444,
            "unit": "ns",
            "range": "± 1880119.4195797646"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 15277048.592592591,
            "unit": "ns",
            "range": "± 6425224.1355449"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 40065744.77777778,
            "unit": "ns",
            "range": "± 1441815.2588729295"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 67526702.44444445,
            "unit": "ns",
            "range": "± 8499475.346309064"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 74403223.22222222,
            "unit": "ns",
            "range": "± 20777679.449194793"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 404785.9358723958,
            "unit": "ns",
            "range": "± 11251.294140822294"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1663307.056640625,
            "unit": "ns",
            "range": "± 16932.581761327427"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1999056.7395833333,
            "unit": "ns",
            "range": "± 30986.937193131704"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5899301.877604167,
            "unit": "ns",
            "range": "± 12669.040726200998"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 41288674.11111111,
            "unit": "ns",
            "range": "± 168513.09573999397"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 385342578.3333333,
            "unit": "ns",
            "range": "± 1831211.4770821345"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "ba8b73bf2eae4c07ba9799a5cc0dc58976c0b3da",
          "message": "Merge pull request #198 from Chris-Wolfgang/vNext\n\nRelease 0.5.0 — polymorphic rows & streaming validation",
          "timestamp": "2026-08-11T11:22:30-04:00",
          "tree_id": "fc5529c4f50ef66a1cdfced1a78bfa529267ce85",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/ba8b73bf2eae4c07ba9799a5cc0dc58976c0b3da"
        },
        "date": 1786461971922,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7379291.651041667,
            "unit": "ns",
            "range": "± 3603.0292596263316"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6592785.091145833,
            "unit": "ns",
            "range": "± 22816.85517791576"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1331764.8125,
            "unit": "ns",
            "range": "± 41019.2847567371"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1780440.1966145833,
            "unit": "ns",
            "range": "± 130299.22842804571"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1640575.60546875,
            "unit": "ns",
            "range": "± 88228.5306898974"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5620375.200520833,
            "unit": "ns",
            "range": "± 4639.370189163131"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 9006591.5,
            "unit": "ns",
            "range": "± 348141.7029472805"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5689655.846354167,
            "unit": "ns",
            "range": "± 31863.212177631332"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 44490444.77777778,
            "unit": "ns",
            "range": "± 285195.61652173195"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 78671417.33333333,
            "unit": "ns",
            "range": "± 3990123.067514328"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 46648675.78787879,
            "unit": "ns",
            "range": "± 530964.6123283356"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2231388.7526041665,
            "unit": "ns",
            "range": "± 25603.290445344763"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3253182.1223958335,
            "unit": "ns",
            "range": "± 364851.42595822783"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3104463.3515625,
            "unit": "ns",
            "range": "± 370171.9149632305"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6529090.611979167,
            "unit": "ns",
            "range": "± 52891.55849366873"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9452039.067708334,
            "unit": "ns",
            "range": "± 648908.1308427032"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 8032588.291666667,
            "unit": "ns",
            "range": "± 134316.05116732215"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 52131865.333333336,
            "unit": "ns",
            "range": "± 496770.10636745574"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 80869916.16666667,
            "unit": "ns",
            "range": "± 12264471.070562005"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 53392114.77777777,
            "unit": "ns",
            "range": "± 4141672.1067910134"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 565933.6100260416,
            "unit": "ns",
            "range": "± 8501.040248643269"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1496866.93359375,
            "unit": "ns",
            "range": "± 50385.96984737413"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 2030192.8151041667,
            "unit": "ns",
            "range": "± 31825.907301786847"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5852555.151041667,
            "unit": "ns",
            "range": "± 14099.61071267944"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 48516075.333333336,
            "unit": "ns",
            "range": "± 178254.24248792688"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 484528038,
            "unit": "ns",
            "range": "± 4607865.672395735"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "231fb807d97fb07175bca316e2ee8343a6869cc1",
          "message": "Merge pull request #199 from Chris-Wolfgang/chore/packagevalidation-baseline-0.5.0\n\nBump PackageValidation baseline to 0.5.0",
          "timestamp": "2026-08-11T13:15:01-04:00",
          "tree_id": "00c4efb07bd6da72152b06e5d51be9eb42330c64",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/231fb807d97fb07175bca316e2ee8343a6869cc1"
        },
        "date": 1786468707419,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5941069.234375,
            "unit": "ns",
            "range": "± 18888.442950304667"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6348851.588541667,
            "unit": "ns",
            "range": "± 391755.81249718514"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1257289.2252604167,
            "unit": "ns",
            "range": "± 45548.281529580425"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1907453.8177083333,
            "unit": "ns",
            "range": "± 256519.4026079958"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1680235.9361979167,
            "unit": "ns",
            "range": "± 5699.897455237129"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4598055.372395833,
            "unit": "ns",
            "range": "± 6731.663343693227"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 5580369.786458333,
            "unit": "ns",
            "range": "± 113061.9443604849"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5408149.90625,
            "unit": "ns",
            "range": "± 38606.251195308054"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 36889664.547619045,
            "unit": "ns",
            "range": "± 92696.12761811966"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 50945126.185185194,
            "unit": "ns",
            "range": "± 5099143.504242271"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 37909946.48717949,
            "unit": "ns",
            "range": "± 57074.358470803236"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2238740.3489583335,
            "unit": "ns",
            "range": "± 111799.83283027075"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3568855.4088541665,
            "unit": "ns",
            "range": "± 208711.5062374634"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3341349.3828125,
            "unit": "ns",
            "range": "± 316724.5508451339"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6088173.692708333,
            "unit": "ns",
            "range": "± 34183.209607847166"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8361421.145833333,
            "unit": "ns",
            "range": "± 242685.58397296068"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 8249726.838541667,
            "unit": "ns",
            "range": "± 737035.470815478"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 47625929.166666664,
            "unit": "ns",
            "range": "± 3627922.8629170274"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 79004607.66666667,
            "unit": "ns",
            "range": "± 7575404.097987353"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 61247504.5,
            "unit": "ns",
            "range": "± 7317695.757795909"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 404531.2353515625,
            "unit": "ns",
            "range": "± 6880.869068836323"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1628676.4635416667,
            "unit": "ns",
            "range": "± 35848.382746599134"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 2112104.6484375,
            "unit": "ns",
            "range": "± 28144.575439374792"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5124520.106770833,
            "unit": "ns",
            "range": "± 13239.220152536735"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 38211760.333333336,
            "unit": "ns",
            "range": "± 364755.0046778952"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 382871762,
            "unit": "ns",
            "range": "± 4268198.114702386"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "45fe2db45a36d68159c62df1f785655c6d53f7d4",
          "message": "Merge pull request #203 from Chris-Wolfgang/vNext\n\nRelease 0.6.0",
          "timestamp": "2026-08-13T13:20:42-04:00",
          "tree_id": "a4e74a38e3cfc4f8e9cc634b3716bbca14aacbc7",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/45fe2db45a36d68159c62df1f785655c6d53f7d4"
        },
        "date": 1786641870839,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7180891.997395833,
            "unit": "ns",
            "range": "± 24100.308954892524"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6784463.453125,
            "unit": "ns",
            "range": "± 38272.64089465168"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1205332.2584635417,
            "unit": "ns",
            "range": "± 2034.8520972904494"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1731297.1848958333,
            "unit": "ns",
            "range": "± 91052.27180339783"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1437225.693359375,
            "unit": "ns",
            "range": "± 7897.019890830331"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5270574.338541667,
            "unit": "ns",
            "range": "± 15891.102968391535"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8260083.921875,
            "unit": "ns",
            "range": "± 246344.6967203911"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5647794.171875,
            "unit": "ns",
            "range": "± 60638.24015132665"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 46842935.80555555,
            "unit": "ns",
            "range": "± 1740804.1917103317"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 71594249.33333333,
            "unit": "ns",
            "range": "± 15306547.123321038"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 48459074.21212121,
            "unit": "ns",
            "range": "± 1014623.24939318"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2222202.8177083335,
            "unit": "ns",
            "range": "± 43020.2750888546"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2993751.1536458335,
            "unit": "ns",
            "range": "± 83747.70042549048"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3024781.8723958335,
            "unit": "ns",
            "range": "± 334246.54555342055"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6607926.450520833,
            "unit": "ns",
            "range": "± 34957.434094269855"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 10002417,
            "unit": "ns",
            "range": "± 283237.9248043849"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7305972.671875,
            "unit": "ns",
            "range": "± 183127.8309439744"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 50879428.333333336,
            "unit": "ns",
            "range": "± 1311265.644659801"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 78269844.66666667,
            "unit": "ns",
            "range": "± 11052979.470311945"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 54076988.88888889,
            "unit": "ns",
            "range": "± 3481800.6318697357"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 579560.9986979166,
            "unit": "ns",
            "range": "± 7812.790711164066"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1521744.255859375,
            "unit": "ns",
            "range": "± 38131.6181649743"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 2099088.3854166665,
            "unit": "ns",
            "range": "± 69474.19318121651"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5810420.005208333,
            "unit": "ns",
            "range": "± 15047.404563533644"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 47036249.57575757,
            "unit": "ns",
            "range": "± 221456.7990032412"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 473406409,
            "unit": "ns",
            "range": "± 11492166.831266286"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "c29b4859e35f3597c0dfbe3a1ff388d2e2796ecb",
          "message": "Merge pull request #214 from Chris-Wolfgang/chore/baseline-0.6.0\n\nchore(release): advance PackageValidation baseline to 0.6.0",
          "timestamp": "2026-08-14T14:31:52-04:00",
          "tree_id": "a13c81482c7477d3a0266c3a1c7c4683e29f1747",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/c29b4859e35f3597c0dfbe3a1ff388d2e2796ecb"
        },
        "date": 1786732530254,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7063680.544270833,
            "unit": "ns",
            "range": "± 24444.664251265058"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6989690.145833333,
            "unit": "ns",
            "range": "± 16971.084122185828"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1214230.9485677083,
            "unit": "ns",
            "range": "± 9756.391020031411"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1994903.2369791667,
            "unit": "ns",
            "range": "± 48138.79027231931"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1672303.5924479167,
            "unit": "ns",
            "range": "± 45616.794981233434"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5421472.7578125,
            "unit": "ns",
            "range": "± 17778.827360746887"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8083897.807291667,
            "unit": "ns",
            "range": "± 805828.208605756"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5693793.010416667,
            "unit": "ns",
            "range": "± 66142.81485425502"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 46916328.424242415,
            "unit": "ns",
            "range": "± 120432.5910951317"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 88737175.83333333,
            "unit": "ns",
            "range": "± 3597970.907999894"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 49104785.1,
            "unit": "ns",
            "range": "± 544359.3180534076"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2347975.0520833335,
            "unit": "ns",
            "range": "± 231621.18839359976"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3337529.8958333335,
            "unit": "ns",
            "range": "± 836109.8736584304"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2937925.484375,
            "unit": "ns",
            "range": "± 159530.90141770517"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6476533.520833333,
            "unit": "ns",
            "range": "± 11266.828583543507"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8971223.817708334,
            "unit": "ns",
            "range": "± 877266.0278284923"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7237549.59375,
            "unit": "ns",
            "range": "± 45639.14602273279"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 51776350.666666664,
            "unit": "ns",
            "range": "± 1126832.69887341"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 109751611.33333333,
            "unit": "ns",
            "range": "± 45407510.16237484"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 50203331.666666664,
            "unit": "ns",
            "range": "± 408177.3484248105"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 560301.0891927084,
            "unit": "ns",
            "range": "± 19466.161681276786"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1506112.0533854167,
            "unit": "ns",
            "range": "± 37345.49127080219"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 2056431.875,
            "unit": "ns",
            "range": "± 23295.52827325382"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6301804.197916667,
            "unit": "ns",
            "range": "± 9047.89509743079"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 48333972.42424243,
            "unit": "ns",
            "range": "± 371252.6189660205"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 467936386.6666667,
            "unit": "ns",
            "range": "± 3958542.409567735"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "dbe1e768de3adcf01bb64b988c882513c48d9ffe",
          "message": "Merge pull request #204 from Chris-Wolfgang/chore/inspectcode-noise-floor\n\nchore(inspectcode): retire 7 remaining alerts on main",
          "timestamp": "2026-08-18T13:16:45-04:00",
          "tree_id": "5b2fd03ad4b993bb9ded021acc9602b2d6ae9930",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/dbe1e768de3adcf01bb64b988c882513c48d9ffe"
        },
        "date": 1787073634605,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6826801.8984375,
            "unit": "ns",
            "range": "± 26859.33373667592"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6669521.854166667,
            "unit": "ns",
            "range": "± 57486.35098317459"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1271988.4765625,
            "unit": "ns",
            "range": "± 48142.27469005191"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1725425.7265625,
            "unit": "ns",
            "range": "± 112706.945009115"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1598937.5546875,
            "unit": "ns",
            "range": "± 99647.60919353359"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5153708.372395833,
            "unit": "ns",
            "range": "± 5054.909147486153"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6881118.067708333,
            "unit": "ns",
            "range": "± 435381.82900634944"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5577055.322916667,
            "unit": "ns",
            "range": "± 51964.47677578477"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 44855837.30303031,
            "unit": "ns",
            "range": "± 208137.73527202447"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 85343679,
            "unit": "ns",
            "range": "± 1790085.1413888112"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 48266960.48484849,
            "unit": "ns",
            "range": "± 658911.6148932867"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2316614.2942708335,
            "unit": "ns",
            "range": "± 121863.3452941131"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3300119.4817708335,
            "unit": "ns",
            "range": "± 410103.9717886398"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2966844.1432291665,
            "unit": "ns",
            "range": "± 187257.1866865047"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6511928.934895833,
            "unit": "ns",
            "range": "± 29065.342404046667"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8109597.75,
            "unit": "ns",
            "range": "± 356459.9083021389"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 6906071.3046875,
            "unit": "ns",
            "range": "± 99597.07301403068"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 44962335.36363637,
            "unit": "ns",
            "range": "± 1046891.4678653765"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 74123995.83333333,
            "unit": "ns",
            "range": "± 2572851.4318932374"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 46824216.81818182,
            "unit": "ns",
            "range": "± 1212140.5953844567"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 523275.6302083333,
            "unit": "ns",
            "range": "± 18208.67294979087"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1516513.90234375,
            "unit": "ns",
            "range": "± 13855.580592361546"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1953107.9270833333,
            "unit": "ns",
            "range": "± 69791.78185112205"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5797440.888020833,
            "unit": "ns",
            "range": "± 18511.270500918807"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 45723572.878787875,
            "unit": "ns",
            "range": "± 153924.2604716062"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 450744412,
            "unit": "ns",
            "range": "± 9636860.521988891"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "d0610ebe3fde92b06e4f97c3ad7c9243ee432003",
          "message": "Merge pull request #227 from Chris-Wolfgang/protected/release-0.6.1-workflow-hardening\n\nchore(security): protected-file split ahead of the 0.6.1 release PR",
          "timestamp": "2026-08-20T22:02:19-04:00",
          "tree_id": "22b78c208c42397d1742c2063c3b52c35f06cd94",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/d0610ebe3fde92b06e4f97c3ad7c9243ee432003"
        },
        "date": 1787277974664,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6930492.705729167,
            "unit": "ns",
            "range": "± 65207.32080107152"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6576913.854166667,
            "unit": "ns",
            "range": "± 9696.099805955064"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1284241.6588541667,
            "unit": "ns",
            "range": "± 74726.50939929792"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2347383.0885416665,
            "unit": "ns",
            "range": "± 773526.7475069127"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1664866.8333333333,
            "unit": "ns",
            "range": "± 139249.83448572533"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5455706.6640625,
            "unit": "ns",
            "range": "± 16269.812096328627"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8798096.671875,
            "unit": "ns",
            "range": "± 418477.65639826225"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5786900.354166667,
            "unit": "ns",
            "range": "± 92348.79738057012"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45388666.44444445,
            "unit": "ns",
            "range": "± 102061.97321304663"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 73769748.66666667,
            "unit": "ns",
            "range": "± 5174447.09900009"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 47970764.76666667,
            "unit": "ns",
            "range": "± 413965.8190348721"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2315998.7135416665,
            "unit": "ns",
            "range": "± 139442.0409006644"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3155126.3098958335,
            "unit": "ns",
            "range": "± 51628.10744909964"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2899905.0338541665,
            "unit": "ns",
            "range": "± 142935.87443186354"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6736658.484375,
            "unit": "ns",
            "range": "± 30153.22708898777"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8870486.411458334,
            "unit": "ns",
            "range": "± 879363.7527754531"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7176172.15625,
            "unit": "ns",
            "range": "± 136067.44709243174"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 51780206.833333336,
            "unit": "ns",
            "range": "± 659898.67934637"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 77658149.83333333,
            "unit": "ns",
            "range": "± 14682411.349942908"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 48658712.73333333,
            "unit": "ns",
            "range": "± 916404.196349848"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 582719.09765625,
            "unit": "ns",
            "range": "± 51284.24669872663"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1526144.1236979167,
            "unit": "ns",
            "range": "± 29664.080184891507"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1904948.4544270833,
            "unit": "ns",
            "range": "± 28432.05158153623"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5790666.53125,
            "unit": "ns",
            "range": "± 51215.96706273904"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 47494976.151515156,
            "unit": "ns",
            "range": "± 1055433.925403218"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 445588130.3333333,
            "unit": "ns",
            "range": "± 2029686.7311150096"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "e71bb5a18a2d8248476b4ae4e6b2000c6fe66729",
          "message": "Merge pull request #225 from Chris-Wolfgang/vNext\n\nchore(release): prepare 0.6.1",
          "timestamp": "2026-08-20T22:38:03-04:00",
          "tree_id": "72ada5d47a91a80b5938975fd867ae5be8a352ba",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/e71bb5a18a2d8248476b4ae4e6b2000c6fe66729"
        },
        "date": 1787280126657,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 4356539.182291667,
            "unit": "ns",
            "range": "± 15975.509457612208"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 4371143.1875,
            "unit": "ns",
            "range": "± 12444.580501542629"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1100138.9934895833,
            "unit": "ns",
            "range": "± 138971.5348372591"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1186164.8815104167,
            "unit": "ns",
            "range": "± 62989.530514299644"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1399799.7252604167,
            "unit": "ns",
            "range": "± 137147.36429466645"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3335673.86328125,
            "unit": "ns",
            "range": "± 13148.973771969266"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4299361.885416667,
            "unit": "ns",
            "range": "± 171065.58393101877"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4852599.458333333,
            "unit": "ns",
            "range": "± 159899.335772693"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 30131038.260416668,
            "unit": "ns",
            "range": "± 13665.181083621874"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 39365435.7948718,
            "unit": "ns",
            "range": "± 1344359.8947912895"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 28593607.6875,
            "unit": "ns",
            "range": "± 69281.80345762386"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1601333.640625,
            "unit": "ns",
            "range": "± 83842.16994644483"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2301146.4947916665,
            "unit": "ns",
            "range": "± 107444.62827139188"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3886968.4635416665,
            "unit": "ns",
            "range": "± 2553069.2221407834"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4271049.356770833,
            "unit": "ns",
            "range": "± 14483.426727749773"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8921853.933333334,
            "unit": "ns",
            "range": "± 2867739.1874382887"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 9737962.247395834,
            "unit": "ns",
            "range": "± 2008019.1044929654"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 32109311.333333332,
            "unit": "ns",
            "range": "± 265303.83693657885"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 83446671.55555557,
            "unit": "ns",
            "range": "± 7341021.890463337"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 93357367.66666667,
            "unit": "ns",
            "range": "± 32333759.80883737"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 360026.9134114583,
            "unit": "ns",
            "range": "± 10892.780660312583"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1252129.49609375,
            "unit": "ns",
            "range": "± 5589.000488629664"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1461820.9778645833,
            "unit": "ns",
            "range": "± 12798.82639635719"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4258766.244791667,
            "unit": "ns",
            "range": "± 31365.795847362908"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 34413656.833333336,
            "unit": "ns",
            "range": "± 1847766.590166763"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 279987937.3333333,
            "unit": "ns",
            "range": "± 1775733.6369130178"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "1bd87e6b43d5ddc1cdecd996ca286b90523f83bf",
          "message": "Merge pull request #228 from Chris-Wolfgang/chore/packagevalidation-baseline-0.6.1\n\nchore(release): advance PackageValidation baseline to 0.6.1",
          "timestamp": "2026-08-21T12:20:14-04:00",
          "tree_id": "c7784779a0e89f316c712ff29e520779a5526045",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/1bd87e6b43d5ddc1cdecd996ca286b90523f83bf"
        },
        "date": 1787329443457,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6585921.598958333,
            "unit": "ns",
            "range": "± 7994.664520436856"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6450900.505208333,
            "unit": "ns",
            "range": "± 6334.058347304202"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1218326.640625,
            "unit": "ns",
            "range": "± 1622.7215036180087"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1990752.2838541667,
            "unit": "ns",
            "range": "± 194580.95776371064"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1605115.4856770833,
            "unit": "ns",
            "range": "± 7358.875562050229"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5110795.078125,
            "unit": "ns",
            "range": "± 9262.439629898916"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 7490356.71875,
            "unit": "ns",
            "range": "± 577891.8532545867"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5635222.088541667,
            "unit": "ns",
            "range": "± 23231.2138681188"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 44724045,
            "unit": "ns",
            "range": "± 204840.8960651433"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 57676577.88888889,
            "unit": "ns",
            "range": "± 668408.6384659741"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 45388168.54545454,
            "unit": "ns",
            "range": "± 176292.1427734703"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2251884.6380208335,
            "unit": "ns",
            "range": "± 18005.663590967553"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3263835.2890625,
            "unit": "ns",
            "range": "± 353494.02086997114"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3125298.9635416665,
            "unit": "ns",
            "range": "± 632932.8849150959"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6586292.416666667,
            "unit": "ns",
            "range": "± 3694.548879621097"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8750341.90625,
            "unit": "ns",
            "range": "± 889682.2801854528"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 6913522.5,
            "unit": "ns",
            "range": "± 101644.73689388022"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 45436680.916666664,
            "unit": "ns",
            "range": "± 754338.7847560232"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 84073244,
            "unit": "ns",
            "range": "± 4378013.964608952"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 49994645.666666664,
            "unit": "ns",
            "range": "± 3211243.923669475"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 537317.8590494791,
            "unit": "ns",
            "range": "± 15194.742973413953"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1544951.6842447917,
            "unit": "ns",
            "range": "± 14937.596301594653"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 2085520.5989583333,
            "unit": "ns",
            "range": "± 13761.747985586524"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6213576.588541667,
            "unit": "ns",
            "range": "± 15082.12779764312"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 45184911.63636363,
            "unit": "ns",
            "range": "± 154742.96472089566"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 428722313.3333333,
            "unit": "ns",
            "range": "± 2226869.1919096494"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "adc9b0307e04832ef0012db21643f50dbaa46fc1",
          "message": "Merge pull request #230 from Chris-Wolfgang/dependabot/nuget/dotnet-dependencies-1710a68599\n\nBump the dotnet-dependencies group with 5 updates",
          "timestamp": "2026-08-21T17:56:02-04:00",
          "tree_id": "435bd16b9c12ecad039f7cc1b48239335f02ee57",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/adc9b0307e04832ef0012db21643f50dbaa46fc1"
        },
        "date": 1787349567738,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5292956.432291667,
            "unit": "ns",
            "range": "± 19225.211138266684"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5268357.515625,
            "unit": "ns",
            "range": "± 47066.556684414434"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1108640.67578125,
            "unit": "ns",
            "range": "± 66130.1046469191"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1523989.0130208333,
            "unit": "ns",
            "range": "± 55254.284882162836"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1507271.7721354167,
            "unit": "ns",
            "range": "± 68471.82294908859"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3926981.4661458335,
            "unit": "ns",
            "range": "± 10515.631754793096"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4807009.723958333,
            "unit": "ns",
            "range": "± 144557.38297954778"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4623659.7421875,
            "unit": "ns",
            "range": "± 49490.15818465723"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 33515592.645833332,
            "unit": "ns",
            "range": "± 139937.67019284444"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 41399136.416666664,
            "unit": "ns",
            "range": "± 884113.834999593"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 32826733.1875,
            "unit": "ns",
            "range": "± 225823.37946491086"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2398393.8489583335,
            "unit": "ns",
            "range": "± 495634.00152239174"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3744061.4661458335,
            "unit": "ns",
            "range": "± 1093836.3855696677"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3159642.6302083335,
            "unit": "ns",
            "range": "± 770854.0839141713"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4980301.619791667,
            "unit": "ns",
            "range": "± 12397.992888278175"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 10141960.138888888,
            "unit": "ns",
            "range": "± 1948990.7937794628"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 5524250.434895833,
            "unit": "ns",
            "range": "± 112359.9168438239"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 37676073.666666664,
            "unit": "ns",
            "range": "± 391480.887455712"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 54381546.88888889,
            "unit": "ns",
            "range": "± 6443821.856038839"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 43647160.97222222,
            "unit": "ns",
            "range": "± 825280.4957121676"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 332607.0813802083,
            "unit": "ns",
            "range": "± 10389.762016041988"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1440456.3600260417,
            "unit": "ns",
            "range": "± 14375.269003622943"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1687431.2825520833,
            "unit": "ns",
            "range": "± 25789.100905778334"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4316841.375,
            "unit": "ns",
            "range": "± 20813.867173158964"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 32624418.622222226,
            "unit": "ns",
            "range": "± 84988.89372425458"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 319372872.5,
            "unit": "ns",
            "range": "± 1184734.4611220905"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "0b1079a5bf2cf50ed898f695d5fef4c5f1e81e55",
          "message": "Merge pull request #235 from Chris-Wolfgang/vNext\n\nRelease v0.7.0 — CsvValidationResult two-ctor API + alert cleanup",
          "timestamp": "2026-08-22T12:27:36-04:00",
          "tree_id": "a236d207ef5516c98e21044870fc38a43b582dde",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/0b1079a5bf2cf50ed898f695d5fef4c5f1e81e55"
        },
        "date": 1787416272931,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7036003.864583333,
            "unit": "ns",
            "range": "± 51207.539159631924"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6556153.505208333,
            "unit": "ns",
            "range": "± 44455.59905309951"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1217003.3411458333,
            "unit": "ns",
            "range": "± 2115.9047040900773"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1708430.7018229167,
            "unit": "ns",
            "range": "± 113413.98524414352"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1735226.1015625,
            "unit": "ns",
            "range": "± 55227.74957835013"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5250802.783854167,
            "unit": "ns",
            "range": "± 75719.67978017489"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6743449.416666667,
            "unit": "ns",
            "range": "± 70506.7572657624"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5630953.440104167,
            "unit": "ns",
            "range": "± 84733.71281738127"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 44350563.38888889,
            "unit": "ns",
            "range": "± 70767.32058009361"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 62819908.25,
            "unit": "ns",
            "range": "± 2718982.243995079"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 47599704.696969695,
            "unit": "ns",
            "range": "± 700782.6607046316"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2359860.7005208335,
            "unit": "ns",
            "range": "± 150940.2047436689"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3139561.6744791665,
            "unit": "ns",
            "range": "± 649700.3328769113"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3273002.5729166665,
            "unit": "ns",
            "range": "± 726102.4566445127"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 7015145.489583333,
            "unit": "ns",
            "range": "± 648810.5485442017"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 7845623.234375,
            "unit": "ns",
            "range": "± 167601.26039176277"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7127629.510416667,
            "unit": "ns",
            "range": "± 106084.21979494077"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 50982763.666666664,
            "unit": "ns",
            "range": "± 4477655.225852598"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 67360607.66666667,
            "unit": "ns",
            "range": "± 861663.529748769"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 52089780.55555555,
            "unit": "ns",
            "range": "± 3053443.2956213043"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 514650.095703125,
            "unit": "ns",
            "range": "± 12829.579733439352"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1533874.4375,
            "unit": "ns",
            "range": "± 27502.465487575453"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1954025.8020833333,
            "unit": "ns",
            "range": "± 42927.005059890565"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6270636.640625,
            "unit": "ns",
            "range": "± 6046.664333585032"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 46182491.696969695,
            "unit": "ns",
            "range": "± 357603.26224319875"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 441945063.3333333,
            "unit": "ns",
            "range": "± 11736967.730877612"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "caae8d4dbf560666d9764add440c66b362262971",
          "message": "Merge pull request #238 from Chris-Wolfgang/chore/baseline-0.7.0\n\nchore(pack): advance PackageValidation baseline to 0.7.0",
          "timestamp": "2026-08-22T14:53:54-04:00",
          "tree_id": "7202bbe419a71b3b1cc248919a167b99c108f935",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/caae8d4dbf560666d9764add440c66b362262971"
        },
        "date": 1787425052325,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7635613.981770833,
            "unit": "ns",
            "range": "± 35221.28357027072"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 7018402.005208333,
            "unit": "ns",
            "range": "± 130991.99178905871"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1290327.3151041667,
            "unit": "ns",
            "range": "± 76035.63543371779"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1920680.8177083333,
            "unit": "ns",
            "range": "± 101223.30663558526"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1702364.1119791667,
            "unit": "ns",
            "range": "± 146311.52588947385"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5437262.278645833,
            "unit": "ns",
            "range": "± 45061.409822589456"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8583513.614583334,
            "unit": "ns",
            "range": "± 364242.9254918597"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5816784.7421875,
            "unit": "ns",
            "range": "± 11193.06191147179"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 47065450.303030305,
            "unit": "ns",
            "range": "± 70437.37704217549"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 113002652,
            "unit": "ns",
            "range": "± 16655473.435591197"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 49351339.57575757,
            "unit": "ns",
            "range": "± 993707.3594976604"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2249724.0494791665,
            "unit": "ns",
            "range": "± 47815.94852447569"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3108113.5208333335,
            "unit": "ns",
            "range": "± 65258.20278141589"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3058026.1015625,
            "unit": "ns",
            "range": "± 494573.47670299374"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6871203.638020833,
            "unit": "ns",
            "range": "± 64610.55561180641"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9664515.682291666,
            "unit": "ns",
            "range": "± 666075.8706140332"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7700762.958333333,
            "unit": "ns",
            "range": "± 515980.97955404455"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 51004131,
            "unit": "ns",
            "range": "± 584647.2279766236"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 99001981.66666667,
            "unit": "ns",
            "range": "± 7872342.971497452"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 54942459.111111104,
            "unit": "ns",
            "range": "± 1484081.9969944137"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 549446.4498697916,
            "unit": "ns",
            "range": "± 11086.026817941854"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1540510.458984375,
            "unit": "ns",
            "range": "± 53723.11747372426"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1953229.16015625,
            "unit": "ns",
            "range": "± 40609.34253322115"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6172652.5234375,
            "unit": "ns",
            "range": "± 42882.45937200105"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 49203397.03030303,
            "unit": "ns",
            "range": "± 275877.64532392623"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 472758791.6666667,
            "unit": "ns",
            "range": "± 5809410.16309077"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "239a9f0324d67f70b30ef4ea5e8aaefa8932dec1",
          "message": "Merge pull request #244 from Chris-Wolfgang/vNext\n\nRelease v0.7.1 — analyzer noise cleanup (0.7.x line)",
          "timestamp": "2026-08-23T09:54:19-04:00",
          "tree_id": "183ca53789ed1e70ac8b1d550eaed0b64f0b1997",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/239a9f0324d67f70b30ef4ea5e8aaefa8932dec1"
        },
        "date": 1787493481784,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7216345.5546875,
            "unit": "ns",
            "range": "± 9027.614399992051"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6897818.3984375,
            "unit": "ns",
            "range": "± 30339.010162099337"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1251238.3209635417,
            "unit": "ns",
            "range": "± 6250.973362689195"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1810055.0911458333,
            "unit": "ns",
            "range": "± 43060.93829850299"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1700768.2981770833,
            "unit": "ns",
            "range": "± 47963.471695976696"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5275006.125,
            "unit": "ns",
            "range": "± 18214.356985107115"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8412469.140625,
            "unit": "ns",
            "range": "± 394581.11631642777"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5880290.908854167,
            "unit": "ns",
            "range": "± 60546.95964535229"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45206867.36363637,
            "unit": "ns",
            "range": "± 138722.9419776465"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 104190532.33333333,
            "unit": "ns",
            "range": "± 9439149.533975204"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 48686229.90909091,
            "unit": "ns",
            "range": "± 987031.0394779703"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2202131.03125,
            "unit": "ns",
            "range": "± 15344.835969455797"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2928507.4635416665,
            "unit": "ns",
            "range": "± 149044.4809064487"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3173736.9947916665,
            "unit": "ns",
            "range": "± 592067.4092506293"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6950334.0859375,
            "unit": "ns",
            "range": "± 170531.86194545648"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9487175.822916666,
            "unit": "ns",
            "range": "± 336801.87140228326"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7674322.260416667,
            "unit": "ns",
            "range": "± 411443.8700809739"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 55140382.166666664,
            "unit": "ns",
            "range": "± 4654917.229477725"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 84189882.5,
            "unit": "ns",
            "range": "± 3399963.3341354947"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 54811378.166666664,
            "unit": "ns",
            "range": "± 5815748.549350491"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 578052.9664713541,
            "unit": "ns",
            "range": "± 30822.55604859463"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1500645.7571614583,
            "unit": "ns",
            "range": "± 12952.447794615186"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1907381.8190104167,
            "unit": "ns",
            "range": "± 45870.90303991719"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6031602.864583333,
            "unit": "ns",
            "range": "± 17191.140545842998"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 47454945.303030305,
            "unit": "ns",
            "range": "± 561089.3193443015"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 465676863,
            "unit": "ns",
            "range": "± 10893680.831477119"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "53332faeaf7abd6a368271e17e7c9d11aa69ee85",
          "message": "Merge pull request #248 from Chris-Wolfgang/chore/baseline-0.7.1\n\nchore(pack): advance PackageValidation baseline to 0.7.1",
          "timestamp": "2026-08-23T15:45:11-04:00",
          "tree_id": "818c534fec0ccf934ec4313e84239827495a8351",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/53332faeaf7abd6a368271e17e7c9d11aa69ee85"
        },
        "date": 1787514538795,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6665560.6171875,
            "unit": "ns",
            "range": "± 16706.620318108333"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6666183.2734375,
            "unit": "ns",
            "range": "± 15275.624827764037"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1213843.263671875,
            "unit": "ns",
            "range": "± 4861.471614820692"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1738679.4713541667,
            "unit": "ns",
            "range": "± 51676.87019931458"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 2097227.5885416665,
            "unit": "ns",
            "range": "± 46779.28708992498"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5158438.481770833,
            "unit": "ns",
            "range": "± 9590.936760586892"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 7136765.760416667,
            "unit": "ns",
            "range": "± 921084.1251316866"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5620203.875,
            "unit": "ns",
            "range": "± 17191.999362991697"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 50073169.19444444,
            "unit": "ns",
            "range": "± 4933852.226553261"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 105292747.66666667,
            "unit": "ns",
            "range": "± 19726481.563431866"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 47866860.45454546,
            "unit": "ns",
            "range": "± 623058.9116239543"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2403920.3802083335,
            "unit": "ns",
            "range": "± 114706.42778124992"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3026681.0286458335,
            "unit": "ns",
            "range": "± 276756.24080291245"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2923751.5078125,
            "unit": "ns",
            "range": "± 214440.46002516043"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6639918.419270833,
            "unit": "ns",
            "range": "± 82346.48899366816"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8543933.911458334,
            "unit": "ns",
            "range": "± 989592.3092578655"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 6879947.041666667,
            "unit": "ns",
            "range": "± 59376.83843929313"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 45554386.54545454,
            "unit": "ns",
            "range": "± 741077.6163904502"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 72739285.16666667,
            "unit": "ns",
            "range": "± 3700901.093512441"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 51710901.333333336,
            "unit": "ns",
            "range": "± 1301988.1079588758"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 519098.0856119792,
            "unit": "ns",
            "range": "± 33365.168419442925"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1485601.4108072917,
            "unit": "ns",
            "range": "± 7176.408781229326"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 2150414.7473958335,
            "unit": "ns",
            "range": "± 119013.63077819337"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5737970.966145833,
            "unit": "ns",
            "range": "± 10712.941541077536"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 45750394.30303031,
            "unit": "ns",
            "range": "± 150969.09657084107"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 439655298.3333333,
            "unit": "ns",
            "range": "± 3027670.7271267683"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "b2f2d30ca93c8222575d79cf717e29e8ab04f08c",
          "message": "Merge pull request #265 from Chris-Wolfgang/vNext\n\nRelease v0.8.0 — options-record configuration and setter deprecation",
          "timestamp": "2026-08-29T20:54:48-04:00",
          "tree_id": "307a767160b092cd952e7b9da84c251e5152c344",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/b2f2d30ca93c8222575d79cf717e29e8ab04f08c"
        },
        "date": 1788051491991,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5130812.080729167,
            "unit": "ns",
            "range": "± 6705.70256457456"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5083090.833333333,
            "unit": "ns",
            "range": "± 21785.660805909523"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 963185.7141927084,
            "unit": "ns",
            "range": "± 8847.13581301122"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1394626.3072916667,
            "unit": "ns",
            "range": "± 208997.17178575805"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1408400.2760416667,
            "unit": "ns",
            "range": "± 151088.98961892346"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4072472.625,
            "unit": "ns",
            "range": "± 8316.75500361903"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4891381.3125,
            "unit": "ns",
            "range": "± 48396.057847874166"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4451328.5625,
            "unit": "ns",
            "range": "± 143006.51659052685"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 34979309.64444444,
            "unit": "ns",
            "range": "± 345841.90782907413"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 47170219.696969695,
            "unit": "ns",
            "range": "± 1596888.8981091126"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 36019898.589743584,
            "unit": "ns",
            "range": "± 696483.0313790484"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2237284.3333333335,
            "unit": "ns",
            "range": "± 330100.67334654"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2637219.484375,
            "unit": "ns",
            "range": "± 461585.3163367923"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2912841.6276041665,
            "unit": "ns",
            "range": "± 397897.1315704727"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5129825.1640625,
            "unit": "ns",
            "range": "± 24108.394109351193"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8893144.119791666,
            "unit": "ns",
            "range": "± 3478535.988460876"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 15153569.291666666,
            "unit": "ns",
            "range": "± 9466256.589076916"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 35562999.57777778,
            "unit": "ns",
            "range": "± 72641.4220887591"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 74500585.22222222,
            "unit": "ns",
            "range": "± 25135970.361350015"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 54713959.77777778,
            "unit": "ns",
            "range": "± 1111421.169065003"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 405091.0325520833,
            "unit": "ns",
            "range": "± 12148.509304594829"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1199520.6139322917,
            "unit": "ns",
            "range": "± 12016.211687809175"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1470123.2408854167,
            "unit": "ns",
            "range": "± 10227.968283445076"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4473750.421875,
            "unit": "ns",
            "range": "± 31204.05542709128"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 36131225.21428571,
            "unit": "ns",
            "range": "± 196896.44353590236"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 342886216.6666667,
            "unit": "ns",
            "range": "± 849315.9525832146"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "570d8ba873c760ac2f0421fd9893d79a850be5cc",
          "message": "Merge pull request #267 from Chris-Wolfgang/chore/baseline-0.8.0\n\nchore(pack): advance PackageValidation baseline to 0.8.0",
          "timestamp": "2026-08-29T21:43:40-04:00",
          "tree_id": "59e87f8db34a7febde5c6952eea6dec79c1422ab",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/570d8ba873c760ac2f0421fd9893d79a850be5cc"
        },
        "date": 1788054434046,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5067669.901041667,
            "unit": "ns",
            "range": "± 5301.9998709555"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5137381.817708333,
            "unit": "ns",
            "range": "± 40399.19965790369"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1129069.6197916667,
            "unit": "ns",
            "range": "± 73066.3118538781"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1578889.76953125,
            "unit": "ns",
            "range": "± 120458.18239692746"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1503062.2981770833,
            "unit": "ns",
            "range": "± 166792.88659973364"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3872439.9609375,
            "unit": "ns",
            "range": "± 5909.677877301297"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 5024895.203125,
            "unit": "ns",
            "range": "± 125697.95715117238"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4425974.880208333,
            "unit": "ns",
            "range": "± 27080.85188522488"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 30155028.375,
            "unit": "ns",
            "range": "± 71248.0462527019"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 74094853.33333333,
            "unit": "ns",
            "range": "± 3099961.0209472524"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 33231054.979166668,
            "unit": "ns",
            "range": "± 1877443.0217012013"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1974203.6666666667,
            "unit": "ns",
            "range": "± 280081.1242557987"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3959136.3229166665,
            "unit": "ns",
            "range": "± 1814715.0584318617"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2257410.97265625,
            "unit": "ns",
            "range": "± 90082.70203051319"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4955436.526041667,
            "unit": "ns",
            "range": "± 17152.206318682536"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 6539041.989583333,
            "unit": "ns",
            "range": "± 215751.44391657625"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 8974786.875,
            "unit": "ns",
            "range": "± 3569214.8851352492"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 37116976.44444444,
            "unit": "ns",
            "range": "± 4208702.624572108"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 73368074.8888889,
            "unit": "ns",
            "range": "± 18127617.24933448"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 55917282.5,
            "unit": "ns",
            "range": "± 10494736.74233456"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 347988.94189453125,
            "unit": "ns",
            "range": "± 12542.898385288247"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1450478.384765625,
            "unit": "ns",
            "range": "± 16126.2329471914"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1736319.6315104167,
            "unit": "ns",
            "range": "± 46246.227025210355"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4325557.778645833,
            "unit": "ns",
            "range": "± 33947.06512044551"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 31872838.2,
            "unit": "ns",
            "range": "± 182950.28867581475"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 307940396.6666667,
            "unit": "ns",
            "range": "± 622406.7166299568"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "5d65eeb81b5fa969c8ffaa56d63445af093a8426",
          "message": "Merge pull request #273 from Chris-Wolfgang/feat/dryrun-options-record\n\nfeat(loader): IsDryRun joins CsvLoaderOptions and the builder; setter deprecated; ISupportDryRun dropped (ADR-0009)",
          "timestamp": "2026-09-15T12:27:28-04:00",
          "tree_id": "e9c2ecc344fc88b0ac21a6a8f1f86282e62ce50f",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/5d65eeb81b5fa969c8ffaa56d63445af093a8426"
        },
        "date": 1789489854737,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5104494.825520833,
            "unit": "ns",
            "range": "± 21378.75028827284"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 4977705.223958333,
            "unit": "ns",
            "range": "± 7074.40886603201"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1073997.7083333333,
            "unit": "ns",
            "range": "± 89952.22209006838"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1467092.1276041667,
            "unit": "ns",
            "range": "± 194303.87491264936"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1326916.3828125,
            "unit": "ns",
            "range": "± 48071.56501496674"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3953397.4869791665,
            "unit": "ns",
            "range": "± 16536.169202034558"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 5038670.130208333,
            "unit": "ns",
            "range": "± 220847.42884044535"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4256560.755208333,
            "unit": "ns",
            "range": "± 80948.30384559883"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 34203938.11111111,
            "unit": "ns",
            "range": "± 91227.90928605039"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 44798587.81818181,
            "unit": "ns",
            "range": "± 174128.04987502834"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 34250883.62222222,
            "unit": "ns",
            "range": "± 41451.857145871516"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2506530.0130208335,
            "unit": "ns",
            "range": "± 1073379.46583939"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3433490.4322916665,
            "unit": "ns",
            "range": "± 402460.85579841724"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2476877.46875,
            "unit": "ns",
            "range": "± 357853.61894100363"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5122778.263020833,
            "unit": "ns",
            "range": "± 16528.161217726432"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 6728051.588541667,
            "unit": "ns",
            "range": "± 674237.9013264044"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 5845413.401041667,
            "unit": "ns",
            "range": "± 494450.7463156282"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 37840501.11111111,
            "unit": "ns",
            "range": "± 819206.4646399074"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 56929463,
            "unit": "ns",
            "range": "± 3903237.9597706795"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 45527472.11111111,
            "unit": "ns",
            "range": "± 250352.716029547"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 380232.09651692706,
            "unit": "ns",
            "range": "± 4988.339939579526"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1151088.8834635417,
            "unit": "ns",
            "range": "± 14557.337496176231"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1529216.5416666667,
            "unit": "ns",
            "range": "± 73181.83248521412"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4377721.596354167,
            "unit": "ns",
            "range": "± 8275.241931695806"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 35094670.08888889,
            "unit": "ns",
            "range": "± 101681.46078348446"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 331907009.6666667,
            "unit": "ns",
            "range": "± 3686548.701264142"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "7b1a052759e2888b591b8ab078d896a0d0176505",
          "message": "Merge pull request #272 from Chris-Wolfgang/dependabot/nuget/dot-config/dotnet-dependencies-42d824b73d\n\nBump the dotnet-dependencies group with 6 updates",
          "timestamp": "2026-09-15T12:53:50-04:00",
          "tree_id": "dba3d341a8c5f945b3f52693ea8ed5ce386c7f8a",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/7b1a052759e2888b591b8ab078d896a0d0176505"
        },
        "date": 1789491446605,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7427281.041666667,
            "unit": "ns",
            "range": "± 54966.025654297046"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 7047951.455729167,
            "unit": "ns",
            "range": "± 37962.41102057021"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1283383.2903645833,
            "unit": "ns",
            "range": "± 66598.31994184347"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2152642.1458333335,
            "unit": "ns",
            "range": "± 40098.22760215682"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1628853.1614583333,
            "unit": "ns",
            "range": "± 53500.54391010795"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5292156.8359375,
            "unit": "ns",
            "range": "± 56756.209328245175"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8357521.932291667,
            "unit": "ns",
            "range": "± 678790.9021850469"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5669792.932291667,
            "unit": "ns",
            "range": "± 122836.99228607398"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45396880,
            "unit": "ns",
            "range": "± 95937.19009658352"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 64053989.23809523,
            "unit": "ns",
            "range": "± 8445219.599833434"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 48196415.666666664,
            "unit": "ns",
            "range": "± 938875.5296094782"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2254458.2682291665,
            "unit": "ns",
            "range": "± 156560.38621623692"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3000823.9114583335,
            "unit": "ns",
            "range": "± 135256.58112728552"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3330099.0885416665,
            "unit": "ns",
            "range": "± 498614.3561909082"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6571330.065104167,
            "unit": "ns",
            "range": "± 140136.8707964411"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9211917.963541666,
            "unit": "ns",
            "range": "± 671411.9983803506"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7375939.364583333,
            "unit": "ns",
            "range": "± 83471.67412854411"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 53220799.666666664,
            "unit": "ns",
            "range": "± 1126175.1523747686"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 80398675.83333333,
            "unit": "ns",
            "range": "± 5681272.8998964075"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 50575376.22222223,
            "unit": "ns",
            "range": "± 1966747.3903249577"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 558612.0074869791,
            "unit": "ns",
            "range": "± 5195.029374441818"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1531137.8717447917,
            "unit": "ns",
            "range": "± 17037.144881760018"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1919190.1145833333,
            "unit": "ns",
            "range": "± 25287.093888373518"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6461180.190104167,
            "unit": "ns",
            "range": "± 12410.006042071604"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 47620950.57575757,
            "unit": "ns",
            "range": "± 179265.43935449858"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 437222824.6666667,
            "unit": "ns",
            "range": "± 355036.30969568924"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "3ecf69337316568cb99aa4a159b1b144d23244a0",
          "message": "Merge pull request #284 from Chris-Wolfgang/chore/hide-single-arg-ctors\n\nchore(api): hide the single-argument stage ctors from IntelliSense and retain them permanently",
          "timestamp": "2026-09-15T18:37:10-04:00",
          "tree_id": "38c417e42bd2955326d65a7caffe708e2a1e0c33",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/3ecf69337316568cb99aa4a159b1b144d23244a0"
        },
        "date": 1789512025041,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 4407112.471354167,
            "unit": "ns",
            "range": "± 80215.781935739"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 4435409.2421875,
            "unit": "ns",
            "range": "± 212053.89647541885"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1100325.0013020833,
            "unit": "ns",
            "range": "± 184228.13795736097"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1338572.0546875,
            "unit": "ns",
            "range": "± 96108.17597633821"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1326463.0755208333,
            "unit": "ns",
            "range": "± 143090.7115701078"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3379617.4739583335,
            "unit": "ns",
            "range": "± 103249.76883363222"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4358442.606770833,
            "unit": "ns",
            "range": "± 135185.2082689748"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4539270.005208333,
            "unit": "ns",
            "range": "± 236683.4297577948"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 27575072.15625,
            "unit": "ns",
            "range": "± 767226.4465449553"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 38489136.44444445,
            "unit": "ns",
            "range": "± 3241472.2436422724"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 28532238.25,
            "unit": "ns",
            "range": "± 239945.92545760807"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1385032.0924479167,
            "unit": "ns",
            "range": "± 87755.49749559672"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 5784377,
            "unit": "ns",
            "range": "± 2203660.004407877"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 5817189.473958333,
            "unit": "ns",
            "range": "± 2872997.9540921133"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4176272.6119791665,
            "unit": "ns",
            "range": "± 26844.060693467127"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 15025894.85185185,
            "unit": "ns",
            "range": "± 7460778.436164241"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 8342177.69047619,
            "unit": "ns",
            "range": "± 2335564.6490719225"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 30993111,
            "unit": "ns",
            "range": "± 1068130.6976310434"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 82532449.83333333,
            "unit": "ns",
            "range": "± 27006233.533580154"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 89864498.83333333,
            "unit": "ns",
            "range": "± 60496468.16325752"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 297920.4951171875,
            "unit": "ns",
            "range": "± 4016.3795187713"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1207901.37109375,
            "unit": "ns",
            "range": "± 7573.341883308018"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1502872.30078125,
            "unit": "ns",
            "range": "± 97538.37449671712"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4152332.6901041665,
            "unit": "ns",
            "range": "± 9396.791719278388"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 31769808.577777777,
            "unit": "ns",
            "range": "± 132197.53147401699"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 295823820.8333333,
            "unit": "ns",
            "range": "± 18758201.319888536"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "2d1ed2416399f1272b136a00cc1827e93aa67237",
          "message": "fix(tfm): ship net5.0/net6.0/net7.0 assemblies — inherited init setters failed on .NET 5-7\n\nWolfgang.Etl.Abstractions ships per-runtime assemblies, and an init-only\nsetter's IsExternalInit modreq has a different identity in its\nnetstandard2.0 build (internal polyfill) and its net5.0+ builds\n(System.Runtime). Now that the options records inherit\nExtractorOptions / LoaderOptions, our netstandard2.1 assembly — compiled\nagainst Abstractions' netstandard2.0 asset but running beside its\nnet5.0/6.0/7.0 asset — threw MissingMethodException for\nExtractorOptions.set_SkipItemCount from the SkipRecordCount /\nMaxRecordCount record aliases and builder methods. Release PR #287's\nStage 1 caught it on net5.0; reproduced locally on net5.0-7.0, green on\nnetcoreapp3.1 and net8.0+.\n\nSame remedy Abstractions and Etl-DbClient already use: target net5.0,\nnet6.0 and net7.0 so each assembly is compiled against the matching\nAbstractions assembly. README framework table and CHANGELOG updated.\n\nCo-Authored-By: Claude Opus 5 <noreply@anthropic.com>",
          "timestamp": "2026-09-16T18:55:42-04:00",
          "tree_id": "c94e0c234acf2c9d255132a25b4ff4f91fc4334a",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/2d1ed2416399f1272b136a00cc1827e93aa67237"
        },
        "date": 1789599558323,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7046749.018229167,
            "unit": "ns",
            "range": "± 30484.921573541746"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6525289.395833333,
            "unit": "ns",
            "range": "± 23708.091110259524"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1221316.35546875,
            "unit": "ns",
            "range": "± 13423.233471144222"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2586900.7083333335,
            "unit": "ns",
            "range": "± 1312245.9880550164"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1837384.5208333333,
            "unit": "ns",
            "range": "± 214185.50625251813"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5294358.080729167,
            "unit": "ns",
            "range": "± 15365.092173467943"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8129413.567708333,
            "unit": "ns",
            "range": "± 782486.8494558405"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5609693.942708333,
            "unit": "ns",
            "range": "± 16744.70906842559"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45584996.75,
            "unit": "ns",
            "range": "± 115132.00855168745"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 70636533.04761904,
            "unit": "ns",
            "range": "± 12995173.926063016"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 47058739.51515152,
            "unit": "ns",
            "range": "± 1109499.6140567474"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2268284.6979166665,
            "unit": "ns",
            "range": "± 153446.3866193604"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3639893.1640625,
            "unit": "ns",
            "range": "± 368974.2723388868"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2956455.8072916665,
            "unit": "ns",
            "range": "± 183078.44550121474"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6426663.90625,
            "unit": "ns",
            "range": "± 28447.974600871778"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9494081.104166666,
            "unit": "ns",
            "range": "± 1047830.584077891"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7215247.916666667,
            "unit": "ns",
            "range": "± 64556.08633449098"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 48344031.166666664,
            "unit": "ns",
            "range": "± 706377.3223698036"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 148587985,
            "unit": "ns",
            "range": "± 30460737.168327954"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 60880664.166666664,
            "unit": "ns",
            "range": "± 1972275.870207901"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 578022.9322916666,
            "unit": "ns",
            "range": "± 38193.935843390136"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1497278.8118489583,
            "unit": "ns",
            "range": "± 9736.528466117057"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1894287.2591145833,
            "unit": "ns",
            "range": "± 43107.35459598846"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6193921.265625,
            "unit": "ns",
            "range": "± 19931.09365932964"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 45664820.51515151,
            "unit": "ns",
            "range": "± 318439.86558937875"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 435526733.3333333,
            "unit": "ns",
            "range": "± 3793160.268895889"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "247382a14117539e6626deff147c8909f9e1ab0f",
          "message": "chore(pack): advance PackageValidation baseline to 0.9.0\n\nv0.9.0 is published and indexed on nuget.org; CompatibilitySuppressions.xml regenerated against it (the ADR-0009 entries were one-release-lived and are now pruned, as PackageValidation requires).\n\nCo-Authored-By: Claude Opus 5 <noreply@anthropic.com>",
          "timestamp": "2026-09-17T13:54:53-04:00",
          "tree_id": "c549f357d6fc5a23155fd238ffed1ee28033063e",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/247382a14117539e6626deff147c8909f9e1ab0f"
        },
        "date": 1789667916373,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6994485.3984375,
            "unit": "ns",
            "range": "± 42818.320266399685"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6585070.674479167,
            "unit": "ns",
            "range": "± 66861.71773438518"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1320915.52734375,
            "unit": "ns",
            "range": "± 126278.4431797412"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1745074.4622395833,
            "unit": "ns",
            "range": "± 184590.84478161714"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 2182417.4244791665,
            "unit": "ns",
            "range": "± 96945.89577348798"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5295496.526041667,
            "unit": "ns",
            "range": "± 36925.30087011108"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6635397.614583333,
            "unit": "ns",
            "range": "± 129595.2502276997"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5776445.221354167,
            "unit": "ns",
            "range": "± 111721.29053688746"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45935849.3939394,
            "unit": "ns",
            "range": "± 423601.5027616876"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 61411866.166666664,
            "unit": "ns",
            "range": "± 6918497.523864675"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 46847715.63636363,
            "unit": "ns",
            "range": "± 670594.3086742877"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2319154.1848958335,
            "unit": "ns",
            "range": "± 28829.53460742022"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3300216.90625,
            "unit": "ns",
            "range": "± 393459.0139324329"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3680894.6953125,
            "unit": "ns",
            "range": "± 1070218.7068418823"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6529551.783854167,
            "unit": "ns",
            "range": "± 64802.17170874898"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8162133.307291667,
            "unit": "ns",
            "range": "± 150526.46077177883"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7004789.041666667,
            "unit": "ns",
            "range": "± 134939.37712740604"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 50898464.5,
            "unit": "ns",
            "range": "± 1886567.28754072"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 88196329.33333333,
            "unit": "ns",
            "range": "± 11426942.141230669"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 51253118,
            "unit": "ns",
            "range": "± 1141966.2613196298"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 484722.5638020833,
            "unit": "ns",
            "range": "± 12529.943892134057"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1456972.470703125,
            "unit": "ns",
            "range": "± 4697.405833784856"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1889744.46875,
            "unit": "ns",
            "range": "± 46430.60220280149"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5832968.408854167,
            "unit": "ns",
            "range": "± 93044.3537966277"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 46113522.63636363,
            "unit": "ns",
            "range": "± 193615.05933745689"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 437581038.6666667,
            "unit": "ns",
            "range": "± 508772.83050231106"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "826653e8f94b4c45691d63408dad8c15f8448442",
          "message": "chore: changelog fragment (internal) for the PublicAPI backfill\n\nCo-Authored-By: Claude Opus 5 <noreply@anthropic.com>",
          "timestamp": "2026-09-17T19:36:05-04:00",
          "tree_id": "b883a7da3a3a00cc2d988012cacc1a69ac1ed785",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/826653e8f94b4c45691d63408dad8c15f8448442"
        },
        "date": 1789688387833,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6890599.03125,
            "unit": "ns",
            "range": "± 19075.810030214652"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6727109.744791667,
            "unit": "ns",
            "range": "± 74022.94120299711"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1207187.73046875,
            "unit": "ns",
            "range": "± 1129.6497813726596"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2004313.2552083333,
            "unit": "ns",
            "range": "± 56449.8626817655"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1655589.2591145833,
            "unit": "ns",
            "range": "± 159046.66145448867"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5305956.8359375,
            "unit": "ns",
            "range": "± 89425.7263686125"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 7784868.575520833,
            "unit": "ns",
            "range": "± 233031.52030663882"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5652377.078125,
            "unit": "ns",
            "range": "± 28471.91305053138"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 46291285.878787875,
            "unit": "ns",
            "range": "± 1691897.0193880894"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 86361215.66666667,
            "unit": "ns",
            "range": "± 6819194.08037402"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 46957501.666666664,
            "unit": "ns",
            "range": "± 1138381.3285654627"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2511507.828125,
            "unit": "ns",
            "range": "± 369350.34300763736"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3697640.8411458335,
            "unit": "ns",
            "range": "± 562687.8283705815"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2868632.9895833335,
            "unit": "ns",
            "range": "± 204637.80448736215"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6547713.330729167,
            "unit": "ns",
            "range": "± 51829.42314394147"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9646972.671875,
            "unit": "ns",
            "range": "± 541666.8000346014"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7272626.630208333,
            "unit": "ns",
            "range": "± 54210.61152737719"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 52822875,
            "unit": "ns",
            "range": "± 1700975.5532461365"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 76653463.83333333,
            "unit": "ns",
            "range": "± 13649494.311327895"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 50857987.666666664,
            "unit": "ns",
            "range": "± 1044178.0987560394"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 565579.2431640625,
            "unit": "ns",
            "range": "± 11728.752704917688"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1533395.185546875,
            "unit": "ns",
            "range": "± 58251.5898672457"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1924207.7552083333,
            "unit": "ns",
            "range": "± 50307.28146269044"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6044307.778645833,
            "unit": "ns",
            "range": "± 52425.37650863058"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 46822684.3939394,
            "unit": "ns",
            "range": "± 214557.93089371148"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 462948817.6666667,
            "unit": "ns",
            "range": "± 835186.3732678673"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "49699333+dependabot[bot]@users.noreply.github.com",
            "name": "dependabot[bot]",
            "username": "dependabot[bot]"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "5660fa7d32402774476fa396fd11359192fee0bd",
          "message": "chore(deps): bump benchmark-action/github-action-benchmark\n\nBumps the github-actions group with 1 update: [benchmark-action/github-action-benchmark](https://github.com/benchmark-action/github-action-benchmark).\n\n\nUpdates `benchmark-action/github-action-benchmark` from 1.22.1 to 1.22.2\n- [Release notes](https://github.com/benchmark-action/github-action-benchmark/releases)\n- [Changelog](https://github.com/benchmark-action/github-action-benchmark/blob/master/CHANGELOG.md)\n- [Commits](https://github.com/benchmark-action/github-action-benchmark/compare/52576c92bccf6ac60c8223ec7eb2565637cae9ba...4322e5726e6334590d251fc4f92bec0efafc45dc)\n\n---\nupdated-dependencies:\n- dependency-name: benchmark-action/github-action-benchmark\n  dependency-version: 1.22.2\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: github-actions\n...\n\nSigned-off-by: dependabot[bot] <support@github.com>",
          "timestamp": "2026-09-18T20:05:54-04:00",
          "tree_id": "71a840af925200ad63ed8dda5c0d2277ae93465c",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/5660fa7d32402774476fa396fd11359192fee0bd"
        },
        "date": 1789776569177,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 4331490.575520833,
            "unit": "ns",
            "range": "± 28880.933546006625"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 4340087.729166667,
            "unit": "ns",
            "range": "± 6468.896314097353"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1006011.35546875,
            "unit": "ns",
            "range": "± 103461.68982295734"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1369011.7200520833,
            "unit": "ns",
            "range": "± 171682.69747498387"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1354783.6315104167,
            "unit": "ns",
            "range": "± 171851.50486067226"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3429376.6458333335,
            "unit": "ns",
            "range": "± 156730.20735632596"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4434597.2265625,
            "unit": "ns",
            "range": "± 210509.7458683084"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4219511.994791667,
            "unit": "ns",
            "range": "± 27408.341745330763"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 27670742.270833332,
            "unit": "ns",
            "range": "± 98480.15393382276"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 36435602.76923077,
            "unit": "ns",
            "range": "± 535577.6544893662"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 28477557.739583332,
            "unit": "ns",
            "range": "± 450139.07842937"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1406412.1328125,
            "unit": "ns",
            "range": "± 78443.92754563307"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 9275437.4765625,
            "unit": "ns",
            "range": "± 1752769.060550343"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 4265814.924479167,
            "unit": "ns",
            "range": "± 1446006.132153511"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4274062.122395833,
            "unit": "ns",
            "range": "± 81383.396450048"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 24060785.185185183,
            "unit": "ns",
            "range": "± 19038958.272729192"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 9233895.197916666,
            "unit": "ns",
            "range": "± 2037525.467345143"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 31437313.88888889,
            "unit": "ns",
            "range": "± 996292.3926280296"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 80616959,
            "unit": "ns",
            "range": "± 65271519.92606545"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 37002172.333333336,
            "unit": "ns",
            "range": "± 2811049.7764836894"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 330026.9293619792,
            "unit": "ns",
            "range": "± 4844.332561093835"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1274046.9407552083,
            "unit": "ns",
            "range": "± 11570.925317429863"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1521709.34765625,
            "unit": "ns",
            "range": "± 27049.712975500235"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3791000.734375,
            "unit": "ns",
            "range": "± 38043.93004546694"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 28143727.916666668,
            "unit": "ns",
            "range": "± 305181.55206354207"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 281641265.5,
            "unit": "ns",
            "range": "± 7518223.373287851"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "b86d02962e22fef7d1a79e0d02ecd20bf3af512b",
          "message": "build: adopt Wolfgang.Etl.Abstractions / TestKit / TestKit.Xunit 0.25.0\n\nThe base contract classes now take the base configuration through CreateSut(int itemCount, int maximumItemCount, int skipItemCount, int reportingInterval); both implementers forward the three values into their options record (CreateLoader grew the three parameters). The vestigial CreateSutWithTimer overrides go (the contract no longer calls it; Chris-Wolfgang/ETL-Abstractions#372 removes the member next). No src change.\n\nVerified: Release build 0 errors; unit suite green on net462 / netcoreapp3.1 / net10.0; coverage gate reproduced locally (src 96.5 %, tests 99.4 %, nothing below 90 %).\n\nCo-Authored-By: Claude Opus 5 <noreply@anthropic.com>",
          "timestamp": "2026-09-18T21:00:12-04:00",
          "tree_id": "edd90a63785e61def4a60dea8f6dca8772255a69",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/b86d02962e22fef7d1a79e0d02ecd20bf3af512b"
        },
        "date": 1789779837653,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7323628.229166667,
            "unit": "ns",
            "range": "± 27268.474395078327"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6942735.690104167,
            "unit": "ns",
            "range": "± 83532.39307668468"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1227937.0618489583,
            "unit": "ns",
            "range": "± 4234.3386536838325"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1901342.7473958333,
            "unit": "ns",
            "range": "± 66488.83606740524"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1629893.765625,
            "unit": "ns",
            "range": "± 92216.59691177083"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5244891.9921875,
            "unit": "ns",
            "range": "± 21680.460032537896"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 7858547.645833333,
            "unit": "ns",
            "range": "± 384529.28328507626"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5665381.0390625,
            "unit": "ns",
            "range": "± 120582.0345863348"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 44914585.69444445,
            "unit": "ns",
            "range": "± 69457.07396850109"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 82118144.52380954,
            "unit": "ns",
            "range": "± 5590104.575927483"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 47515431.75757576,
            "unit": "ns",
            "range": "± 594100.5138292423"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2041072.3567708333,
            "unit": "ns",
            "range": "± 13954.161526097812"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3389417.3776041665,
            "unit": "ns",
            "range": "± 347765.0152242063"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3004599.5442708335,
            "unit": "ns",
            "range": "± 164927.99169354246"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6694146.705729167,
            "unit": "ns",
            "range": "± 12285.29691466651"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9406643.067708334,
            "unit": "ns",
            "range": "± 506738.29013358377"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7300201.953125,
            "unit": "ns",
            "range": "± 54840.75652757578"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 55297632.666666664,
            "unit": "ns",
            "range": "± 1386395.0750133719"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 91045094.66666667,
            "unit": "ns",
            "range": "± 15377318.088580599"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 53906732.44444444,
            "unit": "ns",
            "range": "± 225346.69917369907"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 619876.1044921875,
            "unit": "ns",
            "range": "± 12209.098597168693"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1495779.21484375,
            "unit": "ns",
            "range": "± 9965.1251812169"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1951569.8984375,
            "unit": "ns",
            "range": "± 28934.587953126742"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5872237.684895833,
            "unit": "ns",
            "range": "± 2874.7101879375878"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 48675495.90909091,
            "unit": "ns",
            "range": "± 70970.4733637822"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 469074980.3333333,
            "unit": "ns",
            "range": "± 10113820.934039338"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "12cba18de569552f21b2f91a309858b63a8856ec",
          "message": "build(pack): fail the pack when THIRD-PARTY-NOTICES.md is missing (#268)\n\nDrops the `Condition=\"Exists(...)\"` from the pack entry so a missing licence-notices file breaks the build rather than quietly producing a package without it — the same treatment Etl-DbClient already has.\n\nCo-Authored-By: Claude Opus 5 <noreply@anthropic.com>",
          "timestamp": "2026-09-18T21:33:24-04:00",
          "tree_id": "07be4417ad5007ae8bf0ed7d1eaf332015594368",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/12cba18de569552f21b2f91a309858b63a8856ec"
        },
        "date": 1789781797891,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5121895.559895833,
            "unit": "ns",
            "range": "± 18260.748021875796"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 4998057.203125,
            "unit": "ns",
            "range": "± 10019.49738605693"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 981831.7565104166,
            "unit": "ns",
            "range": "± 30711.604521538087"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1434360.6158854167,
            "unit": "ns",
            "range": "± 102254.2522069772"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1417936.515625,
            "unit": "ns",
            "range": "± 187923.52398972938"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3966585.59375,
            "unit": "ns",
            "range": "± 6233.638120705249"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 5035704.203125,
            "unit": "ns",
            "range": "± 28627.53164452941"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4303925.921875,
            "unit": "ns",
            "range": "± 85828.09249566554"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 34228270.311111115,
            "unit": "ns",
            "range": "± 82183.7056688724"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 43028323.43333333,
            "unit": "ns",
            "range": "± 371991.7095113831"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 34496768.688888885,
            "unit": "ns",
            "range": "± 66765.53457826196"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2296999.4453125,
            "unit": "ns",
            "range": "± 348366.6162169992"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2711577.84375,
            "unit": "ns",
            "range": "± 312714.14282243163"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2637899.0885416665,
            "unit": "ns",
            "range": "± 385180.4831516965"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5115218.557291667,
            "unit": "ns",
            "range": "± 24340.397778886938"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 7536510.015625,
            "unit": "ns",
            "range": "± 1071118.8803380094"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 5572835.066666666,
            "unit": "ns",
            "range": "± 114565.53644444942"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 37651090.22222222,
            "unit": "ns",
            "range": "± 474756.8316172581"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 62751833.333333336,
            "unit": "ns",
            "range": "± 4842362.9398116125"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 50907098.44444444,
            "unit": "ns",
            "range": "± 219436.1275036894"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 397690.3922526042,
            "unit": "ns",
            "range": "± 15075.625780811286"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1157701.9993489583,
            "unit": "ns",
            "range": "± 45446.25827824181"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1512520.2395833333,
            "unit": "ns",
            "range": "± 41245.24047530192"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4391123.893229167,
            "unit": "ns",
            "range": "± 20062.877164354042"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 35369762.13333333,
            "unit": "ns",
            "range": "± 315119.66238488763"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 341316515.3333333,
            "unit": "ns",
            "range": "± 527406.788982976"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "fb9846d2c6fa0a472708106ff0e9ff2a4345aab0",
          "message": "chore(analyzers): S1133 off for the scheduled [Obsolete] setters and record aliases\n\nResolves the 21 S1133 alerts on the deliberate obsolete setters / aliases.\n\nVerified locally: Release build 0 errors.\n\nCo-Authored-By: Claude Opus 5 <noreply@anthropic.com>",
          "timestamp": "2026-09-19T14:20:43-04:00",
          "tree_id": "8043da7a27fe0d525ad46f62111d1b812b28cf28",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/fb9846d2c6fa0a472708106ff0e9ff2a4345aab0"
        },
        "date": 1789842550510,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7174600.96875,
            "unit": "ns",
            "range": "± 18134.065683394216"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6798488.151041667,
            "unit": "ns",
            "range": "± 34616.91739884571"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1207405.634765625,
            "unit": "ns",
            "range": "± 4906.734714224"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1779324.3997395833,
            "unit": "ns",
            "range": "± 140988.03772736673"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 2195820.3098958335,
            "unit": "ns",
            "range": "± 25225.55628613019"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5255899.567708333,
            "unit": "ns",
            "range": "± 13473.824628142695"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8492010.71875,
            "unit": "ns",
            "range": "± 407996.51508816786"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5549095.182291667,
            "unit": "ns",
            "range": "± 82011.74419258891"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 46366429.57575757,
            "unit": "ns",
            "range": "± 486508.7628943736"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 69942289,
            "unit": "ns",
            "range": "± 5811898.358310099"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 49156631.75757576,
            "unit": "ns",
            "range": "± 875782.2852918117"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2407005.7265625,
            "unit": "ns",
            "range": "± 430786.05420473113"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3368174.7578125,
            "unit": "ns",
            "range": "± 679962.8855152467"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3645334.7994791665,
            "unit": "ns",
            "range": "± 465614.5235817146"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6527972.015625,
            "unit": "ns",
            "range": "± 20100.48292063858"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9223718.192708334,
            "unit": "ns",
            "range": "± 644518.8685270302"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7336012.734375,
            "unit": "ns",
            "range": "± 331288.1569260553"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 55792277.833333336,
            "unit": "ns",
            "range": "± 4931223.335750834"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 79988229.83333333,
            "unit": "ns",
            "range": "± 12392265.809163919"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 59218120.333333336,
            "unit": "ns",
            "range": "± 6476544.40446567"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 567695.3447265625,
            "unit": "ns",
            "range": "± 23852.27256583556"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1537753.6432291667,
            "unit": "ns",
            "range": "± 18204.33113639722"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1911765.9895833333,
            "unit": "ns",
            "range": "± 35219.60334241589"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5855027.020833333,
            "unit": "ns",
            "range": "± 47253.55015814795"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 48479976.09090909,
            "unit": "ns",
            "range": "± 198060.3936753519"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 453143155.6666667,
            "unit": "ns",
            "range": "± 607438.8385330109"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "edbe0c4e36477678ae65f2d57f0762c40e2d1e5e",
          "message": "chore: CheckNamespace — Mapping/* deliberately stay in the flat public namespace\n\nResolves the 6 CheckNamespace alerts on `Mapping/*`.\n\nVerified locally: Release build 0 errors.\n\nCo-Authored-By: Claude Opus 5 <noreply@anthropic.com>",
          "timestamp": "2026-09-19T14:50:36-04:00",
          "tree_id": "834bfb0a400fa0779e001254b59eea69e79b8470",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/edbe0c4e36477678ae65f2d57f0762c40e2d1e5e"
        },
        "date": 1789844122578,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7105474.692708333,
            "unit": "ns",
            "range": "± 13382.986261362217"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6727744.619791667,
            "unit": "ns",
            "range": "± 25295.11036509516"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1363693.3802083333,
            "unit": "ns",
            "range": "± 65782.04391663702"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1713241.1419270833,
            "unit": "ns",
            "range": "± 35176.967140364875"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1925218.1197916667,
            "unit": "ns",
            "range": "± 237304.79454119309"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5191043.244791667,
            "unit": "ns",
            "range": "± 15260.905230094148"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8454054.588541666,
            "unit": "ns",
            "range": "± 274285.32770517375"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5494339.90625,
            "unit": "ns",
            "range": "± 6647.81489964036"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45579302.63636363,
            "unit": "ns",
            "range": "± 177200.0604799775"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 77658126.33333333,
            "unit": "ns",
            "range": "± 4283744.573047394"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 46699003.333333336,
            "unit": "ns",
            "range": "± 487907.21702009917"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2267386.859375,
            "unit": "ns",
            "range": "± 163729.5228943888"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2886844.1223958335,
            "unit": "ns",
            "range": "± 104466.3911329789"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2710628.2447916665,
            "unit": "ns",
            "range": "± 65138.405060804005"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6409146.731770833,
            "unit": "ns",
            "range": "± 9235.255670008579"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9184161.307291666,
            "unit": "ns",
            "range": "± 127475.44383628517"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7307281.744791667,
            "unit": "ns",
            "range": "± 221906.14914716384"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 48900763,
            "unit": "ns",
            "range": "± 1002806.9765379826"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 85562183.44444446,
            "unit": "ns",
            "range": "± 8711917.712079767"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 61074861.333333336,
            "unit": "ns",
            "range": "± 5322579.0005993415"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 549628.6497395834,
            "unit": "ns",
            "range": "± 8951.035921221901"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1487132.5045572917,
            "unit": "ns",
            "range": "± 12994.121803184928"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1903249.91015625,
            "unit": "ns",
            "range": "± 56611.27705242812"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6173135.71875,
            "unit": "ns",
            "range": "± 35576.722877975524"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 47016289.36363637,
            "unit": "ns",
            "range": "± 170160.87147320612"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 451000761.6666667,
            "unit": "ns",
            "range": "± 3980161.5165757197"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "f84665e556ff65dc2990cf1e4e5b16e7410ecb8a",
          "message": "refactor: constructor chains — redundant casts dropped, dead logger default removed (S3427)\n\nResolves 8 InspectCode alerts in the two stages' constructor chains.\n\nVerified locally: Release build 0 errors; unit suites green on net462 / net10.0.\n\nCo-Authored-By: Claude Opus 5 <noreply@anthropic.com>",
          "timestamp": "2026-09-19T15:28:25-04:00",
          "tree_id": "07504097ed9e92137dd71be55ff5bd1cbd1cec20",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/f84665e556ff65dc2990cf1e4e5b16e7410ecb8a"
        },
        "date": 1789846331496,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7177082.583333333,
            "unit": "ns",
            "range": "± 66787.44083907381"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6736357.372395833,
            "unit": "ns",
            "range": "± 9438.275295274967"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1237064.01171875,
            "unit": "ns",
            "range": "± 15195.268695113295"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1662751.5872395833,
            "unit": "ns",
            "range": "± 99619.68978154457"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1603841.2005208333,
            "unit": "ns",
            "range": "± 72825.4345452223"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5275169.260416667,
            "unit": "ns",
            "range": "± 55027.861171354205"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8262445.572916667,
            "unit": "ns",
            "range": "± 179274.36667286165"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5809132.065104167,
            "unit": "ns",
            "range": "± 93219.10238562853"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 46005117.18181818,
            "unit": "ns",
            "range": "± 86948.55236596808"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 78153855.5,
            "unit": "ns",
            "range": "± 5116507.684542415"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 48505097.57575757,
            "unit": "ns",
            "range": "± 1040149.0978760131"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2008471.4270833333,
            "unit": "ns",
            "range": "± 3520.610725902025"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3066643.0598958335,
            "unit": "ns",
            "range": "± 342407.59045817755"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2743450.2109375,
            "unit": "ns",
            "range": "± 125302.4334315194"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6678531.640625,
            "unit": "ns",
            "range": "± 11401.51495061904"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9905905.75,
            "unit": "ns",
            "range": "± 393830.7476999053"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7525416.885416667,
            "unit": "ns",
            "range": "± 160916.58792464997"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 49682069.666666664,
            "unit": "ns",
            "range": "± 558514.5166892114"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 105588253,
            "unit": "ns",
            "range": "± 4348377.578118188"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 53940494.22222223,
            "unit": "ns",
            "range": "± 4352212.735625873"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 585401.6878255209,
            "unit": "ns",
            "range": "± 10832.729024030448"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1500292.732421875,
            "unit": "ns",
            "range": "± 15014.656373669524"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 2087165.4895833333,
            "unit": "ns",
            "range": "± 97446.85422459825"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6698384.549479167,
            "unit": "ns",
            "range": "± 65486.26267029667"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 47506488.23333333,
            "unit": "ns",
            "range": "± 497652.24058356724"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 464386868.3333333,
            "unit": "ns",
            "range": "± 3015967.8465945777"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "6002408a935a037678558a8ca4d2053069afad7a",
          "message": "fix(pack): ship the generated per-package THIRD-PARTY-NOTICES.md only\n\nrelease.yaml (previous PR) now renders obj/THIRD-PARTY-NOTICES.md per project\nand Directory.Build.props packs it at the package root; the csproj items that\npacked the repository-wide file to the same path made `dotnet pack` fail with\nNU5118 (warning-as-error, duplicate file) - the release would have died at the\npack step (ETL-Abstractions#633). The PR pipeline never packs, so this only\nshows at release time.\n\nCo-Authored-By: Claude Opus 5 <noreply@anthropic.com>",
          "timestamp": "2026-09-21T17:09:06-04:00",
          "tree_id": "1e8615b87ab1b3c71d7fb6387a49ca3b7d634503",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/6002408a935a037678558a8ca4d2053069afad7a"
        },
        "date": 1790025164941,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7157369.143229167,
            "unit": "ns",
            "range": "± 12740.042408692238"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6769092.674479167,
            "unit": "ns",
            "range": "± 35291.23893779686"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1273297.1901041667,
            "unit": "ns",
            "range": "± 45050.18669851322"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1797777.7213541667,
            "unit": "ns",
            "range": "± 61447.228536440845"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1629588.46484375,
            "unit": "ns",
            "range": "± 45900.228035197724"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5275934.278645833,
            "unit": "ns",
            "range": "± 86469.57150633908"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8456387.505208334,
            "unit": "ns",
            "range": "± 627417.3150377203"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5698669.049479167,
            "unit": "ns",
            "range": "± 18778.130677560817"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45866311.18181818,
            "unit": "ns",
            "range": "± 45745.28526914726"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 66703553.666666664,
            "unit": "ns",
            "range": "± 9420709.03947178"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 47759502.18181818,
            "unit": "ns",
            "range": "± 1152846.1415503363"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2210069.5911458335,
            "unit": "ns",
            "range": "± 38538.565233705085"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3254395.8723958335,
            "unit": "ns",
            "range": "± 153989.8201886779"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3039258.1432291665,
            "unit": "ns",
            "range": "± 67757.89845909236"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6650318.091145833,
            "unit": "ns",
            "range": "± 23015.47866995968"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9628670.255208334,
            "unit": "ns",
            "range": "± 1238110.49317705"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7336676.708333333,
            "unit": "ns",
            "range": "± 180125.14979388868"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 52683819,
            "unit": "ns",
            "range": "± 1307264.6165011886"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 76990009,
            "unit": "ns",
            "range": "± 7376790.218507708"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 49568285.77777777,
            "unit": "ns",
            "range": "± 288524.63420772797"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 549309.6526692709,
            "unit": "ns",
            "range": "± 18432.149038995867"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1532154.7708333333,
            "unit": "ns",
            "range": "± 11218.259197589205"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1924365.0807291667,
            "unit": "ns",
            "range": "± 29379.474238710438"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6314707.111979167,
            "unit": "ns",
            "range": "± 43362.854906344466"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 47647630.90909091,
            "unit": "ns",
            "range": "± 215380.91494483015"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 451165906.3333333,
            "unit": "ns",
            "range": "± 1186973.5168765702"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "4e465d07e0f75c47c51bf10845dfc5396ff2afcc",
          "message": "build(analyzers): S3427 off for CsvExtractor.cs / CsvLoader.cs until the 2026-12-15 wave\n\nThe (reader|writer, logger = null) default is redundant next to the\nsingle-argument constructor, but dropping it rewrites a recorded public\nsignature; 0.10.0 ships with none, so the defaults come back in the\ncompanion PR and the rule is silenced for exactly these two files until\n#379 removes them.\n\nCo-Authored-By: Claude Opus 5 <noreply@anthropic.com>",
          "timestamp": "2026-09-22T09:03:10-04:00",
          "tree_id": "95d3ee826a456ae1e1e204778f52cab7e5fdc2ff",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/4e465d07e0f75c47c51bf10845dfc5396ff2afcc"
        },
        "date": 1790082411473,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6909416.927083333,
            "unit": "ns",
            "range": "± 10708.317921530788"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6572105.690104167,
            "unit": "ns",
            "range": "± 5695.439284368423"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1234902.6640625,
            "unit": "ns",
            "range": "± 2176.27849112698"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1709937.5924479167,
            "unit": "ns",
            "range": "± 70796.03884224757"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1630482.3619791667,
            "unit": "ns",
            "range": "± 114591.20093703234"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5302129.653645833,
            "unit": "ns",
            "range": "± 24141.341792370014"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8291483.46875,
            "unit": "ns",
            "range": "± 581725.9666985064"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5677044.346354167,
            "unit": "ns",
            "range": "± 93757.58473394612"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45670184.696969695,
            "unit": "ns",
            "range": "± 272873.13885710906"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 75583424.42857143,
            "unit": "ns",
            "range": "± 11003776.945571419"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 94253123,
            "unit": "ns",
            "range": "± 6003979.820774134"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2289103.7447916665,
            "unit": "ns",
            "range": "± 172689.14640642214"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3058585.3489583335,
            "unit": "ns",
            "range": "± 90950.81240054221"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3256722.7890625,
            "unit": "ns",
            "range": "± 507059.91599968803"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6590861.661458333,
            "unit": "ns",
            "range": "± 69702.31592192897"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9448604.078125,
            "unit": "ns",
            "range": "± 1094398.972045565"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7225227.791666667,
            "unit": "ns",
            "range": "± 113339.78460968465"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 49507048,
            "unit": "ns",
            "range": "± 419876.5432588489"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 100314283.83333333,
            "unit": "ns",
            "range": "± 8495874.42076212"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 56103639.5,
            "unit": "ns",
            "range": "± 2660990.2040840453"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 570850.359375,
            "unit": "ns",
            "range": "± 29918.356015748792"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1517379.4778645833,
            "unit": "ns",
            "range": "± 46865.71062714106"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1903086.8020833333,
            "unit": "ns",
            "range": "± 52333.0860352867"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6094994.825520833,
            "unit": "ns",
            "range": "± 56684.523301085974"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 46555060.76666667,
            "unit": "ns",
            "range": "± 447873.952080877"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 450972782.6666667,
            "unit": "ns",
            "range": "± 1514217.5110209014"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "b0575bddb69e9836d3824c39bd05545bb0bc9926",
          "message": "changelog: the fragment also covers the dated S3427 suppression\n\nCo-Authored-By: Claude Opus 5 <noreply@anthropic.com>",
          "timestamp": "2026-09-22T09:51:37-04:00",
          "tree_id": "77a0a003e5b40436beabd71c833a2dd709245fd6",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/b0575bddb69e9836d3824c39bd05545bb0bc9926"
        },
        "date": 1790085423050,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7024801.203125,
            "unit": "ns",
            "range": "± 15808.843349611358"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6756256.963541667,
            "unit": "ns",
            "range": "± 155210.01121748"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1215239.47265625,
            "unit": "ns",
            "range": "± 3702.8250398872797"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1852964.6614583333,
            "unit": "ns",
            "range": "± 46993.588285530735"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1685379.5338541667,
            "unit": "ns",
            "range": "± 125013.17874092092"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5166644.234375,
            "unit": "ns",
            "range": "± 17654.709157339206"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8711438.005208334,
            "unit": "ns",
            "range": "± 584749.8946739567"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5622108.763020833,
            "unit": "ns",
            "range": "± 65854.92186075551"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45959416.72727273,
            "unit": "ns",
            "range": "± 198448.24921276525"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 79229561.9047619,
            "unit": "ns",
            "range": "± 4063498.167964791"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 46867425.27272727,
            "unit": "ns",
            "range": "± 830125.0696042641"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1995569.15234375,
            "unit": "ns",
            "range": "± 8603.505876359226"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2897417.6536458335,
            "unit": "ns",
            "range": "± 161834.5402434146"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3238028.7239583335,
            "unit": "ns",
            "range": "± 958102.0817791563"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6429517.638020833,
            "unit": "ns",
            "range": "± 36272.79487145233"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9672300,
            "unit": "ns",
            "range": "± 199500.95919443533"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7294510.442708333,
            "unit": "ns",
            "range": "± 250977.65226410408"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 50381585.833333336,
            "unit": "ns",
            "range": "± 579322.4100352785"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 75373349.5,
            "unit": "ns",
            "range": "± 16688793.497052139"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 57758638.166666664,
            "unit": "ns",
            "range": "± 2262355.3491094373"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 562877.267578125,
            "unit": "ns",
            "range": "± 21547.350842910593"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1552562.1790364583,
            "unit": "ns",
            "range": "± 17028.573252381535"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1893540.3098958333,
            "unit": "ns",
            "range": "± 47766.94185887701"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6571541.2578125,
            "unit": "ns",
            "range": "± 34381.647562582206"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 45561908.6060606,
            "unit": "ns",
            "range": "± 234417.66894119064"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 449218489.3333333,
            "unit": "ns",
            "range": "± 1795222.9648047436"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "13e8669c23cd715d1536d1b8a3d4d46f9cab7385",
          "message": "build: adopt Wolfgang.Etl.Abstractions / ErrorPolicies / TestKit / TestKit.Xunit 0.26.0\n\nDependency bump only: 0.26.0 declares IsTrimmable / IsAotCompatible on net8.0+\nand carries no public API change from 0.25.0, so no source changes are needed.\nRelease build and net10.0 test pass verified locally.\n\nCo-Authored-By: Claude Opus 5 <noreply@anthropic.com>",
          "timestamp": "2026-09-22T10:13:56-04:00",
          "tree_id": "ea0044a496e0432dbf868d2643fe2afdc04af5a3",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/13e8669c23cd715d1536d1b8a3d4d46f9cab7385"
        },
        "date": 1790086834169,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6919667.432291667,
            "unit": "ns",
            "range": "± 16668.1601547653"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6789099.505208333,
            "unit": "ns",
            "range": "± 17669.035602843236"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1237284.8997395833,
            "unit": "ns",
            "range": "± 5025.411740024662"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1914780.546875,
            "unit": "ns",
            "range": "± 53545.63261807777"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1634328.2239583333,
            "unit": "ns",
            "range": "± 145267.15873906825"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5373025.747395833,
            "unit": "ns",
            "range": "± 38067.778668248575"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8201144.4375,
            "unit": "ns",
            "range": "± 318891.64236346923"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5648343.940104167,
            "unit": "ns",
            "range": "± 32480.824697277607"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 48817710.63636363,
            "unit": "ns",
            "range": "± 92622.37292374138"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 75979349.47619046,
            "unit": "ns",
            "range": "± 4678131.530624489"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 47042384.45454546,
            "unit": "ns",
            "range": "± 753459.8968917932"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2180241.6015625,
            "unit": "ns",
            "range": "± 20461.53481554031"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2966514.2890625,
            "unit": "ns",
            "range": "± 121250.55339109153"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2873520.9479166665,
            "unit": "ns",
            "range": "± 196891.8368943306"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6557463.283854167,
            "unit": "ns",
            "range": "± 24166.27001629183"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9447035.333333334,
            "unit": "ns",
            "range": "± 660959.1080365775"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7297696.875,
            "unit": "ns",
            "range": "± 349972.95406405"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 51166814.666666664,
            "unit": "ns",
            "range": "± 1145530.0001632797"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 96643377.66666667,
            "unit": "ns",
            "range": "± 19753313.356067162"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 56491077.666666664,
            "unit": "ns",
            "range": "± 639760.6421217887"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 556186.65234375,
            "unit": "ns",
            "range": "± 12531.493558378404"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1476174.1569010417,
            "unit": "ns",
            "range": "± 6062.159668476651"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1943151.7005208333,
            "unit": "ns",
            "range": "± 25446.12246748788"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5814370.447916667,
            "unit": "ns",
            "range": "± 28198.50254648995"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 47575168.51515152,
            "unit": "ns",
            "range": "± 308250.633092393"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 457291011,
            "unit": "ns",
            "range": "± 7862542.521129472"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "a849420479a61df1284d3a0a1195744e9c2222ab",
          "message": "release: v0.10.0\n\nMINOR release built against Wolfgang.Etl.Abstractions 0.26.0. CHANGELOG\nassembled from the changelog/unreleased fragments (now removed); <Version>\n0.9.0 -> 0.10.0. AssemblyVersion moves 0.9.0.0 → 0.10.0.0 (now derived from <Version>).\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-09-22T19:31:26-04:00",
          "tree_id": "d18977f24ea002194bc1f788180103c67ab2d74e",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/a849420479a61df1284d3a0a1195744e9c2222ab"
        },
        "date": 1790120111118,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5210275.971354167,
            "unit": "ns",
            "range": "± 2977.131956849899"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5019888.018229167,
            "unit": "ns",
            "range": "± 27335.347561571445"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1027257.7682291666,
            "unit": "ns",
            "range": "± 69970.81896236382"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1399692.0911458333,
            "unit": "ns",
            "range": "± 41200.24269671582"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1380615.80078125,
            "unit": "ns",
            "range": "± 44118.77218407528"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3961597.4088541665,
            "unit": "ns",
            "range": "± 15902.435267189248"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4995608.192708333,
            "unit": "ns",
            "range": "± 108957.42783932219"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4343925.1640625,
            "unit": "ns",
            "range": "± 56968.727359148186"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 34049240.266666666,
            "unit": "ns",
            "range": "± 131360.81022745563"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 42397580.93939394,
            "unit": "ns",
            "range": "± 625392.3766626867"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 34517044.73333333,
            "unit": "ns",
            "range": "± 107969.82083664987"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1612524.9700520833,
            "unit": "ns",
            "range": "± 7325.13899236191"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 5026908.309895833,
            "unit": "ns",
            "range": "± 1316281.8231426054"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2260229.7395833335,
            "unit": "ns",
            "range": "± 117774.91705730911"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5025220.807291667,
            "unit": "ns",
            "range": "± 9854.806084676304"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 14378051.731770834,
            "unit": "ns",
            "range": "± 3628925.068505333"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 12619561.28125,
            "unit": "ns",
            "range": "± 6531751.386108492"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 35108215.91111111,
            "unit": "ns",
            "range": "± 157877.50799697312"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 65749742.111111104,
            "unit": "ns",
            "range": "± 8906259.060194427"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 66958992.11111111,
            "unit": "ns",
            "range": "± 43440125.78476616"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 376335.7083333333,
            "unit": "ns",
            "range": "± 10018.714604547296"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1154046.5709635417,
            "unit": "ns",
            "range": "± 53474.756646491325"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1499799.5833333333,
            "unit": "ns",
            "range": "± 13828.628755435257"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4489764.375,
            "unit": "ns",
            "range": "± 12497.930774135004"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 35299265.11904762,
            "unit": "ns",
            "range": "± 164509.23770374956"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 349604451.3333333,
            "unit": "ns",
            "range": "± 24306796.54504703"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "7a412bf3334408ce9480b6dcc0445af17589d61c",
          "message": "chore(pack): advance PackageValidation baseline to 0.10.0\n\nv0.10.0 published — all seven release jobs green on the re-cut tag, 4 assets attached, docs\ndeployed, and the flatcontainer index has it. Doing this before the CDN catches up fails the\npack with NU1102.\n\nCarries an `internal` changelog fragment rather than the `no-changelog` label — the change is\nreal, just not consumer-visible.\n\nCo-Authored-By: Claude Opus 5 <noreply@anthropic.com>",
          "timestamp": "2026-09-23T08:15:06-04:00",
          "tree_id": "d66e840d14dcb7920ee0f3e4528e5ae64ea96fa1",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/7a412bf3334408ce9480b6dcc0445af17589d61c"
        },
        "date": 1790165928431,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7141711.984375,
            "unit": "ns",
            "range": "± 24328.542101287305"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6817343.270833333,
            "unit": "ns",
            "range": "± 28430.56875098055"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1206835.8704427083,
            "unit": "ns",
            "range": "± 3845.3925897937725"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2531777.0078125,
            "unit": "ns",
            "range": "± 1088309.618644259"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1419019.7955729167,
            "unit": "ns",
            "range": "± 11943.533363093882"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5360623.4140625,
            "unit": "ns",
            "range": "± 12372.648935944908"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8055206.661458333,
            "unit": "ns",
            "range": "± 486332.46007791004"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5701002.244791667,
            "unit": "ns",
            "range": "± 74756.38312211464"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 46306434.545454554,
            "unit": "ns",
            "range": "± 227288.30634291924"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 81637867.8095238,
            "unit": "ns",
            "range": "± 2977980.090387614"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 47495714.666666664,
            "unit": "ns",
            "range": "± 627090.7417254071"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2150512.2760416665,
            "unit": "ns",
            "range": "± 55351.87129303329"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2921214.359375,
            "unit": "ns",
            "range": "± 159667.1847401625"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3116420.3020833335,
            "unit": "ns",
            "range": "± 320991.75228991976"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6564140.53125,
            "unit": "ns",
            "range": "± 26093.08090886761"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8998106.90625,
            "unit": "ns",
            "range": "± 516729.07540533243"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7157733.875,
            "unit": "ns",
            "range": "± 131032.42346567262"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 51024027.333333336,
            "unit": "ns",
            "range": "± 851082.3163533204"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 85342290.83333333,
            "unit": "ns",
            "range": "± 9479805.692713331"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 57504012.833333336,
            "unit": "ns",
            "range": "± 2207939.4295322243"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 561753.8642578125,
            "unit": "ns",
            "range": "± 17151.716314075627"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1529753.689453125,
            "unit": "ns",
            "range": "± 23322.040502607833"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1889634.6510416667,
            "unit": "ns",
            "range": "± 41542.68777896972"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5772936.322916667,
            "unit": "ns",
            "range": "± 28889.532801079007"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 50032109.63636363,
            "unit": "ns",
            "range": "± 765253.6769291488"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 457510132.3333333,
            "unit": "ns",
            "range": "± 19173705.8598088"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "49699333+dependabot[bot]@users.noreply.github.com",
            "name": "dependabot[bot]",
            "username": "dependabot[bot]"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "cfd42373907f52982657141150ec23d31435475b",
          "message": "Bump the dotnet-dependencies group with 9 updates\n\nBumps cyclonedx from 6.2.0 to 6.3.1\nBumps Meziantou.Analyzer from 3.0.296 to 3.0.303\nBumps Microsoft.Bcl.AsyncInterfaces from 10.0.12 to 10.0.13\nBumps Microsoft.Extensions.Logging.Abstractions from 10.0.12 to 10.0.13\nBumps Microsoft.SourceLink.GitHub from 10.0.401 to 10.0.402\nBumps Microsoft.VisualStudio.Threading.Analyzers from 18.7.23 to 18.12.1\nBumps Wolfgang.Etl.Abstractions from 0.26.0 to 0.26.1\nBumps Wolfgang.Etl.TestKit from 0.26.0 to 0.26.1\nBumps Wolfgang.Etl.TestKit.Xunit from 0.26.0 to 0.26.1\n\n---\nupdated-dependencies:\n- dependency-name: cyclonedx\n  dependency-version: 6.3.1\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: Meziantou.Analyzer\n  dependency-version: 3.0.303\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.Bcl.AsyncInterfaces\n  dependency-version: 10.0.13\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.Bcl.AsyncInterfaces\n  dependency-version: 10.0.13\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.Extensions.Logging.Abstractions\n  dependency-version: 10.0.13\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.SourceLink.GitHub\n  dependency-version: 10.0.402\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.VisualStudio.Threading.Analyzers\n  dependency-version: 18.12.1\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: Wolfgang.Etl.Abstractions\n  dependency-version: 0.26.1\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Wolfgang.Etl.TestKit\n  dependency-version: 0.26.1\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Wolfgang.Etl.TestKit.Xunit\n  dependency-version: 0.26.1\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n...\n\nSigned-off-by: dependabot[bot] <support@github.com>",
          "timestamp": "2026-10-17T18:25:43-04:00",
          "tree_id": "5e7ea41ad1f53efce8f2099576c06c45972ecb3d",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/cfd42373907f52982657141150ec23d31435475b"
        },
        "date": 1792276165762,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 3723217.03515625,
            "unit": "ns",
            "range": "± 33059.31912930356"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 3769639.6197916665,
            "unit": "ns",
            "range": "± 119973.39682360088"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1008176.2135416666,
            "unit": "ns",
            "range": "± 149911.94583717795"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1055223.0963541667,
            "unit": "ns",
            "range": "± 21969.91488288026"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1165943.421875,
            "unit": "ns",
            "range": "± 244879.29978017748"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 2886065.4296875,
            "unit": "ns",
            "range": "± 60710.549044488296"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 3903511.9765625,
            "unit": "ns",
            "range": "± 139411.67236251602"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 3106441.5572916665,
            "unit": "ns",
            "range": "± 44644.69623484332"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 23812707.71875,
            "unit": "ns",
            "range": "± 817484.4223192158"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 31311096.4375,
            "unit": "ns",
            "range": "± 80372.94797137514"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 24715297.635416668,
            "unit": "ns",
            "range": "± 443956.73693485616"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1311625.7591145833,
            "unit": "ns",
            "range": "± 97124.18738870026"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3162475.0260416665,
            "unit": "ns",
            "range": "± 637230.3378337887"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 1934594.80078125,
            "unit": "ns",
            "range": "± 60730.54328186745"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 3518994.3463541665,
            "unit": "ns",
            "range": "± 100692.40467263451"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 5540430.739583333,
            "unit": "ns",
            "range": "± 446349.10904453037"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 4663707.114583333,
            "unit": "ns",
            "range": "± 105110.45516288176"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 23350189.40625,
            "unit": "ns",
            "range": "± 464200.47510327416"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 39856744.86666667,
            "unit": "ns",
            "range": "± 2904653.9642199073"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 30720136.520833332,
            "unit": "ns",
            "range": "± 896737.4608174291"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 277963.15804036456,
            "unit": "ns",
            "range": "± 4703.66756071143"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1028268.5709635416,
            "unit": "ns",
            "range": "± 45002.518410093435"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1253601.3359375,
            "unit": "ns",
            "range": "± 41298.234779993145"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3274478.4518229165,
            "unit": "ns",
            "range": "± 30416.54871121047"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 26580982.958333332,
            "unit": "ns",
            "range": "± 422413.1781744548"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 238174515.88888887,
            "unit": "ns",
            "range": "± 2107432.586470429"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "4f2812079ade884ceb68e433243ca5745df79c35",
          "message": "build(deps): bump ReSharper global tools to 2026.2.4 and ReportGenerator to 5.5.12\n\nThe .config/dotnet-tools.json half of Dependabot #509, split out of the\ncsproj PR because the tool manifest is a protected file and the Protected\nFiles Guard fails a PR that mixes it with other files.\n\n- jetbrains.resharper.globaltools 2026.2.3.1 -> 2026.2.4 (pr.yaml reads the\n  InspectCode version from here)\n- dotnet-reportgenerator-globaltool 5.5.11 -> 5.5.12\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-02T10:22:26-05:00",
          "tree_id": "653cb046d25a4e4a09a4fdea53b4c8aec438458d",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/4f2812079ade884ceb68e433243ca5745df79c35"
        },
        "date": 1793633774180,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7034777.9609375,
            "unit": "ns",
            "range": "± 19327.940904206444"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6608755.53125,
            "unit": "ns",
            "range": "± 8542.110518244071"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1220953.3665364583,
            "unit": "ns",
            "range": "± 8214.858135476126"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2671205.6223958335,
            "unit": "ns",
            "range": "± 1506973.3379974647"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1619735.76953125,
            "unit": "ns",
            "range": "± 171998.27888694"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5152933.643229167,
            "unit": "ns",
            "range": "± 10953.285578436677"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 7309163.375,
            "unit": "ns",
            "range": "± 271566.73432167177"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5658718.692708333,
            "unit": "ns",
            "range": "± 38983.64300396299"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45926282.90909091,
            "unit": "ns",
            "range": "± 269606.2873492404"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 61751904.291666664,
            "unit": "ns",
            "range": "± 4941470.158827893"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 48395560.27272727,
            "unit": "ns",
            "range": "± 329304.4677976547"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2166256.5390625,
            "unit": "ns",
            "range": "± 12262.316197557035"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3095348.453125,
            "unit": "ns",
            "range": "± 450922.1340736788"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2890679.3411458335,
            "unit": "ns",
            "range": "± 31035.98523032677"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6537002.127604167,
            "unit": "ns",
            "range": "± 79061.56242573958"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8826389.84375,
            "unit": "ns",
            "range": "± 548266.2550767846"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7116626.151041667,
            "unit": "ns",
            "range": "± 73757.63876658607"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 50821634.833333336,
            "unit": "ns",
            "range": "± 3258753.4993957556"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 83037261.16666667,
            "unit": "ns",
            "range": "± 6048298.060499257"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 54959797.5,
            "unit": "ns",
            "range": "± 965674.7418164411"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 602013.4928385416,
            "unit": "ns",
            "range": "± 14822.098119002136"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1525749.2591145833,
            "unit": "ns",
            "range": "± 20953.579622731908"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1958291.2096354167,
            "unit": "ns",
            "range": "± 54544.625912063115"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6351510.3515625,
            "unit": "ns",
            "range": "± 49476.35002832223"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 47742404.63636363,
            "unit": "ns",
            "range": "± 1391109.5340674315"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 440714928.6666667,
            "unit": "ns",
            "range": "± 594879.0705818564"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "56ccc525ed79baf2450cea2a8b535863a4395239",
          "message": "style: fix formatting and style drift against the CLAUDE.md rules\n\n- Three blank lines between members where there were one, two or five\n  (CsvExtractor/CsvLoader ctors, CsvExtractorOptions, CsvLoaderOptions);\n  trailing blank lines removed in CsvValidationResult.\n- CsvExtractor._initialRecordIndex declared above its property.\n- Allman throw in CsvDiscriminator; long comment wrapped in\n  CsvCheckpointExtensions; `_csvWriterDisposal` local renamed.\n- CsvLoaderBuilder: pragma restore moved above the RunAsync attribute so the\n  attribute sits on the method.\n- CsvExtractorBuilder: redundant nested CS0618 disable/restore pairs removed\n  (the file-wide block already covers them).\n- Collapsed `new X(arg, new Options { ... });` initializers in tests and\n  examples rewritten to the multi-line argument-list form.\n- Trailing whitespace in docs/cookbook/polymorphic-rows.md.\n\nRefs #470\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-03T08:51:36-05:00",
          "tree_id": "9a2c8d74af2e8c5983d9dded7d95feda87e32660",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/56ccc525ed79baf2450cea2a8b535863a4395239"
        },
        "date": 1793714167569,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7488902.3515625,
            "unit": "ns",
            "range": "± 19774.465558659613"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6601981.481770833,
            "unit": "ns",
            "range": "± 83396.01453310292"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1211007.4518229167,
            "unit": "ns",
            "range": "± 2886.5037719344655"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2774192.7239583335,
            "unit": "ns",
            "range": "± 1052163.385136552"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1738779.6028645833,
            "unit": "ns",
            "range": "± 83476.48809528678"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5156901.807291667,
            "unit": "ns",
            "range": "± 14493.76838338647"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 7896200.135416667,
            "unit": "ns",
            "range": "± 739916.0680209006"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5417259.075520833,
            "unit": "ns",
            "range": "± 16967.76272123283"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45157142.96969697,
            "unit": "ns",
            "range": "± 772682.7783035263"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 60811903.541666664,
            "unit": "ns",
            "range": "± 8620405.319498405"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 47736871.9,
            "unit": "ns",
            "range": "± 1214152.4336957408"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2143812.5729166665,
            "unit": "ns",
            "range": "± 17189.18038412284"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3239495.7526041665,
            "unit": "ns",
            "range": "± 156168.18480030133"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2864416.7942708335,
            "unit": "ns",
            "range": "± 76936.62260535911"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6396403.114583333,
            "unit": "ns",
            "range": "± 19717.17077946195"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8701600.625,
            "unit": "ns",
            "range": "± 184282.38514344097"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7308673.260416667,
            "unit": "ns",
            "range": "± 278534.5244121192"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 53251550.666666664,
            "unit": "ns",
            "range": "± 1328923.4144149667"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 97240521.66666667,
            "unit": "ns",
            "range": "± 16866909.05183801"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 52936239.88888889,
            "unit": "ns",
            "range": "± 2980084.3867154773"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 634029.9733072916,
            "unit": "ns",
            "range": "± 12551.085612436329"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1560179.4069010417,
            "unit": "ns",
            "range": "± 25244.53266413278"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 2038911.9088541667,
            "unit": "ns",
            "range": "± 23791.36830024538"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5908814.786458333,
            "unit": "ns",
            "range": "± 37039.72771689302"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 47232560.84848485,
            "unit": "ns",
            "range": "± 505432.304899941"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 454454703,
            "unit": "ns",
            "range": "± 1322263.8871038565"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "4e290fa40be9af10be62605daf87c216f14fb3e6",
          "message": "chore(build): project-file hygiene (runner slots, duplicate ref, csproj restatements, slnx) (#482)\n\n* deps(semgrep): override mcp to 1.30.0 for GHSA-84m7-p3x7-pcfv\n\nsemgrep 1.180.0 pins mcp==1.29.0 exactly, so a plain upgrade resolves\nnothing. Add semgrep-overrides.txt (mcp==1.30.0) and recompile the\nhash-pinned semgrep.txt with --override. The workflow installs with\n--no-deps --require-hashes, so pip does not re-check semgrep's pin.\nRemove the override once a semgrep release allows mcp>=1.30.0.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* test: clear InspectCode S2094 and RedundantExplicitTupleComponentName alerts\n\n- CsvExtractorDiscriminatorTests: NamedRow was an empty base record\n  (S2094). Give it the Kind discriminator column, mirroring LedgerRow's\n  RecordType, and assert the bound value in the by-name test.\n- SourceLinkPdbTests: drop the explicit `Name:` tuple component, which\n  is inferred from `entry.Name`.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* docs(readme): fix broken links, stale status and obsolete members as primary API\n\n- Badge queries the pull_request event pr.yaml now runs on.\n- Drop \"coming soon\"; link the NuGet package.\n- README-FORMATTING.md and format.ps1 links point at docs/ and scripts/.\n- Features table: MaximumItemCount/SkipItemCount on the options record, no\n  Encoding row (inert), ErrorPolicy instead of the obsolete callbacks.\n- \"Observing bad data\" rewritten around ErrorPolicy.\n- DocFX paragraph: output is docfx_project/_site, deployed by release.yaml.\n- net5.0-net8.0 in the prerequisites note; trailing whitespace removed.\n\nRefs #463\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* docs: bring the repo docs back in line with the workflows and the shipped version\n\n- WORKFLOW_SECURITY.md and RELEASE-WORKFLOW-SETUP.md take repo-template's\n  current text (pull_request + protected-files.yaml; OIDC Trusted Publishing,\n  no NUGET_API_KEY), with Setup-BranchRuleset / baseline links adjusted for a\n  repository where the setup script has already deleted itself.\n- copilot-instructions.md rewritten for ETL-Csv (it was the template's own).\n- DocFX getting-started / introduction pages filled in; index.md intro fixed.\n- migration README, pipeline-extensions loader list (IsDryRun), CONTRIBUTING\n  (8 analyzers, no StreamReader.ReadLine ban), THIRD-PARTY-NOTICES versions and\n  committed-vs-generated note, CHANGELOG duplicate refs, abi-stability escape\n  hatch, CODEOWNERS template residue.\n\nRefs #464\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* docs(xml): XML doc comments and code comments match the code again\n\n- Builders' Encoding(...) docs no longer claim to set the inert Encoding\n  property.\n- \"The exception always propagates\" (CsvReadingExceptionInfo,\n  ReadingExceptionOccurred remarks, builder doc) now says ErrorPolicy decides.\n- Builder comments describe the mutation replay, not ApplyOptions.\n- IsDryRun summaries say \"Gets or sets\" and cref SkipItemCount /\n  MaximumItemCount instead of the obsolete aliases.\n- CsvValidationException failures doc, checkpoint remarks, CsvLogMessages\n  note, and the stale CS0618 boilerplate in the benchmarks Program.cs.\n\nThe two nested .editorconfig rationales are protected files and go in\ntheir own PR to main.\n\nRefs #465\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* style: fix formatting and style drift against the CLAUDE.md rules\n\n- Three blank lines between members where there were one, two or five\n  (CsvExtractor/CsvLoader ctors, CsvExtractorOptions, CsvLoaderOptions);\n  trailing blank lines removed in CsvValidationResult.\n- CsvExtractor._initialRecordIndex declared above its property.\n- Allman throw in CsvDiscriminator; long comment wrapped in\n  CsvCheckpointExtensions; `_csvWriterDisposal` local renamed.\n- CsvLoaderBuilder: pragma restore moved above the RunAsync attribute so the\n  attribute sits on the method.\n- CsvExtractorBuilder: redundant nested CS0618 disable/restore pairs removed\n  (the file-wide block already covers them).\n- Collapsed `new X(arg, new Options { ... });` initializers in tests and\n  examples rewritten to the multi-line argument-list form.\n- Trailing whitespace in docs/cookbook/polymorphic-rows.md.\n\nRefs #470\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* chore(build): project-file hygiene (runner slots, duplicate ref, csproj restatements, slnx)\n\n- Tests.Unit: xunit.runner.visualstudio 3.0.1 uncapped on net8.0/net9.0/\n  net10.0; 2.8.2 (capped) stays on net462-net481/net6.0/net7.0 and 2.4.5 on\n  netcoreapp3.1/net5.0.\n- Tests.Unit: drop the Microsoft.Bcl.AsyncInterfaces reference; it flows in\n  through the src ProjectReference.\n- src csproj: drop LangVersion, Nullable, Authors, Copyright and\n  RepositoryType (Directory.Build.props sets them; the copyright year is now\n  derived) and the ApplicationIcon a class library does not use.\n- ETL-Csv.slnx: add the workflows, scripts, docs and root files the solution\n  items were missing.\n- Stray double blank lines before </Project>.\n\nRefs #468\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* deps(semgrep): override opentelemetry to 1.45.1 for GHSA-xcq7-p3pf-p88h\n\nFixes Dependabot alert #38 (opentelemetry-api <= 1.45.0, unbounded\ntracestate parsing) in the hash-pinned Semgrep tool tree.\n\nsemgrep pins opentelemetry-api/-sdk/-exporter-otlp-proto-http ~=1.37.0\nand the instrumentation packages ~=0.58b0, so --upgrade-package cannot\nmove them. The override moves the whole family in lockstep (1.45.1 /\n0.66b1) rather than api alone, because opentelemetry-sdk pins\nopentelemetry-api exactly and a mixed api/sdk tree is untested.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* fix(aot): annotate the reflection path at its boundary; smoke inherits Release TWAE\n\nThe native AOT publish of the smoke harness reported 7 trim/AOT diagnostics\nin library code. Each now sits under an annotation:\n\n- CsvClassMapFactory.GetMap(Type) / BuildFromColumnMaps(Type): add\n  [RequiresDynamicCode] (MakeGenericMethod) beside the existing RUC.\n- CsvDiscriminator: move the direct-init reflective branch into\n  RegisterReflectiveClassMaps, marked RUC + RequiresDynamicCode (fixes the\n  IL2072 on Mapping's unannotatable Type values).\n- CsvLoader.WriteRecordByRuntimeTypeReflective: RUC + RequiresDynamicCode\n  (covers the IL2060 in its cache lambda); the existing suppression moves\n  to the WriteRecordByRuntimeType seam.\n- CsvExtractor.RegisterRecordMap: the IL2026 suppression its CsvLoader twin\n  already carries; ExtractWorkerAsync is an override of an unannotated base\n  member, so RUC cannot move further out (IL2046) and is surfaced at the\n  public constructors.\n- RequiresDynamicCodeAttribute polyfill for net5.0/net6.0.\n\nThe smoke csproj drops TreatWarningsAsErrors=false and allows only the\nCsvHelper codes (IL2070, IL2075, IL3050) as warnings, tracked by #5.\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* docs(changelog): add fragment for the AOT annotation change\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* ci(aot): point the AotSmoke csproj comment at aot-smoke.yaml\n\nNon-protected half of #505, split out so #505 is protected-only and passes\nthe Protected Files Guard. #505 renames aot.yaml to aot-smoke.yaml; this is\nthe one comment in the smoke csproj that names the workflow file.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-03T09:21:25-05:00",
          "tree_id": "1e0ed01b0274fba1c6ff308ec07db24f75591503",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/4e290fa40be9af10be62605daf87c216f14fb3e6"
        },
        "date": 1793715904304,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 3336229.0325520835,
            "unit": "ns",
            "range": "± 6713.818281468846"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 3569980.2057291665,
            "unit": "ns",
            "range": "± 1534.8290843001084"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 701000.3919270834,
            "unit": "ns",
            "range": "± 14684.232197437019"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 859989.7721354166,
            "unit": "ns",
            "range": "± 29869.33437457099"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1212340.8880208333,
            "unit": "ns",
            "range": "± 18072.809754902806"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 2897557.8033854165,
            "unit": "ns",
            "range": "± 13290.833075167835"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 3571391.1588541665,
            "unit": "ns",
            "range": "± 336898.7356028998"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 2909928.6588541665,
            "unit": "ns",
            "range": "± 68469.69610715308"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 21529402.666666668,
            "unit": "ns",
            "range": "± 56988.389175880846"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 26526249.270833332,
            "unit": "ns",
            "range": "± 147924.09078413437"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 24227706.197916668,
            "unit": "ns",
            "range": "± 127201.84214643134"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1242677.3776041667,
            "unit": "ns",
            "range": "± 30632.897253786345"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 1778000.1966145833,
            "unit": "ns",
            "range": "± 142468.5615211693"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 1653910.7421875,
            "unit": "ns",
            "range": "± 103858.94024113879"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 3404984.546875,
            "unit": "ns",
            "range": "± 13271.957301054475"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 5148299.885416667,
            "unit": "ns",
            "range": "± 662625.8738870778"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 3983384.2395833335,
            "unit": "ns",
            "range": "± 117980.49114467445"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 23280260.166666668,
            "unit": "ns",
            "range": "± 448360.6139262617"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 37124065.166666664,
            "unit": "ns",
            "range": "± 1159875.4868284983"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 30528305.25,
            "unit": "ns",
            "range": "± 464234.4835219531"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 288868.60628255206,
            "unit": "ns",
            "range": "± 2481.8743388774924"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 985099.9895833334,
            "unit": "ns",
            "range": "± 64987.34629795073"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1290334.2526041667,
            "unit": "ns",
            "range": "± 29907.927902252206"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3113516.4622395835,
            "unit": "ns",
            "range": "± 2812.2501455704805"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 22543220.666666668,
            "unit": "ns",
            "range": "± 36916.77108534159"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 215546302,
            "unit": "ns",
            "range": "± 1586779.655053278"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "2e2faf1a6e20189209a7126975483c2178f3a1c3",
          "message": "test: clear InspectCode RedundantArgumentDefaultValue and CA1822 in CsvLoaderTests\n\nDrop the explicit null for ItemErrorContext's optional rawContent, and\nhave ExplodingRecord.Detonate read Name so it stays an instance property\n(CsvHelper only writes instance members; a static one would never throw).\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-03T13:49:37-05:00",
          "tree_id": "6fa689bd6f6876428a38d0a7013d734eb8120bfb",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/2e2faf1a6e20189209a7126975483c2178f3a1c3"
        },
        "date": 1793732284669,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6913447.3671875,
            "unit": "ns",
            "range": "± 22537.026077654205"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6682958.591145833,
            "unit": "ns",
            "range": "± 33124.38129913463"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1235323.841796875,
            "unit": "ns",
            "range": "± 1194.861295605321"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2339587.1223958335,
            "unit": "ns",
            "range": "± 90104.90061684711"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1629465.3424479167,
            "unit": "ns",
            "range": "± 101159.59965125297"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5164540.84375,
            "unit": "ns",
            "range": "± 8915.96597626853"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 7460575.145833333,
            "unit": "ns",
            "range": "± 336926.781361818"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5711142.138020833,
            "unit": "ns",
            "range": "± 19454.54990942646"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 47260510.333333336,
            "unit": "ns",
            "range": "± 61677.45609003916"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 94147991.66666667,
            "unit": "ns",
            "range": "± 896995.7313556924"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 48876253.833333336,
            "unit": "ns",
            "range": "± 738346.6206208991"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2263381.3671875,
            "unit": "ns",
            "range": "± 160959.3913356755"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3246294.7838541665,
            "unit": "ns",
            "range": "± 589588.5970916435"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3396345.8177083335,
            "unit": "ns",
            "range": "± 493765.1533973905"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6441914.546875,
            "unit": "ns",
            "range": "± 20825.534338232486"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8651466.348958334,
            "unit": "ns",
            "range": "± 119894.25531189263"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7181853.8125,
            "unit": "ns",
            "range": "± 31825.554565100992"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 51651225.166666664,
            "unit": "ns",
            "range": "± 2934889.485438606"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 78342861.66666667,
            "unit": "ns",
            "range": "± 11065579.96173424"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 53599644.333333336,
            "unit": "ns",
            "range": "± 3170881.310077704"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 650765.6533203125,
            "unit": "ns",
            "range": "± 11953.892688970769"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1554451.2688802083,
            "unit": "ns",
            "range": "± 32373.544888870427"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1923800.625,
            "unit": "ns",
            "range": "± 19421.716120848116"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6320120.484375,
            "unit": "ns",
            "range": "± 29810.921406344954"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 47187912.78787879,
            "unit": "ns",
            "range": "± 212143.1740278583"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 460090049,
            "unit": "ns",
            "range": "± 2685801.6540148677"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "d53fe7cfe39c73cc1a52a42d4c5f66ed4b5bff1d",
          "message": "test: kill the surviving CsvClassMapFactory mutants (#404, partial)\n\nNew CsvClassMapFactoryTests pin what the factory writes into the CsvHelper\nmember maps on both paths: null map for an unattributed type, CsvIgnore-only\nand CsvColumn-only types, ignore winning over CsvColumn, index 0, a non-empty\nname/format only, duplicate index 0, and the argument messages.\n\nRefs #404\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-03T15:00:44-05:00",
          "tree_id": "c661f7e561c4a020aa3eb85fcaf61fbc7163275c",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/d53fe7cfe39c73cc1a52a42d4c5f66ed4b5bff1d"
        },
        "date": 1793736306585,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7026756.5390625,
            "unit": "ns",
            "range": "± 10184.707764342389"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6741796.6171875,
            "unit": "ns",
            "range": "± 32517.671646239734"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1223620.248046875,
            "unit": "ns",
            "range": "± 4017.6983485905816"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2354318.2057291665,
            "unit": "ns",
            "range": "± 78888.77198595763"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1932761.8125,
            "unit": "ns",
            "range": "± 249524.75498664606"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5399623.544270833,
            "unit": "ns",
            "range": "± 14784.532292424175"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6629312.661458333,
            "unit": "ns",
            "range": "± 169076.96903192505"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5670441.25,
            "unit": "ns",
            "range": "± 108903.12092724671"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45429732.24242425,
            "unit": "ns",
            "range": "± 107606.61733094246"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 67949084,
            "unit": "ns",
            "range": "± 7255364.944640867"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 48213623.75757576,
            "unit": "ns",
            "range": "± 1185838.8684302436"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2289286.9401041665,
            "unit": "ns",
            "range": "± 136490.6821483317"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3199725.9322916665,
            "unit": "ns",
            "range": "± 173332.7148516581"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3064661.5078125,
            "unit": "ns",
            "range": "± 102768.03184827804"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6803905.177083333,
            "unit": "ns",
            "range": "± 26245.56078657359"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9838375.197916666,
            "unit": "ns",
            "range": "± 1311334.086294514"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7685965.96875,
            "unit": "ns",
            "range": "± 182962.9381800647"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 50864301.833333336,
            "unit": "ns",
            "range": "± 572203.5632590322"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 83770880.83333333,
            "unit": "ns",
            "range": "± 7948756.104208418"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 55106035.77777778,
            "unit": "ns",
            "range": "± 942243.2939617106"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 597944.4593098959,
            "unit": "ns",
            "range": "± 4898.75464718702"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1628922.6751302083,
            "unit": "ns",
            "range": "± 56438.53319349491"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1981290.56640625,
            "unit": "ns",
            "range": "± 28931.204749283243"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6780848.528645833,
            "unit": "ns",
            "range": "± 7321.043520522908"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 48761532.36363637,
            "unit": "ns",
            "range": "± 60901.73859838268"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 494085538,
            "unit": "ns",
            "range": "± 5156711.082131323"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "27688f9672d9a691aa6fa03cf56bb73183ee8813",
          "message": "chore(analyzers): drop two stale nested .editorconfig suppressions\n\n- Mapping/.editorconfig: the [CsvClassMapFactory.cs] S8969 block matched\n  nothing (the file lives in src/Wolfgang.Etl.Csv/, not Mapping/) and its\n  rationale described `!` bangs the code no longer has.\n- Validation/.editorconfig: CsvValidationResult.cs has no `??`, so its\n  null-coalescing ReSharper entry suppressed nothing.\n\nRefs #465\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-04T16:18:31-05:00",
          "tree_id": "9bce4ce888b3af29382b55a6b0ae5ecbf713a380",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/27688f9672d9a691aa6fa03cf56bb73183ee8813"
        },
        "date": 1793827338687,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 3917703.9114583335,
            "unit": "ns",
            "range": "± 35110.2357115361"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 4081808.3203125,
            "unit": "ns",
            "range": "± 27555.924008885268"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 845532.1302083334,
            "unit": "ns",
            "range": "± 29213.079074733752"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1324991.5598958333,
            "unit": "ns",
            "range": "± 127414.65307021713"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1173202.0208333333,
            "unit": "ns",
            "range": "± 34426.75708306857"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 2963673.6783854165,
            "unit": "ns",
            "range": "± 44241.301842365705"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4678255.174479167,
            "unit": "ns",
            "range": "± 284091.1863119969"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 3504692.3072916665,
            "unit": "ns",
            "range": "± 140464.43753934882"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 26549107.947916668,
            "unit": "ns",
            "range": "± 2804284.177710129"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 32452037.53333333,
            "unit": "ns",
            "range": "± 987416.0571876648"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 25709109.614583332,
            "unit": "ns",
            "range": "± 665742.1339513946"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1285615.3763020833,
            "unit": "ns",
            "range": "± 111576.02567695937"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2581771.140625,
            "unit": "ns",
            "range": "± 47122.15576991738"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2089441.9114583333,
            "unit": "ns",
            "range": "± 87375.65542158297"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4050733.828125,
            "unit": "ns",
            "range": "± 21049.95006444377"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 5791849.552083333,
            "unit": "ns",
            "range": "± 196398.0606988884"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 4742152.765625,
            "unit": "ns",
            "range": "± 209996.98021876003"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 25623714.447916668,
            "unit": "ns",
            "range": "± 344892.31342089624"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 46156959.583333336,
            "unit": "ns",
            "range": "± 3893545.4433726706"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 33871522.333333336,
            "unit": "ns",
            "range": "± 918355.7518849359"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 319562.4339192708,
            "unit": "ns",
            "range": "± 2961.9735184172605"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1079394.2513020833,
            "unit": "ns",
            "range": "± 52747.642052657095"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1304722.8190104167,
            "unit": "ns",
            "range": "± 89476.36851964059"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3537173.96484375,
            "unit": "ns",
            "range": "± 154998.30585769707"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 25811102.666666668,
            "unit": "ns",
            "range": "± 90955.30481927871"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 243709182.88888893,
            "unit": "ns",
            "range": "± 1864399.071773158"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "10226939b1d1bb78ebd5bee7eb92541d97b2cad6",
          "message": "feat(schema): a column binds by name or by index, not both\n\nCsvSchemaBuilder.Column now throws ArgumentException for a blank name and for a\nname combined with a non-negative index, instead of silently ignoring the name.\nStricter than [CsvColumn] on purpose: the builder is new API, and an ambiguous\nbinding should fail early rather than depend on one parser's precedence.\n\nCo-Authored-By: Claude Sonnet 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-05T09:16:58-05:00",
          "tree_id": "3ae2e86711d17483f682980845762e3c15e66d75",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/10226939b1d1bb78ebd5bee7eb92541d97b2cad6"
        },
        "date": 1793888966128,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 3885556.8203125,
            "unit": "ns",
            "range": "± 51123.72045144296"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 3906127.7005208335,
            "unit": "ns",
            "range": "± 11118.369560942148"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 989606.578125,
            "unit": "ns",
            "range": "± 65142.323933374326"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1310930.4596354167,
            "unit": "ns",
            "range": "± 175570.183721077"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1389464.3072916667,
            "unit": "ns",
            "range": "± 39622.989656005804"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3079637.2591145835,
            "unit": "ns",
            "range": "± 58916.673106998"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4032533.7630208335,
            "unit": "ns",
            "range": "± 274354.09267212416"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 3382159.078125,
            "unit": "ns",
            "range": "± 115284.0305726375"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 25711260.510416668,
            "unit": "ns",
            "range": "± 195250.75033063037"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 37089991.41025641,
            "unit": "ns",
            "range": "± 946056.4822657155"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 25475096.375,
            "unit": "ns",
            "range": "± 337590.8616194316"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1395563.4635416667,
            "unit": "ns",
            "range": "± 47436.8130833613"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2378282.4869791665,
            "unit": "ns",
            "range": "± 426217.5530360235"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2005845.99609375,
            "unit": "ns",
            "range": "± 79358.16183592359"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4058660.140625,
            "unit": "ns",
            "range": "± 78431.91663108271"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 5377641.567708333,
            "unit": "ns",
            "range": "± 25751.310334360536"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 4802750.098958333,
            "unit": "ns",
            "range": "± 232242.03803967187"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 25437909.802083332,
            "unit": "ns",
            "range": "± 641885.7283146583"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 44230849.333333336,
            "unit": "ns",
            "range": "± 3544000.7796950885"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 32015084.958333332,
            "unit": "ns",
            "range": "± 1615139.802282106"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 327100.61767578125,
            "unit": "ns",
            "range": "± 3450.114383314058"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1060890.0716145833,
            "unit": "ns",
            "range": "± 53233.29529829403"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1414524.8763020833,
            "unit": "ns",
            "range": "± 66464.89741174465"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3536592.09375,
            "unit": "ns",
            "range": "± 70865.7609258751"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 27140294.302083332,
            "unit": "ns",
            "range": "± 413424.6136949914"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 247418746.77777776,
            "unit": "ns",
            "range": "± 6172856.726405449"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "id": "2afb702a6c5f339fd06dd61df01e37a623626638",
          "message": "ci(pr): coverage step names carry no percentage\n\nThe coverage steps are now just 'Enforce coverage thresholds' and the\nStage 1 summary line says 'coverage gate'; the values live only in the\nenv block (CODECOV_MINIMUM / CODECOV_TEST_MINIMUM), so changing a\nthreshold never means renaming a step. Step names are not required-check\ncontexts (job names are), so the ruleset is unaffected.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-03T14:49:24Z",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/2afb702a6c5f339fd06dd61df01e37a623626638"
        },
        "date": 1793901198967,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7191168.911458333,
            "unit": "ns",
            "range": "± 16139.09213632987"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6666369.825520833,
            "unit": "ns",
            "range": "± 38981.404401362444"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1292314.0546875,
            "unit": "ns",
            "range": "± 86434.1993898345"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2608799.3723958335,
            "unit": "ns",
            "range": "± 1280209.853912042"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1627201.953125,
            "unit": "ns",
            "range": "± 54097.565429529604"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5102876.536458333,
            "unit": "ns",
            "range": "± 29682.50823921786"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6210074.505208333,
            "unit": "ns",
            "range": "± 7402.681143384203"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5533315.005208333,
            "unit": "ns",
            "range": "± 97227.13561202883"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 43932498.36111111,
            "unit": "ns",
            "range": "± 288732.37275777856"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 76729813.66666667,
            "unit": "ns",
            "range": "± 5551873.318974896"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 46636012.45454546,
            "unit": "ns",
            "range": "± 630812.6968748382"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2359414.2005208335,
            "unit": "ns",
            "range": "± 167183.84773983207"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2943141.9088541665,
            "unit": "ns",
            "range": "± 397330.2741483255"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3088319.7630208335,
            "unit": "ns",
            "range": "± 257154.47935092277"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6617730.346354167,
            "unit": "ns",
            "range": "± 14298.404700149546"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8125395.380208333,
            "unit": "ns",
            "range": "± 654536.6285794713"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7402566.395833333,
            "unit": "ns",
            "range": "± 230913.74100870403"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 49953804.833333336,
            "unit": "ns",
            "range": "± 366607.60434636835"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 61895366.55555556,
            "unit": "ns",
            "range": "± 6951177.808563746"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 53819590,
            "unit": "ns",
            "range": "± 1405556.7241673316"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 570455.7734375,
            "unit": "ns",
            "range": "± 2114.516477729682"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1569380.984375,
            "unit": "ns",
            "range": "± 3506.095050163101"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1923578.2565104167,
            "unit": "ns",
            "range": "± 24841.162118174525"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6289494.791666667,
            "unit": "ns",
            "range": "± 3541.890316095462"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 46412701.51515152,
            "unit": "ns",
            "range": "± 222614.65255437134"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 439301640,
            "unit": "ns",
            "range": "± 1612614.9119250386"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "49699333+dependabot[bot]@users.noreply.github.com",
            "name": "dependabot[bot]",
            "username": "dependabot[bot]"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "05e00c6c38bda644859ab4229b9140a7e6077a58",
          "message": "build(deps): bump the github-actions group with 4 updates\n\nBumps the github-actions group with 4 updates: [github/codeql-action/upload-sarif](https://github.com/github/codeql-action), [actions/setup-dotnet](https://github.com/actions/setup-dotnet), [github/codeql-action/init](https://github.com/github/codeql-action) and [github/codeql-action/analyze](https://github.com/github/codeql-action).\n\n\nUpdates `github/codeql-action/upload-sarif` from 4.39.1 to 4.39.2\n- [Release notes](https://github.com/github/codeql-action/releases)\n- [Changelog](https://github.com/github/codeql-action/blob/main/CHANGELOG.md)\n- [Commits](https://github.com/github/codeql-action/compare/9b3254085494b55a0f7c4c2b3d2d52cc712ce370...1fc58d04a4d4374f921bdac573c3811c240f9c26)\n\nUpdates `actions/setup-dotnet` from 6.0.0 to 6.1.0\n- [Release notes](https://github.com/actions/setup-dotnet/releases)\n- [Commits](https://github.com/actions/setup-dotnet/compare/a98b56852c35b8e3190ac28c8c2271da59106c68...0f4a354dd5547a28c70b7853dbd95d5b67886e73)\n\nUpdates `github/codeql-action/init` from 4.39.1 to 4.39.2\n- [Release notes](https://github.com/github/codeql-action/releases)\n- [Changelog](https://github.com/github/codeql-action/blob/main/CHANGELOG.md)\n- [Commits](https://github.com/github/codeql-action/compare/9b3254085494b55a0f7c4c2b3d2d52cc712ce370...1fc58d04a4d4374f921bdac573c3811c240f9c26)\n\nUpdates `github/codeql-action/analyze` from 4.39.1 to 4.39.2\n- [Release notes](https://github.com/github/codeql-action/releases)\n- [Changelog](https://github.com/github/codeql-action/blob/main/CHANGELOG.md)\n- [Commits](https://github.com/github/codeql-action/compare/9b3254085494b55a0f7c4c2b3d2d52cc712ce370...1fc58d04a4d4374f921bdac573c3811c240f9c26)\n\n---\nupdated-dependencies:\n- dependency-name: github/codeql-action/upload-sarif\n  dependency-version: 4.39.2\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: github-actions\n- dependency-name: actions/setup-dotnet\n  dependency-version: 6.1.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: github-actions\n- dependency-name: github/codeql-action/init\n  dependency-version: 4.39.2\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: github-actions\n- dependency-name: github/codeql-action/analyze\n  dependency-version: 4.39.2\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: github-actions\n...\n\nSigned-off-by: dependabot[bot] <support@github.com>",
          "timestamp": "2026-11-06T08:51:09-05:00",
          "tree_id": "49156db1c7273ef9184ce253d08a41666b313eec",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/05e00c6c38bda644859ab4229b9140a7e6077a58"
        },
        "date": 1793973300206,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 3726115.265625,
            "unit": "ns",
            "range": "± 95679.46851531499"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 3818148.109375,
            "unit": "ns",
            "range": "± 19174.55417677905"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 798293.3190104166,
            "unit": "ns",
            "range": "± 60629.21910822468"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1138969.3958333333,
            "unit": "ns",
            "range": "± 16101.034680654324"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1225305.3020833333,
            "unit": "ns",
            "range": "± 56105.722635969214"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 2762543.5481770835,
            "unit": "ns",
            "range": "± 10438.582952655432"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 3425897.6510416665,
            "unit": "ns",
            "range": "± 112511.24178592971"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 2900834.1328125,
            "unit": "ns",
            "range": "± 36920.72326219391"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 23019119.072916668,
            "unit": "ns",
            "range": "± 122051.98892556348"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 28834979.729166668,
            "unit": "ns",
            "range": "± 99290.09777422897"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 23581032.489583332,
            "unit": "ns",
            "range": "± 275317.56584921"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1303384.90234375,
            "unit": "ns",
            "range": "± 129451.89310713181"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 1795848.5885416667,
            "unit": "ns",
            "range": "± 47884.00854377653"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 1704282.7838541667,
            "unit": "ns",
            "range": "± 55790.60950586591"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 3387649.6380208335,
            "unit": "ns",
            "range": "± 10089.71485610281"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 5011177.1875,
            "unit": "ns",
            "range": "± 450490.0480764466"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 4182342.8385416665,
            "unit": "ns",
            "range": "± 316655.09636565903"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 23963986.354166668,
            "unit": "ns",
            "range": "± 517872.45626191056"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 41376851.916666664,
            "unit": "ns",
            "range": "± 2480512.5634356593"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 29799151.46875,
            "unit": "ns",
            "range": "± 38244.08904282883"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 293012.14469401044,
            "unit": "ns",
            "range": "± 2377.3869657143814"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 1031787.8424479166,
            "unit": "ns",
            "range": "± 58056.007933719426"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1172936.48046875,
            "unit": "ns",
            "range": "± 60770.474278129885"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3104150.1588541665,
            "unit": "ns",
            "range": "± 10789.957453537128"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 23430192.760416668,
            "unit": "ns",
            "range": "± 35162.43423575954"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 213689916.66666666,
            "unit": "ns",
            "range": "± 2748724.098760914"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "37c30b713135a4292e5c1fa3d9d9a6a471075fc9",
          "message": "docs: README features table covers checkpoints, IsDryRun, NewLine and IgnoreBlankLines\n\nCloses #580\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-07T09:28:27-05:00",
          "tree_id": "cee0a2ad963cf7aaa2a2e6b1225a61f7ba1bf6ac",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/37c30b713135a4292e5c1fa3d9d9a6a471075fc9"
        },
        "date": 1794061937782,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5144213.049479167,
            "unit": "ns",
            "range": "± 27940.69786611902"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5271780.515625,
            "unit": "ns",
            "range": "± 123738.02547314794"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1131908.5494791667,
            "unit": "ns",
            "range": "± 89880.64791569844"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1545784.0807291667,
            "unit": "ns",
            "range": "± 105780.16382849982"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1558795.375,
            "unit": "ns",
            "range": "± 179363.71537589998"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3929397.9973958335,
            "unit": "ns",
            "range": "± 3318.553794530195"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 5117463.861979167,
            "unit": "ns",
            "range": "± 147975.95577160513"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4675176.4765625,
            "unit": "ns",
            "range": "± 69554.99577950152"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 32354824.833333332,
            "unit": "ns",
            "range": "± 491547.49457147426"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 47868240,
            "unit": "ns",
            "range": "± 2497906.1102678077"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 32569767.75,
            "unit": "ns",
            "range": "± 60562.20721971928"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1699091.84765625,
            "unit": "ns",
            "range": "± 68008.72031399945"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 4131633.4661458335,
            "unit": "ns",
            "range": "± 1120834.047293666"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3438698.9401041665,
            "unit": "ns",
            "range": "± 1047744.7812362558"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4970929.236979167,
            "unit": "ns",
            "range": "± 11189.791305121324"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 7208295.145833333,
            "unit": "ns",
            "range": "± 980619.0380745367"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 6236944.09375,
            "unit": "ns",
            "range": "± 321345.45074951573"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 35708902.86666667,
            "unit": "ns",
            "range": "± 3104289.644703124"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 53588346.22222222,
            "unit": "ns",
            "range": "± 254580.17022635683"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 45732387.111111104,
            "unit": "ns",
            "range": "± 5556002.909117454"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 5065.450042724609,
            "unit": "ns",
            "range": "± 15.226366977116529"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 716618.2630208334,
            "unit": "ns",
            "range": "± 616.6850977948444"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1148879.5559895833,
            "unit": "ns",
            "range": "± 73445.08420299635"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3835767.4739583335,
            "unit": "ns",
            "range": "± 5375.148246140668"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 31928602.916666668,
            "unit": "ns",
            "range": "± 30624.148207308186"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 324024691.1666667,
            "unit": "ns",
            "range": "± 156115.04556042425"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "1b8d94d818cbca37c800759c1502323018b26d2e",
          "message": "fix: clear the two InspectCode findings on the src nits\n\n- CsvExtractor.TryValidate keeps its null guard on result.Failures, which a\n  validator can still null through `with { Failures = null! }` (covered by\n  CsvSourceNitsTests); a disable-once comment names the one inspection.\n- The NotNullWhen polyfill's ReturnValue getter is suppressed with a\n  disable/restore pair: InspectCode did not honour the disable-once comment\n  there (checked locally).\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-07T20:24:44-05:00",
          "tree_id": "86a14331c9ab5a156c5a3e3ae891345b4e5c2424",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/1b8d94d818cbca37c800759c1502323018b26d2e"
        },
        "date": 1794101328126,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 3668584.62890625,
            "unit": "ns",
            "range": "± 63520.6196595678"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 3985992.1328125,
            "unit": "ns",
            "range": "± 186374.0967491076"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 864567.5104166666,
            "unit": "ns",
            "range": "± 107551.81402635544"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1122010.6979166667,
            "unit": "ns",
            "range": "± 13972.678714338275"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1093619.2174479167,
            "unit": "ns",
            "range": "± 65339.924457421876"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 2936668.1770833335,
            "unit": "ns",
            "range": "± 15592.664911880001"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 3786415.4869791665,
            "unit": "ns",
            "range": "± 134973.09513193963"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 3473005.0859375,
            "unit": "ns",
            "range": "± 203511.41845315913"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 25816316.885416668,
            "unit": "ns",
            "range": "± 132030.71782532294"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 32652353.770833332,
            "unit": "ns",
            "range": "± 1786006.1291140867"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 25905747.15625,
            "unit": "ns",
            "range": "± 496177.7291163299"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1326905.03125,
            "unit": "ns",
            "range": "± 89724.65159628054"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 1953386.2877604167,
            "unit": "ns",
            "range": "± 92603.36507529968"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 1971692.0403645833,
            "unit": "ns",
            "range": "± 92776.21152645233"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4042696.265625,
            "unit": "ns",
            "range": "± 99875.92957516672"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 5138438.252604167,
            "unit": "ns",
            "range": "± 384306.19308093685"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 4323850.979166667,
            "unit": "ns",
            "range": "± 116743.79700942703"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 26254791.5625,
            "unit": "ns",
            "range": "± 188051.95798261894"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 46956480.833333336,
            "unit": "ns",
            "range": "± 1953902.6191615418"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 32572489.729166668,
            "unit": "ns",
            "range": "± 1228691.1782891515"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 4969.345509847005,
            "unit": "ns",
            "range": "± 67.8349958865051"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 506109.3720703125,
            "unit": "ns",
            "range": "± 6682.0075946816505"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 762693.853515625,
            "unit": "ns",
            "range": "± 4834.908911890616"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 2902729.1940104165,
            "unit": "ns",
            "range": "± 2337.245729067187"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 27451094.552083332,
            "unit": "ns",
            "range": "± 218096.1081186375"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 268678198.5,
            "unit": "ns",
            "range": "± 19384377.25612834"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "f134068d27edd5df27aab5d6fef6696b94530a81",
          "message": "test: add the System using the record ToString assertions need on older TFMs\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-07T20:49:58-05:00",
          "tree_id": "7e0f48cd2b0f96ab13f1330e310abdefb9ec2e85",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/f134068d27edd5df27aab5d6fef6696b94530a81"
        },
        "date": 1794103729094,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7281478.2734375,
            "unit": "ns",
            "range": "± 103953.28896531273"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6584467.919270833,
            "unit": "ns",
            "range": "± 6971.760324029103"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1264946.1549479167,
            "unit": "ns",
            "range": "± 89760.6119705505"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1996239.4244791667,
            "unit": "ns",
            "range": "± 17330.125785798766"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1405170.3274739583,
            "unit": "ns",
            "range": "± 2842.8705382417274"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5228335.419270833,
            "unit": "ns",
            "range": "± 15431.465223670795"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 9120094.40625,
            "unit": "ns",
            "range": "± 48758.811781667806"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5635982.682291667,
            "unit": "ns",
            "range": "± 137786.59032672594"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45458160.21212121,
            "unit": "ns",
            "range": "± 347231.03638349124"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 94414762.33333333,
            "unit": "ns",
            "range": "± 5016237.578508452"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 47397761.24242424,
            "unit": "ns",
            "range": "± 546223.2614953596"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1947782.3307291667,
            "unit": "ns",
            "range": "± 16890.664395084405"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3687050.9921875,
            "unit": "ns",
            "range": "± 899307.4668158465"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2723919.3489583335,
            "unit": "ns",
            "range": "± 82838.74579403996"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6443984.278645833,
            "unit": "ns",
            "range": "± 5269.832680560119"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 11976660.171875,
            "unit": "ns",
            "range": "± 447395.8034121989"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7067889.859375,
            "unit": "ns",
            "range": "± 235678.9357872802"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 50723428.666666664,
            "unit": "ns",
            "range": "± 2496538.2641192554"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 117955144.33333333,
            "unit": "ns",
            "range": "± 3187575.0078535145"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 47860629.09090909,
            "unit": "ns",
            "range": "± 699927.2868691733"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 7354.0339762369795,
            "unit": "ns",
            "range": "± 18.04787814404971"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 726437.6731770834,
            "unit": "ns",
            "range": "± 291.9069988090163"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1234177.84765625,
            "unit": "ns",
            "range": "± 8457.638922412492"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4986465.119791667,
            "unit": "ns",
            "range": "± 11767.762495952795"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 45850923.6060606,
            "unit": "ns",
            "range": "± 334227.5149788493"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 452766417.3333333,
            "unit": "ns",
            "range": "± 4648637.641925355"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "66bba69b569a98b48ff6487642277e91fc9ed7e1",
          "message": "docs: ICsvExtractorBuilder documents the post-materialization InvalidOperationException\n\nCloses #577\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-08T16:09:36-05:00",
          "tree_id": "88b3e4310d6f6a624d41dc94e7cce4f7d980bdb1",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/66bba69b569a98b48ff6487642277e91fc9ed7e1"
        },
        "date": 1794172393482,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6339292.557291667,
            "unit": "ns",
            "range": "± 54058.15204862831"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6190685.96875,
            "unit": "ns",
            "range": "± 229693.83317423743"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1302734.4127604167,
            "unit": "ns",
            "range": "± 72085.08157853698"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2219543.7473958335,
            "unit": "ns",
            "range": "± 16332.622676614537"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1647601.0013020833,
            "unit": "ns",
            "range": "± 140719.0240329722"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4747174.658854167,
            "unit": "ns",
            "range": "± 5689.790854046298"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6068018.291666667,
            "unit": "ns",
            "range": "± 211628.80221797188"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5528944.1875,
            "unit": "ns",
            "range": "± 36335.7295341227"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 39400423.102564104,
            "unit": "ns",
            "range": "± 64491.36622483824"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 55432743.03703704,
            "unit": "ns",
            "range": "± 4730783.498998988"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 39265343.589743584,
            "unit": "ns",
            "range": "± 183887.41038707815"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2459830.0338541665,
            "unit": "ns",
            "range": "± 278164.43623646366"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3678362.8072916665,
            "unit": "ns",
            "range": "± 185560.59472624597"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3146276.7161458335,
            "unit": "ns",
            "range": "± 40940.52580801109"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6022705.786458333,
            "unit": "ns",
            "range": "± 67308.95200322072"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 11261153.125,
            "unit": "ns",
            "range": "± 269230.3381172781"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 6912759.046875,
            "unit": "ns",
            "range": "± 183658.94813760364"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 40832482.30769231,
            "unit": "ns",
            "range": "± 695441.5300354554"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 107260173,
            "unit": "ns",
            "range": "± 11631613.191108402"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 50811121.333333336,
            "unit": "ns",
            "range": "± 1260118.8190073916"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 6097.795537312825,
            "unit": "ns",
            "range": "± 98.33284191980484"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 928986.2005208334,
            "unit": "ns",
            "range": "± 104633.7782503599"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1335525.3736979167,
            "unit": "ns",
            "range": "± 81984.2018726095"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4609582.2734375,
            "unit": "ns",
            "range": "± 9250.884099895518"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 41207697.51282051,
            "unit": "ns",
            "range": "± 446753.6537776802"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 386853475.6666667,
            "unit": "ns",
            "range": "± 2536826.2968491423"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "23a9bf697f62727aaf8c9d09b09300fdfb580c0f",
          "message": "style: remove unused System.Linq using from CsvSchemaBuilder (RedundantUsingDirective)\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-08T17:16:39-05:00",
          "tree_id": "c6a6cbebc810cb50e94d6c0028c1e4608e9ad713",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/23a9bf697f62727aaf8c9d09b09300fdfb580c0f"
        },
        "date": 1794176759109,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7955707.114583333,
            "unit": "ns",
            "range": "± 56157.72203986832"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 7533242.875,
            "unit": "ns",
            "range": "± 62278.55722223621"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 2019322.2291666667,
            "unit": "ns",
            "range": "± 32172.78512217048"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2756691.9088541665,
            "unit": "ns",
            "range": "± 255939.7575219681"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 2469015.2447916665,
            "unit": "ns",
            "range": "± 27802.366519225594"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 6226673.5,
            "unit": "ns",
            "range": "± 56233.734186026624"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8437583.307291666,
            "unit": "ns",
            "range": "± 348271.6303483036"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 6716561.403645833,
            "unit": "ns",
            "range": "± 59921.077117259825"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 48588379.78787879,
            "unit": "ns",
            "range": "± 102340.99530500655"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 68336971.16666667,
            "unit": "ns",
            "range": "± 7682721.133904873"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 52287457.166666664,
            "unit": "ns",
            "range": "± 94340.37865486628"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2341055.8255208335,
            "unit": "ns",
            "range": "± 64664.94011757126"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3627508.28125,
            "unit": "ns",
            "range": "± 109802.23096467747"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3126177.4739583335,
            "unit": "ns",
            "range": "± 189034.25348162948"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 7417209.151041667,
            "unit": "ns",
            "range": "± 99753.09275778738"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 12560478.09375,
            "unit": "ns",
            "range": "± 759849.1823037397"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7808973.520833333,
            "unit": "ns",
            "range": "± 75675.70975441561"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 54020808.666666664,
            "unit": "ns",
            "range": "± 1780350.610694796"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 143979957.33333334,
            "unit": "ns",
            "range": "± 6416062.820736276"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 55323608,
            "unit": "ns",
            "range": "± 243213.30716009354"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 8445.59693400065,
            "unit": "ns",
            "range": "± 48.53052328171015"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 850388.314453125,
            "unit": "ns",
            "range": "± 67716.35464967742"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1777332.29296875,
            "unit": "ns",
            "range": "± 12350.154960828337"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 6203558.606770833,
            "unit": "ns",
            "range": "± 44185.2251757329"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 47723827.75757576,
            "unit": "ns",
            "range": "± 176869.3446882477"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 473317010.6666667,
            "unit": "ns",
            "range": "± 4016329.1613350534"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "322727fba2ace93a5e260f269cc6c76d380506c4",
          "message": "fix: annotate TRecord on ResumeFromCheckpointAsync for trimming (IL2091)\n\nCsvExtractor<TRecord> requires DynamicallyAccessedMembers(PublicProperties)\non TRecord; the extension method's own TRecord did not carry it, so\nInspectCode reported IL2091 at the generic constraint.\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-08T17:53:22-05:00",
          "tree_id": "e107bb0c2e755d114ca2ec56df19f233c94b3e63",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/322727fba2ace93a5e260f269cc6c76d380506c4"
        },
        "date": 1794178629742,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6299705.15625,
            "unit": "ns",
            "range": "± 19675.847517115613"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6431685.510416667,
            "unit": "ns",
            "range": "± 45348.93313142917"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1268301.4791666667,
            "unit": "ns",
            "range": "± 53706.52397606334"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2050047.5703125,
            "unit": "ns",
            "range": "± 175769.04902432056"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 2738168.4427083335,
            "unit": "ns",
            "range": "± 1249276.518423589"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4655979.934895833,
            "unit": "ns",
            "range": "± 7976.263154873454"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6033981.981770833,
            "unit": "ns",
            "range": "± 144705.87073217102"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5429533.348958333,
            "unit": "ns",
            "range": "± 16247.714576819964"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 38398547.833333336,
            "unit": "ns",
            "range": "± 25837.471440538087"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 58279940.74074074,
            "unit": "ns",
            "range": "± 3595680.9934184323"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 40449620.179487176,
            "unit": "ns",
            "range": "± 677765.1271970394"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2214398.15625,
            "unit": "ns",
            "range": "± 50490.805001501474"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3576293.2239583335,
            "unit": "ns",
            "range": "± 292141.0867745364"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3081567.9505208335,
            "unit": "ns",
            "range": "± 82974.37903423909"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6209296.2265625,
            "unit": "ns",
            "range": "± 2669.2060884309944"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 10909778.239583334,
            "unit": "ns",
            "range": "± 578847.778735833"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7004560.619791667,
            "unit": "ns",
            "range": "± 319195.4533905466"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 43209113.94444445,
            "unit": "ns",
            "range": "± 678888.7666140007"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 101234932.5,
            "unit": "ns",
            "range": "± 8883519.137896042"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 53959257.166666664,
            "unit": "ns",
            "range": "± 38664.01248038456"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 7295.742655436198,
            "unit": "ns",
            "range": "± 42.185696991834064"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 895487.5234375,
            "unit": "ns",
            "range": "± 56385.09577680059"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1648434.7630208333,
            "unit": "ns",
            "range": "± 452451.94498071575"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4578089.828125,
            "unit": "ns",
            "range": "± 13982.11760873595"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 39033544.05128205,
            "unit": "ns",
            "range": "± 30832.979657185024"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 389537338,
            "unit": "ns",
            "range": "± 3156610.0368027724"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "a4668b1e9073f405703e7c7643ac1625bd19b826",
          "message": "docs: the loader does not emit the discriminator value\n\nCloses #573\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-08T20:03:02-05:00",
          "tree_id": "fc043fbbe45b0cc89443fc16dbd60fa20d838b97",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/a4668b1e9073f405703e7c7643ac1625bd19b826"
        },
        "date": 1794186663092,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6619017.916666667,
            "unit": "ns",
            "range": "± 15916.27378636256"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6553988.302083333,
            "unit": "ns",
            "range": "± 26344.695718243485"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1288611.1822916667,
            "unit": "ns",
            "range": "± 83099.35621461424"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2331550.40625,
            "unit": "ns",
            "range": "± 9418.015367597063"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1603359.0911458333,
            "unit": "ns",
            "range": "± 85245.19335153325"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5139451.661458333,
            "unit": "ns",
            "range": "± 28679.701285064973"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8650119.864583334,
            "unit": "ns",
            "range": "± 65353.46768013493"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5623988.825520833,
            "unit": "ns",
            "range": "± 104360.29376170595"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 44478591.75,
            "unit": "ns",
            "range": "± 197635.90519196785"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 80917218.5,
            "unit": "ns",
            "range": "± 6488172.920675223"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 46606063.121212125,
            "unit": "ns",
            "range": "± 1032850.6055671668"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2463551.0104166665,
            "unit": "ns",
            "range": "± 180500.30426863526"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3385033.9583333335,
            "unit": "ns",
            "range": "± 46360.50360487578"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2930532.203125,
            "unit": "ns",
            "range": "± 48388.629470834094"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6743255.703125,
            "unit": "ns",
            "range": "± 5479.69444781313"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 10833086.380208334,
            "unit": "ns",
            "range": "± 139064.58734500353"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7178659.078125,
            "unit": "ns",
            "range": "± 49011.03484517264"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 51275701.5,
            "unit": "ns",
            "range": "± 943906.902322337"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 102629946,
            "unit": "ns",
            "range": "± 5208879.733093192"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 70551820.16666667,
            "unit": "ns",
            "range": "± 30837403.098913714"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 7805.7210032145185,
            "unit": "ns",
            "range": "± 191.42543376838702"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 733391.7431640625,
            "unit": "ns",
            "range": "± 3188.478914882812"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1224953.7506510417,
            "unit": "ns",
            "range": "± 3168.857240796526"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5156259.619791667,
            "unit": "ns",
            "range": "± 6369.399687608991"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 44023998.77777778,
            "unit": "ns",
            "range": "± 407728.51627536654"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 462184931.6666667,
            "unit": "ns",
            "range": "± 2992117.739221058"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "3fadb70ac7b70fff517b549e1c469dd8abb8f75e",
          "message": "docs: options constructors document the ArgumentException from ValidateOptions\n\nCloses #574\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-08T20:48:08-05:00",
          "tree_id": "7c2583039164c671c58d6f85e117d51ac5b1c7e7",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/3fadb70ac7b70fff517b549e1c469dd8abb8f75e"
        },
        "date": 1794189114487,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5307063.674479167,
            "unit": "ns",
            "range": "± 18351.52854659803"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5194011.677083333,
            "unit": "ns",
            "range": "± 23358.859338858336"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 955027.9153645834,
            "unit": "ns",
            "range": "± 7944.360684974451"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1474455.3151041667,
            "unit": "ns",
            "range": "± 42718.58590854348"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1260634.6302083333,
            "unit": "ns",
            "range": "± 8615.863802636817"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4003743.5911458335,
            "unit": "ns",
            "range": "± 4802.9177522772525"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 7146441.734375,
            "unit": "ns",
            "range": "± 60948.19109944272"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4628014.072916667,
            "unit": "ns",
            "range": "± 43976.9945159251"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 35330781.288888894,
            "unit": "ns",
            "range": "± 83440.40636913081"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 66094921.00000001,
            "unit": "ns",
            "range": "± 2882666.6321181594"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 36951927.47619048,
            "unit": "ns",
            "range": "± 616971.5471666858"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1924111.7265625,
            "unit": "ns",
            "range": "± 230648.50056857616"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 4718388.872395833,
            "unit": "ns",
            "range": "± 3352540.06805844"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3061294.4817708335,
            "unit": "ns",
            "range": "± 488589.6135975419"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5319704.325520833,
            "unit": "ns",
            "range": "± 3141.469699025186"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 11350644.505208334,
            "unit": "ns",
            "range": "± 1767879.9306118388"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 8545881.864583334,
            "unit": "ns",
            "range": "± 453805.7345979585"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 36204310.974358976,
            "unit": "ns",
            "range": "± 275624.740895502"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 125327945.33333333,
            "unit": "ns",
            "range": "± 91561314.84437813"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 51197966.5,
            "unit": "ns",
            "range": "± 11514730.724631341"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 6446.976061503093,
            "unit": "ns",
            "range": "± 231.30570064722122"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 577652.2037760416,
            "unit": "ns",
            "range": "± 1356.7884686196123"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 954861.2252604166,
            "unit": "ns",
            "range": "± 3144.836519686071"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4137317.2708333335,
            "unit": "ns",
            "range": "± 96580.40659409398"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 36526860.26190477,
            "unit": "ns",
            "range": "± 1946008.7067339127"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 343563054,
            "unit": "ns",
            "range": "± 5073618.29651453"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "cdb47a708f0a7acba6d774f89864897cb7cd4c8d",
          "message": "fix: CsvLoaderBuilder rejects configuration after RunAsync, like CsvExtractorBuilder\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-08T21:05:21-05:00",
          "tree_id": "7c18444d7edafb7f7d7aeefb2cbf7a1971f10e72",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/cdb47a708f0a7acba6d774f89864897cb7cd4c8d"
        },
        "date": 1794190124647,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5162583.75,
            "unit": "ns",
            "range": "± 33772.34588625564"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5140695.34375,
            "unit": "ns",
            "range": "± 148407.9688428869"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 943585.7526041666,
            "unit": "ns",
            "range": "± 2514.898444306312"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1528048.1015625,
            "unit": "ns",
            "range": "± 163467.00183440142"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1376565.1028645833,
            "unit": "ns",
            "range": "± 18680.993109964995"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3944081.96875,
            "unit": "ns",
            "range": "± 8918.268570275563"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6764514.151041667,
            "unit": "ns",
            "range": "± 16098.479938433484"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4434464.78125,
            "unit": "ns",
            "range": "± 236296.74064873185"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 34293093.44444445,
            "unit": "ns",
            "range": "± 258067.22630577913"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 63714869.55555556,
            "unit": "ns",
            "range": "± 184647.13692287367"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 35575228.97619048,
            "unit": "ns",
            "range": "± 414913.49973571586"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2311045.8932291665,
            "unit": "ns",
            "range": "± 318299.9027529315"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2839523.5286458335,
            "unit": "ns",
            "range": "± 297997.03401770414"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3729824.1354166665,
            "unit": "ns",
            "range": "± 1263072.0081946084"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5172055.401041667,
            "unit": "ns",
            "range": "± 4657.0635930894205"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9477823.479166666,
            "unit": "ns",
            "range": "± 1274788.5265074654"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 5920749.171875,
            "unit": "ns",
            "range": "± 214976.34960079627"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 39568820.21428571,
            "unit": "ns",
            "range": "± 379862.2407320389"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 78952874.16666667,
            "unit": "ns",
            "range": "± 3019190.185253752"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 46227616.44444445,
            "unit": "ns",
            "range": "± 785675.336778659"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 5611.878911336263,
            "unit": "ns",
            "range": "± 93.17862156296887"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 572091.0764973959,
            "unit": "ns",
            "range": "± 100.30144279281527"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 971531.9661458334,
            "unit": "ns",
            "range": "± 33307.230168766015"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4007634.1614583335,
            "unit": "ns",
            "range": "± 12292.679828573515"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 34110602.333333336,
            "unit": "ns",
            "range": "± 59597.91494350749"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 345527330.3333333,
            "unit": "ns",
            "range": "± 20678317.35561011"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "16383448d9680eb219196643a5595f48e74bcac5",
          "message": "style: mark CsvSchemaBuilder.cs namespace as intentionally flat (CheckNamespace)\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-09T08:25:58-05:00",
          "tree_id": "2e66a6a5727acd6d5acee661a91fd24dc3600eab",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/16383448d9680eb219196643a5595f48e74bcac5"
        },
        "date": 1794230990351,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7005992.908854167,
            "unit": "ns",
            "range": "± 38917.08115629521"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 7138221.5546875,
            "unit": "ns",
            "range": "± 101966.49711613619"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1213859.38671875,
            "unit": "ns",
            "range": "± 4078.242304841742"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2718210.6953125,
            "unit": "ns",
            "range": "± 1018961.5593008636"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 2497013.3828125,
            "unit": "ns",
            "range": "± 923489.4332145265"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5319730.421875,
            "unit": "ns",
            "range": "± 27735.73626360565"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 9631792.671875,
            "unit": "ns",
            "range": "± 54498.490759570996"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5686015.276041667,
            "unit": "ns",
            "range": "± 129782.63034354497"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 46350403.45454546,
            "unit": "ns",
            "range": "± 524535.3264893431"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 83263209.72222222,
            "unit": "ns",
            "range": "± 1162432.446426959"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 47395622.96969697,
            "unit": "ns",
            "range": "± 234881.0296996053"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2245854.6380208335,
            "unit": "ns",
            "range": "± 57514.120848205406"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3143915.9088541665,
            "unit": "ns",
            "range": "± 119585.76296319526"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2883773.0833333335,
            "unit": "ns",
            "range": "± 158981.30287629645"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6776255.971354167,
            "unit": "ns",
            "range": "± 23632.83011822346"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 11697264.786458334,
            "unit": "ns",
            "range": "± 294218.94115331036"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7481039.5,
            "unit": "ns",
            "range": "± 271232.67843913165"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 53991371.166666664,
            "unit": "ns",
            "range": "± 1969280.229797256"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 112315232.33333333,
            "unit": "ns",
            "range": "± 5703163.447851581"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 53425314.333333336,
            "unit": "ns",
            "range": "± 962256.5436930441"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 8387.511276245117,
            "unit": "ns",
            "range": "± 91.28038188513142"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 747820.7760416666,
            "unit": "ns",
            "range": "± 2383.747166780516"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1242124.9973958333,
            "unit": "ns",
            "range": "± 1830.8770990259618"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5459013.125,
            "unit": "ns",
            "range": "± 142848.1013033097"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 46047967.90909091,
            "unit": "ns",
            "range": "± 245801.45389477775"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 459277614.3333333,
            "unit": "ns",
            "range": "± 1487056.5458335245"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "29eb3159bdb96c54e49b42f90acee9609c5fd100",
          "message": "test: remove five unused using directives (InspectCode RedundantUsingDirective)\n\nThe test-quality and mutation-survivor PRs left these behind. Removing them\nbuilds on every target framework of the test and benchmark projects, so they\nare not the single-slice false positive InspectCode sometimes reports.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-09T09:56:06-05:00",
          "tree_id": "25c70dfed4e382147fad13d3f45f62b9ad7ce1ff",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/29eb3159bdb96c54e49b42f90acee9609c5fd100"
        },
        "date": 1794236393881,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5451312.268229167,
            "unit": "ns",
            "range": "± 84485.94383159906"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5333763.736979167,
            "unit": "ns",
            "range": "± 93548.36265518605"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1067919.8763020833,
            "unit": "ns",
            "range": "± 61392.25010147211"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1486194.80078125,
            "unit": "ns",
            "range": "± 165290.91834060205"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1415331.0169270833,
            "unit": "ns",
            "range": "± 129453.75832902899"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4063451.3984375,
            "unit": "ns",
            "range": "± 10763.111473421355"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6931039.348958333,
            "unit": "ns",
            "range": "± 29954.70005648154"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4381144.973958333,
            "unit": "ns",
            "range": "± 58734.992509432996"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 35814716.261904754,
            "unit": "ns",
            "range": "± 110707.96576423218"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 63221436.75,
            "unit": "ns",
            "range": "± 428604.04827013344"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 36029721.266666666,
            "unit": "ns",
            "range": "± 374437.53912050324"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1661493.9231770833,
            "unit": "ns",
            "range": "± 46386.80497948915"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3095880.828125,
            "unit": "ns",
            "range": "± 899243.109289389"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2185913.4583333335,
            "unit": "ns",
            "range": "± 67092.69532825742"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5312906.1796875,
            "unit": "ns",
            "range": "± 79316.26899833568"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8649510.161458334,
            "unit": "ns",
            "range": "± 280609.80352273764"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 5730376.309895833,
            "unit": "ns",
            "range": "± 113862.67686001166"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 37744670.428571425,
            "unit": "ns",
            "range": "± 36330.50374979923"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 81389734.33333333,
            "unit": "ns",
            "range": "± 3449482.6639155014"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 45535517.333333336,
            "unit": "ns",
            "range": "± 4751678.665060572"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 6254.542655944824,
            "unit": "ns",
            "range": "± 162.1419971188102"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 573320.8014322916,
            "unit": "ns",
            "range": "± 1057.4235855073298"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 976729.232421875,
            "unit": "ns",
            "range": "± 7180.99378441134"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4091115.3723958335,
            "unit": "ns",
            "range": "± 24450.243419378592"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 35252951.800000004,
            "unit": "ns",
            "range": "± 112007.65800559438"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 341063886,
            "unit": "ns",
            "range": "± 835156.7836616068"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "544a0d995d3fef3262e7d410cbffe6e367187ef8",
          "message": "test: assert Quote, Escape, Comment and NewLine change parsing/output\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-09T19:24:18-05:00",
          "tree_id": "2b05a740641e32cf9f7de5f522c2884c6a116622",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/544a0d995d3fef3262e7d410cbffe6e367187ef8"
        },
        "date": 1794270465129,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 3455246.2330729165,
            "unit": "ns",
            "range": "± 6710.919660202265"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 3754216.2135416665,
            "unit": "ns",
            "range": "± 166921.58112038078"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 892883.9765625,
            "unit": "ns",
            "range": "± 127050.68892966189"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1184217.0885416667,
            "unit": "ns",
            "range": "± 3765.3301575044397"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1050838.42578125,
            "unit": "ns",
            "range": "± 15916.63654665546"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 2630211.4973958335,
            "unit": "ns",
            "range": "± 19000.553331058232"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 3943979.1197916665,
            "unit": "ns",
            "range": "± 38658.03221646839"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 2926153.8294270835,
            "unit": "ns",
            "range": "± 38095.34548310765"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 21765896.03125,
            "unit": "ns",
            "range": "± 157195.5042944664"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 41460372.44444445,
            "unit": "ns",
            "range": "± 928410.3586057014"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 23011828.90625,
            "unit": "ns",
            "range": "± 223030.9501183115"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1323113.1145833333,
            "unit": "ns",
            "range": "± 129905.77228675454"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2539598.0390625,
            "unit": "ns",
            "range": "± 164927.9836180573"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 1889120.3958333333,
            "unit": "ns",
            "range": "± 157715.63367426064"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 3463627.1354166665,
            "unit": "ns",
            "range": "± 26602.36338600901"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 5826899.5390625,
            "unit": "ns",
            "range": "± 222434.80982209207"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 4257168.901041667,
            "unit": "ns",
            "range": "± 76450.48289860417"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 22414787.208333332,
            "unit": "ns",
            "range": "± 292073.60377111286"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 52210810.333333336,
            "unit": "ns",
            "range": "± 4759513.864475565"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 31831697.166666668,
            "unit": "ns",
            "range": "± 1932918.727224879"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 3946.407628377279,
            "unit": "ns",
            "range": "± 29.926047964330312"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 457656.623046875,
            "unit": "ns",
            "range": "± 7622.240071371833"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 778334.6966145834,
            "unit": "ns",
            "range": "± 25451.562134152173"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 2938222.0872395835,
            "unit": "ns",
            "range": "± 11017.31147356722"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 21760553.833333332,
            "unit": "ns",
            "range": "± 87177.14964356709"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 218804753.55555555,
            "unit": "ns",
            "range": "± 927830.8387090735"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "e9870fd4d32b5bbe73f81bcd6fe43906d35aead6",
          "message": "docs: LeaveOpen applies when the run completes, not on stage disposal (#638)\n\n* test: assert reader liveness directly instead of through a closure (AccessToDisposedClosure)\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* test: map DerivedRecord.Id in the inherited-property test (UnusedMember.Local)\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* style: mark CsvSchema.cs namespace as intentionally flat (CheckNamespace)\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* fix: reset CSV per-run counters at the start of every extract/load run\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* fix: CsvExtractorBuilder disposes its owned reader when materialization throws\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* fix: CsvLoaderBuilder validates before truncating and disposes its writer on failure\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* fix: format CsvValidator threshold messages with the invariant culture\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* chore: fix ETL-Csv.slnx solution items (aot-smoke.yaml, missing tracked files)\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* chore(scripts): StrictMode and ErrorActionPreference=Stop in the three gh-mutating setup scripts\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* test: assert Quote, Escape, Comment and NewLine change parsing/output\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* test: extractor keeps a quoted embedded line break and reports the raw line number\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* test: drop the unused DerivedRecord.Id instead of mapping it\n\nMapping Id made InspectCode report its never-used setter instead\n(UnusedAutoPropertyAccessor.Local, alert 1104 on the PR head). The test only\nneeds a derived type with an inherited property.\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* docs: LeaveOpen applies when the run completes, not on stage disposal\n\nCloses #575\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* ci(differential): run the macOS leg on macos-latest\n\nGitHub no longer offers the macos-14 image: the scheduled run on\n2026-11-09 cancelled the macos-arm64 job with \"The configuration\n'macos-14-arm64-us-default' is not supported\", which also skipped the\nmanifest diff. macos-latest is Apple Silicon, as macos-14 was; AuditTrail\nmade the same change on 2026-11-07.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* test: drive the replayed-mutation test with SkipRecordCount(-1)\n\nSince #656 the builder validates InitialRecordIndex eagerly, so\nInitialRecordIndex(0) throws at the call and never reaches the replay\nthis test is about. A negative SkipRecordCount is still only rejected by\nthe extractor's own setter when the mutation is replayed.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* ci: re-trigger checks after the stack was created\n\nThe pull_request and pull_request_target runs fired when the PRs were added to the\nGitHub stack (17:55Z) never started Stage 3 or the Protected Files Guard, and\nneither run can be retried. This commit changes no files.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* fix: build validator messages with string.Format(InvariantCulture)\n\nInspectCode (S6618) flags FormattableString.Invariant and suggests string.Create,\nbut string.Create(IFormatProvider, ...) exists only on .NET 6+ and this library\nalso targets net462/netstandard2.0. string.Format(CultureInfo.InvariantCulture, ...)\nis available on every TFM and keeps the messages culture-invariant.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* test: restore using System.Linq in CsvSchemaBuilderTests (main does not compile)\n\nThe native-stack squash of #616 (75b3308) dropped the using, although #616's own\nhead still had it; LoadToStringAsync calls records.ToAsyncEnumerable(), so the test\nproject fails with CS1061 on main (pr.yaml push run at 544a0d9: Stage 1 and\nInspectCode both fail to build).\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* docs: obsolete SkipRecordCount/MaxRecordCount setters name the non-obsolete replacement (#639)\n\nCloses #576\n\nCo-authored-by: Claude Fable 5.1 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-10T09:09:20-05:00",
          "tree_id": "d49aef030b7621b30c6f7b9d82ec94ca81fc5ec6",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/e9870fd4d32b5bbe73f81bcd6fe43906d35aead6"
        },
        "date": 1794319978636,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 3985964.8671875,
            "unit": "ns",
            "range": "± 123035.06343588176"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 3985422.0494791665,
            "unit": "ns",
            "range": "± 91896.63521397844"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 967207.1263020834,
            "unit": "ns",
            "range": "± 97612.29154989128"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1048456.1953125,
            "unit": "ns",
            "range": "± 36761.95262673963"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1069844.7473958333,
            "unit": "ns",
            "range": "± 198807.78247796133"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 2843601.2473958335,
            "unit": "ns",
            "range": "± 5927.176872632004"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4393490.625,
            "unit": "ns",
            "range": "± 59610.95233899678"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 3258423.203125,
            "unit": "ns",
            "range": "± 101863.66557756242"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 26172278.104166668,
            "unit": "ns",
            "range": "± 128502.95934716384"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 44639700.11111111,
            "unit": "ns",
            "range": "± 1062689.4369039098"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 30564410.1875,
            "unit": "ns",
            "range": "± 823182.4752191205"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1248789.4114583333,
            "unit": "ns",
            "range": "± 97533.55110593617"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2791127.5885416665,
            "unit": "ns",
            "range": "± 43670.584432162424"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 1952789.30078125,
            "unit": "ns",
            "range": "± 209621.20860957855"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 3684147.6979166665,
            "unit": "ns",
            "range": "± 81589.9911045019"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 6801337.989583333,
            "unit": "ns",
            "range": "± 699686.0332307526"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 4407421.3125,
            "unit": "ns",
            "range": "± 63670.37003377852"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 24728680.59375,
            "unit": "ns",
            "range": "± 158016.055620152"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 53340762.11111111,
            "unit": "ns",
            "range": "± 2198355.610977172"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 30987539.625,
            "unit": "ns",
            "range": "± 929352.1164078926"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 4401.396100362142,
            "unit": "ns",
            "range": "± 226.22728990174576"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 469861.2135416667,
            "unit": "ns",
            "range": "± 20945.679626143337"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 703936.4348958334,
            "unit": "ns",
            "range": "± 5239.232233787359"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 2734408.26953125,
            "unit": "ns",
            "range": "± 50180.006078373226"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 23968333.291666668,
            "unit": "ns",
            "range": "± 882793.2064651505"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 220645838.44444445,
            "unit": "ns",
            "range": "± 1908486.0077194902"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "49699333+dependabot[bot]@users.noreply.github.com",
            "name": "dependabot[bot]",
            "username": "dependabot[bot]"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "083ebb3e839781075dad8af1c84e3d859e8a60c2",
          "message": "Bump the dotnet-dependencies group with 8 updates (#689)\n\nBumps dotnet-reportgenerator-globaltool from 5.5.12 to 5.6.0\nBumps dotnet-stryker from 5.0.0 to 5.1.0\nBumps jetbrains.resharper.globaltools from 2026.2.4.1 to 2026.3.0\nBumps Meziantou.Analyzer from 3.0.321 to 3.0.339\nBumps Microsoft.Bcl.AsyncInterfaces from 10.0.14 to 11.0.0\nBumps Microsoft.Extensions.Logging.Abstractions from 10.0.14 to 11.0.0\nBumps Microsoft.SourceLink.GitHub from 10.0.403 to 11.0.100\nBumps SonarAnalyzer.CSharp from 10.35.0.4138 to 10.36.0.15337\n\n---\nupdated-dependencies:\n- dependency-name: dotnet-reportgenerator-globaltool\n  dependency-version: 5.6.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: dotnet-stryker\n  dependency-version: 5.1.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: jetbrains.resharper.globaltools\n  dependency-version: 2026.3.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: Meziantou.Analyzer\n  dependency-version: 3.0.339\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.Bcl.AsyncInterfaces\n  dependency-version: 11.0.0\n  dependency-type: direct:production\n  update-type: version-update:semver-major\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.Extensions.Logging.Abstractions\n  dependency-version: 11.0.0\n  dependency-type: direct:production\n  update-type: version-update:semver-major\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.SourceLink.GitHub\n  dependency-version: 11.0.100\n  dependency-type: direct:production\n  update-type: version-update:semver-major\n  dependency-group: dotnet-dependencies\n- dependency-name: SonarAnalyzer.CSharp\n  dependency-version: 10.36.0.15337\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n...\n\nSigned-off-by: dependabot[bot] <support@github.com>\nCo-authored-by: dependabot[bot] <49699333+dependabot[bot]@users.noreply.github.com>\nCo-authored-by: Chris Wolfgang <210299580+Chris-Wolfgang@users.noreply.github.com>",
          "timestamp": "2026-11-13T18:07:05-05:00",
          "tree_id": "3ab247713471a6decfd3250c395b5929c14232a4",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/083ebb3e839781075dad8af1c84e3d859e8a60c2"
        },
        "date": 1794611434113,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5222636.947916667,
            "unit": "ns",
            "range": "± 12833.314863408525"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5204452.682291667,
            "unit": "ns",
            "range": "± 118987.17566308117"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1140396.2174479167,
            "unit": "ns",
            "range": "± 145770.99445636422"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1425491.3802083333,
            "unit": "ns",
            "range": "± 64350.69476940221"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1454458.8528645833,
            "unit": "ns",
            "range": "± 134015.8573028159"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4044160.9010416665,
            "unit": "ns",
            "range": "± 23202.063873833562"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6801435,
            "unit": "ns",
            "range": "± 29304.623320553597"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4440756.684895833,
            "unit": "ns",
            "range": "± 103297.6466328843"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 36343767.28571429,
            "unit": "ns",
            "range": "± 224270.104780395"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 62693811.583333336,
            "unit": "ns",
            "range": "± 228470.79973886753"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 35188406.11111111,
            "unit": "ns",
            "range": "± 221083.79688752847"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2303685.03125,
            "unit": "ns",
            "range": "± 328238.1579883751"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2736573.4973958335,
            "unit": "ns",
            "range": "± 210872.00598730895"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2977036.4036458335,
            "unit": "ns",
            "range": "± 893490.3245803544"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5247805.0859375,
            "unit": "ns",
            "range": "± 57045.62830059777"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8522985.166666666,
            "unit": "ns",
            "range": "± 261721.18353425627"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 5862394.7734375,
            "unit": "ns",
            "range": "± 114655.28217465279"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 37046516.26190476,
            "unit": "ns",
            "range": "± 70000.5450027041"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 78484439,
            "unit": "ns",
            "range": "± 5489192.5445202775"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 46858692.111111104,
            "unit": "ns",
            "range": "± 802574.6406569238"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 6153.515764872233,
            "unit": "ns",
            "range": "± 125.06208777336657"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 579754.4996744791,
            "unit": "ns",
            "range": "± 2734.2531044288917"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 957280.1477864584,
            "unit": "ns",
            "range": "± 1582.8330940295139"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4011733.0598958335,
            "unit": "ns",
            "range": "± 11313.00694558698"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 35245545.822222225,
            "unit": "ns",
            "range": "± 950686.3397205599"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 357244728.3333333,
            "unit": "ns",
            "range": "± 7079577.541411234"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "0bb529f8dcb599a51cdf824c52118c3c7424c2a4",
          "message": "fix: copy ColumnMaps into a private immutable list when assigned (#723)\n\nCo-authored-by: Claude Sonnet 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-17T22:11:33-05:00",
          "tree_id": "1c0e7cc89e511f62f80c363271ec6621ff546171",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/0bb529f8dcb599a51cdf824c52118c3c7424c2a4"
        },
        "date": 1794971742236,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5243744.9375,
            "unit": "ns",
            "range": "± 41603.64862504195"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5277247.833333333,
            "unit": "ns",
            "range": "± 71143.3513141003"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1087696.3541666667,
            "unit": "ns",
            "range": "± 147257.272991611"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1328308.2747395833,
            "unit": "ns",
            "range": "± 33670.52312074713"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1347517.7408854167,
            "unit": "ns",
            "range": "± 37427.85083617221"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3960126.8697916665,
            "unit": "ns",
            "range": "± 21338.470468372045"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6796663.8984375,
            "unit": "ns",
            "range": "± 9690.686494102973"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4329429.434895833,
            "unit": "ns",
            "range": "± 67702.1936521881"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 33533441.51111111,
            "unit": "ns",
            "range": "± 189633.51219587892"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 62205364.40740741,
            "unit": "ns",
            "range": "± 153751.47999923368"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 35379871.9047619,
            "unit": "ns",
            "range": "± 362958.0726526054"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2319907.6197916665,
            "unit": "ns",
            "range": "± 342986.98992033873"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 7636182.1875,
            "unit": "ns",
            "range": "± 2529388.193077835"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3434147.7643229165,
            "unit": "ns",
            "range": "± 647532.4550879509"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5280633.638020833,
            "unit": "ns",
            "range": "± 16360.16801351876"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 15612498.96875,
            "unit": "ns",
            "range": "± 2913695.4154962907"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 8039225.46875,
            "unit": "ns",
            "range": "± 1441383.9603143148"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 35022018.55555556,
            "unit": "ns",
            "range": "± 107788.3651051735"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 80339109.83333333,
            "unit": "ns",
            "range": "± 13606191.168316599"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 48399037.333333336,
            "unit": "ns",
            "range": "± 1309211.4394876533"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 5558.222503662109,
            "unit": "ns",
            "range": "± 48.63577253560239"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 575927.7552083334,
            "unit": "ns",
            "range": "± 697.5096663556089"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 953308.3411458334,
            "unit": "ns",
            "range": "± 2793.8376745696114"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3910728.3541666665,
            "unit": "ns",
            "range": "± 12567.605681389217"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 33768059.800000004,
            "unit": "ns",
            "range": "± 36817.23270613709"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 338591924,
            "unit": "ns",
            "range": "± 2330307.2531005433"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "821b90236323357730e65be6335460625e695f25",
          "message": "chore: update Etl.Abstractions/TestKit to 0.28.0 (#730)\n\nCo-authored-by: Claude Sonnet 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-19T20:24:40-05:00",
          "tree_id": "f53f020981792b831874c3087f2c2f7850f46cd2",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/821b90236323357730e65be6335460625e695f25"
        },
        "date": 1795138124884,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 4559424.6796875,
            "unit": "ns",
            "range": "± 162088.30661588578"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 4568260.966145833,
            "unit": "ns",
            "range": "± 15091.69496676059"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1078178.5286458333,
            "unit": "ns",
            "range": "± 146533.9384677872"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1474159.4778645833,
            "unit": "ns",
            "range": "± 178728.7372002761"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1245640.7330729167,
            "unit": "ns",
            "range": "± 38639.015842600915"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3492854.59375,
            "unit": "ns",
            "range": "± 7347.683336823121"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4854889.455729167,
            "unit": "ns",
            "range": "± 102873.6437150555"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4702692.330729167,
            "unit": "ns",
            "range": "± 235960.30866339468"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 29339402.1875,
            "unit": "ns",
            "range": "± 1109537.7588490623"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 40857081.63888889,
            "unit": "ns",
            "range": "± 2493381.831474322"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 32244076.645833332,
            "unit": "ns",
            "range": "± 3023204.6896003108"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1515679.9401041667,
            "unit": "ns",
            "range": "± 77009.31179187454"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3572028.640625,
            "unit": "ns",
            "range": "± 1154883.0591823985"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2910055.3828125,
            "unit": "ns",
            "range": "± 643260.7896115453"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4641730.494791667,
            "unit": "ns",
            "range": "± 278749.83467452414"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8181780.0625,
            "unit": "ns",
            "range": "± 179308.75243075608"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 6091763.333333333,
            "unit": "ns",
            "range": "± 101873.88621608535"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 35958223.38095238,
            "unit": "ns",
            "range": "± 2074515.725475847"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 67416196.88888888,
            "unit": "ns",
            "range": "± 1372747.9278625487"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 42051505.11111111,
            "unit": "ns",
            "range": "± 2406535.103123931"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 5890.818656921387,
            "unit": "ns",
            "range": "± 349.00786814909327"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 615090.3603515625,
            "unit": "ns",
            "range": "± 10616.428398452665"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1138973.390625,
            "unit": "ns",
            "range": "± 74476.10470174922"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3765545.8828125,
            "unit": "ns",
            "range": "± 40637.6081666395"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 30942683.066666666,
            "unit": "ns",
            "range": "± 597828.4473002629"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 286267119.1666667,
            "unit": "ns",
            "range": "± 478896.75113231177"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "146fa3ec1c793edd2e559c3bf96442a7dbecb635",
          "message": "docs: cite ETL-Abstractions ADR-0015 for the AssemblyVersion policy (#732)\n\nThe csproj comment named ADR-0011, which records the TestKit package split.\nThe policy is ADR-0015 (Chris-Wolfgang/ETL-Abstractions#989). ADR-0004 here\nnow links it by number too.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-20T20:14:42-05:00",
          "tree_id": "c18e1a582716d6da617e3a79c8437a7181b1d535",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/146fa3ec1c793edd2e559c3bf96442a7dbecb635"
        },
        "date": 1795223928074,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 3883660.8020833335,
            "unit": "ns",
            "range": "± 30797.21556472865"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 3798904.4609375,
            "unit": "ns",
            "range": "± 10897.420837361251"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1022367.6002604166,
            "unit": "ns",
            "range": "± 124322.32455427822"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1303702.9361979167,
            "unit": "ns",
            "range": "± 115215.07145859362"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1221351.4466145833,
            "unit": "ns",
            "range": "± 90148.88093240466"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 2840279.9661458335,
            "unit": "ns",
            "range": "± 13673.96594837426"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4367753.828125,
            "unit": "ns",
            "range": "± 166036.50863288026"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 3109770.3098958335,
            "unit": "ns",
            "range": "± 31059.884774095004"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 23858320.697916668,
            "unit": "ns",
            "range": "± 85171.77086331768"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 36843367.02380952,
            "unit": "ns",
            "range": "± 848087.3731722743"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 23919683.90625,
            "unit": "ns",
            "range": "± 360474.04282697587"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1360472.3385416667,
            "unit": "ns",
            "range": "± 60961.87662412313"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2920217.0260416665,
            "unit": "ns",
            "range": "± 38718.39466249528"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2015332.7877604167,
            "unit": "ns",
            "range": "± 149261.07492843855"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 3695948.2395833335,
            "unit": "ns",
            "range": "± 152509.41253994883"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 6484907.859375,
            "unit": "ns",
            "range": "± 589216.6637127865"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 4312804.78125,
            "unit": "ns",
            "range": "± 56340.57581002978"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 24436465.729166668,
            "unit": "ns",
            "range": "± 146142.68976464358"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 49757109.583333336,
            "unit": "ns",
            "range": "± 2619903.539116342"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 32740309.15625,
            "unit": "ns",
            "range": "± 2899137.1654467992"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 4042.762969970703,
            "unit": "ns",
            "range": "± 49.8191948287512"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 506424.2220052083,
            "unit": "ns",
            "range": "± 36991.79283695486"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 733778.4798177084,
            "unit": "ns",
            "range": "± 13332.328967167996"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 2790408.9361979165,
            "unit": "ns",
            "range": "± 21178.658054926"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 22883054.885416668,
            "unit": "ns",
            "range": "± 199966.70620531525"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 229499156.33333334,
            "unit": "ns",
            "range": "± 4556551.205804166"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "13a9468de171dff202b150c4c06cf553df4f639b",
          "message": "ci: install the .NET 11.0.x SDK and run net11.0 in every test stage (#733)\n\nSyncs repo-template#831: 11.0.x beside 10.0.x in every setup-dotnet step,\nand net11.0 in the pr.yaml Stage 1-3 TFM filters and scripts/build-pr.ps1.\nThis repo's own workflows get 11.0.x too, because the stacked PR moves\nglobal.json to the 11.0 SDK. First half of #683.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-20T20:54:43-05:00",
          "tree_id": "41bf6fbb04ec8538fed2a593c92c3031ca47920e",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/13a9468de171dff202b150c4c06cf553df4f639b"
        },
        "date": 1795226381710,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7268537.765625,
            "unit": "ns",
            "range": "± 50305.64790074394"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6920780.526041667,
            "unit": "ns",
            "range": "± 57066.6691724861"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1434431.6666666667,
            "unit": "ns",
            "range": "± 23643.402370641787"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1821251.1002604167,
            "unit": "ns",
            "range": "± 59083.19733977799"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1842878.2330729167,
            "unit": "ns",
            "range": "± 69846.46115652128"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5618580.567708333,
            "unit": "ns",
            "range": "± 38031.01252737134"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 7365188.208333333,
            "unit": "ns",
            "range": "± 378578.26282210316"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 6015173.3359375,
            "unit": "ns",
            "range": "± 34165.652067769486"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 47258709.151515156,
            "unit": "ns",
            "range": "± 57441.64468514928"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 75116598.5,
            "unit": "ns",
            "range": "± 9457499.79511944"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 48912068.51515152,
            "unit": "ns",
            "range": "± 247710.28283914865"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2280763.5859375,
            "unit": "ns",
            "range": "± 136297.5859424653"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3620781.3515625,
            "unit": "ns",
            "range": "± 489998.7730765904"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3076241.3567708335,
            "unit": "ns",
            "range": "± 600599.2056615882"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6828920.9453125,
            "unit": "ns",
            "range": "± 23965.013050284473"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 11319714.010416666,
            "unit": "ns",
            "range": "± 415293.7376288508"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7287992.9375,
            "unit": "ns",
            "range": "± 183056.26998049166"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 50907405.53333333,
            "unit": "ns",
            "range": "± 158543.01958195324"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 99032130.77777778,
            "unit": "ns",
            "range": "± 3659879.3741777283"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 56875455.666666664,
            "unit": "ns",
            "range": "± 842073.0414045645"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 6942.771644592285,
            "unit": "ns",
            "range": "± 35.977940091843244"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 756981.9814453125,
            "unit": "ns",
            "range": "± 6016.348276547957"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1455782.0944010417,
            "unit": "ns",
            "range": "± 11973.553704725735"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5800398.263020833,
            "unit": "ns",
            "range": "± 13385.622494319985"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 46746366.27272727,
            "unit": "ns",
            "range": "± 79471.2858639377"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 481546676.6666667,
            "unit": "ns",
            "range": "± 7000952.769936413"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "2b02f947d4c361b82163878027552ff8f4d8e264",
          "message": "build: add net11.0 to the package and the unit-test project (#734)\n\n* ci: install the .NET 11.0.x SDK and run net11.0 in every test stage\n\nSyncs repo-template#831: 11.0.x beside 10.0.x in every setup-dotnet step,\nand net11.0 in the pr.yaml Stage 1-3 TFM filters and scripts/build-pr.ps1.\nThis repo's own workflows get 11.0.x too, because the stacked PR moves\nglobal.json to the 11.0 SDK. First half of #683.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* build: add net11.0 to the package and the unit-test project\n\nAppends net11.0 to both TargetFrameworks lists, adds it to the modern-slot\nconditions (xunit.runner.visualstudio 3.0.1, Roslyn, CsCheck), keeps the\nVerify snapshot pass on net10.0 only (#if NET10_0), and moves global.json to\nthe 11.0.100 SDK. Second half of #683; stacked on the CI PR.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-21T08:38:06-05:00",
          "tree_id": "296c39778afee7f558d77931c22d219eaadd9a29",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/2b02f947d4c361b82163878027552ff8f4d8e264"
        },
        "date": 1795268519692,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6901662.12890625,
            "unit": "ns",
            "range": "± 14148.598367168112"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6696311.231770833,
            "unit": "ns",
            "range": "± 45899.232596215246"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1216537.6640625,
            "unit": "ns",
            "range": "± 17259.869008872403"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2451230.5390625,
            "unit": "ns",
            "range": "± 39826.5856269917"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1407083.6829427083,
            "unit": "ns",
            "range": "± 7571.736808835226"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5201904.348958333,
            "unit": "ns",
            "range": "± 24653.61443246436"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 9255224.244791666,
            "unit": "ns",
            "range": "± 13597.378658868756"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5551042.3984375,
            "unit": "ns",
            "range": "± 71774.16882859448"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45705272.909090914,
            "unit": "ns",
            "range": "± 300067.72602573776"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 91819941,
            "unit": "ns",
            "range": "± 2034568.195373898"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 46359373.78787879,
            "unit": "ns",
            "range": "± 270295.78094526747"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2157739.2265625,
            "unit": "ns",
            "range": "± 27002.88689342383"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3239241.1510416665,
            "unit": "ns",
            "range": "± 257172.4664457142"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3119066.5885416665,
            "unit": "ns",
            "range": "± 216008.64013582256"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6372989.583333333,
            "unit": "ns",
            "range": "± 10905.851467698154"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 11802498.020833334,
            "unit": "ns",
            "range": "± 142898.22736310246"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7376270.182291667,
            "unit": "ns",
            "range": "± 486903.5076815706"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 54394615.333333336,
            "unit": "ns",
            "range": "± 4080593.5715845716"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 104984049.33333333,
            "unit": "ns",
            "range": "± 10396086.43006667"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 52054924.666666664,
            "unit": "ns",
            "range": "± 536231.5532250144"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 7138.302060445149,
            "unit": "ns",
            "range": "± 56.625792081076064"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 734640.2314453125,
            "unit": "ns",
            "range": "± 1134.147384958709"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1220233.3352864583,
            "unit": "ns",
            "range": "± 735.0214021676447"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5164942.739583333,
            "unit": "ns",
            "range": "± 333.9614524602045"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 46172207.361111104,
            "unit": "ns",
            "range": "± 101643.85859577796"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 455469972.3333333,
            "unit": "ns",
            "range": "± 1442135.5797921128"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "0b1b95d97dbae592b0e5d5b297a747611dbe4456",
          "message": "feat: add standard exception constructors to CsvValidationException (#748)\n\nAdd (), (string?) and (string?, Exception?) constructors alongside the\nexisting (int lineNumber, IReadOnlyList<string> failures) one. The new\nconstructors leave LineNumber at 0 and Failures empty. Add tests for each\nconstructor, PublicAPI.Unshipped entries and a changelog fragment.\n\nRefs #208\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-21T15:50:13-05:00",
          "tree_id": "20439c5376d02bc8a164a23513b5ebbbb2a6f365",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/0b1b95d97dbae592b0e5d5b297a747611dbe4456"
        },
        "date": 1795294506530,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5213495.84375,
            "unit": "ns",
            "range": "± 33222.18397220625"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5090655.046875,
            "unit": "ns",
            "range": "± 35655.697519633984"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1032612.2057291666,
            "unit": "ns",
            "range": "± 80310.21194641484"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1533480.4557291667,
            "unit": "ns",
            "range": "± 208290.90438845128"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1453019.3671875,
            "unit": "ns",
            "range": "± 165328.02444429"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3993475.0651041665,
            "unit": "ns",
            "range": "± 7272.484238940335"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6891694.072916667,
            "unit": "ns",
            "range": "± 130005.76987610635"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4271823.830729167,
            "unit": "ns",
            "range": "± 75242.47201774221"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 33673583.822222225,
            "unit": "ns",
            "range": "± 107493.81047711655"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 63956767.666666664,
            "unit": "ns",
            "range": "± 4174646.994340013"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 35384644.52380952,
            "unit": "ns",
            "range": "± 695012.9132326128"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1688433.0078125,
            "unit": "ns",
            "range": "± 77101.65638250875"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2691277.40625,
            "unit": "ns",
            "range": "± 257951.35547621176"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2892433.9036458335,
            "unit": "ns",
            "range": "± 265908.86200840486"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5047719.268229167,
            "unit": "ns",
            "range": "± 7931.634659365574"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8797672.96875,
            "unit": "ns",
            "range": "± 795784.6289370622"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 5752786.020833333,
            "unit": "ns",
            "range": "± 319168.24012354395"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 35697264.88888889,
            "unit": "ns",
            "range": "± 311320.5450610204"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 70734324.83333333,
            "unit": "ns",
            "range": "± 7862651.442888562"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 48416489.333333336,
            "unit": "ns",
            "range": "± 2090589.192786649"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 5299.341222127278,
            "unit": "ns",
            "range": "± 48.04752590419899"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 573983.8317057291,
            "unit": "ns",
            "range": "± 1694.5101016173032"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 951167.5553385416,
            "unit": "ns",
            "range": "± 5021.624392127278"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3950010.84375,
            "unit": "ns",
            "range": "± 8652.179811557091"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 34094825.97777778,
            "unit": "ns",
            "range": "± 245249.71886581535"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 337596801,
            "unit": "ns",
            "range": "± 5536432.808315387"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "49699333+dependabot[bot]@users.noreply.github.com",
            "name": "dependabot[bot]",
            "username": "dependabot[bot]"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "4872630a9a6abd4f786f8fc61ed4b17fc51330da",
          "message": "Bump coverlet.collector and 7 others (#743)\n\nBumps coverlet.collector from 10.1.0 to 10.1.1\nBumps cyclonedx from 6.3.1 to 6.3.2\nBumps jetbrains.resharper.globaltools from 2026.3.0 to 2026.3.0.1\nBumps Meziantou.Analyzer from 3.0.339 to 3.0.341\nBumps Microsoft.CodeAnalysis.CSharp to 5.12.0\nBumps microsoft.cst.devskim.cli from 1.0.100 to 1.0.103\nBumps nuget-license from 4.0.18 to 4.0.19\nBumps SonarAnalyzer.CSharp from 10.36.0.15337 to 10.37.0.15768\n\n---\nupdated-dependencies:\n- dependency-name: coverlet.collector\n  dependency-version: 10.1.1\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: coverlet.collector\n  dependency-version: 10.1.1\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: cyclonedx\n  dependency-version: 6.3.2\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: jetbrains.resharper.globaltools\n  dependency-version: 2026.3.0.1\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Meziantou.Analyzer\n  dependency-version: 3.0.341\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.CodeAnalysis.CSharp\n  dependency-version: 5.12.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: microsoft.cst.devskim.cli\n  dependency-version: 1.0.103\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: nuget-license\n  dependency-version: 4.0.19\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: SonarAnalyzer.CSharp\n  dependency-version: 10.37.0.15768\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n...\n\nSigned-off-by: dependabot[bot] <support@github.com>\nCo-authored-by: dependabot[bot] <49699333+dependabot[bot]@users.noreply.github.com>\nCo-authored-by: Chris Wolfgang <210299580+Chris-Wolfgang@users.noreply.github.com>\nCo-authored-by: Claude Sonnet 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-22T19:57:24-05:00",
          "tree_id": "965da882a17ec22b4350514751a31f10f4f54a75",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/4872630a9a6abd4f786f8fc61ed4b17fc51330da"
        },
        "date": 1795395672830,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 4551255.283854167,
            "unit": "ns",
            "range": "± 24269.227920580917"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 4749846.390625,
            "unit": "ns",
            "range": "± 24792.551425545"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1032539.7643229166,
            "unit": "ns",
            "range": "± 84949.74324169838"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1379600.6302083333,
            "unit": "ns",
            "range": "± 74228.62806470785"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1476578.9895833333,
            "unit": "ns",
            "range": "± 209081.5561015853"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3518552.8697916665,
            "unit": "ns",
            "range": "± 5144.67299866609"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4764589.572916667,
            "unit": "ns",
            "range": "± 51321.329814206685"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4663320.713541667,
            "unit": "ns",
            "range": "± 25701.278428124664"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 29913194.177083332,
            "unit": "ns",
            "range": "± 53008.17341583407"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 51075714.44444445,
            "unit": "ns",
            "range": "± 2206670.7984497123"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 30407879.4375,
            "unit": "ns",
            "range": "± 219387.88949839852"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2059267.3385416667,
            "unit": "ns",
            "range": "± 327254.83995409886"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3107902.2734375,
            "unit": "ns",
            "range": "± 44998.26759566171"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 1874857.3684895833,
            "unit": "ns",
            "range": "± 105614.66536781105"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4589345.786458333,
            "unit": "ns",
            "range": "± 37802.54289866124"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 6604046.15625,
            "unit": "ns",
            "range": "± 251648.3547632602"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 4882816.565104167,
            "unit": "ns",
            "range": "± 151355.29740931725"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 34762913.44444445,
            "unit": "ns",
            "range": "± 545383.5553266216"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 56297495.88888889,
            "unit": "ns",
            "range": "± 5425706.867653391"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 38024323.77777777,
            "unit": "ns",
            "range": "± 1790144.7466215424"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 5580.427177429199,
            "unit": "ns",
            "range": "± 123.92343317169207"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 611144.109375,
            "unit": "ns",
            "range": "± 1039.4256786683236"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 964105.60546875,
            "unit": "ns",
            "range": "± 4077.373299090701"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3579157.5794270835,
            "unit": "ns",
            "range": "± 1963.4467437350067"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 30233009.9375,
            "unit": "ns",
            "range": "± 79592.50491032064"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 302913482,
            "unit": "ns",
            "range": "± 660906.9829584569"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "5ceff815b3197b96c94f01681a07e50addf8f8ca",
          "message": "Release v0.11.0 — CsvSchemaBuilder, net11.0, exception ctors (#753)\n\n* release: v0.11.0\n\nMINOR bump: new public API (CsvSchema, CsvSchemaBuilder, Schema option, CsvValidationException ctors), net11.0 target, Abstractions/TestKit 0.28.0, and review fixes. Folds PublicAPI.Unshipped into Shipped and assembles the changelog fragments. PackageValidationBaselineVersion is intentionally unchanged.\n\nCo-Authored-By: Claude Sonnet 5.5 <noreply@anthropic.com>\n\n* ci: refire checks after applying no-changelog label (release PR consumes its fragments)\n\nCo-Authored-By: Claude Sonnet 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Sonnet 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-23T18:40:41-05:00",
          "tree_id": "2064f45b72f9bb37a895dfc9d3c9467be994b9d2",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/5ceff815b3197b96c94f01681a07e50addf8f8ca"
        },
        "date": 1795477591637,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6409591.2578125,
            "unit": "ns",
            "range": "± 211864.57552741343"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6545662.815104167,
            "unit": "ns",
            "range": "± 76609.54981796246"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1665508.8723958333,
            "unit": "ns",
            "range": "± 458138.9192575522"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2087895.1223958333,
            "unit": "ns",
            "range": "± 99090.67552547943"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1716962.78125,
            "unit": "ns",
            "range": "± 22374.513845096793"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4823981.083333333,
            "unit": "ns",
            "range": "± 41336.35678214559"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6328704.546875,
            "unit": "ns",
            "range": "± 108058.66233725975"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5597501.231770833,
            "unit": "ns",
            "range": "± 42460.53117643267"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 37523113.14285714,
            "unit": "ns",
            "range": "± 13057.951196261492"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 65157478.333333336,
            "unit": "ns",
            "range": "± 7247636.146972893"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 41231467.410256416,
            "unit": "ns",
            "range": "± 861439.7525479788"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1963461.9231770833,
            "unit": "ns",
            "range": "± 16070.991899500461"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3582905.0911458335,
            "unit": "ns",
            "range": "± 201636.59353311785"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3551640.28125,
            "unit": "ns",
            "range": "± 351773.8673768981"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6249033.5703125,
            "unit": "ns",
            "range": "± 14478.33640279057"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 11864471.380208334,
            "unit": "ns",
            "range": "± 328556.1055096917"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7931592.177083333,
            "unit": "ns",
            "range": "± 250021.97904135392"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 43418408.44444445,
            "unit": "ns",
            "range": "± 314793.77031837695"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 107978464.33333333,
            "unit": "ns",
            "range": "± 549555.4672872733"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 51670674.888888896,
            "unit": "ns",
            "range": "± 268913.08506701444"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 7288.426478068034,
            "unit": "ns",
            "range": "± 76.5997709432485"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 892126.2317708334,
            "unit": "ns",
            "range": "± 61590.865480764725"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1339521.84765625,
            "unit": "ns",
            "range": "± 25460.381162492286"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4862585.432291667,
            "unit": "ns",
            "range": "± 47364.93235772744"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 39000322.025641024,
            "unit": "ns",
            "range": "± 394176.07499156095"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 401636117,
            "unit": "ns",
            "range": "± 1881269.1293570944"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "e879258afb65aa2b4fa074447a004d4c488f2e22",
          "message": "chore(pack): advance PackageValidation baseline to 0.11.0 (#755)\n\nv0.11.0 is in the NuGet flatcontainer index. Doing this before the CDN has it fails the pack with NU1102. Carries an internal changelog fragment, as the 0.10.0 baseline PR did. PublicAPI.Unshipped.txt files are already empty, so there is nothing to fold.\n\nCo-authored-by: Claude Sonnet 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-24T13:02:52-05:00",
          "tree_id": "80561e37d9892b8550080b9788281bd172adf959",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/e879258afb65aa2b4fa074447a004d4c488f2e22"
        },
        "date": 1795543595929,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 3977152.5494791665,
            "unit": "ns",
            "range": "± 29675.964536747575"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 4135373.4765625,
            "unit": "ns",
            "range": "± 17261.315093423662"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 829978.22265625,
            "unit": "ns",
            "range": "± 38605.05333992117"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1280976.4401041667,
            "unit": "ns",
            "range": "± 161151.913640287"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1305788.76953125,
            "unit": "ns",
            "range": "± 89767.15764037069"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 2943381.08984375,
            "unit": "ns",
            "range": "± 29249.42984896461"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4347531.302083333,
            "unit": "ns",
            "range": "± 44105.35272054468"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 3331241.91015625,
            "unit": "ns",
            "range": "± 71708.7683382897"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 25123608.645833332,
            "unit": "ns",
            "range": "± 47697.140102621204"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 42549339.86111111,
            "unit": "ns",
            "range": "± 492854.18409078295"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 25882469.833333332,
            "unit": "ns",
            "range": "± 185269.6105014361"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1387420.23046875,
            "unit": "ns",
            "range": "± 27420.898552707597"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2411805.75390625,
            "unit": "ns",
            "range": "± 357029.7086429907"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3145230.4609375,
            "unit": "ns",
            "range": "± 973254.8712863124"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4229312.921875,
            "unit": "ns",
            "range": "± 58460.98904167179"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 6865094.166666667,
            "unit": "ns",
            "range": "± 387301.7728177677"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 4786687.963541667,
            "unit": "ns",
            "range": "± 68955.26183189191"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 25752710.354166668,
            "unit": "ns",
            "range": "± 194706.85255460587"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 56836436.77777778,
            "unit": "ns",
            "range": "± 6207579.823397915"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 31801353.75,
            "unit": "ns",
            "range": "± 900991.579803501"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 4821.511166890462,
            "unit": "ns",
            "range": "± 169.06017698982387"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 519940.1484375,
            "unit": "ns",
            "range": "± 3705.9850989988895"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 983133.0299479166,
            "unit": "ns",
            "range": "± 109627.41032047574"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 2974078.0768229165,
            "unit": "ns",
            "range": "± 1597.9176995652635"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 25085752.177083332,
            "unit": "ns",
            "range": "± 537968.4816657127"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 257032840.66666666,
            "unit": "ns",
            "range": "± 1875521.2919226172"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "d134a361b41f439c5a25ae33d4fb8cc7bd7894ba",
          "message": "fix: write each checkpoint through its own uniquely named temp file (#704) (#762)\n\n* fix: write each checkpoint through its own uniquely named temp file (#704)\n\nWriteCheckpointAsync wrote through a fixed \"<path>.tmp\", so two writers of\nthe same checkpoint opened the same temp file and a stale one from an earlier\ncrash was reused. Each call now creates \"<path>.<random>.tmp\" with\nFileMode.CreateNew; the flush-to-disk and the delete-on-failure paths from\n#713 are unchanged.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* test: drop the temp-file cleanup helper that never runs\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* fix: name the checkpoint temp file with Path.GetRandomFileName()\n\nThe built-in random-name API is enough for uniqueness here and gives a\nshorter name than a 32-character GUID. It stays in the target folder, so\nthe atomic rename is unchanged (review r4720934667).\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-27T20:03:12-05:00",
          "tree_id": "d421373e852691f9520ebd79b3aef60e5a1e0a61",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/d134a361b41f439c5a25ae33d4fb8cc7bd7894ba"
        },
        "date": 1795828018129,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6867310.0859375,
            "unit": "ns",
            "range": "± 14670.124522432048"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6663224.533854167,
            "unit": "ns",
            "range": "± 26033.745087780833"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1453621.1171875,
            "unit": "ns",
            "range": "± 24335.81963352777"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2422297.9114583335,
            "unit": "ns",
            "range": "± 29239.508882536225"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1662844.1197916667,
            "unit": "ns",
            "range": "± 54108.803555456456"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5085834.453125,
            "unit": "ns",
            "range": "± 29602.87417863832"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8923355.630208334,
            "unit": "ns",
            "range": "± 41401.224375831596"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5731313.497395833,
            "unit": "ns",
            "range": "± 45608.6367253382"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45630780.18181819,
            "unit": "ns",
            "range": "± 263912.25929531147"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 92805788.66666667,
            "unit": "ns",
            "range": "± 3819153.65818781"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 45686551.02777778,
            "unit": "ns",
            "range": "± 886505.7029682513"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1944608.7734375,
            "unit": "ns",
            "range": "± 4147.965958988071"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3091172.4791666665,
            "unit": "ns",
            "range": "± 122830.2192626244"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2843952.2083333335,
            "unit": "ns",
            "range": "± 99138.41341872928"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6498545.229166667,
            "unit": "ns",
            "range": "± 6391.58081678897"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 11189515.296875,
            "unit": "ns",
            "range": "± 47522.10776360466"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7205902.677083333,
            "unit": "ns",
            "range": "± 231678.24948113208"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 52319475,
            "unit": "ns",
            "range": "± 1628123.8579149162"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 101640604.33333333,
            "unit": "ns",
            "range": "± 1710297.294281124"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 54463243,
            "unit": "ns",
            "range": "± 1424885.1754456502"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 6972.600959777832,
            "unit": "ns",
            "range": "± 36.2980213029722"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 731785.7649739584,
            "unit": "ns",
            "range": "± 3011.331297134086"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1201857.1998697917,
            "unit": "ns",
            "range": "± 5710.71475300508"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5092025.174479167,
            "unit": "ns",
            "range": "± 62212.4067218079"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 44464176.166666664,
            "unit": "ns",
            "range": "± 32920.719667778314"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 431097302,
            "unit": "ns",
            "range": "± 1390723.4944686166"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "15ce942d64f42795c9277a0c29ce80bc4c06ab45",
          "message": "chore(analyzers): set InspectCode severity for the BCL attribute polyfills (#782)\n\nCI's InspectCode honours the `// ReSharper disable` comments in the five\nattribute polyfills under src/Wolfgang.Etl.Csv/Properties only on some\nruns, so alerts 146, 148, 149, 521, 1121 and 1131 flap between open and\nfixed on unchanged code (6 results at ccd5ee1, 0 at c9727a2). A\nfolder-local .editorconfig sets CheckNamespace and\nUnusedAutoPropertyAccessor.Global to none for those five files by name.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-04T13:29:41-05:00",
          "tree_id": "f2305d9e21ef9d74504be3c87e9b035c914af774",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/15ce942d64f42795c9277a0c29ce80bc4c06ab45"
        },
        "date": 1796409214282,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6961994.825520833,
            "unit": "ns",
            "range": "± 45196.0255890295"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 7196092.895833333,
            "unit": "ns",
            "range": "± 31019.789635109213"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1225732.1354166667,
            "unit": "ns",
            "range": "± 4761.76527736652"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2562189.515625,
            "unit": "ns",
            "range": "± 131227.30719934058"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1646977.73046875,
            "unit": "ns",
            "range": "± 92152.3352960953"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5420916.471354167,
            "unit": "ns",
            "range": "± 22518.65246541168"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 8634454.786458334,
            "unit": "ns",
            "range": "± 338228.86985144456"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5752021.221354167,
            "unit": "ns",
            "range": "± 42659.47615792919"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 48163952.53333333,
            "unit": "ns",
            "range": "± 758547.7052733328"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 83626441.61111112,
            "unit": "ns",
            "range": "± 774858.4342764417"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 46980163.75757576,
            "unit": "ns",
            "range": "± 156846.21209412676"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2266852.0859375,
            "unit": "ns",
            "range": "± 94197.57395615948"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3325840.9583333335,
            "unit": "ns",
            "range": "± 234801.09307727995"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2910760.0911458335,
            "unit": "ns",
            "range": "± 110870.74952415506"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6758128.669270833,
            "unit": "ns",
            "range": "± 15930.947430005488"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 11766341.567708334,
            "unit": "ns",
            "range": "± 286807.631863707"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7529087.390625,
            "unit": "ns",
            "range": "± 564961.9259181643"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 52860006.166666664,
            "unit": "ns",
            "range": "± 4133012.0857467963"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 108466237.66666667,
            "unit": "ns",
            "range": "± 5471481.866666683"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 51887285.55555556,
            "unit": "ns",
            "range": "± 5049711.13247591"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 7967.061559041341,
            "unit": "ns",
            "range": "± 88.67600831334407"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 745039.833984375,
            "unit": "ns",
            "range": "± 1869.1684237242168"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1241999.921875,
            "unit": "ns",
            "range": "± 25034.37864614961"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5560134.4296875,
            "unit": "ns",
            "range": "± 16409.631063067096"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 45912590.81818182,
            "unit": "ns",
            "range": "± 140661.21030959437"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 472678263.6666667,
            "unit": "ns",
            "range": "± 5899843.065392615"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "dbc12d6e06b5f7017b75a8fddd98a4d55a74d4d2",
          "message": "test: kill or annotate 15 Stryker survivors in the pipeline builders (#404) (#785)\n\n- InitialRecordIndex(1) is accepted (the < 1 -> <= 1 survivor).\n- The path-based sink writes to \"<name>.<32 hex>.tmp\" beside the\n  destination (the three temporary-name string survivors).\n- A loader that rejects its options on the path route leaves no\n  temporary file (the Dispose and DeleteQuietly survivors), and on the\n  writer route the caller sees the constructor's ArgumentException, not\n  one from the cleanup (the DeleteQuietly null-path return, no coverage).\n- Stryker disable once comments, each with its reason, on the\n  ValidateOptions calls (the builders have no Schema setter), LeaveOpen,\n  append and ConfigureAwait.\n\nRefs #404\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-04T14:09:26-05:00",
          "tree_id": "c6b757ea2540bda3321173d0f9a2d12b676567c2",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/dbc12d6e06b5f7017b75a8fddd98a4d55a74d4d2"
        },
        "date": 1796411642762,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 3939327.9453125,
            "unit": "ns",
            "range": "± 50098.04651425537"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 3846896.0625,
            "unit": "ns",
            "range": "± 58236.948543974744"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 985434.90625,
            "unit": "ns",
            "range": "± 147064.7325663173"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1248050.40625,
            "unit": "ns",
            "range": "± 28812.170665178575"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1201463.2916666667,
            "unit": "ns",
            "range": "± 66498.54691727193"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 2946225.2369791665,
            "unit": "ns",
            "range": "± 5528.617107039205"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 5080110.442708333,
            "unit": "ns",
            "range": "± 166887.997582393"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 3243803.9661458335,
            "unit": "ns",
            "range": "± 37136.275782922676"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 25066697.5,
            "unit": "ns",
            "range": "± 97868.09930645634"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 36337591.30769231,
            "unit": "ns",
            "range": "± 402829.136723768"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 24590366.291666668,
            "unit": "ns",
            "range": "± 281679.235526413"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1309119.3984375,
            "unit": "ns",
            "range": "± 79603.16906168473"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3343308.7135416665,
            "unit": "ns",
            "range": "± 233061.1669352993"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 1841698.8125,
            "unit": "ns",
            "range": "± 124145.63309851108"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 3827872.9140625,
            "unit": "ns",
            "range": "± 34507.6112326428"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 6765920.916666667,
            "unit": "ns",
            "range": "± 315588.5376682649"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 4545413.625,
            "unit": "ns",
            "range": "± 324559.5731674493"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 25324610.09375,
            "unit": "ns",
            "range": "± 99634.78055785791"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 56383597.333333336,
            "unit": "ns",
            "range": "± 1539637.6770692742"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 34063016.916666664,
            "unit": "ns",
            "range": "± 1684951.4782901823"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 5176.021141052246,
            "unit": "ns",
            "range": "± 415.5426452095821"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 502181.1995442708,
            "unit": "ns",
            "range": "± 30078.460533319405"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 929596.3059895834,
            "unit": "ns",
            "range": "± 151984.4583804581"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 2788463.08203125,
            "unit": "ns",
            "range": "± 23201.24560669785"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 24747128.520833332,
            "unit": "ns",
            "range": "± 1903200.119142254"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 255638348.55555555,
            "unit": "ns",
            "range": "± 1484138.7002835472"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "f10f7060e9805d170113144d65cd3756ce42ccd2",
          "message": "test: kill or annotate 6 of the 11 Stryker survivors in CsvExtractor (#404) (#788)\n\nNew tests pin the physical line number after a skipped preamble in\nprogress, the ErrorPolicy context and BadDataFound, and the bad-data\ncount restarting on a reused extractor. Two equivalent mutants are\nannotated: the line-number reset that SkipPreambleAsync overwrites, and\nskip = true on the unknown-discriminator Skip path.\n\nRefs #404\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-04T16:22:26-05:00",
          "tree_id": "9fe99f4dfc92eb9450cfd5c78b47dcefe8e27df9",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/f10f7060e9805d170113144d65cd3756ce42ccd2"
        },
        "date": 1796419579352,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5384171.4921875,
            "unit": "ns",
            "range": "± 16363.838995106737"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5193885.8125,
            "unit": "ns",
            "range": "± 19729.536147426028"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1036480.828125,
            "unit": "ns",
            "range": "± 114237.69346089066"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1518719.4153645833,
            "unit": "ns",
            "range": "± 182240.35734328788"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1455673.0104166667,
            "unit": "ns",
            "range": "± 103145.1746333513"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4037854.2135416665,
            "unit": "ns",
            "range": "± 17099.933919473908"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6878826.713541667,
            "unit": "ns",
            "range": "± 45895.484930236074"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4386148.877604167,
            "unit": "ns",
            "range": "± 84708.94140694894"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 34235631.777777776,
            "unit": "ns",
            "range": "± 132284.91015476565"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 69421952,
            "unit": "ns",
            "range": "± 926974.5362029908"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 35270626.08888889,
            "unit": "ns",
            "range": "± 187212.34104402148"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2337109.1979166665,
            "unit": "ns",
            "range": "± 931618.2337290348"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3993470.4752604165,
            "unit": "ns",
            "range": "± 641053.3662003027"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2535143.8072916665,
            "unit": "ns",
            "range": "± 369178.0924231658"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5115187.1328125,
            "unit": "ns",
            "range": "± 93327.28432018946"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9254645.005208334,
            "unit": "ns",
            "range": "± 900960.2720936775"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7491440.299479167,
            "unit": "ns",
            "range": "± 645762.6758495545"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 35376174.30952381,
            "unit": "ns",
            "range": "± 336747.5753526194"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 80448739.33333333,
            "unit": "ns",
            "range": "± 11362124.168944648"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 45633604.111111104,
            "unit": "ns",
            "range": "± 499414.13646350865"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 5497.167495727539,
            "unit": "ns",
            "range": "± 64.82208345013966"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 573530.185546875,
            "unit": "ns",
            "range": "± 4462.795959615844"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 949149.8971354166,
            "unit": "ns",
            "range": "± 5577.666825840244"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3974111.9192708335,
            "unit": "ns",
            "range": "± 22049.3205548784"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 33944982.42222222,
            "unit": "ns",
            "range": "± 83868.27948004911"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 335733566.6666667,
            "unit": "ns",
            "range": "± 2791170.4225067184"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "10754f2722320eacd2088434a7826e3768bb4c34",
          "message": "test: kill the last 5 CsvExtractor survivors and the CsvExtractorBuilder cache survivor (#404) (#791)\n\n* test: kill the last 5 CsvExtractor survivors and the CsvExtractorBuilder cache survivor (#404)\n\n- Record whose constructor throws: CsvHelper's CurrentIndex is still -1,\n  which kills the Logical (593) and Conditional (596) mutants in\n  ToCsvReadingExceptionInfo and covers the -1 column number.\n- Hoist the three ConfigureAwait(false) awaits out of the preamble, header\n  and skip conditions into their own statements so each Boolean mutant can\n  be annotated alone without hiding the condition's killed mutants; add\n  tests for the two new end-of-file break paths.\n- A second pipeline operator on a caller-supplied extractor must not\n  replay the builder settings: kills the Pipeline() cache block removal.\n\nRefs #404\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* ci: re-run the PR checks now that the no-changelog label is on the PR\n\nThe opened event fired before gh applied the label, and a re-run reuses that\npayload, so the changelog check needs a new synchronize event.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-05T16:18:48-05:00",
          "tree_id": "9d34a7c63f3d61bad2d6510abafd65950c84b271",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/10754f2722320eacd2088434a7826e3768bb4c34"
        },
        "date": 1796505803404,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5179909.127604167,
            "unit": "ns",
            "range": "± 43619.353067680735"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5049742.0234375,
            "unit": "ns",
            "range": "± 2302.0777284705055"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 943096.4453125,
            "unit": "ns",
            "range": "± 1804.4407195323845"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1477398.0221354167,
            "unit": "ns",
            "range": "± 132347.71222600195"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1418314.37109375,
            "unit": "ns",
            "range": "± 182902.55969423844"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4009899.4609375,
            "unit": "ns",
            "range": "± 9922.389002461772"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 7044441.489583333,
            "unit": "ns",
            "range": "± 16660.59320891172"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4511935.2890625,
            "unit": "ns",
            "range": "± 77760.390427123"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 35201730.26666667,
            "unit": "ns",
            "range": "± 29552.336006706526"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 62899668.458333336,
            "unit": "ns",
            "range": "± 64261.318319753664"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 37030101.688888885,
            "unit": "ns",
            "range": "± 2029947.6516058757"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1668196.3567708333,
            "unit": "ns",
            "range": "± 52773.08688548066"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2976036.5833333335,
            "unit": "ns",
            "range": "± 629262.9573717047"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2317838.69921875,
            "unit": "ns",
            "range": "± 60119.76724568195"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5121665.2578125,
            "unit": "ns",
            "range": "± 9978.487768723962"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9374813.979166666,
            "unit": "ns",
            "range": "± 381998.43831758376"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 5870064.815104167,
            "unit": "ns",
            "range": "± 17754.522970322432"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 35875022.222222224,
            "unit": "ns",
            "range": "± 294302.604566586"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 95153800,
            "unit": "ns",
            "range": "± 27890458.33249898"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 50821829.166666664,
            "unit": "ns",
            "range": "± 10243436.3218505"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 5719.900342305501,
            "unit": "ns",
            "range": "± 89.85500432265644"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 585971.3929036459,
            "unit": "ns",
            "range": "± 11875.98112498709"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1047743.53515625,
            "unit": "ns",
            "range": "± 58150.09156404917"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4031553.6796875,
            "unit": "ns",
            "range": "± 41270.51591475956"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 35257401.08888889,
            "unit": "ns",
            "range": "± 678671.3430510461"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 336464116,
            "unit": "ns",
            "range": "± 643224.3887548108"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "636ba22a4f4ea537466f3eb2d4f13b12d0af727b",
          "message": "test: kill or annotate the last 3 Stryker survivors in CsvCheckpointExtensions (#404) (#792)\n\n- Line 256 (TryDeleteTemporaryFile exception filter, Equality): new test writes a\n  checkpoint into a missing folder so the cleanup's File.Delete also throws; asserts\n  the caller still sees the open failure, not the cleanup's.\n- Lines 209/212 (WriteCheckpointAsync catch filter and cleanup call): annotated with\n  Stryker disable once; they only differ from their mutants when the write fails after\n  the temp file exists, which a test cannot cause.\n\nRefs #404\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-07T10:11:23-05:00",
          "tree_id": "466e0bbd7a27da920bce8d048d7668ad948822f2",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/636ba22a4f4ea537466f3eb2d4f13b12d0af727b"
        },
        "date": 1796656601899,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5176188.911458333,
            "unit": "ns",
            "range": "± 12359.927682131292"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5041867.09375,
            "unit": "ns",
            "range": "± 41352.843360010695"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1052277.6875,
            "unit": "ns",
            "range": "± 75279.75069425805"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1449583.7122395833,
            "unit": "ns",
            "range": "± 160468.116587847"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1268650.62890625,
            "unit": "ns",
            "range": "± 91697.22180690535"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4109548.9635416665,
            "unit": "ns",
            "range": "± 90210.89710334584"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6994684.640625,
            "unit": "ns",
            "range": "± 131409.7130248881"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4471586.591145833,
            "unit": "ns",
            "range": "± 54798.80871849837"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 35451154.688888885,
            "unit": "ns",
            "range": "± 564484.8377320764"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 65167717.041666664,
            "unit": "ns",
            "range": "± 179520.22068738058"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 36373458.547619045,
            "unit": "ns",
            "range": "± 517682.0892919254"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2551492.5104166665,
            "unit": "ns",
            "range": "± 1060008.687499746"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 5400322.609375,
            "unit": "ns",
            "range": "± 1995420.861443594"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3564494.7057291665,
            "unit": "ns",
            "range": "± 1424472.1563094202"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5228128.838541667,
            "unit": "ns",
            "range": "± 27796.11241371603"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 10713242.677083334,
            "unit": "ns",
            "range": "± 1565801.4040125343"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 8127371.869791667,
            "unit": "ns",
            "range": "± 1944151.0079961924"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 36551864.85714286,
            "unit": "ns",
            "range": "± 245181.9759721706"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 126720199.33333333,
            "unit": "ns",
            "range": "± 44562605.35658379"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 79764054.22222222,
            "unit": "ns",
            "range": "± 55923622.60453933"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 6047.801144917806,
            "unit": "ns",
            "range": "± 104.95889409617538"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 579112.1139322916,
            "unit": "ns",
            "range": "± 2449.8776685664925"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1055343.5390625,
            "unit": "ns",
            "range": "± 52829.31999581078"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4016171.734375,
            "unit": "ns",
            "range": "± 13208.96358219567"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 35090665.95555556,
            "unit": "ns",
            "range": "± 627102.3469192593"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 347529969.6666667,
            "unit": "ns",
            "range": "± 6974184.976167204"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "a4a1e2301fcf25e4d85e09d9ad4a5327bf241958",
          "message": "Release v0.12.0 — checkpoint unique temp-file fix (#793)\n\n* release: v0.12.0\n\nMinor bump per the 0.x release policy (every 0.x release is a minor bump).\nShips the checkpoint unique-temp-file fix (#704) plus the internal\nPackageValidation baseline advance to 0.11.0. The CsvHelper 34 migration\n(#763 stack) is in open draft PRs and is not part of this release.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* ci: re-run checks with the no-changelog label\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-07T13:00:39-05:00",
          "tree_id": "66d7eb94ccf1fbcc69722517b2a64dd8aea8b18f",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/a4a1e2301fcf25e4d85e09d9ad4a5327bf241958"
        },
        "date": 1796667078092,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5159587.375,
            "unit": "ns",
            "range": "± 15911.82495573836"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5050640.119791667,
            "unit": "ns",
            "range": "± 33417.53971441272"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1098196.21484375,
            "unit": "ns",
            "range": "± 98420.1543845083"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1514734.6692708333,
            "unit": "ns",
            "range": "± 171791.94924030398"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1378066.5598958333,
            "unit": "ns",
            "range": "± 165486.71934833092"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4114999.6848958335,
            "unit": "ns",
            "range": "± 88528.84332676441"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 7263292.036458333,
            "unit": "ns",
            "range": "± 68227.84579185075"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4325141.625,
            "unit": "ns",
            "range": "± 17320.847567282486"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 35145179.77777778,
            "unit": "ns",
            "range": "± 271184.9654037933"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 71411559.5,
            "unit": "ns",
            "range": "± 2193639.077144586"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 35992761.833333336,
            "unit": "ns",
            "range": "± 457415.2442664869"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2143101.8411458335,
            "unit": "ns",
            "range": "± 607928.2346523962"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3486596.0572916665,
            "unit": "ns",
            "range": "± 1244901.548061989"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 6528147.010416667,
            "unit": "ns",
            "range": "± 2368599.4025453674"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5196567.859375,
            "unit": "ns",
            "range": "± 128298.13965029392"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 16275619.333333334,
            "unit": "ns",
            "range": "± 12734444.155354679"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 10133426.515625,
            "unit": "ns",
            "range": "± 271618.97304953285"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 37111281.84615385,
            "unit": "ns",
            "range": "± 386036.15135088033"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 75144076.5,
            "unit": "ns",
            "range": "± 9619943.736931574"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 74507918,
            "unit": "ns",
            "range": "± 9833892.163704123"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 6129.168210347493,
            "unit": "ns",
            "range": "± 244.15763700169495"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 585915.078125,
            "unit": "ns",
            "range": "± 14020.67168124375"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 952845.3912760416,
            "unit": "ns",
            "range": "± 8988.188505419366"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4266392.473958333,
            "unit": "ns",
            "range": "± 139146.18339333078"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 35488880.666666664,
            "unit": "ns",
            "range": "± 1447879.26109691"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 339955838.3333333,
            "unit": "ns",
            "range": "± 4163658.9805172966"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "fb0d9bd64e29cfa60d68c9fabf21cd0bd0f13cac",
          "message": "chore: update Etl.Abstractions/TestKit to 0.29.0 (#794)\n\nMoves every Wolfgang.Etl.Abstractions / ErrorPolicies / TestKit / TestKit.Xunit\nreference from 0.28.0 to 0.29.0 (published 2026-12-07), ahead of the next\nrelease, so Dependabot has nothing to bump. No source or test changes needed.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-07T17:42:57-05:00",
          "tree_id": "cb50084306a49abdf8b183edead66df6b5eedaf2",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/fb0d9bd64e29cfa60d68c9fabf21cd0bd0f13cac"
        },
        "date": 1796683604373,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5150170.765625,
            "unit": "ns",
            "range": "± 8558.917244467553"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5091892.848958333,
            "unit": "ns",
            "range": "± 36420.53093834092"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1097371.3020833333,
            "unit": "ns",
            "range": "± 89424.90857161426"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1562974.7369791667,
            "unit": "ns",
            "range": "± 63534.79472582506"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1376938.4166666667,
            "unit": "ns",
            "range": "± 107081.6668857489"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3967338.5104166665,
            "unit": "ns",
            "range": "± 9882.007829906102"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6955218.325520833,
            "unit": "ns",
            "range": "± 33274.117915774965"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4319520.625,
            "unit": "ns",
            "range": "± 125598.99764757237"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 33766329.02222222,
            "unit": "ns",
            "range": "± 183147.608692266"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 64784509.833333336,
            "unit": "ns",
            "range": "± 388113.34628215677"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 34858569.97777777,
            "unit": "ns",
            "range": "± 292424.3306636156"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2285262.5677083335,
            "unit": "ns",
            "range": "± 333225.421917746"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2819739.8541666665,
            "unit": "ns",
            "range": "± 179861.50552891576"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3507854.2604166665,
            "unit": "ns",
            "range": "± 737996.073038372"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5066663.903645833,
            "unit": "ns",
            "range": "± 24591.681123784863"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 10313834.739583334,
            "unit": "ns",
            "range": "± 3161019.665795883"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 11999877.125,
            "unit": "ns",
            "range": "± 4493460.233507942"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 36141873.26190476,
            "unit": "ns",
            "range": "± 52994.12632134635"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 82947544.83333333,
            "unit": "ns",
            "range": "± 2297448.807225165"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 44114104.36666667,
            "unit": "ns",
            "range": "± 1301205.6667284896"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 5379.702537536621,
            "unit": "ns",
            "range": "± 78.18718709924379"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 578479.6083984375,
            "unit": "ns",
            "range": "± 2005.4935748861158"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 970061.8567708334,
            "unit": "ns",
            "range": "± 40620.33439661624"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4068082.5625,
            "unit": "ns",
            "range": "± 70628.65568029601"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 34243423.35555556,
            "unit": "ns",
            "range": "± 263187.09899456415"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 344813756,
            "unit": "ns",
            "range": "± 7520012.754246165"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "75582ccc77bf4b8024d1f53a0faf15196dffc4d6",
          "message": "chore(pack): advance PackageValidation baseline to 0.12.0 (#796)\n\nThe release is on nuget.org, so the next release validates its API surface\nagainst what actually shipped.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-07T22:22:07-05:00",
          "tree_id": "7af36f153f922fb5bfa39a5e2df2f9e617ca367f",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/75582ccc77bf4b8024d1f53a0faf15196dffc4d6"
        },
        "date": 1796700356627,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5117149.989583333,
            "unit": "ns",
            "range": "± 27135.923432417952"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5057539.838541667,
            "unit": "ns",
            "range": "± 12805.095741188325"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1007681.2174479166,
            "unit": "ns",
            "range": "± 62533.73395735998"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1465801.6315104167,
            "unit": "ns",
            "range": "± 130659.29342210037"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1453908.4127604167,
            "unit": "ns",
            "range": "± 117242.18473292867"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3931897.2109375,
            "unit": "ns",
            "range": "± 24538.491054011953"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6766905.3125,
            "unit": "ns",
            "range": "± 227606.20100967673"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4441956.84375,
            "unit": "ns",
            "range": "± 253406.31966009404"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 34136232,
            "unit": "ns",
            "range": "± 126880.17485887413"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 66903643,
            "unit": "ns",
            "range": "± 3054781.541297675"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 34922448.24444444,
            "unit": "ns",
            "range": "± 202654.83719976738"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1868928.9088541667,
            "unit": "ns",
            "range": "± 183422.97654910345"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2996874.1067708335,
            "unit": "ns",
            "range": "± 554858.1071855897"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2627417.5052083335,
            "unit": "ns",
            "range": "± 276544.3257677649"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5070213.330729167,
            "unit": "ns",
            "range": "± 45420.28731779273"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8470992.786458334,
            "unit": "ns",
            "range": "± 191770.7571136689"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 5520914.1484375,
            "unit": "ns",
            "range": "± 73774.63521160059"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 35819102.30952381,
            "unit": "ns",
            "range": "± 158079.73657420097"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 85204881,
            "unit": "ns",
            "range": "± 5223528.886060146"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 47130519.111111104,
            "unit": "ns",
            "range": "± 629932.672927505"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 5336.1723073323565,
            "unit": "ns",
            "range": "± 33.57172241718646"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 575144.9189453125,
            "unit": "ns",
            "range": "± 4839.79355504229"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 952974.8880208334,
            "unit": "ns",
            "range": "± 6836.681879359982"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3965229.3385416665,
            "unit": "ns",
            "range": "± 12454.018207268622"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 33843526.733333334,
            "unit": "ns",
            "range": "± 105384.58265624609"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 344950052.3333333,
            "unit": "ns",
            "range": "± 2980350.0366350147"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "49699333+dependabot[bot]@users.noreply.github.com",
            "name": "dependabot[bot]",
            "username": "dependabot[bot]"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "3b89996047d2fad0406d5c10191f096c00822329",
          "message": "Bump the dotnet-dependencies group with 8 updates (#800)\n\nBumps dotnet-reportgenerator-globaltool from 5.6.2 to 5.6.3\nBumps jetbrains.resharper.globaltools from 2026.3.0.2 to 2026.3.1\nBumps Meziantou.Analyzer from 3.0.344 to 3.0.353\nBumps Microsoft.Bcl.AsyncInterfaces from 11.0.0 to 11.0.1\nBumps Microsoft.Extensions.Logging.Abstractions from 11.0.0 to 11.0.1\nBumps Microsoft.NET.Test.Sdk from 18.12.0 to 18.13.0\nBumps Microsoft.VisualStudio.Threading.Analyzers from 18.12.1 to 18.13.4\nBumps nuget-license from 4.0.19 to 4.0.20\n\n---\nupdated-dependencies:\n- dependency-name: dotnet-reportgenerator-globaltool\n  dependency-version: 5.6.3\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: jetbrains.resharper.globaltools\n  dependency-version: 2026.3.1\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Meziantou.Analyzer\n  dependency-version: 3.0.353\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.Bcl.AsyncInterfaces\n  dependency-version: 11.0.1\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.Extensions.Logging.Abstractions\n  dependency-version: 11.0.1\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.NET.Test.Sdk\n  dependency-version: 18.13.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.VisualStudio.Threading.Analyzers\n  dependency-version: 18.13.4\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: nuget-license\n  dependency-version: 4.0.20\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n...\n\nSigned-off-by: dependabot[bot] <support@github.com>\nCo-authored-by: dependabot[bot] <49699333+dependabot[bot]@users.noreply.github.com>",
          "timestamp": "2026-12-11T21:39:02-05:00",
          "tree_id": "94aead9e6a4f08afbb4f993f6f5f639955837474",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/3b89996047d2fad0406d5c10191f096c00822329"
        },
        "date": 1797043371394,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7299609.432291667,
            "unit": "ns",
            "range": "± 11459.107501195645"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 7342793.385416667,
            "unit": "ns",
            "range": "± 25872.238400573293"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1347295.6223958333,
            "unit": "ns",
            "range": "± 47461.28275036741"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1990917.4739583333,
            "unit": "ns",
            "range": "± 4923.959678778171"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 2162836.0859375,
            "unit": "ns",
            "range": "± 17344.19987988283"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5322341.270833333,
            "unit": "ns",
            "range": "± 42706.35489830634"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 9145998.625,
            "unit": "ns",
            "range": "± 51111.17458058541"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 6107509.510416667,
            "unit": "ns",
            "range": "± 36307.04877147021"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 45948442.96969697,
            "unit": "ns",
            "range": "± 580397.370897373"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 92107607.66666667,
            "unit": "ns",
            "range": "± 1440159.0399401495"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 47516872.75757576,
            "unit": "ns",
            "range": "± 736583.0771741262"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2005847.3203125,
            "unit": "ns",
            "range": "± 6739.162864667696"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3259602.6588541665,
            "unit": "ns",
            "range": "± 281251.4091408482"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3000047.21875,
            "unit": "ns",
            "range": "± 413945.0326927214"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6608062.252604167,
            "unit": "ns",
            "range": "± 21656.696148391173"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 12029432.921875,
            "unit": "ns",
            "range": "± 210216.2680577503"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7327957.453125,
            "unit": "ns",
            "range": "± 114748.73435385368"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 54524342,
            "unit": "ns",
            "range": "± 3611518.5510725263"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 122712472,
            "unit": "ns",
            "range": "± 5749711.81512439"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 52005789.666666664,
            "unit": "ns",
            "range": "± 4028924.040423489"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 7977.133148193359,
            "unit": "ns",
            "range": "± 114.0242544790541"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 748492.5862630209,
            "unit": "ns",
            "range": "± 2244.491268974902"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1380506.125,
            "unit": "ns",
            "range": "± 30393.29414111929"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5272323.440104167,
            "unit": "ns",
            "range": "± 38337.517537049585"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 45893387.03030303,
            "unit": "ns",
            "range": "± 221140.549348808"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 442345066.3333333,
            "unit": "ns",
            "range": "± 881206.3701184492"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "f4ce824425d176833253bca1fc328eb95d5e4216",
          "message": "fix(builder): validate option values at composition and replace destinations atomically (#862)\n\n- The path-mode extractor builder runs the constructor's option-value validation in Pipeline(), so an\n  empty Delimiter fails at composition as the comment says; the deprecated CsvExtractor.Delimiter\n  setter rejects null/empty, so the existing-instance builder mode fails up front too. (#811)\n- New internal AtomicFile.MoveOverwrite, shared by the checkpoint writer and CsvLoaderBuilder:\n  File.Move(overwrite) on every net5.0+ asset (was net8.0+), and on net462/netstandard a Move that\n  falls back to File.Replace when the destination exists, with no File.Exists check-then-act\n  window. (#812)\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-18T10:39:57-05:00",
          "tree_id": "1be132531c2985a161bea4717f52aa1d348a15e9",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/f4ce824425d176833253bca1fc328eb95d5e4216"
        },
        "date": 1797608690759,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 4619242.231770833,
            "unit": "ns",
            "range": "± 27130.99956516847"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 4705534.947916667,
            "unit": "ns",
            "range": "± 50025.044023984454"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1005936.3020833334,
            "unit": "ns",
            "range": "± 79524.8432160469"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1416713.9270833333,
            "unit": "ns",
            "range": "± 71361.17207987724"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1402648.1458333333,
            "unit": "ns",
            "range": "± 140601.88366073256"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3587187.3190104165,
            "unit": "ns",
            "range": "± 2752.7637754781645"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4961505.059895833,
            "unit": "ns",
            "range": "± 27860.829890320718"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4590978.747395833,
            "unit": "ns",
            "range": "± 79545.46207799386"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 29607703.625,
            "unit": "ns",
            "range": "± 112749.13770553113"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 45553484.88888889,
            "unit": "ns",
            "range": "± 905400.9996061524"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 29898986.34375,
            "unit": "ns",
            "range": "± 195143.20526932055"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2458284.1328125,
            "unit": "ns",
            "range": "± 1069427.7427848696"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2774122.0338541665,
            "unit": "ns",
            "range": "± 378834.03026720864"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2649589.8072916665,
            "unit": "ns",
            "range": "± 340789.7965256097"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4593649.502604167,
            "unit": "ns",
            "range": "± 15968.225418709666"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 6662320.901041667,
            "unit": "ns",
            "range": "± 147813.40190378774"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 4815957.315104167,
            "unit": "ns",
            "range": "± 42400.73032760798"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 34978333.666666664,
            "unit": "ns",
            "range": "± 754336.912739777"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 54845892,
            "unit": "ns",
            "range": "± 2607106.715785994"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 37078234.44444445,
            "unit": "ns",
            "range": "± 2538142.6116997492"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 5575.636439005534,
            "unit": "ns",
            "range": "± 139.41827593264384"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 616394.3518880209,
            "unit": "ns",
            "range": "± 2423.5633246698508"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 938188.5618489584,
            "unit": "ns",
            "range": "± 6647.653064601427"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3519853.3580729165,
            "unit": "ns",
            "range": "± 5665.378574484874"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 30169336.208333332,
            "unit": "ns",
            "range": "± 217506.6904948395"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 298026296.3333333,
            "unit": "ns",
            "range": "± 1394196.505062713"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "ab5581d313e9c10691aadd873fd92ce8c4cd8765",
          "message": "ci: close fail-open gates and fix stale comments in protected CI config and gate scripts (#864)\n\n* ci: close fail-open gates and fix stale comments in protected CI config and gate scripts\n\n- DevSkim (pr.yaml + build-pr.ps1): SARIF output; ANY finding fails, as does a missing or\n  unparseable results file. Before, only text matching error/critical/high failed. (#825)\n- Protected Files Guard: capture the PR-files listing and fail when it errors or is empty, instead\n  of passing through a process substitution that hides the failure. (#826)\n- pr-benchmarks: write the delta to the job summary, and skip the comment upsert on fork PRs, whose\n  read-only token failed the job. (#836)\n- shadow.yaml: find the tracking issue by exact title, not an unquoted search. (#856)\n- release.yaml: trigger-docs waits for publish-nuget (a release with no packages still deploys\n  docs); the stray \"Publish to NuGet\" / \"Build and deploy documentation\" comments sit on their\n  jobs. (#831)\n- build-pr.ps1: fail when a test project's TFMs cannot be evaluated, when tests ran on a\n  coverage-collecting TFM but no coverage file exists, and when a ran assembly has no coverage row,\n  mirroring pr.yaml (#843); verify the gitleaks archive SHA-256 per platform and check the download\n  and extraction exit codes (#851).\n- changelog.ps1: take the PR number from a trailing \"(#N)\" or \"Merge pull request #N\" before the\n  first \"#N\" in the subject. (#853)\n- sourcelink.yaml / third-party-notices.ps1: describe the SDK's built-in SourceLink. (#852)\n- src .editorconfig: drop the RCS1194 suppression for CsvValidationException (it now has the standard\n  constructors) and the passed 2026-12-15 removal date (#813); tests/.editorconfig: the xUnit1051\n  note says the setting is inert here (#820).\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* ci: take the strict DevSkim change (#825) back out of this PR\n\nFailing on any DevSkim finding turns this PR red: it surfaces four findings already on main\n(pr.yaml:83 DS173237 on the pinned GITLEAKS_SHA256, cross-platform-differential.yaml:64 and\nlicense-audit/url-license-mappings.json:3 DS137138, samples/Wolfgang.Etl.Csv.Shadow/Program.cs:240\nDS148264) plus DS173237 on the new gitleaks SHA-256 pins in build-pr.ps1. Which rules or paths to\nexclude is a decision for #825; restore pr.yaml and the build-pr.ps1 DevSkim step to main.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-18T11:13:01-05:00",
          "tree_id": "a24177e87c5e36e85259ba95d24889effe18f323",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/ab5581d313e9c10691aadd873fd92ce8c4cd8765"
        },
        "date": 1797610591611,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5293505.1640625,
            "unit": "ns",
            "range": "± 23379.122231851394"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 4965376.2265625,
            "unit": "ns",
            "range": "± 20738.812641925164"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1118909.48828125,
            "unit": "ns",
            "range": "± 78680.08756425879"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1525823.7669270833,
            "unit": "ns",
            "range": "± 188067.7220955447"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1389749.7447916667,
            "unit": "ns",
            "range": "± 51202.41267573848"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4012323.9609375,
            "unit": "ns",
            "range": "± 6298.80948487552"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 6802252.140625,
            "unit": "ns",
            "range": "± 121913.83719404145"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4319007.390625,
            "unit": "ns",
            "range": "± 43429.02216236074"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 34981775.35555556,
            "unit": "ns",
            "range": "± 147160.8291308579"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 62654113.55555556,
            "unit": "ns",
            "range": "± 2806832.3731053383"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 35489166.77777778,
            "unit": "ns",
            "range": "± 1060592.0469212597"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1665093.2734375,
            "unit": "ns",
            "range": "± 47642.39116714713"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2912823.8046875,
            "unit": "ns",
            "range": "± 430383.73202767124"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 3697100.3984375,
            "unit": "ns",
            "range": "± 1171538.0594071497"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5195384.270833333,
            "unit": "ns",
            "range": "± 11566.842264550069"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 8588064.09375,
            "unit": "ns",
            "range": "± 143890.6256092045"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 5858566.307291667,
            "unit": "ns",
            "range": "± 91755.95500361848"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 36394305.28571429,
            "unit": "ns",
            "range": "± 83619.90989417057"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 82114438.16666667,
            "unit": "ns",
            "range": "± 1782805.974351551"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 47172503.666666664,
            "unit": "ns",
            "range": "± 1087780.4405409421"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 5938.003125508626,
            "unit": "ns",
            "range": "± 150.56548893886531"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 579703.1624348959,
            "unit": "ns",
            "range": "± 8546.839730242014"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 960629.2506510416,
            "unit": "ns",
            "range": "± 3525.3921434647295"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3996629.8984375,
            "unit": "ns",
            "range": "± 21346.3237766675"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 35074447.311111115,
            "unit": "ns",
            "range": "± 238222.25937989782"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 341629593,
            "unit": "ns",
            "range": "± 3579998.9939832385"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "cdb05c55f969cc5bc594fa6362a0f41e0e794c88",
          "message": "build(deps): take the non-protected bumps from #866 (#868)\n\n- nuget-license 4.0.20 -> 4.0.21, jetbrains.resharper.globaltools 2026.3.1 -> 2026.3.2 (.config/dotnet-tools.json)\n- Microsoft.CodeAnalysis.CSharp 5.12.0 -> 5.13.0 (benchmarks, Tests.Unit)\n\nLeaves the legacy-slot Microsoft.NET.Test.Sdk pin at 17.13.0: #866 moved it to 18.13.0,\nwhich errors on net5.0-net7.0 and netcoreapp3.1 (Test.Sdk 18 supports net8.0+ only).\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-19T14:16:05-05:00",
          "tree_id": "5d666529eec7338178c9613ab246558a61f28f0e",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/cdb05c55f969cc5bc594fa6362a0f41e0e794c88"
        },
        "date": 1797708000034,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6042708.8671875,
            "unit": "ns",
            "range": "± 21466.738566169617"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 5868205.03125,
            "unit": "ns",
            "range": "± 25060.997126416896"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1150407.4388020833,
            "unit": "ns",
            "range": "± 100277.25477409847"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1575166.8072916667,
            "unit": "ns",
            "range": "± 50789.46687833929"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1575631.5364583333,
            "unit": "ns",
            "range": "± 89318.9911566019"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 4627320.888020833,
            "unit": "ns",
            "range": "± 41606.860297158346"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 7839992.520833333,
            "unit": "ns",
            "range": "± 105136.33530628146"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4762954.4375,
            "unit": "ns",
            "range": "± 58228.99711007715"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 39647994.74358974,
            "unit": "ns",
            "range": "± 92765.60886775443"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 78256477,
            "unit": "ns",
            "range": "± 3764994.3488131226"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 39564049.94871795,
            "unit": "ns",
            "range": "± 223776.4263890703"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2167713.671875,
            "unit": "ns",
            "range": "± 286210.9418909537"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3121528.7890625,
            "unit": "ns",
            "range": "± 133368.08759715286"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2532220.2890625,
            "unit": "ns",
            "range": "± 116250.14785315508"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 5909672.700520833,
            "unit": "ns",
            "range": "± 131510.64757517865"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 9859148.5625,
            "unit": "ns",
            "range": "± 409673.62434859807"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 6885320.4375,
            "unit": "ns",
            "range": "± 134184.20542774908"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 42174493.416666664,
            "unit": "ns",
            "range": "± 773422.3474147291"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 90047941.5,
            "unit": "ns",
            "range": "± 4425359.437318312"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 50125946.44444444,
            "unit": "ns",
            "range": "± 746147.2758447095"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 6161.624908447266,
            "unit": "ns",
            "range": "± 51.40596291294443"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 672497.5546875,
            "unit": "ns",
            "range": "± 7597.434279696337"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1092521.521484375,
            "unit": "ns",
            "range": "± 28152.450290442415"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 4769763.981770833,
            "unit": "ns",
            "range": "± 55475.5565791915"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 38827611.23076923,
            "unit": "ns",
            "range": "± 605579.4871033153"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 396046320.3333333,
            "unit": "ns",
            "range": "± 12138363.801766131"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "faec239777b8dde6410f9e8a464d3f861c26d26e",
          "message": "fix(logging): log out-of-window skips with their own events, not 'Skipped item N of SkipItemCount' (#819) (#871)\n\nUnknown-discriminator and unmapped-runtime-type skips now log EventId 4\nSkippedUnmappedRecord; a null bound record logs EventId 15 SkippedNullRecord.\nSkippedItem (EventId 2) stays for the SkipItemCount window only.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-19T20:34:59-05:00",
          "tree_id": "c3bd1e02c3d986a68e1db1d6ffe6b4e26feed01e",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/faec239777b8dde6410f9e8a464d3f861c26d26e"
        },
        "date": 1797730737067,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 7016656.505208333,
            "unit": "ns",
            "range": "± 51087.18437751978"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6868117.328125,
            "unit": "ns",
            "range": "± 182383.7173715646"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1294279.2109375,
            "unit": "ns",
            "range": "± 89632.56297391128"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 2481927.5520833335,
            "unit": "ns",
            "range": "± 15803.241030974918"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1578052.6223958333,
            "unit": "ns",
            "range": "± 97984.58906410291"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5167652.197916667,
            "unit": "ns",
            "range": "± 11727.894417771058"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 7784411.359375,
            "unit": "ns",
            "range": "± 285507.0052450719"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 6053169.135416667,
            "unit": "ns",
            "range": "± 51722.396455988106"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 48022370.18181818,
            "unit": "ns",
            "range": "± 56643.716183767945"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 93386101.66666667,
            "unit": "ns",
            "range": "± 4302184.518930974"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 47969610.72727273,
            "unit": "ns",
            "range": "± 524070.5183783268"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2022516.8802083333,
            "unit": "ns",
            "range": "± 2820.510091171061"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3355483.0182291665,
            "unit": "ns",
            "range": "± 236199.35586539021"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2926852.2135416665,
            "unit": "ns",
            "range": "± 34565.321460701925"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6545348.825520833,
            "unit": "ns",
            "range": "± 11237.971956831669"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 11706295.604166666,
            "unit": "ns",
            "range": "± 246212.77614094745"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7199742.557291667,
            "unit": "ns",
            "range": "± 169508.4386662927"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 50088306.833333336,
            "unit": "ns",
            "range": "± 388300.30470961944"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 107990674,
            "unit": "ns",
            "range": "± 5433032.639098812"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 51756206,
            "unit": "ns",
            "range": "± 2506459.8170256657"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 7511.232027689616,
            "unit": "ns",
            "range": "± 173.05012971768676"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 741473.9235026041,
            "unit": "ns",
            "range": "± 3340.1946156996073"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1328091.2721354167,
            "unit": "ns",
            "range": "± 75467.90449379841"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5318227.401041667,
            "unit": "ns",
            "range": "± 36262.35453565787"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 46370387.78787879,
            "unit": "ns",
            "range": "± 349851.2890314083"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 448101822.6666667,
            "unit": "ns",
            "range": "± 647007.1728461233"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "87db53990c0d3f82f1057bc68833553839d1fd94",
          "message": "refactor: retire per-component progress-timer plumbing (TestKit timer harness) (#873)\n\nTestKit's ManualProgressTimerCore + WithManualProgressTimer(...) drives the\nbase classes' timer core directly, so the per-component injection seam is dead.\n\nRetired on both CsvExtractor and CsvLoader:\n- the internal (stream, IProgressTimer timer, ILogger? logger) constructor\n- the private IProgressTimer? _progressTimer field\n- the private int _progressTimerWired flag\n- the protected override CreateProgressTimer(...)\n\nThe base class's default CreateProgressTimer is inherited unchanged, so runtime\nbehaviour is identical. The overrides were on sealed types and never appeared in\nthe PublicAPI baselines; dotnet pack against the 0.12.0 PackageValidation\nbaseline reports no CP0002/CP0008.\n\nTests:\n- timer-tick tests (extractor/loader \"reports progress each time it ticks\",\n  \"reports the last line read\", loader line-number tests) now use\n  ManualProgressTimerCore + WithManualProgressTimer and Tick() instead of the\n  internal ctor + ManualProgressTimer.Fire()\n- the loader line-number helper builds through the public options constructor,\n  dropping its CS0618 pragma\n- removed the six Internal_constructor_* tests, which exercised only the retired\n  constructor; their public-constructor equivalents remain\n- docs/review/flows.md I3/F3 updated\n\nRefs Chris-Wolfgang/ETL-Abstractions#352\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-21T10:02:11-05:00",
          "tree_id": "e209f8867a2071382fcc656985736d1dacc3fa1c",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/87db53990c0d3f82f1057bc68833553839d1fd94"
        },
        "date": 1797865553982,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 4599785.130208333,
            "unit": "ns",
            "range": "± 2026.9237985137188"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 4694456.072916667,
            "unit": "ns",
            "range": "± 9189.306251683387"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1119202.9934895833,
            "unit": "ns",
            "range": "± 111065.1206710184"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1396598.1393229167,
            "unit": "ns",
            "range": "± 189879.61108953666"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1385486.2434895833,
            "unit": "ns",
            "range": "± 121773.38138282171"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3594548.5494791665,
            "unit": "ns",
            "range": "± 19363.44306939257"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4773649.140625,
            "unit": "ns",
            "range": "± 47616.60013659031"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4301103.770833333,
            "unit": "ns",
            "range": "± 70785.68796231336"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 27724689.041666668,
            "unit": "ns",
            "range": "± 183726.19170882113"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 48580299,
            "unit": "ns",
            "range": "± 1116897.486096792"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 29228182.625,
            "unit": "ns",
            "range": "± 291376.60721991945"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1505443.7213541667,
            "unit": "ns",
            "range": "± 104012.3878176707"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2014649.05078125,
            "unit": "ns",
            "range": "± 127178.73637320718"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 1911208.4869791667,
            "unit": "ns",
            "range": "± 94492.86698559955"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4441362.932291667,
            "unit": "ns",
            "range": "± 3363.8695113115896"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 6721855.020833333,
            "unit": "ns",
            "range": "± 133652.4790102581"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 5171627.645833333,
            "unit": "ns",
            "range": "± 238715.76129172018"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 32530842.666666668,
            "unit": "ns",
            "range": "± 1534205.9429908143"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 54395560.44444445,
            "unit": "ns",
            "range": "± 2528011.979578604"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 35968184.77777778,
            "unit": "ns",
            "range": "± 2312954.906285568"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 4668.76459757487,
            "unit": "ns",
            "range": "± 111.26169344654612"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 620114.0348307291,
            "unit": "ns",
            "range": "± 2770.200996043533"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1109531.5559895833,
            "unit": "ns",
            "range": "± 139097.2099300854"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3588049.2799479165,
            "unit": "ns",
            "range": "± 9438.627294792212"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 29991790.302083332,
            "unit": "ns",
            "range": "± 114089.29891383213"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 299951643,
            "unit": "ns",
            "range": "± 1404915.595457962"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "8040f658a03b202228e077f26a9b87b06b939474",
          "message": "build(deps): bump Etl Abstractions/TestKit to 0.30.0, keep the 17.x Test.Sdk line (#928)\n\n* build(deps): take #926's updates except the 17.x Test.Sdk line\n\nApplies Dependabot #926's non-protected updates from main:\n- Wolfgang.Etl.Abstractions, Wolfgang.Etl.TestKit, Wolfgang.Etl.TestKit.Xunit 0.29.0 -> 0.30.0\n- dotnet-reportgenerator-globaltool 5.6.3 -> 5.6.4\n- dotnet-symbol 10.0.750501 -> 11.0.756701\n\nKeeps the netcoreapp3.1/net5.0-net7.0 Microsoft.NET.Test.Sdk reference on\n17.13.0: #926 moved it to 18.13.0, which does not support those TFMs and\nfailed Stage 1 (run 51824071079). Adds a dependabot ignore for that line,\nmatching ETL-Json. Meziantou.Analyzer (Directory.Build.props, protected)\ngoes in its own PR.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* build(deps): move the dotnet-tools.json bumps to #927\n\n.config/dotnet-tools.json is a protected file here, so the Protected Files\nGuard rejects it alongside other changes. It now goes in the\nprotected-only PR with Directory.Build.props.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-26T15:23:15-05:00",
          "tree_id": "c20ca5d0b8527187265792e4f9487a9bcff24193",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/8040f658a03b202228e077f26a9b87b06b939474"
        },
        "date": 1798316836960,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 3930809.9635416665,
            "unit": "ns",
            "range": "± 147755.80989776165"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 4271738.03125,
            "unit": "ns",
            "range": "± 451314.8768363098"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 961703.9192708334,
            "unit": "ns",
            "range": "± 110208.44859408004"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1434369.44921875,
            "unit": "ns",
            "range": "± 27412.730465812656"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1187678.58203125,
            "unit": "ns",
            "range": "± 43200.65890037688"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3039777.3125,
            "unit": "ns",
            "range": "± 58559.35559971998"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4255563.388020833,
            "unit": "ns",
            "range": "± 69153.26426841243"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 3305023.5494791665,
            "unit": "ns",
            "range": "± 47723.177735256686"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 25236785.583333332,
            "unit": "ns",
            "range": "± 147483.69673995278"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 37749206.38095238,
            "unit": "ns",
            "range": "± 3088317.495781568"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 25287724.270833332,
            "unit": "ns",
            "range": "± 231789.37426627497"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 1350583.5533854167,
            "unit": "ns",
            "range": "± 71097.59260642754"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 2214380.4231770835,
            "unit": "ns",
            "range": "± 72935.40314092327"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2582850.1666666665,
            "unit": "ns",
            "range": "± 95653.65957807109"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 3994243.8645833335,
            "unit": "ns",
            "range": "± 72184.78534171639"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 6496409.229166667,
            "unit": "ns",
            "range": "± 100572.63717129744"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 4197782.182291667,
            "unit": "ns",
            "range": "± 121779.42758036395"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 26983370.958333332,
            "unit": "ns",
            "range": "± 1781777.223034098"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 54564925.55555555,
            "unit": "ns",
            "range": "± 5862498.093710342"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 32113146.31111111,
            "unit": "ns",
            "range": "± 1332423.4639565994"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 4829.532221476237,
            "unit": "ns",
            "range": "± 299.14527614875965"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 506500.6292317708,
            "unit": "ns",
            "range": "± 3857.4332282750906"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 981591.6484375,
            "unit": "ns",
            "range": "± 122893.08399981572"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 2973870.8138020835,
            "unit": "ns",
            "range": "± 119673.07351511063"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 25148167.104166668,
            "unit": "ns",
            "range": "± 278666.67971339106"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 246647770.33333334,
            "unit": "ns",
            "range": "± 5945658.18508767"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "e96e99d133a9868a7be4e1514d697261b0185757",
          "message": "ci: close three gaps Copilot found in the protected config (#977 review)\n\n- protected-files: exempt a Dependabot commit only when web-flow (GitHub) committed it, not merely when its signature is valid. Someone with push access could keep dependabot[bot] as the author and sign with their own key.\n- cross-platform-differential: fail when the TRX has no UnitTestResult, and require a real TestName=Outcome row in the baseline. A zero-test run wrote a lone '=' line, which passed the size check.\n- release: derive prerelease from the tag when publishing, so a UI-saved RC draft left unchecked is not published as stable and latest.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-31T20:38:04-05:00",
          "tree_id": "c077c95992f773c1e5c278ffc70cff85d103439e",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/e96e99d133a9868a7be4e1514d697261b0185757"
        },
        "date": 1798767753614,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 6921610.9140625,
            "unit": "ns",
            "range": "± 4468.362481087466"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 6762828.2265625,
            "unit": "ns",
            "range": "± 20713.13027853902"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 1279075.0052083333,
            "unit": "ns",
            "range": "± 71471.83996369434"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 1972623.6614583333,
            "unit": "ns",
            "range": "± 32369.743052040856"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 1622304.0559895833,
            "unit": "ns",
            "range": "± 74114.26206041659"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 5114058.940104167,
            "unit": "ns",
            "range": "± 10840.59603421484"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 9105017.255208334,
            "unit": "ns",
            "range": "± 95664.67324741792"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 5504578.822916667,
            "unit": "ns",
            "range": "± 113694.83235307828"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 46566511.09090909,
            "unit": "ns",
            "range": "± 682619.8203556265"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 93825410.33333333,
            "unit": "ns",
            "range": "± 7086232.582431679"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 46096821.96969697,
            "unit": "ns",
            "range": "± 628164.1436187701"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 2002574.48046875,
            "unit": "ns",
            "range": "± 9093.808172753588"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 3261680.9713541665,
            "unit": "ns",
            "range": "± 152528.52785300976"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 2854152.1822916665,
            "unit": "ns",
            "range": "± 191462.64017513546"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 6463149.986979167,
            "unit": "ns",
            "range": "± 21145.181797887348"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 11257983.833333334,
            "unit": "ns",
            "range": "± 177506.10139781877"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 7227306.390625,
            "unit": "ns",
            "range": "± 172909.33235600265"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 52972977.166666664,
            "unit": "ns",
            "range": "± 571580.6819680694"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 112254835,
            "unit": "ns",
            "range": "± 14858522.568500308"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 49757383.21212121,
            "unit": "ns",
            "range": "± 112030.73146196836"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 7557.70295715332,
            "unit": "ns",
            "range": "± 56.55602056947831"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 753730.7164713541,
            "unit": "ns",
            "range": "± 6433.288239463763"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 1327635.04296875,
            "unit": "ns",
            "range": "± 84770.11115100041"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 5252482.869791667,
            "unit": "ns",
            "range": "± 29605.258250006547"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 46137180.57575757,
            "unit": "ns",
            "range": "± 237450.47798013286"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 465487041.3333333,
            "unit": "ns",
            "range": "± 639365.8509619773"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "85f51bf003039540f8e57ce65a509af9747154d1",
          "message": "release: v0.13.0\n\nMINOR bump from 0.12.0: six breaking changes (a 0.x breaking change is a minor bump), two features, seventeen fixes. Assembles the 45 changelog fragments into CHANGELOG.md with scripts/changelog.ps1 and removes them. PublicAPI.Unshipped.txt files were already empty; PackageValidationBaselineVersion stays 0.12.0 until 0.13.0 is on the NuGet CDN.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n(cherry picked from commit f7b721a07539aed9a88c5ac01ea722f01c64829c)",
          "timestamp": "2026-12-31T23:55:19-05:00",
          "tree_id": "6a03822d01045388fe37a0ce24b281b896c3bde6",
          "url": "https://github.com/Chris-Wolfgang/ETL-Csv/commit/85f51bf003039540f8e57ce65a509af9747154d1"
        },
        "date": 1798779806862,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Extract_Memory(RecordCount: 10000)",
            "value": 5127515.966145833,
            "unit": "ns",
            "range": "± 35096.242427193276"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.DateTimeBenchmarks.Load_Memory(RecordCount: 10000)",
            "value": 4073347.765625,
            "unit": "ns",
            "range": "± 171043.3420480108"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 1000)",
            "value": 395409.294921875,
            "unit": "ns",
            "range": "± 1102.0650297416148"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 1000)",
            "value": 510424.8307291667,
            "unit": "ns",
            "range": "± 20449.560379847022"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 1000)",
            "value": 545308.1927083334,
            "unit": "ns",
            "range": "± 42002.138879564896"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 10000)",
            "value": 3878062.5065104165,
            "unit": "ns",
            "range": "± 12009.041369425973"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 10000)",
            "value": 4507488.174479167,
            "unit": "ns",
            "range": "± 36502.84988557161"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 10000)",
            "value": 4226502.497395833,
            "unit": "ns",
            "range": "± 89462.45012353528"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.Memory_TextReader(RecordCount: 100000)",
            "value": 37819586.666666664,
            "unit": "ns",
            "range": "± 111660.71222718997"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_1KB(RecordCount: 100000)",
            "value": 57158796.166666664,
            "unit": "ns",
            "range": "± 4058626.9456938677"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.ExtractorBenchmarks.File_TextReader_64KB(RecordCount: 100000)",
            "value": 40189573.5,
            "unit": "ns",
            "range": "± 163249.18331572137"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 1000)",
            "value": 389563.73649088544,
            "unit": "ns",
            "range": "± 737.7290839391742"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 1000)",
            "value": 731180.9283854166,
            "unit": "ns",
            "range": "± 26722.746645494197"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 1000)",
            "value": 704486.1692708334,
            "unit": "ns",
            "range": "± 114268.01111277025"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 10000)",
            "value": 4034237.2265625,
            "unit": "ns",
            "range": "± 23609.18002276036"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 10000)",
            "value": 5986050.075520833,
            "unit": "ns",
            "range": "± 68314.30537562036"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 10000)",
            "value": 4191505.3359375,
            "unit": "ns",
            "range": "± 45495.356633069336"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.Memory_TextWriter(RecordCount: 100000)",
            "value": 38386347.78571429,
            "unit": "ns",
            "range": "± 1261554.237120189"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_1KB(RecordCount: 100000)",
            "value": 61201489.5,
            "unit": "ns",
            "range": "± 3367694.3344394765"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.LoaderBenchmarks.File_TextWriter_64KB(RecordCount: 100000)",
            "value": 37991345.90476191,
            "unit": "ns",
            "range": "± 377263.5062359397"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 0)",
            "value": 4249.991058349609,
            "unit": "ns",
            "range": "± 29.11122382043082"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1)",
            "value": 5729.622149149577,
            "unit": "ns",
            "range": "± 56.88601477681271"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000)",
            "value": 386147.18408203125,
            "unit": "ns",
            "range": "± 2048.983513088033"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 10000)",
            "value": 3937821.1979166665,
            "unit": "ns",
            "range": "± 3479.2963957625457"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 100000)",
            "value": 39215760.61538461,
            "unit": "ns",
            "range": "± 29463.288816148808"
          },
          {
            "name": "Wolfgang.Etl.Csv.Benchmarks.MemoryDeltaBenchmarks.Extract_MemoryDelta(RecordCount: 1000000)",
            "value": 401657999,
            "unit": "ns",
            "range": "± 2602308.1963956538"
          }
        ]
      }
    ]
  }
}