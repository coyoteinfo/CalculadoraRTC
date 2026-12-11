param([switch]$RequireOriginalFramework)
$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$core = Join-Path $repo 'src/Coyote.CalculadoraRTC.Core/Coyote.CalculadoraRTC.Core.csproj'
$fixtures = Join-Path $repo 'tests/Coyote.CalculadoraRTC.Core.Tests/Fixtures'
$release = (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full').Release
Write-Host "Installed .NET Framework Release=$release (original 4.5 = 378389)"
if ($RequireOriginalFramework -and $release -ne 378389) { throw 'Original .NET Framework 4.5 required.' }
$tempRoot = (Resolve-Path ([IO.Path]::GetTempPath())).Path
$work = Join-Path $tempRoot ('rtc-package-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $work | Out-Null
$previousCache = $env:NUGET_PACKAGES

function Invoke-Checked($program, [string[]]$arguments) {
    & $program @arguments
    if ($LASTEXITCODE -ne 0) { throw "$program failed with exit code $LASTEXITCODE" }
}

try {
    $feed = Join-Path $work 'feed'
    Invoke-Checked dotnet @('pack', $core, '-c', 'Release', '-o', $feed)
    $env:NUGET_PACKAGES = Join-Path $work 'packages'
    $feedXml = [Security.SecurityElement]::Escape($feed)
    $config = Join-Path $work 'NuGet.Config'
    @"
<configuration><packageSources><clear /><add key="core" value="$feedXml" /><add key="nuget.org" value="https://api.nuget.org/v3/index.json" /></packageSources></configuration>
"@ | Set-Content $config
    $db = Join-Path $work 'fixture.db'
    $fixtureScript = @'
import pathlib, sqlite3, sys
with sqlite3.connect(sys.argv[1]) as connection:
    connection.executescript(pathlib.Path(sys.argv[2]).read_text(encoding='utf-8-sig'))
    connection.execute('INSERT INTO NCM VALUES (?,?,?,?)',
                       ('01012100', ' - Servi\u00e7o ', '2026-01-01', '2026-12-31'))
    connection.execute('INSERT INTO VERSAO_BASE_DADO VALUES (?,?,?,?)',
                       (1, '2026-01-01', 'Smoke', '1.0'))
'@
    Invoke-Checked python @('-c', $fixtureScript, $db, (Join-Path $fixtures 'OfficialSchema.sql'))
    $package = Get-ChildItem -LiteralPath $feed -Filter '*.nupkg' | Select-Object -First 1
    $version = $package.BaseName.Substring('Coyote.CalculadoraRTC.Core.'.Length)
    foreach ($arch in 'x86','x64') {
        $consumer = Join-Path $work $arch
        New-Item -ItemType Directory -Path $consumer | Out-Null
        $project = Join-Path $consumer 'Smoke.csproj'
        @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net45</TargetFramework><OutputType>Exe</OutputType><PlatformTarget>$arch</PlatformTarget></PropertyGroup>
  <ItemGroup><PackageReference Include="Coyote.CalculadoraRTC.Core" Version="$version" /></ItemGroup>
</Project>
"@ | Set-Content $project
        Copy-Item -LiteralPath (Join-Path $fixtures 'FrameworkSmoke.cs.txt') -Destination (Join-Path $consumer 'Program.cs')
        $out = Join-Path $consumer 'output'
        Invoke-Checked dotnet @('build', $project, '--configfile', $config, '-c', 'Release', '-o', $out)
        $bits = if ($arch -eq 'x86') { '32' } else { '64' }
        Invoke-Checked (Join-Path $out 'Smoke.exe') @($db, $bits)
        if ($arch -eq 'x64') {
            $bridge = Join-Path $work 'bridge'
            New-Item -ItemType Directory -Path $bridge | Out-Null
            $bridgeProject = Join-Path $bridge 'Bridge.csproj'
            @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net45</TargetFramework></PropertyGroup>
  <ItemGroup><PackageReference Include="Coyote.CalculadoraRTC.Core" Version="$version" /></ItemGroup>
</Project>
"@ | Set-Content $bridgeProject
            $transitive = Join-Path $work 'transitive'
            New-Item -ItemType Directory -Path $transitive | Out-Null
            $transitiveProject = Join-Path $transitive 'Smoke.csproj'
            (Get-Content -Raw $project) -replace '<PackageReference [^>]*/>', '<ProjectReference Include="../bridge/Bridge.csproj" />' | Set-Content $transitiveProject
            Copy-Item -LiteralPath (Join-Path $fixtures 'FrameworkSmoke.cs.txt') -Destination (Join-Path $transitive 'Program.cs')
            $transitiveOutput = Join-Path $transitive 'output'
            Invoke-Checked dotnet @('build', $transitiveProject, '--configfile', $config, '-c', 'Release', '-o', $transitiveOutput)
            Invoke-Checked (Join-Path $transitiveOutput 'Smoke.exe') @($db, '64')
            $native64 = Join-Path $transitiveOutput 'rtc-sqlite/x64/rtc_sqlite3.dll'
            Move-Item -LiteralPath $native64 -Destination "$native64.saved"
            Invoke-Checked (Join-Path $transitiveOutput 'Smoke.exe') @($db, '64', 'native-load-failure')
            Copy-Item -LiteralPath (Join-Path $transitiveOutput 'rtc-sqlite/x86/rtc_sqlite3.dll') -Destination $native64
            Invoke-Checked (Join-Path $transitiveOutput 'Smoke.exe') @($db, '64', 'native-load-failure')
        }
    }
    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
    $msbuild = if (Test-Path -LiteralPath $vswhere) {
        & $vswhere -latest -products '*' -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
    }
    if (!$msbuild) {
        Write-Host 'packages.config skipped: full MSBuild unavailable.'
    } else {
        $legacy = Join-Path $work 'legacy'
        New-Item -ItemType Directory -Path $legacy | Out-Null
        $packageDir = "packages\Coyote.CalculadoraRTC.Core.$version"
        $project = Join-Path $legacy 'Legacy.csproj'
        $refs = Join-Path $env:NUGET_PACKAGES 'microsoft.netframework.referenceassemblies.net45/1.0.3/build'
        $refs = [Security.SecurityElement]::Escape($refs)
        @"
<Project ToolsVersion="Current" xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
  <PropertyGroup><TargetFrameworkVersion>v4.5</TargetFrameworkVersion><OutputType>Exe</OutputType><PlatformTarget>x86</PlatformTarget><OutputPath>output\</OutputPath><TargetFrameworkRootPath>$refs\</TargetFrameworkRootPath></PropertyGroup>
  <ItemGroup><Compile Include="Program.cs" /><Reference Include="System" /><Reference Include="Coyote.CalculadoraRTC.Core"><HintPath>$packageDir\lib\net45\Coyote.CalculadoraRTC.Core.dll</HintPath><Private>True</Private></Reference><None Include="packages.config" /></ItemGroup>
  <Import Project="`$(MSBuildToolsPath)\Microsoft.CSharp.targets" />
  <Import Project="$packageDir\build\Coyote.CalculadoraRTC.Core.targets" Condition="Exists('$packageDir\build\Coyote.CalculadoraRTC.Core.targets')" />
</Project>
"@ | Set-Content $project
        "<packages><package id=`"Coyote.CalculadoraRTC.Core`" version=`"$version`" targetFramework=`"net45`" /></packages>" | Set-Content (Join-Path $legacy 'packages.config')
        Copy-Item -LiteralPath (Join-Path $fixtures 'FrameworkSmoke.cs.txt') -Destination (Join-Path $legacy 'Program.cs')
        Invoke-Checked $msbuild @($project, '/t:Restore', '/p:RestorePackagesConfig=true', "/p:RestoreConfigFile=$config", "/p:RestoreRepositoryPath=$legacy\packages")
        Invoke-Checked $msbuild @($project, '/t:Build')
        Invoke-Checked (Join-Path $legacy 'output/Legacy.exe') @($db, '32')
    }
} finally {
    $env:NUGET_PACKAGES = $previousCache
    $resolved = (Resolve-Path -LiteralPath $work).Path
    if ([IO.Path]::GetDirectoryName($resolved) -eq $tempRoot -and [IO.Path]::GetFileName($resolved) -match '^rtc-package-[a-f0-9]{32}$') {
        Remove-Item -LiteralPath $resolved -Recurse -Force
    }
}
