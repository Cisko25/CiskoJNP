$transcript = "C:\Users\franc\.cursor\projects\c-Users-franc-Desktop-CJP\agent-transcripts\acafc050-d8a6-491e-8347-f35e74d337b1\acafc050-d8a6-491e-8347-f35e74d337b1.jsonl"
$lines = Get-Content $transcript

$files = @{}

for ($i = 0; $i -lt $lines.Count; $i++) {
    $obj = ($lines[$i] | ConvertFrom-Json)
    if ($obj.message.content) {
        foreach ($c in $obj.message.content) {
            if ($c.type -eq "tool_use") {
                $path = $c.input.path
                if ($path -and ($path -match "Models|Services|Platforms")) {
                    $key = [System.IO.Path]::GetFileName($path)
                    if ($c.name -eq "Write") {
                        $files[$key] = $c.input.contents
                    }
                    elseif ($c.name -eq "StrReplace") {
                        $oldStr = $c.input.old_string
                        $newStr = $c.input.new_string
                        if ($files.ContainsKey($key)) {
                            if ($files[$key].Contains($oldStr)) {
                                $files[$key] = $files[$key].Replace($oldStr, $newStr)
                            }
                        } else {
                            if ($key -eq "AndroidManifest.xml" -or $key -eq "MainActivity.cs") {
                                $files[$key] = $newStr
                            }
                        }
                    }
                }
            }
        }
    }
}

# Create Directories
New-Item -ItemType Directory -Force -Path "Models" | Out-Null
New-Item -ItemType Directory -Force -Path "Services" | Out-Null
New-Item -ItemType Directory -Force -Path "Platforms\Android" | Out-Null

# Write Models
$files["GameConfig.cs"] | Set-Content "Models\GameConfig.cs" -Encoding UTF8
$files["Achievement.cs"] | Set-Content "Models\Achievement.cs" -Encoding UTF8
$files["GameTheme.cs"] | Set-Content "Models\GameTheme.cs" -Encoding UTF8
$files["MatchRecord.cs"] | Set-Content "Models\MatchRecord.cs" -Encoding UTF8

# Write Services
$files["AuthService.cs"] | Set-Content "Services\AuthService.cs" -Encoding UTF8
$files["FirebaseService.cs"] | Set-Content "Services\FirebaseService.cs" -Encoding UTF8
$files["AchievementService.cs"] | Set-Content "Services\AchievementService.cs" -Encoding UTF8

# Write Platforms\Android
$files["AndroidManifest.xml"] | Set-Content "Platforms\Android\AndroidManifest.xml" -Encoding UTF8
$files["MainActivity.cs"] | Set-Content "Platforms\Android\MainActivity.cs" -Encoding UTF8
$files["WebAuthenticationCallbackActivity.cs"] | Set-Content "Platforms\Android\WebAuthenticationCallbackActivity.cs" -Encoding UTF8

# Write MainApplication.cs
@'
using Android.App;
using Android.Runtime;

namespace JackNPoy;

[Application]
public class MainApplication : MauiApplication
{
	public MainApplication(IntPtr handle, JniHandleOwnership ownership)
		: base(handle, ownership)
	{
	}

	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
'@ | Set-Content "Platforms\Android\MainApplication.cs" -Encoding UTF8

Write-Host "All source files successfully written!"
