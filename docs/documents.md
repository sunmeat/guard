# Documents

[Українська](uk/documents.md) · [README](../README.md)

`Guard.IsJson` and `Guard.IsXml` validate one document. The defaults are 1 Mi UTF-16 units and 64 levels. XML prohibits DTDs and external resolution. The optional `Sunmeat.Guard.Documents` package exposes `GuardDocuments` for YAML, TOML, CBOR, and XML Schema. YAML validates one document with aliases, anchors and explicit tags disabled. TOML rejects key redefinitions. CBOR validates one strict value with byte and depth caps. Use XSD with application-owned schemas. Includes, imports, external resolution, and inline schemas are disabled.
