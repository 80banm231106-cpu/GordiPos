param([string]$Url = 'http://192.168.100.4:5000/api/salud')
while ($true) {
    try {
        $r = Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec 2
        if ($r.StatusCode -eq 200) { Write-Host 'API arriba. AHORA detenla en la VM.' -ForegroundColor Green; break }
    } catch {}
    Start-Sleep -Milliseconds 500
}
while ($true) {
    try {
        $r = Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec 2
    } catch {
        $inicio = Get-Date
        Write-Host 'CAIDA detectada' -ForegroundColor Red
        break
    }
    Start-Sleep -Milliseconds 200
}
while ($true) {
    try {
        $r = Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec 2
        if ($r.StatusCode -eq 200) {
            $fin = Get-Date
            $segundos = [math]::Round(($fin - $inicio).TotalSeconds, 2)
            Write-Host "RECUPERADA. Tiempo de recuperacion: $segundos s" -ForegroundColor Cyan
            if (-not (Test-Path 'mttr.csv')) { 'Fecha,Url,Tiempo_s' | Out-File 'mttr.csv' -Encoding utf8 }
            "$(Get-Date -Format 'yyyy-MM-dd HH:mm:ss'),$Url,$segundos" | Out-File 'mttr.csv' -Append -Encoding utf8
            break
        }
    } catch {}
    Start-Sleep -Milliseconds 200
}