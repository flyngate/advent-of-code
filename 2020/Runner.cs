namespace AdventOfCode;

record struct Configuration(string TargetDay, string TargetMethod);

class Runner
{
    public static void Main(string[] args)
    {
        var configuration = ReadConfiguration();
        var targetDay = configuration.TargetDay;
        var targetMethod = configuration.TargetMethod;
        var inputPath = args[0];

        var solution = GetSolution(targetDay, targetMethod);
        var input = ReadInput(inputPath);
        var result = RunSolution(solution, targetMethod, input);

        Console.WriteLine(result);
    }

    static object GetSolution(string day, string methodName)
    {
        var name = $"AdventOfCode.Day{day.PadLeft(2, '0')}.Solution";
        var type = Type.GetType(name) ?? throw new Exception($"Solution `{name}` not found.");

        return Activator.CreateInstance(type) ?? throw new Exception("Can't create instance.");
    }

    static object RunSolution(object solution, string methodName, string input)
    {
        var type = solution.GetType();
        var methodInfo = type.GetMethod(methodName) ?? throw new Exception($"Can't get method info for `{methodName}`.");

        return methodInfo.Invoke(solution, [input]);
    }

    static string ReadInput(string inputPath)
    {
        return File.ReadAllText(inputPath).TrimEnd();
    }

    static Configuration ReadConfiguration()
    {
        var dict = File.ReadAllText(".env")
            .Trim()
            .Split("\n")
            .Where(line => line.Length > 0)
            .Select(line => line.Split("=", 2))
            .Select(kv => new KeyValuePair<string, string>(kv[0], kv[1]))
            .ToDictionary();
        
        return new Configuration(
            dict["TARGET_DAY"],
            dict["TARGET_LEVEL"] == "1" ? "PartOne": "PartTwo"
        );
    }
}
