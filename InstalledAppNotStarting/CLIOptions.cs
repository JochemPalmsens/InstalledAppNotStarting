using CommandLine;

namespace InstalledAppNotStarting;

public sealed class CLIOptions
{
    [Value(0, Required = false, HelpText = "File to open", MetaName = "infile")]
    public string? Path { get; set; } = null;
}
