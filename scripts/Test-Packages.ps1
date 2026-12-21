#requires -Version 7.2
param([Parameter(Mandatory)][string]$Package)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$packagePath = (Resolve-Path $Package).Path
$work = Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid())
$previous = $env:DOTNET_CLI_HOME
$env:DOTNET_CLI_HOME = $work
function Invoke-Dotnet {
    & dotnet @args
    if ($LASTEXITCODE) { throw "dotnet $args failed" }
}
New-Item $work -ItemType Directory | Out-Null
Push-Location $work
try {
    Invoke-Dotnet new install $packagePath
    Invoke-Dotnet new basic-hexagonal -n Sample.Service
    if (!(Test-Path Sample.Service/Dockerfile -PathType Leaf)) { throw 'Missing Dockerfile' }
    Invoke-Dotnet build Sample.Service/Sample.Service.sln
    Invoke-Dotnet test Sample.Service/Sample.Service.sln --no-build

    Expand-Archive "$root/artifacts/BasicHexagonal.VisualStudio.zip" raw
    $schema = Get-ChildItem "$env:ProgramFiles/Microsoft Visual Studio/*/*/Xml/Schemas/*/vstemplate.xsd" |
        Sort-Object FullName -Descending | Select-Object -First 1
    if (!$schema) { throw 'Install Visual Studio with the XML schemas' }
    foreach ($manifest in Get-ChildItem raw -Recurse -Filter *.vstemplate) {
        [xml]$xml = Get-Content $manifest.FullName -Raw
        $null = $xml.Schemas.Add($xml.DocumentElement.NamespaceURI, $schema.FullName)
        $xml.Validate($null)
    }
    # Simulate parameter expansion without launching the IDE on a CI runner.
    [xml]$group = Get-Content raw/BasicHexagonal.vstemplate -Raw
    $links = $group.VSTemplate.TemplateContent.ProjectCollection.ProjectTemplateLink
    if ($links.Count -ne 5) { throw 'Expected five projects' }
    foreach ($link in $links) {
        $name = $link.ProjectName.Replace('$safeprojectname$', 'Sample.Service')
        $path = Resolve-Path "raw/$($link.InnerText)"
        [xml]$child = Get-Content $path -Raw
        $project = $child.VSTemplate.TemplateContent.Project
        $files = @($project.File)
        foreach ($item in $project.SelectNodes('.//*[local-name()="ProjectItem"]')) {
            $relative = $item.InnerText
            for ($node = $item.ParentNode; $node.LocalName -eq 'Folder'; $node = $node.ParentNode) {
                $relative = "$($node.GetAttribute('Name'))/$relative"
            }
            $files += $relative
        }
        foreach ($file in $files) {
            $target = if ($file -eq $project.File) {
                $project.TargetFileName.Replace('$safeprojectname$', $name)
            } else { $file }
            $dest = "vs/$name/$target"
            New-Item (Split-Path $dest) -ItemType Directory -Force | Out-Null
            (Get-Content "$(Split-Path $path)/$file" -Raw).Replace('$ext_safeprojectname$', 'Sample.Service') |
                Set-Content $dest -NoNewline
        }
    }
    Invoke-Dotnet build vs/Sample.Service.Api
    Invoke-Dotnet test vs/Sample.Service.UnitTests
} finally {
    Pop-Location
    $env:DOTNET_CLI_HOME = $previous
    Remove-Item -LiteralPath $work -Recurse -Force
}
