#requires -Version 7.2
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$source = "$root/content/BasicHexagonal"
$output = "$root/artifacts"
$stage = Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid())
$schema = 'http://schemas.microsoft.com/developer/vstemplate/2005'
$token = '$ext_safeprojectname$'
$defaults = ([xml](Get-Content "$source/Directory.Build.props" -Raw)).Project.PropertyGroup
$versions = @{}
foreach ($v in ([xml](Get-Content "$source/Directory.Packages.props" -Raw)).Project.ItemGroup.PackageVersion) {
    $versions[$v.Include] = $v.Version
}

function Get-TemplateItems($directory, $destination) {
    foreach ($item in Get-ChildItem $directory -Exclude bin,obj,.vs,TestResults) {
        $name = $item.Name
        if ($item.PSIsContainer) {
            New-Item "$destination/$name" -ItemType Directory | Out-Null
            "<Folder Name=""$name"" TargetFolderName=""$name"">"
            Get-TemplateItems $item.FullName "$destination/$name"
            '</Folder>'
        } elseif ($item.Extension -eq '.cs' -or $name -eq 'appsettings.json') {
            (Get-Content $item.FullName -Raw).Replace('BasicHexagonal', $token) |
                Set-Content "$destination/$name" -NoNewline
            "<ProjectItem ReplaceParameters=""true"">$name</ProjectItem>"
        }
    }
}

New-Item $output -ItemType Directory -Force | Out-Null
New-Item $stage -ItemType Directory | Out-Null
try {
    $links = foreach ($file in Get-ChildItem "$source/*/*/*.csproj") {
        $layer = $file.BaseName.Substring('BasicHexagonal.'.Length)
        $dir = "$stage/$layer"
        New-Item $dir -ItemType Directory | Out-Null
        # ProjectGroup creates sibling directories and cannot emit solution-level props.
        [xml]$doc = Get-Content $file.FullName -Raw
        $null = $doc.Project.PrependChild($doc.ImportNode($defaults, $true))
        foreach ($ref in $doc.SelectNodes('//PackageReference')) {
            if (!$versions.ContainsKey($ref.Include)) { throw "Missing version for $($ref.Include)" }
            $ref.SetAttribute('Version', $versions[$ref.Include])
        }
        foreach ($ref in $doc.SelectNodes('//ProjectReference')) {
            $ref.Include = $ref.Include.Replace('..\..\src\', '..\')
        }
        $doc.OuterXml.Replace('BasicHexagonal', $token) | Set-Content "$dir/$layer.csproj"
        $items = (Get-TemplateItems $file.DirectoryName $dir) -join [Environment]::NewLine
        @"
<VSTemplate Version="3.0.0" Type="Project" xmlns="$schema">
  <TemplateData>
    <Name>Basic Hexagonal $layer</Name>
    <Description>Basic Hexagonal $layer</Description>
    <ProjectType>CSharp</ProjectType>
    <Hidden>true</Hidden>
  </TemplateData>
  <TemplateContent>
    <Project File="$layer.csproj" ReplaceParameters="true" TargetFileName="$( '$safeprojectname$' ).csproj">
      $items
    </Project>
  </TemplateContent>
</VSTemplate>
"@ | Set-Content "$dir/$layer.vstemplate"
        '<ProjectTemplateLink ProjectName="$safeprojectname$.{0}" CopyParameters="true">{0}\{0}.vstemplate</ProjectTemplateLink>' -f $layer
    }
    @"
<VSTemplate Version="3.0.0" Type="ProjectGroup" xmlns="$schema">
  <TemplateData>
    <Name>Basic Hexagonal Architecture API (VS)</Name>
    <Description>ASP.NET Core on .NET 10 with Domain, Application, Infrastructure, API and xUnit tests.</Description>
    <ProjectType>CSharp</ProjectType>
    <CreateNewFolder>true</CreateNewFolder>
    <DefaultName>HexagonalApi</DefaultName>
    <ProvideDefaultName>true</ProvideDefaultName>
  </TemplateData>
  <TemplateContent>
    <ProjectCollection>
      $($links -join [Environment]::NewLine)
    </ProjectCollection>
  </TemplateContent>
</VSTemplate>
"@ | Set-Content "$stage/BasicHexagonal.vstemplate"
    $zip = "$output/BasicHexagonal.VisualStudio.zip"
    if (Test-Path $zip) { Remove-Item -LiteralPath $zip }
    [IO.Compression.ZipFile]::CreateFromDirectory($stage, $zip)
} finally {
    Remove-Item -LiteralPath $stage -Recurse -Force
}
