# Internet and communications

[Українська](uk/internet.md) · [README](../README.md)

`IsEmail` validates a single address and its IDN domain. `IsPhone` expects an E.164-style international string such as `+12025550123`. `IsUrl` expects absolute HTTP(S) and rejects credentials. IP rules accept strict IPv4 or IPv6 literals without brackets and scope IDs. `IsCidr` checks address and prefix width. Syntax checks make no DNS or network requests. Enforce your network access policy separately before fetching any URL.
