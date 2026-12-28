Imports System.Diagnostics

' One coordinator per form. Only the registration outcome subscription is session-scoped.
Friend NotInheritable Class TutorialCoordinator
    Implements IDisposable

    Private WithEvents host As RegistrationForm
    Private WithEvents lookup As TargetLookup
    Private WithEvents runner As New TutorialRunner()
    Private guide As GuideView
    Private currentTarget As String

    Public Sub New(form As RegistrationForm)
        lookup = New TargetLookup(form)
        host = form
        AddHandler host.startButton.Click, AddressOf StartTutorial
        AddHandler host.endButton.Click, AddressOf EndTutorial
    End Sub

    Private Sub StartTutorial(sender As Object, e As EventArgs)
        StopGuidance()
        host.ResetDraft()
        host.endButton.Enabled = True
        AddHandler host.RegistrationChanged, AddressOf Observe
        RunGuidance(AddressOf runner.Start)
        If currentTarget Is Nothing Then
            host.ShowStatus("Tutorial unavailable. You can continue practicing on your own.")
        Else
            host.ShowStatus("Tutorial in progress. You can end it at any time.")
        End If
    End Sub

    Private Sub Observe(outcome As RegistrationOutcome)
        RunGuidance(Sub() runner.Observe(outcome))
    End Sub

    Private Sub ShowInstruction(id As String, instruction As String, number As Integer, total As Integer) Handles runner.StepChanged
        currentTarget = id
        Dim target = lookup.Locate(id)
        If guide Is Nothing Then guide = New GuideView(host)
        guide.ShowStep(target, instruction, number, total)
    End Sub

    Private Sub RefreshTarget() Handles lookup.Changed, host.Layout, host.LocationChanged,
                                       host.Resize, host.VisibleChanged, host.DpiChanged
        If currentTarget Is Nothing OrElse guide Is Nothing Then Return
        RunGuidance(Sub() guide.Reposition(lookup.Locate(currentTarget)))
    End Sub

    Private Sub EndTutorial(sender As Object, e As EventArgs)
        StopGuidance()
        host.ShowStatus("Tutorial ended. You can continue practicing on your own.")
    End Sub

    Private Sub CompleteTutorial() Handles runner.Completed
        StopGuidance()
        host.ShowStatus("Tutorial complete. No record was stored.")
    End Sub

    Private Sub DetachSession()
        RemoveHandler host.RegistrationChanged, AddressOf Observe
        currentTarget = Nothing
        host.endButton.Enabled = False
    End Sub

    Private Sub StopGuidance()
        DetachSession()
        If guide IsNot Nothing Then RunGuidance(AddressOf guide.Dismiss)
    End Sub

    ' Outcomes are synchronous: a failed lookup or render must return to the
    ' calling validation/save handler, not unwind it or overwrite its status.
    Private Sub RunGuidance(action As Action)
        Try
            action()
        Catch ex As Exception
            Trace.TraceError("Tutorial stopped: {0}", ex.GetType().Name)
            DetachSession()
            CloseGuide()
        End Try
    End Sub

    Private Sub CloseGuide()
        Dim window = guide
        guide = Nothing
        Try
            window?.Close()
        Catch ex As Exception
            Trace.TraceError("Tutorial window cleanup failed: {0}", ex.GetType().Name)
        End Try
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        If host Is Nothing Then Return
        DetachSession()
        RemoveHandler host.startButton.Click, AddressOf StartTutorial
        RemoveHandler host.endButton.Click, AddressOf EndTutorial
        lookup.Dispose()
        lookup = Nothing
        host = Nothing
        CloseGuide()
    End Sub

    Private Sub HostClosed() Handles host.FormClosed, host.Disposed
        Dispose()
    End Sub
End Class
