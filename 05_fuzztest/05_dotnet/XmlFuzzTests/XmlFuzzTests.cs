using System.IO;
using System.Xml;
using FsCheck.Xunit;

public class XmlFuzzTests
{
    [Property]
    public bool Parser_handles_arbitrary_strings(string input)
    {
        try
        {
            using var reader = XmlReader.Create(new StringReader(input));
            while (reader.Read()) { }

            return true;
        }
        catch (XmlException)
        {
            // Malformed XML is expected input.
            return true;
        }
    }
}

