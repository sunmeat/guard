using System.Formats.Cbor;
using System.Xml;
using System.Xml.Schema;
using Tomlyn;
using Tomlyn.Parsing;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;

namespace Sunmeat.Guard.Documents;

/// <summary>Validates optional formats under explicit size and nesting limits.</summary>
public static class GuardDocuments
{
    /// <summary>Checks one YAML document without aliases, anchors or explicit tags.</summary>
    public static bool IsYaml(string? value, DocumentLimits? limits = null)
    {
        limits = Configure(limits);
        if (value is null || value.Length > limits.MaxCharacters || !Guard.IsUnicode(value))
            return false;

        try
        {
            var parser = new Parser(new StringReader(value));
            var depth = 0;
            var documents = 0;
            while (parser.MoveNext())
            {
                switch (parser.Current)
                {
                    case DocumentStart when ++documents > 1:
                    case AnchorAlias:
                    case NodeEvent node when !node.Tag.IsEmpty || !node.Anchor.IsEmpty:
                        return false;
                    case MappingStart or SequenceStart:
                        if (++depth > limits.MaxDepth)
                            return false;
                        break;
                    case MappingEnd or SequenceEnd:
                        depth--;
                        break;
                }
            }
            return documents == 1;
        }
        catch (YamlException) { return false; }
    }

    /// <summary>Checks TOML syntax including key redefinitions.</summary>
    public static bool IsToml(string? value, DocumentLimits? limits = null)
    {
        limits = Configure(limits);
        if (value is null || value.Length > limits.MaxCharacters || !Guard.IsUnicode(value))
            return false;

        try
        {
            SyntaxParser.ParseStrict(value, new TomlSerializerOptions { MaxDepth = limits.MaxDepth });
            return true;
        }
        catch (TomlException) { return false; }
    }

    /// <summary>Checks one strict CBOR value using the supplied byte and nesting limits.</summary>
    public static bool IsCbor(ReadOnlyMemory<byte> value, int maxBytes = 1_048_576, int maxDepth = 64)
    {
        if (maxBytes is < 1 or > 64 * 1024 * 1024 || maxDepth is < 1 or > 256)
            throw new ArgumentException("Invalid CBOR limits.");
        if (value.IsEmpty || value.Length > maxBytes)
            return false;

        try
        {
            var reader = new CborReader(value, CborConformanceMode.Strict);
            return ReadCbor(reader, maxDepth) && reader.BytesRemaining == 0;
        }
        catch (CborContentException) { return false; }
        catch (InvalidOperationException) { return false; }
    }

    /// <summary>Checks XML against one local XSD without DTDs, external schema directives or resolution.</summary>
    public static bool IsXmlSchema(string? value, string? schema, DocumentLimits? limits = null)
    {
        limits = Configure(limits);
        if (!Guard.IsXml(value, limits) || !Guard.IsXml(schema, limits))
            return false;

        var valid = true;
        ValidationEventHandler reject = (_, _) => valid = false;
        try
        {
            using var schemaText = new StringReader(schema!);
            using var schemaReader = XmlReader.Create(schemaText, XmlSettings(limits));
            var compiled = XmlSchema.Read(schemaReader, reject);
            if (!valid || compiled is null || compiled.Includes.Count != 0)
                return false;

            var schemas = new XmlSchemaSet { XmlResolver = null };
            schemas.ValidationEventHandler += reject;
            schemas.Add(compiled);
            schemas.Compile();
            if (!valid)
                return false;

            var settings = XmlSettings(limits);
            settings.ValidationType = ValidationType.Schema;
            settings.ValidationFlags = XmlSchemaValidationFlags.ReportValidationWarnings | XmlSchemaValidationFlags.ProcessIdentityConstraints;
            settings.Schemas = schemas;
            settings.ValidationEventHandler += reject;
            using var content = new StringReader(value!);
            using var reader = XmlReader.Create(content, settings);
            while (valid && reader.Read()) { }
            return valid;
        }
        catch (XmlException) { return false; }
        catch (XmlSchemaException) { return false; }
    }

    /// <summary>Returns YAML source or throws a localized argument exception.</summary>
    public static string Yaml(string? value, DocumentLimits? limits = null) =>
        IsYaml(value, limits) ? value! : throw new ArgumentException(GuardMessages.Get("YAML"));

    /// <summary>Returns TOML source or throws a localized argument exception.</summary>
    public static string Toml(string? value, DocumentLimits? limits = null) =>
        IsToml(value, limits) ? value! : throw new ArgumentException(GuardMessages.Get("TOML"));

    /// <summary>Returns CBOR bytes or throws a localized argument exception.</summary>
    public static ReadOnlyMemory<byte> Cbor(ReadOnlyMemory<byte> value, int maxBytes = 1_048_576, int maxDepth = 64) =>
        IsCbor(value, maxBytes, maxDepth) ? value : throw new ArgumentException(GuardMessages.Get("CBOR"));

    private static DocumentLimits Configure(DocumentLimits? limits)
    {
        limits ??= new DocumentLimits();
        limits.Check();
        return limits;
    }

    private static XmlReaderSettings XmlSettings(DocumentLimits limits) => new()
    {
        DtdProcessing = DtdProcessing.Prohibit,
        XmlResolver = null,
        MaxCharactersInDocument = limits.MaxCharacters
    };

    private static bool ReadCbor(CborReader reader, int depth)
    {
        switch (reader.PeekState())
        {
            case CborReaderState.Tag:
                if (depth == 0)
                    return false;
                reader.ReadTag();
                return ReadCbor(reader, depth - 1);
            case CborReaderState.StartArray:
                if (depth == 0)
                    return false;
                reader.ReadStartArray();
                while (reader.PeekState() != CborReaderState.EndArray)
                    if (!ReadCbor(reader, depth - 1))
                        return false;
                reader.ReadEndArray();
                return true;
            case CborReaderState.StartMap:
                if (depth == 0)
                    return false;
                reader.ReadStartMap();
                while (reader.PeekState() != CborReaderState.EndMap)
                    if (!ReadCbor(reader, depth - 1))
                        return false;
                reader.ReadEndMap();
                return true;
            case CborReaderState.Finished or CborReaderState.EndArray or CborReaderState.EndMap:
                return false;
            default:
                reader.SkipValue();
                return true;
        }
    }
}

/// <summary>Fluent extensions for the optional document formats.</summary>
public static class DocumentPropertyRules
{
    /// <summary>Checks YAML syntax and document limits.</summary>
    public static PropertyRules<T, string?> Yaml<T>(this PropertyRules<T, string?> rule, DocumentLimits? limits = null) =>
        rule.Must(value => GuardDocuments.IsYaml(value, limits)).WithCode("YAML");

    /// <summary>Checks TOML syntax and document limits.</summary>
    public static PropertyRules<T, string?> Toml<T>(this PropertyRules<T, string?> rule, DocumentLimits? limits = null) =>
        rule.Must(value => GuardDocuments.IsToml(value, limits)).WithCode("TOML");

    /// <summary>Checks CBOR syntax and document limits.</summary>
    public static PropertyRules<T, ReadOnlyMemory<byte>> Cbor<T>(this PropertyRules<T, ReadOnlyMemory<byte>> rule, int maxBytes = 1_048_576, int maxDepth = 64) =>
        rule.Must(value => GuardDocuments.IsCbor(value, maxBytes, maxDepth)).WithCode("CBOR");

    /// <summary>Checks a document against a local XSD.</summary>
    public static PropertyRules<T, string?> XmlSchema<T>(this PropertyRules<T, string?> rule, string schema, DocumentLimits? limits = null) =>
        rule.Must(value => GuardDocuments.IsXmlSchema(value, schema, limits)).WithCode("XML_SCHEMA");
}
