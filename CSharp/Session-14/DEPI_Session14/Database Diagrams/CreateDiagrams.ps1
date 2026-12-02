Add-Type -AssemblyName PresentationCore,PresentationFramework,WindowsBase
$culture = [Globalization.CultureInfo]::InvariantCulture
$font = New-Object Windows.Media.Typeface('Segoe UI')
$navy = [System.Windows.Media.Brushes]::MidnightBlue
$ink = [System.Windows.Media.Brushes]::DarkSlateGray
$muted = [System.Windows.Media.Brushes]::SlateGray
$white = [System.Windows.Media.Brushes]::White
$lineBrush = [System.Windows.Media.SolidColorBrush]::new([System.Windows.Media.Color]::FromRgb(115, 137, 161))
function Draw-Text($dc, [string]$text, [double]$x, [double]$y, [double]$size, $brush, [bool]$bold=$false) {
    $style = if ($bold) { [System.Windows.FontStyles]::Normal } else { [System.Windows.FontStyles]::Normal }
    $weight = if ($bold) { [System.Windows.FontWeights]::SemiBold } else { [System.Windows.FontWeights]::Normal }
    $type = [System.Windows.Media.Typeface]::new('Segoe UI', $style, $weight, [System.Windows.FontStretches]::Normal)
    $ft = [System.Windows.Media.FormattedText]::new($text, $culture, [System.Windows.FlowDirection]::LeftToRight, $type, $size, $brush, 1.0)
    $dc.DrawText($ft, [System.Windows.Point]::new($x, $y))
}
function Draw-Card($dc, [string]$name, [string[]]$fields, [double]$x, [double]$y, [double]$w=360, [double]$h=245) {
    $rect = [System.Windows.Rect]::new($x,$y,$w,$h)
    $dc.DrawRoundedRectangle($white, $lineBrush, $rect, 12, 12)
    $header = [System.Windows.Rect]::new($x,$y,$w,48)
    $dc.DrawRoundedRectangle($navy, $navy, $header, 12, 12)
    $dc.DrawRectangle($navy,$null,[System.Windows.Rect]::new($x,$y+28,$w,20))
    Draw-Text $dc $name ($x+18) ($y+21) 21 $white $true
    for($i=0;$i -lt $fields.Count;$i++){ Draw-Text $dc $fields[$i] ($x+20) ($y+62+$i*30) 17 $ink }
}
function Draw-Relation($dc,[double]$x1,[double]$y1,[double]$x2,[double]$y2,[string]$label,[double]$lx,[double]$ly) {
    $pen=[System.Windows.Media.Pen]::new($lineBrush,3)
    $dc.DrawLine($pen,[System.Windows.Point]::new($x1,$y1),[System.Windows.Point]::new($x2,$y2))
    Draw-Text $dc $label $lx $ly 15 $muted $true
}
function Save-Diagram([string]$file,[double]$width,[double]$height,[string]$title,[string]$subtitle,[scriptblock]$draw) {
    $visual=[System.Windows.Media.DrawingVisual]::new(); $dc=$visual.RenderOpen()
    $dc.DrawRectangle([System.Windows.Media.SolidColorBrush]::new([System.Windows.Media.Color]::FromRgb(246,248,251)),$null,[System.Windows.Rect]::new(0,0,$width,$height))
    Draw-Text $dc $title 55 35 32 $navy $true
    Draw-Text $dc $subtitle 56 82 17 $muted
    & $draw $dc
    $dc.Close()
    $bmp=[System.Windows.Media.Imaging.RenderTargetBitmap]::new([int]$width,[int]$height,96,96,[System.Windows.Media.PixelFormats]::Pbgra32)
    $bmp.Render($visual)
    $encoder=[System.Windows.Media.Imaging.PngBitmapEncoder]::new(); $encoder.Frames.Add([System.Windows.Media.Imaging.BitmapFrame]::Create($bmp))
    $stream=[IO.File]::Create($file); try{$encoder.Save($stream)}finally{$stream.Dispose()}
}
Save-Diagram (Join-Path $PSScriptRoot 'ECommerceSystem-DatabaseDiagram.png') 1600 1000 'E-Commerce System' 'Entity relationship diagram | Junction table: OrderDetail' {
    param($dc)
    Draw-Card $dc 'Category' @('PK  Id : int','Name : string') 70 210 340 180
    Draw-Card $dc 'Product' @('PK  Id : int','Name : string','Price : decimal','FK  CategoryId : int') 530 180 370 230
    Draw-Card $dc 'Customer' @('PK  Id : int','Name : string','Email : string') 1120 180 370 210
    Draw-Card $dc 'Order' @('PK  Id : int','OrderDate : DateTime','FK  CustomerId : int') 1120 620 370 210
    Draw-Card $dc 'OrderDetail' @('PK, FK  OrderId : int','PK, FK  ProductId : int','Quantity : int') 530 620 370 210
    Draw-Relation $dc 410 290 530 290 '1  to  many' 416 258
    Draw-Relation $dc 900 720 1120 720 'many  to  1' 925 685
    Draw-Relation $dc 715 410 715 620 '1  to  many' 730 505
    Draw-Relation $dc 1305 390 1305 620 '1  to  many' 1320 493
}
Save-Diagram (Join-Path $PSScriptRoot 'LibrarySystem-DatabaseDiagram.png') 1400 850 'Library System' 'Entity relationship diagram | Junction table: Loan' {
    param($dc)
    Draw-Card $dc 'Author' @('PK  Id : int','Name : string','BirthDate : DateTime') 65 245 340 205
    Draw-Card $dc 'Book' @('PK  Id : int','Title : string','ISBN : string','FK  AuthorId : int') 520 195 350 235
    Draw-Card $dc 'Borrower' @('PK  Id : int','Name : string','MembershipDate : DateTime') 65 565 360 205
    Draw-Card $dc 'Loan' @('PK, FK  BookId : int','PK, FK  BorrowerId : int','LoanDate : DateTime','ReturnDate : DateTime?') 880 430 430 255
    Draw-Relation $dc 405 330 520 330 '1  to  many' 410 295
    Draw-Relation $dc 870 325 1080 430 '1  to  many' 900 355
    Draw-Relation $dc 425 660 880 590 '1  to  many' 565 630
}
Save-Diagram (Join-Path $PSScriptRoot 'HealthCareSystem-DatabaseDiagram.png') 1400 750 'Health Care System' 'Entity relationship diagram | Junction table: Appointment' {
    param($dc)
    Draw-Card $dc 'Patient' @('PK  Id : int','Name : string','DateOfBirth : DateTime') 65 270 350 205
    Draw-Card $dc 'Appointment' @('PK, FK  PatientId : int','PK, FK  DoctorId : int','AppointmentDate : DateTime') 520 250 390 225
    Draw-Card $dc 'Doctor' @('PK  Id : int','Name : string','Specialization : string') 1010 270 350 205
    Draw-Relation $dc 415 375 520 375 '1  to  many' 420 340
    Draw-Relation $dc 910 375 1010 375 'many  to  1' 913 340
    Draw-Text $dc 'Patient and Doctor are many-to-many through Appointment.' 525 545 18 $muted $true
}



