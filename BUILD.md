# Compileren / Building (Windows)

.NET 8 SDK on Windows is required to build. The original executable is self-contained for Windows x64. These commands produce a NEW executable, not necessarily a byte-identical build.

From the repository root in PowerShell, run one command at a time; stop if it fails:

```powershell
dotnet restore .\LinkExtractor\LinkExtractor.csproj -r win-x64 -p:SelfContained=true
& .\LinkExtractor\collect_licenses.ps1
dotnet publish .\LinkExtractor\LinkExtractor.csproj --no-restore -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -o dist
```

Respect execution policies. Restore may require internet. Check the actual package graph and runtime notices before redistribution. The collection script does not guarantee complete runtime notices. The restored resource included in this repository was recovered from the original EXE; a new build should regenerate it for its own package graph.

The original embedded shared Manual resources and README.txt are retained (including references to LinkChecker); LinkChecker source is excluded. No application C# files were modified in this documentation update. A new build requires a new checksum, security check, scan and release review. Build was not tested in this environment.
