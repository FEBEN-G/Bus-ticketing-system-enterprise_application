$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

$logs = Join-Path $root ".run-logs"
New-Item -ItemType Directory -Force -Path $logs | Out-Null

$deadline = (Get-Date).AddMinutes(3)
do {
  try {
    $r = Invoke-WebRequest -Uri "http://localhost:8080/realms/bus-ticketing" -UseBasicParsing -TimeoutSec 5
    if ($r.StatusCode -eq 200) {
      Write-Host "KEYCLOAK_READY"
      break
    }
  } catch {
    Write-Host "waiting keycloak..."
  }
  Start-Sleep -Seconds 5
} while ((Get-Date) -lt $deadline)

$services = @(
  @{ Name = "Booking.Api"; Project = "src/Booking/Booking.Api/Booking.Api.csproj"; Url = "http://localhost:5026" },
  @{ Name = "Trip.Api"; Project = "src/Trip/Trip.Api/Trip.Api.csproj"; Url = "http://localhost:5233" },
  @{ Name = "BusProvider.Api"; Project = "src/BusProvider/BusProvider.Api/BusProvider.Api.csproj"; Url = "http://localhost:5031" },
  @{ Name = "Payment.Api"; Project = "src/Payment/Payment.Api/Payment.Api.csproj"; Url = "http://localhost:5081" },
  @{ Name = "Passenger.Api"; Project = "src/Passenger/Passenger.Api/Passenger.Api.csproj"; Url = "http://localhost:5285" },
  @{ Name = "Notification.Api"; Project = "src/Notification/Notification.Api/Notification.Api.csproj"; Url = "http://localhost:5037" },
  @{ Name = "Dispute.Api"; Project = "src/Dispute/Dispute.Api/Dispute.Api.csproj"; Url = "http://localhost:5027" },
  @{ Name = "Rating.Api"; Project = "src/Rating/Rating.Api/Rating.Api.csproj"; Url = "http://localhost:5194" }
)

foreach ($svc in $services) {
  $out = Join-Path $logs "$($svc.Name).out.log"
  $err = Join-Path $logs "$($svc.Name).err.log"
  Write-Host "Starting $($svc.Name) on $($svc.Url)"
  $env:ASPNETCORE_ENVIRONMENT = "Development"
  Start-Process -FilePath "dotnet" `
    -ArgumentList @("run", "--project", $svc.Project, "--no-launch-profile", "--urls", $svc.Url) `
    -WorkingDirectory $root `
    -RedirectStandardOutput $out `
    -RedirectStandardError $err `
    -WindowStyle Hidden | Out-Null
}

$env:ASPNETCORE_ENVIRONMENT = "Local"
Write-Host "Starting Gateway on http://localhost:8000"
Start-Process -FilePath "dotnet" `
  -ArgumentList @("run", "--project", "src/Gateway/Gateway.csproj", "--no-launch-profile", "--urls", "http://localhost:8000") `
  -WorkingDirectory $root `
  -RedirectStandardOutput (Join-Path $logs "Gateway.out.log") `
  -RedirectStandardError (Join-Path $logs "Gateway.err.log") `
  -WindowStyle Hidden | Out-Null

Write-Host "ALL_STARTED"
Write-Host "Logs: $logs"
