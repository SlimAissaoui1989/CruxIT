using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Xml;

namespace CruxIT.Library.Loggings;

public sealed class CXConsoleLogCapture : IDisposable
{
    private readonly TextWriter _originalOutput;
    private readonly TextWriter _originalError;
    private readonly Dictionary<string, TextWriter> _logWriters = new();

    public CXConsoleLogCapture(string contentRootPath)
    {
        var directory = Path.Combine(contentRootPath, "Logs", $"{DateTime.Today:yyyy-MM-dd}");
        Directory.CreateDirectory(directory);

        var streamCrit = new FileStream(Path.Combine(directory, "Crit.log"),
            FileMode.Append, FileAccess.Write, FileShare.Read);
        var streamFail = new FileStream(Path.Combine(directory, "Fail.log"),
            FileMode.Append, FileAccess.Write, FileShare.Read);
        var streamInfo = new FileStream(Path.Combine(directory, "Info.log"),
            FileMode.Append, FileAccess.Write, FileShare.Read);
        var streamWarn = new FileStream(Path.Combine(directory, "Warn.log"),
            FileMode.Append, FileAccess.Write, FileShare.Read);

        _logWriters["CRIT"] = TextWriter.Synchronized(new StreamWriter(streamCrit) { AutoFlush = true });
        _logWriters["FAIL"] = TextWriter.Synchronized(new StreamWriter(streamFail) { AutoFlush = true });
        _logWriters["INFO"] = TextWriter.Synchronized(new StreamWriter(streamInfo) { AutoFlush = true });
        _logWriters["WARN"] = TextWriter.Synchronized(new StreamWriter(streamWarn) { AutoFlush = true });
        _logWriters["Other"] = TextWriter.Synchronized(new StreamWriter(streamWarn) { AutoFlush = true });

        _originalOutput = Console.Out;
        _originalError = Console.Error;

        Console.SetOut(new ConsoleFileWriter(_originalOutput, _logWriters));
        Console.SetError(new ConsoleFileWriter(_originalError, _logWriters));
    }

    public void Dispose()
    {
        Console.SetOut(_originalOutput);
        Console.SetError(_originalError);
        foreach (var writer in _logWriters.Values)
            writer.Dispose();
    }

    private sealed class ConsoleFileWriter : TextWriter
    {
        private readonly TextWriter _console;
        private readonly Dictionary<string, TextWriter> _files;

        public ConsoleFileWriter(TextWriter console, Dictionary<string, TextWriter> files)
        {
            _console = console;
            _files = files;
        }

        public override Encoding Encoding => _console.Encoding;

        private (string FileType, string TextValue) TextEditor(string value)
        {
            string text = value.Replace("\u001b[40m\u001b[1m\u001b[33m", "")
                .Replace("\u001b[39m\u001b[22m\u001b[49m", "")
                .Replace("\u001b[40m\u001b[32m", "")
                .Replace("\u001b[41m\u001b[30m", "")
                .Replace("\u001b[41m\u001b[1m\u001b[37m", "");
            string filetype = text[0..4].ToUpper();

            text = text[6..];
            text = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss.ffffff}] {text.Replace("\r\n     ", "=>       ")}";
            return (filetype, text);
        }

        public override void Write(char value)
        {
            _console.Write(value);
            _files["INFO"].Write(value);
        }

        public override void Write(string? value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 4) return;

            var editedText = TextEditor(value);
            TextWriter? file = _files.ContainsKey(editedText.FileType) ? _files[editedText.FileType] : null;

            if (file == null) return;

            _console.Write(value);
            file.Write(editedText.TextValue);
        }

        public override void WriteLine(string? value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 4) return;

            var editedText = TextEditor(value);

            TextWriter? file = _files.ContainsKey(editedText.FileType) ? _files[editedText.FileType] : null;

            if (file == null) return;


            _console.Write(value);
            file.Write(editedText.TextValue);
        }

        public override void Flush()
        {
            _console.Flush();
            _files["INFO"].Flush();
        }
    }
}
