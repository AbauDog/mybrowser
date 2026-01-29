
add-type -AssemblyName System.Drawing

$iconPath = "icon\notepad_exe_v2.ico"
$absPath = Join-Path (Get-Location) $iconPath

Write-Host "Checking transparency for: $absPath"

if (-not (Test-Path $absPath)) {
    Write-Error "File not found."
    exit
}

try {
    $icon = [System.Drawing.Icon]::ExtractAssociatedIcon($absPath) 
    # ExtractAssociatedIcon often gets a specific size. Let's try loading directly.
    $icon = [System.Drawing.Icon]::new($absPath)
    
    $bitmap = $icon.ToBitmap()
    
    $pixel = $bitmap.GetPixel(0, 0)
    Write-Host "Pixel (0,0) (Top-Left) Color: $($pixel.ToString())"
    Write-Host "Pixel (0,0) Alpha: $($pixel.A)"

    $pixel = $bitmap.GetPixel(0, $bitmap.Height - 1)
    Write-Host "Pixel (0,Bottom) Color: $($pixel.ToString())"
    Write-Host "Pixel (0,Bottom) Alpha: $($pixel.A)"
    
    # Check for *any* transparent pixel
    $hasAlpha = $false
    for ($x = 0; $x -lt $bitmap.Width; $x++) {
        for ($y = 0; $y -lt $bitmap.Height; $y++) {
            if ($bitmap.GetPixel($x, $y).A -lt 255) {
                $hasAlpha = $true
                break
            }
        }
        if ($hasAlpha) { break }
    }
    
    Write-Host "Has any transparent pixels: $hasAlpha"
    
    $bitmap.Dispose()
    $icon.Dispose()
}
catch {
    Write-Error "Error inspecting icon: $_"
}
