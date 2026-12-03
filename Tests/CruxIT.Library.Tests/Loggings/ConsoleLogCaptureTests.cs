using CruxIT.Library.Loggings;

namespace CruxIT.Library.Tests.Loggings;

[CollectionDefinition(nameof(ConsoleLogCaptureCollection), DisableParallelization = true)]
public sealed class ConsoleLogCaptureCollection { }

[Collection(nameof(ConsoleLogCaptureCollection))]
public sealed class ConsoleLogCaptureTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("cruxit-console-").FullName;

    [Theory]
    [InlineData("info", "Info.log", false)]
    [InlineData("\u001b[40m\u001b[1m\u001b[33mwarn\u001b[39m\u001b[22m\u001b[49m", "Warn.log", false)]
    [InlineData("fail", "Fail.log", true)]
    [InlineData("crit", "Crit.log", true)]
    public void Write_RoutesEntriesBySeverity(string prefix, string expectedFile, bool useStandardError)
    {
        var startDate = DateTime.Today;
        using (var capture = new CXConsoleLogCapture(_root))
        {
            var writer = useStandardError ? Console.Error : Console.Out;
            writer.Write($"{prefix}: Example.Category[0]\r\n     Example message\r\n");
        }

        var directory = GetLogDirectory();
        Assert.Contains(Path.GetFileName(directory), new[]
        {
            $"{startDate:yyyy-MM-dd}",
            $"{DateTime.Today:yyyy-MM-dd}"
        });

        var files = Directory.GetFiles(directory);
        Assert.Equal(4, files.Length);

        var message = Assert.Single(File.ReadAllLines(Path.Combine(directory, expectedFile)));
        Assert.Matches(@"^\[\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}\.\d{6}\]", message);
        Assert.EndsWith("Example.Category[0]=>       Example message", message);
        Assert.DoesNotContain("\u001b", message, StringComparison.Ordinal);
        Assert.All(files.Where(file => Path.GetFileName(file) != expectedFile),
            file => Assert.Empty(File.ReadAllText(file)));
    }

    [Fact]
    public void Dispose_RestoresOriginalConsoleWriters()
    {
        var originalOutput = Console.Out;
        var originalError = Console.Error;

        using (var capture = new CXConsoleLogCapture(_root))
        {
            Assert.NotSame(originalOutput, Console.Out);
            Assert.NotSame(originalError, Console.Error);
        }

        Assert.Same(originalOutput, Console.Out);
        Assert.Same(originalError, Console.Error);
    }

    private string GetLogDirectory()
        => Assert.Single(Directory.GetDirectories(Path.Combine(_root, "Logs")));

    public void Dispose()
    {
        var logs = Path.Combine(_root, "Logs");
        if (Directory.Exists(logs))
        {
            foreach (var directory in Directory.GetDirectories(logs))
            {
                foreach (var file in Directory.GetFiles(directory))
                    File.Delete(file);

                Directory.Delete(directory);
            }

            Directory.Delete(logs);
        }

        Directory.Delete(_root);
    }
}
