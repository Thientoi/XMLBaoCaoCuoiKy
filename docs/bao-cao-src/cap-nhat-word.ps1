<#
  cap-nhat-word.ps1 - Mo bao cao bang Microsoft Word (COM), cap nhat Muc luc / Danh muc hinh / Danh muc bang
  va cac truong (so trang), luu lai, xuat them ban PDF de doc thu.
#>
param(
  [string]$Docx = (Join-Path $PSScriptRoot "..\BaoCao_QuanLyNhanVienNhaHang.docx"),
  [string]$Pdf = (Join-Path $PSScriptRoot "..\BaoCao_QuanLyNhanVienNhaHang.pdf")
)
$ErrorActionPreference = 'Stop'
$Docx = (Resolve-Path $Docx).Path
$word = New-Object -ComObject Word.Application
$word.Visible = $false
$word.DisplayAlerts = 0
try {
  $doc = $word.Documents.Open($Docx, $false, $false, $false)
  for ($lan = 0; $lan -lt 2; $lan++) {
    foreach ($toc in $doc.TablesOfContents) { [void]$toc.Update() }
    [void]$doc.Fields.Update()
  }
  $doc.Save()
  "Trang: " + $doc.ComputeStatistics(2)
  if ($Pdf) {
    # PDF/A-1b de Word nhung du moi phong chu; tao bookmark theo tieu de de dieu huong trong PDF.
    # Doi so: file, PDF(17), khong mo, toi uu in(0), ca tai lieu(0), tu 1, den 1, noi dung(0),
    #         thuoc tinh tai lieu, IRM, bookmark theo heading(1), the cau truc, bitmap font thieu, PDF/A
    $doc.ExportAsFixedFormat($Pdf, 17, $false, 0, 0, 1, 1, 0, $true, $true, 1, $true, $true, $true)
    "PDF: $Pdf"
  }
  $doc.Close($false)
}
finally {
  $word.Quit()
  [void][System.Runtime.InteropServices.Marshal]::ReleaseComObject($word)
}
