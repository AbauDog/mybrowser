
# Script to convert transparent PNG to Multi-Size ICO with Aspect Ratio Preservation
add-type -AssemblyName System.Drawing

$inputFile = "icon\notepad.png"
$outputFile = "icon\notepad_rectified.ico"

$currentDir = Get-Location
$inputPath = Join-Path $currentDir $inputFile
$outputPath = Join-Path $currentDir $outputFile

Write-Host "Converting $inputPath to $outputPath (Preserving Aspect Ratio)"

if (-not (Test-Path $inputPath)) {
    Write-Error "Input file not found."
    exit 1
}

try {
    $srcImg = [System.Drawing.Image]::FromFile($inputPath)
    $sizes = @(16, 32, 48, 256)
    
    $ms = New-Object System.IO.MemoryStream
    $writer = New-Object System.IO.BinaryWriter($ms)
    
    # Header
    $writer.Write([int16]0)
    $writer.Write([int16]1) 
    $writer.Write([int16]$sizes.Count)

    $offset = 6 + (16 * $sizes.Count)
    $pngBuffers = @()

    foreach ($size in $sizes) {
        # Create square canvas
        $newBitmap = New-Object System.Drawing.Bitmap($size, $size)
        $g = [System.Drawing.Graphics]::FromImage($newBitmap)
        $g.Clear([System.Drawing.Color]::Transparent)
        $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
        
        # Calculate aspect ratio
        $ratioW = $size / $srcImg.Width
        $ratioH = $size / $srcImg.Height
        $ratio = [Math]::Min($ratioW, $ratioH)
        
        $w = [int]($srcImg.Width * $ratio)
        $h = [int]($srcImg.Height * $ratio)
        
        # Center image
        $x = [int](($size - $w) / 2)
        $y = [int](($size - $h) / 2)
        
        $g.DrawImage($srcImg, $x, $y, $w, $h)
        $g.Flush()
        
        # Save PNG to memory
        $imgMs = New-Object System.IO.MemoryStream
        $newBitmap.Save($imgMs, [System.Drawing.Imaging.ImageFormat]::Png)
        $buffer = $imgMs.ToArray()
        $pngBuffers += , $buffer
        $len = $buffer.Length
        
        # Write Entry
        $dim = if ($size -ge 256) { 0 } else { [byte]$size }
        $writer.Write([byte]$dim) # Width
        $writer.Write([byte]$dim) # Height
        $writer.Write([byte]0)    # Colors
        $writer.Write([byte]0)    # Reserved
        $writer.Write([int16]1)   # Planes
        $writer.Write([int16]32)  # BPP
        $writer.Write([int32]$len) # Size
        $writer.Write([int32]$offset) # Offset
        
        $offset += $len
        
        $g.Dispose()
        $newBitmap.Dispose()
        $imgMs.Dispose()
    }

    foreach ($buffer in $pngBuffers) {
        $writer.Write($buffer)
    }

    [System.IO.File]::WriteAllBytes($outputPath, $ms.ToArray())
    
    $writer.Close()
    $ms.Dispose()
    $srcImg.Dispose()

    Write-Host "Success: Created $outputPath"
}
catch {
    Write-Error "Failed: $_"
    exit 1
}
