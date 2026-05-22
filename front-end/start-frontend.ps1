$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$url = "http://127.0.0.1:5500/pages/login.html"

Start-Process -FilePath python -ArgumentList "-m http.server 5500 --bind 127.0.0.1" -WorkingDirectory $root -WindowStyle Hidden
Start-Sleep -Seconds 1
Start-Process $url
