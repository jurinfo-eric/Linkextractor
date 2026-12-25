# Build (Windows)
Install .NET 8 SDK. From the repository root in PowerShell:

```powershell
dotnet restore .\LinkExtractor\LinkExtractor.csproj -r win-x64 -p:SelfContained=true
& .\LinkExtractor\collect_licenses.ps1
dotnet publish .\LinkExtractor\LinkExtractor.csproj --no-restore -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -o dist
```
Stop if any step fails. Respect execution policies; ask your administrator if blocked. Verify dependencies and notices before distributing. A new build has a different hash and requires a new scan. Build not tested here. Shared Manual resources and original README.txt are retained because the project embeds them; LinkChecker source is excluded.
