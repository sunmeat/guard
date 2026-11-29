# Image signatures

[Українська](uk/images.md) · [README](../README.md)

`IsImageFile` and `ImageFileAsync` recognize JPEG, PNG, GIF, WebP, BMP, TIFF and an SVG XML root. Pick the exact type with `IsFileContent(path, FileContent.Png)`. Signature checks can reject a mismatched type before decoding. Applications serving user images still need separate decoding, dimension/pixel limits, and an SVG policy.
