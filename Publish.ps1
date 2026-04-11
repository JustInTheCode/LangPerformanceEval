function Publish-DotNetApp {
    param (
        [string[]]$publishArgs,
        [string]$projectPath,
        [string]$oldName,
        [string]$newName
    )

    Write-Host "Publishing $newName..."

    $outputFile = ".\$newName"
    if (Test-Path $outputFile) {
        Remove-Item -Path $outputFile -Force
    }

    dotnet publish "$projectPath" -c Release -r win-x64 @publishArgs --output "." --nologo
    Rename-Item -Path ".\$oldName" -NewName "$newName"

    Write-Host "Successfully published $newName!"
}

function Publish-GoApp {
    param (
        [string]$projectPath,
        [string]$outputName
    )

    Write-Host "Publishing $outputName..."

    $outputFile = ".\$outputName"
    if (Test-Path $outputFile) {
        Remove-Item -Path $outputFile -Force
    }

    Push-Location $projectPath
    go build -o "../$outputName"
    Pop-Location

    Write-Host "Successfully published $outputName!"
}

function Publish-RustApp {
    param (
        [string]$projectPath,
        [string]$binaryName,
        [string]$outputName
    )

    Write-Host "Publishing $outputName..."

    $outputFile = ".\$outputName"
    if (Test-Path $outputFile) {
        Remove-Item -Path $outputFile -Force
    }

    Push-Location $projectPath
    cargo build --release
    Copy-Item -Path ".\target\release\$binaryName" -Destination "..\$outputName"
    Pop-Location

    Write-Host "Successfully published $outputName!"
}

Publish-DotNetApp `
    -publishArgs @("--self-contained", "true", "/p:PublishSingleFile=true") `
    -projectPath ".\DotNetWorkload" `
    -oldName "DotNetWorkload.exe" `
    -newName "DotNetWorkloadJitApp.exe"

Publish-DotNetApp `
    -publishArgs @("--self-contained", "true", "/p:PublishSingleFile=true") `
    -projectPath ".\DotNetLight" `
    -oldName "DotNetLight.exe" `
    -newName "DotNetLightJitApp.exe"

Publish-DotNetApp `
    -publishArgs @("/p:PublishAot=true") `
    -projectPath ".\DotNetWorkload" `
    -oldName "DotNetWorkload.exe" `
    -newName "DotNetWorkloadAotApp.exe"

Publish-DotNetApp `
    -publishArgs @("/p:PublishAot=true") `
    -projectPath ".\DotNetLight" `
    -oldName "DotNetLight.exe" `
    -newName "DotNetLightAotApp.exe"

Publish-GoApp `
    -projectPath ".\GolangWorkload" `
    -outputName "GolangWorkloadApp.exe"

Publish-GoApp `
    -projectPath ".\GolangLight" `
    -outputName "GolangLightApp.exe"

Publish-RustApp `
    -projectPath ".\RustWorkload" `
    -binaryName "RustWorkload.exe" `
    -outputName "RustWorkloadApp.exe"

Publish-RustApp `
    -projectPath ".\RustLight" `
    -binaryName "RustLight.exe" `
    -outputName "RustLightApp.exe"

Publish-DotNetApp `
    -publishArgs @("--self-contained", "true", "/p:PublishSingleFile=true") `
    -projectPath ".\PerformanceProfiler" `
    -oldName "PerformanceProfiler.exe" `
    -newName "PerformanceProfilerApp.exe"

Write-Host "All builds completed successfully!"
