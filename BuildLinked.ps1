# Set Working Directory
Split-Path $MyInvocation.MyCommand.Path | Push-Location
[Environment]::CurrentDirectory = $PWD

Remove-Item "$env:RELOADEDIIMODS/p3ppc.battleRewards/*" -Force -Recurse
dotnet publish "./p3ppc.battleRewards.csproj" -c Release -o "$env:RELOADEDIIMODS/p3ppc.battleRewards" /p:OutputPath="./bin/Release" /p:ReloadedILLink="true"

# Restore Working Directory
Pop-Location