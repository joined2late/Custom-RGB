param([switch]$Test)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$fx = "$env:windir\Microsoft.NET\Framework64\v4.0.30319"

New-Item -ItemType Directory -Force build | Out-Null
& "$fx\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /out:build\Custom-RGB.exe /reference:System.Management.dll /reference:System.Web.Extensions.dll "/reference:$fx\WPF\WindowsBase.dll" "/reference:$fx\WPF\PresentationCore.dll" "/reference:$fx\WPF\PresentationFramework.dll" /reference:System.Xaml.dll /resource:examples\reference-pc.json,parts /resource:src\Styles.xaml,styles src\*.cs
if ($LASTEXITCODE) { throw 'Compilation failed' }
if ($Test) {
    foreach ($phase in 'create','restart') {
        $result = Start-Process .\build\Custom-RGB.exe -ArgumentList "--test-$phase" -Wait -PassThru -WindowStyle Hidden
        Get-Content "build\$phase.log"
        if ($result.ExitCode) { throw "$phase failed" }
    }
}

