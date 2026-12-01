using System;
using System.IO;
using System.Linq;
using System.Xml;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;

[Properties(
    MaxTest = 500,
    StartSize = 1,
    EndSize = 100)]
public class FsCheckExamples
{
    // 1. Basic property
    [Property]
    public bool Addition_is_commutative(int a, int b)
    {
        return (long)a + b == (long)b + a;
    }

    // 2. Override class-level configuration
    [Property(MaxTest = 1000, Verbose = true)]
    public bool Multiplication_by_one(int value)
    {
        return value * 1 == value;
    }

    // 3. String reversal property
    [Property]
    public bool Reversing_twice_returns_original(string input)
    {
        return new string(
            input.Reverse().Reverse().ToArray()) == input;
    }

    // 4. Control parallelism
    [Property(Parallelism = 1)]
    public bool Adding_zero_preserves_value(int value)
    {
        return value + 0 == value;
    }

    // 5. NonZeroInt parameter
    [Property]
    public bool NonZero_integer_is_never_zero(NonZeroInt value)
    {
        return value.Get != 0;
    }

    // 6. PositiveInt parameter
    [Property]
    public bool Positive_integer_is_positive(PositiveInt value)
    {
        return value.Get > 0;
    }

    // 7. XML fuzz testing with arbitrary input
    [Property]
    public bool Xml_parser_handles_arbitrary_input(string input)
    {
        try
        {
            using var reader = XmlReader.Create(
                new StringReader(input));

            while (reader.Read()) { }

            return true;
        }
        catch (XmlException)
        {
            // Malformed XML is expected.
            return true;
        }
    }

    // 8. XML parsing with custom valid XML generator
    [Property(Arbitrary = new[] { typeof(XmlGenerators) })]
    public bool Generated_xml_is_parseable(string xml)
    {
        using var reader = XmlReader.Create(
            new StringReader(xml));

        while (reader.Read()) { }

        return true;
    }

    // 9. Numeric strings with custom generator
    [Property(Arbitrary = new[] { typeof(NumericStringGenerators) })]
    public bool Generated_strings_contain_only_digits(string input)
    {
        return input.All(char.IsDigit);
    }

    // 10. XML escaping roundtrip
    [Property]
    public bool Xml_escaping_preserves_text(string input)
    {
        string escaped =
            System.Security.SecurityElement.Escape(input) ?? "";

        string xml = $"<root>{escaped}</root>";

        try
        {
            using var reader = XmlReader.Create(
                new StringReader(xml));

            reader.ReadToFollowing("root");

            return reader.ReadElementContentAsString() == input;
        }
        catch (XmlException)
        {
            // Invalid XML characters should be rejected.
            return input.Any(c =>
                !(c == '\t' || c == '\n' || c == '\r' ||
                  (c >= 0x20 && c <= 0xD7FF) ||
                  (c >= 0xE000 && c <= 0xFFFD) ||
                  (c >= 0x10000 && c <= 0x10FFFF)));
        }
    }
}

// Custom valid XML generator
public static class XmlGenerators
{
    public static Arbitrary<string> ValidXml()
    {
        var validCharacters = Gen.Elements(
            Enumerable.Range(0x20, 0xD7FF - 0x20 + 1)
                .Concat(
                    Enumerable.Range(0xE000, 0xFFFD - 0xE000 + 1))
                .Select(c => (char)c)
                .Where(c => c != '<' && c != '>' && c != '&')
                .ToArray());

        var generator =
            from length in Gen.Choose(0, 100)
            from chars in Gen.ArrayOf(validCharacters, length)
            select $"<root>{new string(chars)}</root>";

        return generator.ToArbitrary();
    }
}

// Custom numeric string generator
public static class NumericStringGenerators
{
    public static Arbitrary<string> NumericStrings()
    {
        var generator =
            from length in Gen.Choose(1, 20)
            from chars in Gen.ArrayOf(
                Gen.Choose(0, 9),
                length)
            select new string(
                chars.Select(c => (char)('0' + c)).ToArray());

        return generator.ToArbitrary();
    }
}
