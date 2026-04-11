// See https://aka.ms/new-console-template for more information

using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace PerformanceProfiler
{
    internal static class Program
    {
        public static void Main(string[] _)
        {
            var apps = GetAppsToBenchmark();
            if (apps == null || apps.Length == 0)
            {
                Console.WriteLine("No apps found in appsettings.json");
                return;
            }

            if (OperatingSystem.IsWindows())
            {
                for (var i = 0; i < apps.Length; i++)
                {
                    apps[i] = $"{apps[i]}.exe";
                }
            }

            Console.WriteLine("Enter the path to the folder containing the apps (. for current folder):");
            var appFolder = Console.ReadLine();
            if (appFolder == null)
            {
                Console.WriteLine("No folder path entered");
                return;
            }

            if (!Directory.Exists(appFolder))
            {
                Console.WriteLine("Folder does not exist");
                return;
            }

            Console.WriteLine("Enter the number of times to run each app:");
            var timesToRunCount = Convert.ToInt32(Console.ReadLine());
            var startupTimesMsByApp = new Dictionary<string, long[]>();
            var executionTimesMsByApp = new Dictionary<string, long[]>();
            var totalTimesMsByApp = new Dictionary<string, long[]>();
            var cpuTimeMsByApp = new Dictionary<string, long[]>();
            var peakWorkingSetsMbByApp = new Dictionary<string, double[]>();
            var binarySizesKibByApp = new Dictionary<string, long>();
            foreach (var app in apps)
            {
                startupTimesMsByApp[app] = new long[timesToRunCount];
                executionTimesMsByApp[app] = new long[timesToRunCount];
                totalTimesMsByApp[app] = new long[timesToRunCount];
                cpuTimeMsByApp[app] = new long[timesToRunCount];
                peakWorkingSetsMbByApp[app] = new double[timesToRunCount];
            }

            Console.WriteLine("Benchmarking");
            for (var iteration = 0; iteration < timesToRunCount; iteration++)
            {
                foreach (var app in apps)
                {
                    var appPath = OperatingSystem.IsWindows() ? $"{appFolder}\\{app}" : $"{appFolder}/{app}";
                    binarySizesKibByApp[app] = new FileInfo(appPath).Length / 1024;

                    BenchmarkApp(app,
                                 appPath,
                                 iteration,
                                 startupTimesMsByApp,
                                 executionTimesMsByApp,
                                 totalTimesMsByApp,
                                 cpuTimeMsByApp,
                                 peakWorkingSetsMbByApp);
                }
            }

            WriteResultsToCsv(apps,
                              startupTimesMsByApp,
                              executionTimesMsByApp,
                              totalTimesMsByApp,
                              cpuTimeMsByApp,
                              peakWorkingSetsMbByApp,
                              binarySizesKibByApp);

            Console.WriteLine("Press any key to exit");
            Console.ReadLine();
        }

        private static string[]? GetAppsToBenchmark()
        {
            var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json", false, true).Build();

            return config.GetSection("Apps").Get<string[]>();
        }

        private static void BenchmarkApp(string app,
                                         string appPath,
                                         int iteration,
                                         Dictionary<string, long[]> startupTimesMsByApp,
                                         Dictionary<string, long[]> executionTimesMsByApp,
                                         Dictionary<string, long[]> totalTimesMsByApp,
                                         Dictionary<string, long[]> cpuTimeMsByApp,
                                         Dictionary<string, double[]> peakWorkingSetsMbByApp)
        {
            Console.WriteLine($"Run {iteration + 1} for {app}");
            var processStartInfo = new ProcessStartInfo
                                   {
                                       FileName = appPath,
                                       RedirectStandardOutput = true,
                                       UseShellExecute = false,
                                       CreateNoWindow = true,
                                   };

            using var process = new Process();
            process.StartInfo = processStartInfo;

            var stopwatch = Stopwatch.StartNew();
            process.Start();

            while (process.StandardOutput.ReadLine() is { } output)
            {
                try
                {
                    var result = JsonSerializer.Deserialize<ExecutionResult>(output);
                    if (result == null)
                    {
                        continue;
                    }

                    stopwatch.Stop();
                    startupTimesMsByApp[app][iteration] = stopwatch.ElapsedMilliseconds - result.ExecutionTimeMs;
                    executionTimesMsByApp[app][iteration] = result.ExecutionTimeMs;
                    totalTimesMsByApp[app][iteration] = stopwatch.ElapsedMilliseconds;
                    cpuTimeMsByApp[app][iteration] = (long)process.TotalProcessorTime.TotalMilliseconds;
                    peakWorkingSetsMbByApp[app][iteration] = (double)process.PeakWorkingSet64 / 1024 / 1024;

                    process.Kill();
                }
                catch (JsonException)
                {
                    // Ignore non-JSON lines
                }
            }
        }

        private static void WriteResultsToCsv(string[] apps,
                                              Dictionary<string, long[]> startupTimesMsByApp,
                                              Dictionary<string, long[]> executionTimesMsByApp,
                                              Dictionary<string, long[]> totalTimesMsByApp,
                                              Dictionary<string, long[]> cpuTimeMsByApp,
                                              Dictionary<string, double[]> workingSetsMbByApp,
                                              Dictionary<string, long> binarySizesByApp)
        {
            var resultFilePath = OperatingSystem.IsWindows() ? ".\\benchmark_results.csv" : "./benchmark_results.csv";
            using (var writer = new StreamWriter(resultFilePath))
            {
                writer.WriteLine("App,Metric,Mean,Min,Max,Total");
                foreach (var app in apps)
                {
                    writer.WriteLine($"{app},Startup Time (ms),{Math.Round(startupTimesMsByApp[app].Average(), 0)},{startupTimesMsByApp[app].Min()},{startupTimesMsByApp[app].Max()},N/A");
                }

                foreach (var app in apps)
                {
                    writer.WriteLine($"{app},Execution Time (ms),{Math.Round(executionTimesMsByApp[app].Average(), 0)},{executionTimesMsByApp[app].Min()},{executionTimesMsByApp[app].Max()},N/A");
                }

                foreach (var app in apps)
                {
                    writer.WriteLine($"{app},Total Time (ms),{Math.Round(totalTimesMsByApp[app].Average(), 0)},{totalTimesMsByApp[app].Min()},{totalTimesMsByApp[app].Max()},N/A");
                }

                foreach (var app in apps)
                {
                    writer.WriteLine($"{app}, CPU Time (ms),{Math.Round(cpuTimeMsByApp[app].Average(), 0)},{cpuTimeMsByApp[app].Min()},{cpuTimeMsByApp[app].Max()},N/A");
                }

                foreach (var app in apps)
                {
                    writer.WriteLine($"{app},Peak Working Set (MiB),{Math.Round(workingSetsMbByApp[app].Average(), 2)},{Math.Round(workingSetsMbByApp[app].Min(), 2)},{Math.Round
                        (workingSetsMbByApp[app].Max(), 2)},N/A");
                }

                foreach (var app in apps)
                {
                    writer.WriteLine($"{app},Binary Size (KiB),N/A,N/A,N/A,{binarySizesByApp[app]}");
                }
            }

            Console.WriteLine($"CSV file saved: {resultFilePath}");
        }
    }
}