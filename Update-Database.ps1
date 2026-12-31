$databaseProject = Join-Path $PSScriptRoot 'AuthenticationDatabase\AuthenticationDatabase.csproj'
$startupProject = Join-Path $PSScriptRoot 'AuthenticationUI\AuthenticationUI\AuthenticationUI.csproj'

dotnet ef database update `
	--project $databaseProject `
	--startup-project $startupProject `
	--context AuthenticationDb

if ($LASTEXITCODE -ne 0) {
	exit $LASTEXITCODE
}
