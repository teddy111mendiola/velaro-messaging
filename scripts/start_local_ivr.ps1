<#
Start Local IVR (PowerShell)

This helper starts ngrok, waits for an HTTPS tunnel, sets AppSettings__MessagingApiUrl
in the current session, and opens a new PowerShell window to run the Velaro.Messaging web app.

Usage:
  .\start_local_ivr.ps1        # uses default port 5002
  .\start_local_ivr.ps1 -Port 6000

After the script prints the ngrok HTTPS URL, run the Twilio CLI commands shown to
point your phone number to the tunnel and simulate a call.

Notes:
- This script requires ngrok to be on PATH and the ngrok web API to be reachable at http://127.0.0.1:4040
- It opens the web app in a new PowerShell window so logs are visible. Close that window to stop the server.
#>

param(
    [int]$Port = 5001
)

Write-Host "Starting local IVR helper (port $Port)..."

# Helpful defaults for local development
$env:AppSettings__AspNetCoreEnvironment = 'Development'
$env:ASPNETCORE_URLS = "http://localhost:$Port"

Write-Host "Launching ngrok..."
$ngrokProc = Start-Process -FilePath ngrok -ArgumentList "http", "$Port" -WindowStyle Hidden -PassThru

Write-Host "Waiting for ngrok to publish a tunnel (will poll http://127.0.0.1:4040/api/tunnels)..."
$tunnelUrl = $null
for ($i = 0; $i -lt 40; $i++) {
    try {
        $resp = Invoke-RestMethod -Uri 'http://127.0.0.1:4040/api/tunnels' -ErrorAction Stop
    }
    catch {
        Start-Sleep -Seconds 1
        continue
    }
    if ($null -ne $resp.tunnels) {
        # ngrok v3 uses public_url; prefer https
        $https = $resp.tunnels | Where-Object { $_.public_url -like 'https:*' } | Select-Object -First 1
        if ($null -ne $https) {
            $tunnelUrl = $https.public_url
            break
        }
    }
    Start-Sleep -Seconds 1
}

if (-not $tunnelUrl) {
    Write-Error "Unable to detect ngrok tunnel. Check ngrok output or run 'ngrok http $Port' manually."
    exit 1
}

$tunnelUrl = $tunnelUrl.TrimEnd('/')
Write-Host "ngrok HTTPS URL detected: $tunnelUrl"

# Export the MessagingApiUrl for the server so it builds the correct wss:// relay URL
$env:AppSettings__MessagingApiUrl = $tunnelUrl
Write-Host "Set AppSettings__MessagingApiUrl = $env:AppSettings__MessagingApiUrl"

# Start the server in a new PowerShell window so logs are visible and it can be stopped independently
$projectPath = Join-Path -Path (Resolve-Path "$PSScriptRoot\..") -ChildPath 'server\Velaro.Messaging\Velaro.Messaging.csproj'
$dotnetCmd = "dotnet run --project `"$projectPath`""
Write-Host "Starting Velaro.Messaging in a new PowerShell window..."
Start-Process -FilePath powershell -ArgumentList '-NoExit', '-Command', $dotnetCmd

Write-Host ""
Write-Host "Next steps (run these locally to configure Twilio):"
Write-Host "1) Configure your Twilio phone number (replace PN..., AC..., AUTH):"
Write-Host "   twilio api:core:incoming-phone-numbers:update --sid PNxxxxxxxxxxxxxxxxxxxx --voice-url \"$tunnelUrl/twilio/webhook/voice/start\" --voice-method POST --sms-url \"$tunnelUrl/twilio/webhook/sms\" --sms-method POST"
Write-Host "2) Simulate a call via Twilio CLI (replace numbers):"
Write-Host "   twilio api:core:calls:create --from \"+1YourTwilioNumber\" --to \"+1YourTestNumber\" --url \"$tunnelUrl/twilio/webhook/voice/start\""
Write-Host ""
Write-Host "Tip: To test connectivity without Twilio, POST to $tunnelUrl/local-twilio/voice/test"

Write-Host "Helper finished. Watch the new PowerShell window for server logs."
