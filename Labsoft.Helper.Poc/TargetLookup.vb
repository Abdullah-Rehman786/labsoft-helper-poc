Imports System.Drawing
Imports System.Windows.Forms

Friend Structure TargetSnapshot
    Public ReadOnly Property ScreenBounds As Rectangle
    Public ReadOnly Property IsAvailable As Boolean
    Public ReadOnly Property UnavailableReason As String

    Public Sub New(bounds As Rectangle, Optional reason As String = Nothing)
        ScreenBounds = bounds
        IsAvailable = reason Is Nothing AndAlso bounds.Width > 0 AndAlso bounds.Height > 0
        UnavailableReason = reason
    End Sub
End Structure

' One set of bindings per training form. Only snapshots leave the lookup.
Friend NotInheritable Class TargetLookup
    Implements IDisposable

    Private ReadOnly targets As Dictionary(Of String, Control)
    Public Event Changed()

    Public Sub New(form As RegistrationForm)
        targets = New Dictionary(Of String, Control) From {
            {"Patient.New", form.newButton},
            {"Patient.FirstName", form.firstName},
            {"Patient.Save", form.saveButton}
        }
        For Each target In targets.Values
            AddHandler target.EnabledChanged, AddressOf TargetChanged
            AddHandler target.VisibleChanged, AddressOf TargetChanged
            AddHandler target.LocationChanged, AddressOf TargetChanged
            AddHandler target.SizeChanged, AddressOf TargetChanged
            AddHandler target.ParentChanged, AddressOf TargetChanged
        Next
    End Sub

    Private Sub TargetChanged(sender As Object, e As EventArgs)
        RaiseEvent Changed()
    End Sub

    Public Function Locate(id As String) As TargetSnapshot
        Dim target As Control = Nothing
        If id Is Nothing OrElse Not targets.TryGetValue(id, target) OrElse target.IsDisposed OrElse target.Parent Is Nothing Then
            Return New TargetSnapshot(Rectangle.Empty, "Missing")
        End If
        If Not target.Visible OrElse target.Width = 0 OrElse target.Height = 0 Then
            Return New TargetSnapshot(Rectangle.Empty, "Hidden")
        End If

        ' Map the outer bounds, including the border of a WinForms text box.
        Dim bounds = target.Parent.RectangleToScreen(target.Bounds)
        Return New TargetSnapshot(bounds, If(target.Enabled, Nothing, "Disabled"))
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        For Each target In targets.Values
            RemoveHandler target.EnabledChanged, AddressOf TargetChanged
            RemoveHandler target.VisibleChanged, AddressOf TargetChanged
            RemoveHandler target.LocationChanged, AddressOf TargetChanged
            RemoveHandler target.SizeChanged, AddressOf TargetChanged
            RemoveHandler target.ParentChanged, AddressOf TargetChanged
        Next
        targets.Clear()
    End Sub
End Class
