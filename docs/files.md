# Files and directories

[Українська](uk/files.md) · [README](../README.md)

`IsFileName` enforces portable names. `IsFileExtension` expects extensions starting with a dot. `IsPathWithinDirectory` resolves paths under a fully qualified root and rejects symbolic links/reparse points on checked components. Recheck at open time in security-sensitive apps since another process can replace path entries. Content signatures and extensions are independent. `IsStreamSizeAsync` supports cancellation, preserves seekable position, and consumes up to the limit plus one byte on non-seekable streams.
