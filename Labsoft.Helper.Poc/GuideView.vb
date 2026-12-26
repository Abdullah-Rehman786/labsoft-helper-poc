Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' A passive drawing surface in the same parent as the registration controls.
Friend Class GuideView
    Inherits Control

    Private Const DurationMs As Double = 250
    Private ReadOnly frames As New Timer With {.Interval = 15}
    Private ReadOnly elapsed As New Stopwatch()
    Private ReadOnly progressFont As New Font("Segoe UI", 10, FontStyle.Bold)
    Private target As Control
    Private startY As Integer
    Private instruction As String
    Private stepNumber As Integer
    Private stepCount As Integer

    Public Sub New()
        SetStyle(ControlStyles.Selectable, False)
        TabStop = False
        DoubleBuffered = True
        ResizeRedraw = True
        Visible = False
        AccessibleRole = AccessibleRole.StaticText
        AddHandler frames.Tick, AddressOf DrawFrame
    End Sub

    Public Sub ShowStep(nextTarget As Control, message As String, number As Integer, total As Integer)
        If target IsNot Nothing Then
            ' Retarget from the current position, even halfway through a move.
            startY = PointerY()
            frames.Stop()
            elapsed.Restart()
            frames.Start()
        End If

        target = nextTarget
        instruction = message
        stepNumber = number
        stepCount = total
        AccessibleName = $"Step {number} of {total}. {message}"
        Visible = True
        Invalidate()
    End Sub

    Public Sub Dismiss()
        frames.Stop()
        elapsed.Reset()
        target = Nothing
        Visible = False
    End Sub

    Private Sub DrawFrame(sender As Object, e As EventArgs)
        If elapsed.ElapsedMilliseconds >= DurationMs Then
            frames.Stop()
            elapsed.Reset()
        End If
        Invalidate()
    End Sub

    Private Function PointerY() As Integer
        Dim destination = target.Top + target.Height \ 2 - Top
        If Not elapsed.IsRunning Then Return destination

        Dim t = Math.Min(1.0, elapsed.Elapsed.TotalMilliseconds / DurationMs)
        Dim eased = t * t * (3 - 2 * t)
        Return CInt(startY + (destination - startY) * eased)
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        If target Is Nothing Then Return

        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim y = PointerY()
        Dim arrow = {
            New Point(10, y), New Point(38, y - 23), New Point(38, y - 10),
            New Point(65, y - 10), New Point(65, y + 10), New Point(38, y + 10),
            New Point(38, y + 23)
        }
        Using fill As New SolidBrush(Color.FromArgb(47, 213, 180)),
              outline As New Pen(Color.FromArgb(0, 92, 89), 2) With {.LineJoin = LineJoin.Round}
            g.FillPolygon(fill, arrow)
            g.DrawPolygon(outline, arrow)
        End Using

        Dim card As New Rectangle(80, y - 46, Math.Min(370, Width - 80), 92)
        Dim mint = Color.FromArgb(107, 231, 207)
        Using background As New SolidBrush(Color.FromArgb(23, 45, 68)),
              accent As New SolidBrush(mint)
            g.FillRectangle(background, card)
            g.FillRectangle(accent, card.X, card.Y, 5, card.Height)
            For i = 1 To stepCount
                Dim x = card.Right - 16 - (stepCount - i + 1) * 24
                g.FillRectangle(If(i <= stepNumber, accent, Brushes.SlateGray), x, card.Y + 26, 19, 4)
            Next
        End Using

        TextRenderer.DrawText(g, $"Step {stepNumber} of {stepCount}", progressFont,
                              New Point(card.X + 18, card.Y + 17), mint)
        TextRenderer.DrawText(g, instruction, Font,
                              New Rectangle(card.X + 18, card.Y + 42, card.Width - 32, 50),
                              Color.White, TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix)
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            frames.Dispose()
            progressFont.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub
End Class
