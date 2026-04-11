using System.Diagnostics;
using System.Text.Json;

namespace DotNetWorkload
{
    internal static class Program
    {
        public static void Main(string[] _)
        {
            var stopwatch = Stopwatch.StartNew();

            var currentProcess = Process.GetCurrentProcess();
            Console.WriteLine($"Process {currentProcess.ProcessName} (ID: {currentProcess.Id}) started.");

            double result = 0;
            for (var i = 0; i < int.MaxValue; i++)
            {
                result += Math.Sqrt(i);
            }

            Console.WriteLine($"Calculation result: {result}");

            CreatePersonObjectList(1000000, new Random());
            CreatePersonObjectDictionary(1000000, new Random());
            CreatePersonObjectJsonList(1000000, new Random());
            CreatePersonStructList(1000000, new Random());
            CreatePersonStructDictionary(1000000, new Random());
            CreatePersonStructJsonList(1000000, new Random());

            stopwatch.Stop();
            var executionResult = new ExecutionResult { ExecutionTimeMs = stopwatch.ElapsedMilliseconds };
            Console.WriteLine($"{JsonSerializer.Serialize(executionResult, SourceGenerationContext.Default.ExecutionResult)}");

            Thread.Sleep(TimeSpan.FromSeconds(5));
        }

        private static PersonObject CreatePersonObject(Random random)
        {
            return new PersonObject
                   {
                       Id = Guid.NewGuid(),
                       FirstName = Guid.NewGuid().ToString(),
                       LastName = Guid.NewGuid().ToString(),
                       Age = random.Next(1, 101),
                       Height = random.NextDouble() * 100,
                       IsAdult = random.Next(0, 1) != 0,
                   };
        }

        private static void CreatePersonObjectList(int numberOfPeople, Random random)
        {
            var people = new List<PersonObject>();
            for (var i = 0; i < numberOfPeople; i++)
            {
                people.Add(CreatePersonObject(random));
            }

            Console.WriteLine($"Assigned {people.Count} person objects to a list");
        }

        private static void CreatePersonObjectDictionary(int numberOfPeople, Random random)
        {
            var peopleById = new Dictionary<Guid, PersonObject>();
            for (var i = 0; i < numberOfPeople; i++)
            {
                var person = CreatePersonObject(random);
                peopleById.TryAdd(person.Id, person);
            }

            Console.WriteLine($"Assigned {peopleById.Count} person objects to a dictionary");
        }

        private static void CreatePersonObjectJsonList(int numberOfPeople, Random random)
        {
            var people = new List<string>();
            for (var i = 0; i < numberOfPeople; i++)
            {
                people.Add(JsonSerializer.Serialize(CreatePersonObject(random), SourceGenerationContext.Default.PersonObject));
            }

            Console.WriteLine($"Assigned {people.Count} JSON serialized person objects to a list");
        }

        private static PersonStruct CreatePersonStruct(Random random)
        {
            return new PersonStruct
                   {
                       Id = Guid.NewGuid(),
                       FirstName = Guid.NewGuid().ToString(),
                       LastName = Guid.NewGuid().ToString(),
                       Age = random.Next(1, 101),
                       Height = random.NextDouble() * 100,
                       IsAdult = random.Next(0, 1) != 0,
                   };
        }

        private static void CreatePersonStructList(int numberOfPeople, Random random)
        {
            var people = new List<PersonStruct>();
            for (var i = 0; i < numberOfPeople; i++)
            {
                people.Add(CreatePersonStruct(random));
            }

            Console.WriteLine($"Assigned {people.Count} person structs to a list");
        }

        private static void CreatePersonStructDictionary(int numberOfPeople, Random random)
        {
            var peopleById = new Dictionary<Guid, PersonStruct>();
            for (var i = 0; i < numberOfPeople; i++)
            {
                var person = CreatePersonStruct(random);
                peopleById.TryAdd(person.Id, person);
            }

            Console.WriteLine($"Assigned {peopleById.Count} person structs to a dictionary");
        }

        private static void CreatePersonStructJsonList(int numberOfPeople, Random random)
        {
            var people = new List<string>();
            for (var i = 0; i < numberOfPeople; i++)
            {
                people.Add(JsonSerializer.Serialize(CreatePersonStruct(random), SourceGenerationContext.Default.PersonStruct));
            }

            Console.WriteLine($"Assigned {people.Count} JSON serialized person structs to a list");
        }
    }
}