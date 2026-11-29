# Build and publish NuGet packages

[Українська](uk/publishing.md) · [README](../README.md)

From the repository root, run the release checks.

```shell
dotnet restore
dotnet format --verify-no-changes --no-restore
dotnet build -c Release
dotnet test -c Release
dotnet pack -c Release -o artifacts
bash scripts/check-readme.sh
bash scripts/check-package.sh artifacts
```

On Windows use `./scripts/check-readme.ps1` and `./scripts/check-package.ps1 artifacts`. Package verification checks the archives, the symbols and Source Link, and installs the packages into a temporary app on each runtime. For a core-only package run the following.

```shell
dotnet pack src/Sunmeat.Guard/Sunmeat.Guard.csproj -c Release -o artifacts
```

The file is `artifacts/Sunmeat.Guard.1.0.0.nupkg`. In a separate project, install from that directory with `dotnet add package Sunmeat.Guard --version 1.0.0 --source /absolute/path/to/guard/artifacts`.

Grant the trusted publishing policy the new-package scope for `Sunmeat.Guard` and its intended add-on IDs for the first release.

After approving publication, use **Publish NuGet** from the `main` branch. Configure the NuGet.org trusted publishing policy for `sunmeat/guard`, workflow `publish.yml`, and environment `nuget`, and set the repository or environment variable `NUGET_USER` to the NuGet.org username. Enter `Sunmeat.Guard` when dispatching the workflow. It publishes the core before its adapters and pushes symbols. Verify the rendered README after indexing. Keep version `1.0.0` for the initial release.

[Publish workflow](https://github.com/sunmeat/guard/actions/workflows/publish.yml) · [NuGet trusted publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing)
