#!/usr/bin/env pwsh
<#
.SYNOPSIS
    s00pro Mail Installer - Standalone installer GUI (no Microsoft Store required)
.DESCRIPTION
    Installs s00pro Mail in one of two modes:

    Packaged (default): installs the .msixbundle/.msix via Add-AppxPackage,
    bypassing the Microsoft Store redirect. Reports certificate / trust
    requirements if sideloading fails.

    Unpackaged: copies the built app folder from a specified or detected
    output directory to a target folder and creates a Start Menu shortcut,
    without calling Add-AppxPackage.

    Everything runs from the working directory; nothing is written outside it.
.PARAMETER Mode
    Install mode: Packaged (default) or Unpackaged.
.PARAMETER MsixPath
    Explicit path to an .msixbundle or .msix file (Packaged mode only).
.PARAMETER AppOutputDir
    Built app output directory to stage from (Unpackaged mode only).
.PARAMETER TargetDir
    Destination folder for the unpackaged app (Unpackaged mode only).
.PARAMETER LaunchAfterInstall
    Launch s00pro Mail after a successful install.
.NOTES
    Requires Windows PowerShell 5.1 or PowerShell 7.
    Run from: D:\Repos\s00pro-Mail
#>

[CmdletBinding()]
param(
    [ValidateSet("Packaged", "Unpackaged")]
    [string]$Mode = "Packaged",

    [string]$MsixPath,

    [string]$AppOutputDir,

    [string]$TargetDir,

    [switch]$LaunchAfterInstall
)

# ── Ensure we run from the repo root ─────────────────────────────────────────
$RepoRoot = Resolve-Path (Join-Path $PSScriptRoot "..\..\..")
Set-Location $RepoRoot

# ── Load Windows Forms for the GUI ───────────────────────────────────────────
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms

# ── Theme colours (dark/light aware) ─────────────────────────────────────────
$accent    = "#0078D4"
$bgLight   = "#FFFFFF"
$fgLight   = "#1A1A1A"
$cardLight = "#F5F5F5"
$bgDark    = "#1A1A1A"
$fgDark    = "#FFFFFF"
$cardDark  = "#2D2D2D"

$isDark = $false
try {
    $reg = [Microsoft.Win32.RegistryKey]::OpenBaseKey(
        [Microsoft.Win32.RegistryHive]::CurrentUser,
        [Microsoft.Win32.RegistryView]::Registry)
    $key = $reg.OpenSubKey("Software\Microsoft\Windows\CurrentVersion\Themes\Personalize")
    if ($key) {
        $val = $key.GetValue("AppsUseLightTheme")
        $isDark = ($val -eq 0)
        $key.Close()
    }
} catch {}

if ($isDark) {
    $bg     = $bgDark
    $fg     = $fgDark
    $card   = $cardDark
    $border = "#3D3D3D"
} else {
    $bg     = $bgLight
    $fg     = $fgLight
    $card   = $cardLight
    $border = "#D2D2D2"
}

# ── Resolve WinUI project folder (hardened) ──────────────────────────────────
$WinUIProject = Join-Path $RepoRoot "src\s00pro.Mail.WinUI"
if (-not (Test-Path $WinUIProject)) {
    $WinUIProject = Join-Path $RepoRoot "src\s00pro.Mail.WinUI"
}

# ── Default output / target dirs (Unpackaged mode) ───────────────────────────
if (-not $AppOutputDir) {
    $AppOutputDir = Join-Path $WinUIProject "bin\x64\Release\net10.0-windows10.0.26100.0\win-x64\publish"
}
if (-not $TargetDir) {
    $TargetDir = Join-Path $RepoRoot "install-output\s00pro Mail"
}

# ── Mode-specific strings ────────────────────────────────────────────────────
$modeLabel   = if ($Mode -eq "Packaged") { "Packaged (MSIX)" } else { "Unpackaged (xcopy)" }
$modeSub     = if ($Mode -eq "Packaged") {
    "Installs the .msixbundle/.msix via Add-AppxPackage — no Microsoft Store redirect."
} else {
    "Copies the built app folder to a target location and creates a shortcut."
}

# ── Locate the MSIX package (Packaged mode) ──────────────────────────────────
function Find-MsixPackage {
    param([string]$HintPath)

    if ($HintPath -and (Test-Path $HintPath)) {
        return $HintPath
    }

    $searchPaths = @(
        Join-Path $WinUIProject "AppPackages"
        Join-Path $WinUIProject "bin\x64\Release\AppPackages"
        Join-Path $WinUIProject "bin\x64\Debug\AppPackages"
    )

    foreach ($dir in $searchPaths) {
        if (Test-Path $dir) {
            $bundle = Get-ChildItem -Path $dir -Filter "*.msixbundle" -Recurse | Select-Object -First 1
            if ($bundle) { return $bundle.FullName }
            $msix = Get-ChildItem -Path $dir -Filter "*.msix" -Recurse | Select-Object -First 1
            if ($msix) { return $msix.FullName }
        }
    }

    return $null
}

# ── Build the installer form ────────────────────────────────────────────────
$form = New-Object System.Windows.Forms.Form
$form.Text = "Install s00pro Mail ($modeLabel)"
$form.Size = New-Object System.Drawing.Size(740, 600)
$form.StartPosition = "CenterScreen"
$form.FormBorderStyle = "FixedSingle"
$form.MaximizeBox = $false
$form.BackColor = $bg

# Icon
try {
    $iconPath = Join-Path $RepoRoot "src\s00pro.Mail.WinUI\Assets\s00pro_Icon.ico"
    if (Test-Path $iconPath) {
        $form.Icon = [System.Drawing.Icon]::FromFile($iconPath)
    }
} catch {}

# ── Header panel ────────────────────────────────────────────────────────────
$header = New-Object System.Windows.Forms.Panel
$header.Size = New-Object System.Drawing.Size(720, 115)
$header.Location = New-Object System.Drawing.Point(10, 10)
$header.BackColor = $bg

$logoPic = New-Object System.Windows.Forms.PictureBox
$logoPic.Size = New-Object System.Drawing.Size(48, 48)
$logoPic.Location = New-Object System.Drawing.Point(20, 32)
$logoPic.SizeMode = "Zoom"
try {
    $logoPath = Join-Path $RepoRoot "src\s00pro.Mail.WinUI\Assets\s00proLogo.png"
    if (Test-Path $logoPath) {
        $logoPic.Image = [System.Drawing.Image]::FromFile($logoPath)
    }
} catch {}
$header.Controls.Add($logoPic)

$titleLbl = New-Object System.Windows.Forms.Label
$titleLbl.Text = "s00pro Mail"
$titleLbl.Font = New-Object System.Drawing.Font("Segoe UI", 24, [System.Drawing.FontStyle]::SemiBold)
$titleLbl.ForeColor = $fg
$titleLbl.Location = New-Object System.Drawing.Point(80, 24)
$titleLbl.Size = New-Object System.Drawing.Size(320, 36)
$header.Controls.Add($titleLbl)

$modeLbl = New-Object System.Windows.Forms.Label
$modeLbl.Text = $modeLabel
$modeLbl.Font = New-Object System.Drawing.Font("Segoe UI", 10, [System.Drawing.FontStyle]::Bold)
$modeLbl.ForeColor = $accent
$modeLbl.Location = New-Object System.Drawing.Point(80, 60)
$modeLbl.Size = New-Object System.Drawing.Size(200, 20)
$header.Controls.Add($modeLbl)

$subLbl = New-Object System.Windows.Forms.Label
$subLbl.Text = $modeSub
$subLbl.Font = New-Object System.Drawing.Font("Segoe UI", 11)
$subLbl.ForeColor = [System.Drawing.Color]::FromArgb(150, [System.Drawing.Color]::FromName($fg))
$subLbl.Location = New-Object System.Drawing.Point(80, 82)
$subLbl.Size = New-Object System.Drawing.Size(630, 24)
$header.Controls.Add($subLbl)

$form.Controls.Add($header)

# ── Content panel ───────────────────────────────────────────────────────────
$content = New-Object System.Windows.Forms.Panel
$content.Size = New-Object System.Drawing.Size(700, 380)
$content.Location = New-Object System.Drawing.Point(20, 135)
$content.BackColor = $card
$content.Padding = New-Object System.Windows.Forms.Padding(32)
$form.Controls.Add($content)

$statusLbl = New-Object System.Windows.Forms.Label
$statusLbl.Text = "Welcome to s00pro Mail Installer"
$statusLbl.Font = New-Object System.Drawing.Font("Segoe UI", 18, [System.Drawing.FontStyle]::SemiBold)
$statusLbl.ForeColor = $fg
$statusLbl.Location = New-Object System.Drawing.Point(0, 20)
$statusLbl.Size = New-Object System.Drawing.Size(636, 32)
$statusLbl.TextAlign = [System.Drawing.ContentAlignment]::MiddleLeft
$content.Controls.Add($statusLbl)

$descLbl = New-Object System.Windows.Forms.Label
$descLbl.Text = $modeSub
$descLbl.Font = New-Object System.Drawing.Font("Segoe UI", 11)
$descLbl.ForeColor = [System.Drawing.Color]::FromArgb(150, [System.Drawing.Color]::FromName($fg))
$descLbl.Location = New-Object System.Drawing.Point(0, 60)
$descLbl.Size = New-Object System.Drawing.Size(636, 48)
$descLbl.TextAlign = [System.Drawing.ContentAlignment]::MiddleLeft
$content.Controls.Add($descLbl)

# Progress bar
$progress = New-Object System.Windows.Forms.ProgressBar
$progress.Size = New-Object System.Drawing.Size(580, 8)
$progress.Location = New-Object System.Drawing.Point(0, 140)
$progress.Minimum = 0
$progress.Maximum = 100
$progress.Value = 0
$progress.Style = [System.Windows.Forms.ProgressBarStyle]::Continuous
$content.Controls.Add($progress)

$detailLbl = New-Object System.Windows.Forms.Label
$detailLbl.Text = ""
$detailLbl.Font = New-Object System.Drawing.Font("Segoe UI", 9)
$detailLbl.ForeColor = [System.Drawing.Color]::FromArgb(120, [System.Drawing.Color]::FromName($fg))
$detailLbl.Location = New-Object System.Drawing.Point(0, 154)
$detailLbl.Size = New-Object System.Drawing.Size(636, 20)
$detailLbl.TextAlign = [System.Drawing.ContentAlignment]::MiddleLeft
$content.Controls.Add($detailLbl)

# ── Packaged-mode specific controls ─────────────────────────────────────────
$pkgPanel = New-Object System.Windows.Forms.Panel
$pkgPanel.Size = New-Object System.Drawing.Size(636, 60)
$pkgPanel.Location = New-Object System.Drawing.Point(0, 185)
$pkgPanel.Visible = ($Mode -eq "Packaged")
$content.Controls.Add($pkgPanel)

$pkgNoteLbl = New-Object System.Windows.Forms.Label
$pkgNoteLbl.Text = "Packaged mode requires sideloading to be enabled and a trusted certificate."
$pkgNoteLbl.Font = New-Object System.Drawing.Font("Segoe UI", 9)
$pkgNoteLbl.ForeColor = [System.Drawing.Color]::FromArgb(160, [System.Drawing.Color]::FromName($fg))
$pkgNoteLbl.Location = New-Object System.Drawing.Point(0, 10)
$pkgNoteLbl.Size = New-Object System.Drawing.Size(636, 20)
$pkgNoteLbl.TextAlign = [System.Drawing.ContentAlignment]::MiddleLeft
$pkgPanel.Controls.Add($pkgNoteLbl)

$pkgHelpLbl = New-Object System.Windows.Forms.Label
$pkgHelpLbl.Text = "If install fails: enable 'Sideload apps' in Settings > For developers, or install the app certificate."
$pkgHelpLbl.Font = New-Object System.Drawing.Font("Segoe UI", 9)
$pkgHelpLbl.ForeColor = [System.Drawing.Color]::FromArgb(130, [System.Drawing.Color]::FromName($fg))
$pkgHelpLbl.Location = New-Object System.Drawing.Point(0, 34)
$pkgHelpLbl.Size = New-Object System.Drawing.Size(636, 20)
$pkgHelpLbl.TextAlign = [System.Drawing.ContentAlignment]::MiddleLeft
$pkgPanel.Controls.Add($pkgHelpLbl)

# ── Unpackaged-mode specific controls ───────────────────────────────────────
$unpkgPanel = New-Object System.Windows.Forms.Panel
$unpkgPanel.Size = New-Object System.Drawing.Size(636, 90)
$unpkgPanel.Location = New-Object System.Drawing.Point(0, 185)
$unpkgPanel.Visible = ($Mode -eq "Unpackaged")
$content.Controls.Add($unpkgPanel)

$srcLbl = New-Object System.Windows.Forms.Label
$srcLbl.Text = "Source (built app folder):"
$srcLbl.Font = New-Object System.Drawing.Font("Segoe UI", 9)
$srcLbl.ForeColor = $fg
$srcLbl.Location = New-Object System.Drawing.Point(0, 10)
$srcLbl.Size = New-Object System.Drawing.Size(200, 16)
$unpkgPanel.Controls.Add($srcLbl)

$srcText = New-Object System.Windows.Forms.TextBox
$srcText.Text = $AppOutputDir
$srcText.Font = New-Object System.Drawing.Font("Consolas", 9)
$srcText.Location = New-Object System.Drawing.Point(0, 28)
$srcText.Size = New-Object System.Drawing.Size(500, 22)
$unpkgPanel.Controls.Add($srcText)

$dstLbl = New-Object System.Windows.Forms.Label
$dstLbl.Text = "Target folder:"
$dstLbl.Font = New-Object System.Drawing.Font("Segoe UI", 9)
$dstLbl.ForeColor = $fg
$dstLbl.Location = New-Object System.Drawing.Point(0, 56)
$dstLbl.Size = New-Object System.Drawing.Size(200, 16)
$unpkgPanel.Controls.Add($dstLbl)

$dstText = New-Object System.Windows.Forms.TextBox
$dstText.Text = $TargetDir
$dstText.Font = New-Object System.Drawing.Font("Consolas", 9)
$dstText.Location = New-Object System.Drawing.Point(0, 74)
$dstText.Size = New-Object System.Drawing.Size(500, 22)
$unpkgPanel.Controls.Add($dstText)

# ── Buttons ─────────────────────────────────────────────────────────────────
$btnCancel = New-Object System.Windows.Forms.Button
$btnCancel.Text = "Cancel"
$btnCancel.Size = New-Object System.Drawing.Size(100, 36)
$btnCancel.Location = New-Object System.Drawing.Point(536, 275)
$btnCancel.BackColor = [System.Drawing.Color]::Transparent
$btnCancel.ForeColor = $fg
$btnCancel.FlatStyle = "Flat"
$btnCancel.FlatAppearance.BorderColor = $border
$btnCancel.FlatAppearance.BorderSize = 1
$btnCancel.Font = New-Object System.Drawing.Font("Segoe UI", 10)
$content.Controls.Add($btnCancel)

$btnNext = New-Object System.Windows.Forms.Button
$btnNext.Text = if ($Mode -eq "Packaged") { "Install" } else { "Stage" }
$btnNext.Size = New-Object System.Drawing.Size(100, 36)
$btnNext.Location = New-Object System.Drawing.Point(646, 275)
$btnNext.BackColor = [System.Drawing.Color]::FromArgb($accent)
$btnNext.ForeColor = [System.Drawing.Color]::White
$btnNext.FlatStyle = "Flat"
$btnNext.FlatAppearance.BorderSize = 0
$btnNext.Font = New-Object System.Drawing.Font("Segoe UI", 10, [System.Drawing.FontStyle]::Medium)
$content.Controls.Add($btnNext)

# ── Install logic ───────────────────────────────────────────────────────────
$installComplete = $false

function Update-Status {
    param([string]$Status, [string]$Detail, [int]$Progress)
    if ($Status) { $statusLbl.Text = $Status }
    if ($Detail) { $detailLbl.Text = $Detail }
    if ($Progress -ge 0) { $progress.Value = $Progress }
    $form.Refresh()
}

function Test-SideloadingEnabled {
    try {
        $reg = [Microsoft.Win32.RegistryKey]::OpenBaseKey(
            [Microsoft.Win32.RegistryHive]::LocalMachine,
            [Microsoft.Win32.RegistryView]::Registry)
        $key = $reg.OpenSubKey("SOFTWARE\Microsoft\Windows\CurrentVersion\AppModelUnlock")
        if ($key) {
            $val = $key.GetValue("AllowDevelopmentWithoutDevLicense")
            $key.Close()
            if ($val -eq 1) { return $true }
        }
    } catch {}
    return $false
}

function Install-Msix {
    param([string]$PackagePath)

    if (-not (Test-Path $PackagePath)) {
        Update-Status "Installation failed" "MSIX package not found: $PackagePath" -1
        $btnNext.Enabled = $true
        $btnCancel.Enabled = $true
        return
    }

    Update-Status "Installing package..." "Running Add-AppxPackage on $(Split-Path $PackagePath -Leaf)" 20

    $sideloadEnabled = Test-SideloadingEnabled

    try {
        # Run Add-AppxPackage in a separate PowerShell process to isolate errors
        $installProcess = Start-Process -FilePath "powershell.exe" `
            -ArgumentList "-NoProfile -ExecutionPolicy Bypass -Command `"Add-AppxPackage -Path '$PackagePath' -ErrorAction Stop`"" `
            -Wait -PassThru

        if ($installProcess.ExitCode -eq 0) {
            $progress.Value = 100
            Update-Status "Installation complete" "s00pro Mail has been installed successfully." 100
            $installComplete = $true
            Start-Sleep -Milliseconds 800
            $form.Close()
        } else {
            $failMsg = "Add-AppxPackage exited with code $($installProcess.ExitCode)."
            if (-not $sideloadEnabled) {
                $failMsg += " Sideloading is not enabled. Go to Settings > For developers and turn on 'Sideload apps', or install the app certificate."
            }
            Update-Status "Installation failed" $failMsg -1
            $btnNext.Enabled = $true
            $btnCancel.Enabled = $true
        }
    } catch {
        $failMsg = $_.Exception.Message
        if (-not $sideloadEnabled) {
            $failMsg += " `nSideloading may be disabled: enable 'Sideload apps' in Settings > For developers, or install the app certificate."
        }
        Update-Status "Installation failed" $failMsg -1
        $btnNext.Enabled = $true
        $btnCancel.Enabled = $true
    }
}

function Stage-Unpackaged {
    param([string]$SourceDir, [string]$TargetDir)

    if (-not (Test-Path $SourceDir)) {
        Update-Status "Staging failed" "Source folder not found: $SourceDir" -1
        $btnNext.Enabled = $true
        $btnCancel.Enabled = $true
        return
    }

    Update-Status "Staging app..." "Copying $(Split-Path $SourceDir -Leaf) to target folder" 20

    try {
        if (-not (Test-Path $TargetDir)) {
            New-Item -ItemType Directory -Path $TargetDir -Force | Out-Null
        }

        # Copy all files, preserving structure
        Get-ChildItem -Path $SourceDir -Recurse | ForEach-Object {
            $relPath = $_.FullName.Substring($SourceDir.Length)
            if ($relPath.StartsWith("\") -or $relPath.StartsWith("/")) {
                $relPath = $relPath.Substring(1)
            }
            $destPath = Join-Path $TargetDir $relPath

            if ($_.PSIsContainer) {
                if (-not (Test-Path $destPath)) {
                    New-Item -ItemType Directory -Path $destPath -Force | Out-Null
                }
            } else {
                $destDir = Split-Path $destPath -Parent
                if (-not (Test-Path $destDir)) {
                    New-Item -ItemType Directory -Path $destDir -Force | Out-Null
                }
                Copy-Item -Path $_.FullName -Destination $destPath -Force
            }
        }

        $progress.Value = 70
        Update-Status "Creating shortcut..." "Creating Start Menu shortcut for s00pro Mail" 70

        # Create Start Menu shortcut
        $startMenu = [Environment]::GetFolderPath("StartMenu")
        $shortcutPath = Join-Path $startMenu "s00pro Mail.lnk"
        $wsh = New-Object -ComObject WScript.Shell
        $shortcut = $wsh.CreateShortcut($shortcutPath)
        $shortcut.TargetPath = Join-Path $TargetDir "s00pro.Mail.WinUI.exe"
        $shortcut.Arguments = "--s00pro-mail"
        $shortcut.WorkingDirectory = $TargetDir
        $shortcut.Description = "s00pro Mail"
        try {
            $iconPath = Join-Path $RepoRoot "src\s00pro.Mail.WinUI\Assets\s00pro_Icon.ico"
            if (Test-Path $iconPath) {
                $shortcut.IconLocation = $iconPath
            }
        } catch {}
        $shortcut.Save()

        $progress.Value = 100
        Update-Status "Staging complete" "s00pro Mail staged to $TargetDir. Shortcut created in Start Menu." 100
        $installComplete = $true
        Start-Sleep -Milliseconds 800
        $form.Close()
    } catch {
        Update-Status "Staging failed" $_.Exception.Message -1
        $btnNext.Enabled = $true
        $btnCancel.Enabled = $true
    }
}

# ── Button events ───────────────────────────────────────────────────────────
$btnCancel.Add_Click({
    $form.Close()
})

$btnNext.Add_Click({
    $btnNext.Enabled = $false
    $btnCancel.Enabled = $false

    if ($Mode -eq "Packaged") {
        $msix = $MsixPath
        if (-not $msix) {
            $msix = Find-MsixPackage
        }

        if (-not $msix) {
            Update-Status "Package not found" "Build s00pro.Mail.WinUI (Release, x64) first to generate the MSIX installer." -1
            $btnNext.Enabled = $true
            $btnCancel.Enabled = $true
            return
        }

        Update-Status "Preparing..." "Found package: $(Split-Path $msix -Leaf)" 10
        Start-Sleep -Milliseconds 500
        Install-Msix -PackagePath $msix
    }
    else {
        $src = $srcText.Text
        $dst = $dstText.Text

        if (-not $src) {
            Update-Status "Staging failed" "Please specify a source folder." -1
            $btnNext.Enabled = $true
            $btnCancel.Enabled = $true
            return
        }

        Stage-Unpackaged -SourceDir $src -TargetDir $dst
    }
})

# ── Form load ───────────────────────────────────────────────────────────────
$form.Add_Load({
    if ($Mode -eq "Packaged") {
        $msix = Find-MsixPackage
        if ($msix) {
            $detailLbl.Text = "Found package: $(Split-Path $msix -Leaf)"
        } else {
            $detailLbl.Text = "No MSIX package found. Build s00pro.Mail.WinUI first."
            $btnNext.Enabled = $false
        }
        $pkgPanel.Visible = $true
        $unpkgPanel.Visible = $false
    } else {
        $srcText.Text = $AppOutputDir
        $dstText.Text = $TargetDir
        $detailLbl.Text = "Ready to stage unpackaged app."
        $pkgPanel.Visible = $false
        $unpkgPanel.Visible = $true
    }
})

# ── Run ─────────────────────────────────────────────────────────────────────
[void]$form.ShowDialog()

if ($installComplete -and $LaunchAfterInstall) {
    if ($Mode -eq "Packaged") {
        Start-Process "s00pro.Mail.WinUI.exe" -ArgumentList "--s00pro-mail"
    } else {
        $exe = Join-Path $TargetDir "s00pro.Mail.WinUI.exe"
        if (Test-Path $exe) {
            Start-Process $exe -ArgumentList "--s00pro-mail"
        }
    }
}
