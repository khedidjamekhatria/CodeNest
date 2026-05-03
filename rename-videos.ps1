$videosPath = "D:\CodeNest Project\CodeNestWebsite\CodeNestWebsite\wwwroot\Videos"
$files = Get-ChildItem $videosPath -Filter "*.mp4"
foreach($f in $files) {
    if($f.Length -lt 50000000) {
        Rename-Item $f.FullName -NewName "intro-programming.mp4"
    } else {
        Rename-Item $f.FullName -NewName "intro-web-dev.mp4"
    }
}
