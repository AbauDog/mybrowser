
add-type -AssemblyName System.Drawing
$img = [System.Drawing.Image]::FromFile("icon\notepad.png")
Write-Host "Width: $($img.Width)"
Write-Host "Height: $($img.Height)"
$img.Dispose()
