namespace Softly.MSTest.TestMethods;

internal sealed class TestContextLogWriter(TestContext testContext, TextWriter? capture = null) : TextWriter
{
    public override Encoding Encoding => Encoding.UTF8;

    public override void WriteLine(string? value)
    {
        var line = value ?? string.Empty;
        testContext.WriteLine(line);
        capture?.WriteLine(line);
    }
}
