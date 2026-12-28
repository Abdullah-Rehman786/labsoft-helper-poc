# Run in Windows PowerShell 5.1 on an interactive desktop after a Release build.
param([switch]$Capture)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms, PresentationFramework
Add-Type @'
using System;
using System.Runtime.InteropServices;
public static class OverlayProbe {
    [DllImport("user32.dll")] public static extern IntPtr GetWindow(IntPtr hwnd, int command);
    [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr hwnd);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(System.Drawing.Point point);
}
'@ -ReferencedAssemblies System.Drawing

[Windows.Forms.Application]::EnableVisualStyles()
$exe = Resolve-Path "$PSScriptRoot\..\Labsoft.Helper.Poc\bin\Release\net48\Labsoft.Helper.Poc.exe"
$app = [Reflection.Assembly]::LoadFrom($exe)
$form = $app.CreateInstance('Labsoft.Helper.Poc.RegistrationForm')
$attach = $app.GetType('Labsoft.Helper.Poc.Program').GetMethod('AttachTutorial', [Reflection.BindingFlags]'Static,NonPublic')
$coordinator = $attach.Invoke($null, @($form))
$private = [Reflection.BindingFlags]'Instance,NonPublic'
$guideField = $coordinator.GetType().GetField('guide', $private)
$lookup = $coordinator.GetType().GetProperty('lookup', $private).GetValue($coordinator)
$start = $form.Controls['header'].Controls['startButton']
$end = $form.Controls['header'].Controls['endButton']
$new = $form.Controls['newButton']
$box = $form.Controls['firstName']
$save = $form.Controls['saveButton']
$status = $form.Controls['status']

function Check($ok, $name) {
    if (!$ok) { throw "Failed: $name. Status: $($status.Text)" }
    "PASS: $name"
}

function Pump([int]$ms = 320) {
    $clock = [Diagnostics.Stopwatch]::StartNew()
    do { [Windows.Forms.Application]::DoEvents() } while ($clock.ElapsedMilliseconds -lt $ms)
}

function Click($button) {
    [void]$button.Focus()
    $button.PerformClick()
}

function TabFromName {
    $msg = [Windows.Forms.Message]::Create($box.Handle, 0x100, [IntPtr]9, [IntPtr]1)
    if (!$box.PreProcessMessage([ref]$msg)) { throw 'Tab not handled' }
}

function ExposeTestForm {
    # Background test hosts can open behind the IDE. Raise only the test form,
    # restoring its normal z-order before any hit tests or captures.
    $form.TopMost = $true
    $form.TopMost = $false
    Pump 80
}

function CheckStep($number, $target, $captureName) {
    Pump
    $client = $form.RectangleToScreen($form.ClientRectangle)
    $tip = $card.PointToScreen([Windows.Point]::new(10, 46))
    $expected = $form.PointToScreen([Drawing.Point]::new($target.Right + 10, $target.Top + [Math]::Floor($target.Height / 2)))
    $center = $target.PointToScreen([Drawing.Point]::new($target.Width / 2, $target.Height / 2))
    $painted = [Drawing.Point]::new($tip.X + 100, $tip.Y)
    $outline = $guide.FindName('Highlight')
    $corner = $outline.PointToScreen([Windows.Point]::new(0, 0))
    Check ($guide.IsVisible -and $guide.FindName('Progress').Text -eq "Step $number of 3" -and
        $guide.FindName('Instruction').Text.Length -gt 0) "Step $number progress and instruction"
    Check ($corner.X -eq $client.X + $target.Left - 4 -and $corner.Y -eq $client.Y + $target.Top - 4 -and
        $outline.ActualWidth -eq $target.Width + 8 -and $outline.ActualHeight -eq $target.Height + 8) "Step $number outline surrounds the target"
    Check ([Math]::Abs($tip.X - $expected.X) -le 1 -and [Math]::Abs($tip.Y - $expected.Y) -le 1 -and
        $tip.X + $card.ActualWidth - 10 -le $client.Right) "Step $number arrow alignment and card bounds"
    Check (!$guide.IsActive -and $form.ContainsFocus -and
        [OverlayProbe]::WindowFromPoint($center) -eq $target.Handle -and
        [OverlayProbe]::WindowFromPoint($painted) -eq $form.Handle) "Step $number focus and native click-through"

    if ($Capture -and $captureName) {
        $image = [Drawing.Bitmap]::new($client.Width, $client.Height)
        $graphics = [Drawing.Graphics]::FromImage($image)
        try {
            $graphics.CopyFromScreen($client.Location, [Drawing.Point]::Empty, $client.Size)
            $path = Join-Path $env:TEMP "Labsoft-overlay-$captureName.png"
            $image.Save($path, [Drawing.Imaging.ImageFormat]::Png)
            "Captured $path"
        } finally { $graphics.Dispose(); $image.Dispose() }
    }
}

try {
    $form.Show()
    ExposeTestForm
    Check (!$box.Enabled -and !$save.Enabled -and !$end.Enabled) 'Registration starts idle'
    Check ($lookup.Locate('Unknown').UnavailableReason -eq 'Missing') 'Unknown ID returns an unavailable snapshot'
    Check ($lookup.Locate('Patient.FirstName').UnavailableReason -eq 'Disabled') 'Lookup reports disabled fields'
    $cursor = [Windows.Forms.Cursor]::Position
    Click $start
    $guide = $guideField.GetValue($coordinator)
    $hwnd = [Windows.Interop.WindowInteropHelper]::new($guide).Handle
    $card = $guide.FindName('Callout')
    Click $start
    Check ([OverlayProbe]::GetWindow($hwnd, 4) -eq $form.Handle -and !$guide.Topmost) 'Owned, non-topmost overlay'
    CheckStep 1 $new 'start'
    $snapshot = $lookup.Locate('Patient.New')
    $new.Enabled = $false
    Check ($snapshot.IsAvailable -and !$lookup.Locate('Patient.New').IsAvailable -and !$guide.IsVisible) 'Disabling the target hides guidance without mutating the previous snapshot'
    $new.Enabled = $true
    $new.Visible = $false
    Check ($lookup.Locate('Patient.New').UnavailableReason -eq 'Hidden' -and !$guide.IsVisible) 'Hidden target suspends guidance'
    $new.Visible = $true
    Check ($guide.IsVisible -and $guide.FindName('Progress').Text -eq 'Step 1 of 3') 'Available target resumes the same step'
    $initial = [Windows.Controls.Canvas]::GetTop($card)
    Click $new
    Pump 95
    $middle = [Windows.Controls.Canvas]::GetTop($card)
    Check ($initial -lt $middle -and $middle -lt $box.Top - 30 -and $box.Focused) 'Animation moves while input stays focused'
    CheckStep 2 $box 'name'
    Check ($cursor -eq [Windows.Forms.Cursor]::Position) 'System cursor unchanged'
    $box.Text = '   '
    TabFromName
    Check ($status.Text -like '*required*' -and $guide.FindName('Progress').Text -eq 'Step 2 of 3') 'Spaces rejected'
    [void]$box.Focus()
    $box.Text = 'J'
    Check ($guide.FindName('Progress').Text -eq 'Step 2 of 3') 'No advance on first letter'
    $box.Text = 'John'
    TabFromName
    Check $save.Focused 'Tab transfers focus to Save'
    CheckStep 3 $save 'save'
    $form.Location = [Drawing.Point]::new(40, 50)
    $form.Size = $form.MinimumSize
    CheckStep 3 $save 'minimum'
    Check ($lookup.Locate('Patient.Save').ScreenBounds -eq $form.RectangleToScreen($save.Bounds)) 'Snapshot uses live outer bounds in screen pixels'
    $form.WindowState = 'Maximized'
    CheckStep 3 $save
    $form.WindowState = 'Minimized'
    Pump 200
    Check (![OverlayProbe]::IsWindowVisible($hwnd)) 'Minimize hides overlay'
    $form.WindowState = 'Normal'
    $form.ClientSize = [Drawing.Size]::new(960, 590)
    ExposeTestForm
    CheckStep 3 $save
    [void]$box.Focus()
    $box.Clear()
    Click $save
    Check ($status.Text -like '*required*' -and $box.Focused -and $save.Enabled) 'Cleared name blocks save'
    CheckStep 2 $box 'invalid'
    $box.Text = 'John'
    TabFromName
    Click $save
    Check (!$guide.IsVisible -and !$save.Enabled -and $status.Text -eq 'Tutorial complete. No record was stored.') 'Successful completion'
    Click $start
    Click $new
    Click $end
    Check (!$guide.IsVisible -and $box.Enabled -and !$end.Enabled) 'End during animation preserves draft'
    $box.Text = 'Jane'
    Click $save
    Check ($status.Text -like 'Simulated save*' -and !$guide.IsVisible) 'Ordinary use after End'
    Click $start
    Click $new
    CheckStep 2 $box
    Check ([Windows.Interop.WindowInteropHelper]::new($guide).Handle -eq $hwnd) 'Restart reuses one native window'
    $box.Text = 'John'
    $enter = [Windows.Forms.KeyEventArgs]::new([Windows.Forms.Keys]::Enter)
    $box.GetType().GetMethod('OnKeyDown', [Reflection.BindingFlags]'Instance,NonPublic').Invoke($box, @($enter))
    Check ($enter.SuppressKeyPress -and $guide.FindName('Progress').Text -eq 'Step 3 of 3') 'Enter accepts a valid name'
    Click $start
    Check (!$box.Text -and !$save.Enabled -and $guide.FindName('Progress').Text -eq 'Step 1 of 3') 'Restart interrupts motion and resets the draft'
    Click $new
    # Force the next ShowStep to use a closed WPF window during synchronous validation.
    $box.Text = 'Jane'
    $guide.Close()
    $save.PerformClick()
    Check (!$end.Enabled -and !$guideField.GetValue($coordinator)) 'Renderer failure detaches guidance and discards the broken window'
    Check ($status.Text -like 'Simulated save*' -and !$save.Enabled) 'Save finishes normally despite a rendering exception'
    Click $start
    $guide = $guideField.GetValue($coordinator)
    $hwnd = [Windows.Interop.WindowInteropHelper]::new($guide).Handle
    Check ($guide.IsVisible -and $end.Enabled) 'Restart creates a working overlay after failure'
    Click $new
    $form.Close()
    Pump 50
    Check (![OverlayProbe]::IsWindow($hwnd)) 'Host close destroys overlay'
    Check (!$lookup.Locate('Patient.New').IsAvailable -and !$guideField.GetValue($coordinator)) 'Closing releases bindings and the overlay reference'
} finally {
    $coordinator.Dispose()
    $form.Dispose()
}
