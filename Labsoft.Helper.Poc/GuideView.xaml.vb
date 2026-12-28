Imports System.Runtime.InteropServices
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Interop
Imports System.Windows.Media.Animation
Imports Forms = System.Windows.Forms

Partial Friend Class GuideView
    Private ReadOnly host As Forms.Form
    Private windowSource As HwndSource

    Public Sub New(ownerForm As Forms.Form)
        InitializeComponent()
        host = ownerForm
    End Sub

    ' Allocate the native window only after the coordinator can close it on failure.
    Private Sub InitializeWindow()
        Dim interop As New WindowInteropHelper(Me) With {.Owner = host.Handle}
        Dim hwnd = interop.EnsureHandle()
        windowSource = HwndSource.FromHwnd(hwnd)

        ' WPF hit testing alone does not pass clicks through a separate native window.
        Dim styles = GetWindowLong(hwnd, GWL_EXSTYLE)
        If SetWindowLong(hwnd, GWL_EXSTYLE, styles Or WS_EX_TRANSPARENT Or WS_EX_NOACTIVATE Or WS_EX_TOOLWINDOW) = 0 Then
            Dim errorCode = Marshal.GetLastWin32Error()
            If errorCode <> 0 Then Throw New System.ComponentModel.Win32Exception(errorCode)
        End If
    End Sub

    Public Sub ShowStep(target As TargetSnapshot, message As String, number As Integer, total As Integer)
        If windowSource Is Nothing Then InitializeWindow()
        Progress.Text = $"Step {number} of {total}"
        Instruction.Text = message
        Segments.Children.Clear()
        For i = 1 To total
            Segments.Children.Add(New Border With {
                .Width = 19, .Height = 4, .Margin = New Thickness(5, 0, 0, 0),
                .Background = Progress.Foreground, .Opacity = If(i <= number, 1.0, 0.35)
            })
        Next
        ' Opening the draft disables New just before the next step arrives.
        ' Keep its last position for the slide even if it was briefly hidden.
        Reposition(target, animate:=Not Double.IsNaN(Canvas.GetTop(Callout)))
    End Sub

    Public Sub Reposition(target As TargetSnapshot, Optional animate As Boolean = False)
        If Not target.IsAvailable OrElse Not host.Visible OrElse host.WindowState = Forms.FormWindowState.Minimized Then
            Hide()
            Return
        End If

        ' Window coordinates are WPF DIPs. The Viewbox keeps the canvas in
        ' client pixels, relative to the host's screen origin.
        Dim client = host.RectangleToScreen(host.ClientRectangle)
        Dim fromDevice = windowSource.CompositionTarget.TransformFromDevice
        Dim origin = fromDevice.Transform(New Point(client.X, client.Y))
        Left = origin.X
        Top = origin.Y
        Width = client.Width * fromDevice.M11
        Height = client.Height * fromDevice.M22
        Surface.Width = client.Width
        Surface.Height = client.Height

        Dim bounds = target.ScreenBounds
        bounds.Offset(-client.X, -client.Y)
        Canvas.SetLeft(Highlight, bounds.Left - 4)
        Canvas.SetTop(Highlight, bounds.Top - 4)
        Highlight.Width = bounds.Width + 8
        Highlight.Height = bounds.Height + 8

        Canvas.SetLeft(Callout, bounds.Right)
        Callout.Width = Math.Min(450, client.Width - bounds.Right - 32)
        Dim destination = bounds.Top + (bounds.Height - Callout.Height) / 2
        Dim current = Canvas.GetTop(Callout)
        If animate OrElse destination <> CDbl(Callout.GetAnimationBaseValue(Canvas.TopProperty)) Then
            Callout.BeginAnimation(Canvas.TopProperty, Nothing)
            Canvas.SetTop(Callout, destination)
            If animate Then
                Dim slide As New DoubleAnimation(current, destination, TimeSpan.FromMilliseconds(250)) With {
                    .EasingFunction = New SineEase With {.EasingMode = EasingMode.EaseInOut},
                    .FillBehavior = FillBehavior.Stop
                }
                Callout.BeginAnimation(Canvas.TopProperty, slide)
            End If
        End If
        If Not IsVisible Then Show()
    End Sub

    Public Sub Dismiss()
        Callout.BeginAnimation(Canvas.TopProperty, Nothing)
        Callout.ClearValue(Canvas.TopProperty)
        Hide()
    End Sub

    Private Const GWL_EXSTYLE As Integer = -20
    Private Const WS_EX_TRANSPARENT As Integer = &H20
    Private Const WS_EX_TOOLWINDOW As Integer = &H80
    Private Const WS_EX_NOACTIVATE As Integer = &H8000000

    <DllImport("user32.dll", EntryPoint:="GetWindowLongW", SetLastError:=True)>
    Private Shared Function GetWindowLong(hwnd As IntPtr, index As Integer) As Integer
    End Function

    <DllImport("user32.dll", EntryPoint:="SetWindowLongW", SetLastError:=True)>
    Private Shared Function SetWindowLong(hwnd As IntPtr, index As Integer, value As Integer) As Integer
    End Function
End Class
