using System.Diagnostics;
using System.Text.Json;
using DotNetLight;

var sw = Stopwatch.StartNew();
var currentProcess = Process.GetCurrentProcess();
Console.WriteLine($"Process {currentProcess.ProcessName} (ID: {currentProcess.Id}) started.");
sw.Stop();

var executionResult = new ExecutionResult { ExecutionTimeMs = sw.ElapsedMilliseconds };
Console.WriteLine($"{JsonSerializer.Serialize(executionResult, DotNetLight.SourceGenerationContext.Default.ExecutionResult)}");

Thread.Sleep(TimeSpan.FromSeconds(150));