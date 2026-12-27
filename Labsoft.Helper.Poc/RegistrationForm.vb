Imports System.Drawing
Imports System.Windows.Forms

Public Class RegistrationForm
    Private ReadOnly tutorial As New TutorialRunner()
    Private ReadOnly targets As Dictionary(Of String, Control)
    Private guide As GuideView

    ' Only one draft can be open. Its value lives in the text box until reset.
    Private draftOpen As Boolean
    Private Event RegistrationChanged(outcome As RegistrationOutcome)

    Public Sub New()
        InitializeComponent()
        MinimumSize = SizeFromClientSize(New Size(756, 480))

        targets = New Dictionary(Of String, Control) From {
            {"Patient.New", newButton},
            {"Patient.FirstName", firstName},
            {"Patient.Save", saveButton}
        }
        AddHandler tutorial.StepChanged, AddressOf ShowInstruction
        AddHandler tutorial.Completed, AddressOf CompleteTutorial
    End Sub

    Protected Overrides Sub OnLayout(e As LayoutEventArgs)
        MyBase.OnLayout(e)
        If status Is Nothing Then Return

        ' Keep the controls aligned and leave room for the overlay's callout.
        newButton.Width = CInt(status.Width * 0.44)
        firstName.Width = newButton.Width
        saveButton.Width = newButton.Width
        guide?.Reposition()
    End Sub

    Private Sub HostBoundsChanged(sender As Object, e As EventArgs) Handles Me.LocationChanged, Me.Resize, Me.VisibleChanged, Me.DpiChanged
        guide?.Reposition()
    End Sub

    Private Sub CloseGuide(sender As Object, e As EventArgs) Handles Me.FormClosed, Me.Disposed
        guide?.Close()
        guide = Nothing
    End Sub

    Private Sub SetDraftOpen(isOpen As Boolean)
        draftOpen = isOpen
        newButton.Enabled = Not isOpen
        firstName.Enabled = isOpen
        saveButton.Enabled = isOpen
        saveButton.BackColor = If(isOpen, newButton.ForeColor, Color.FromArgb(230, 236, 241))
    End Sub

    Private Sub OpenDraft(sender As Object, e As EventArgs) Handles newButton.Click
        firstName.Clear()
        SetDraftOpen(True)
        firstName.Focus()
        ShowStatus("Draft open. Use a fictional first name.")
        RaiseEvent RegistrationChanged(RegistrationOutcome.DraftOpened)
    End Sub

    Private Sub NameKeyDown(sender As Object, e As KeyEventArgs) Handles firstName.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            FinishEditing()
        End If
    End Sub

    Private Sub NameValidating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles firstName.Validating
        FinishEditing()
    End Sub

    Private Sub FinishEditing()
        If draftOpen AndAlso CheckName() Then
            ShowStatus("First name accepted. Ready to save.")
        End If
    End Sub

    Private Function CheckName() As Boolean
        ' Invoking Save directly can finish editing without a focus change.
        If firstName.Text.Trim().Length > 0 Then
            RaiseEvent RegistrationChanged(RegistrationOutcome.FirstNameAccepted)
            Return True
        End If

        ShowStatus("First name is required. Enter a name before saving.", isError:=True)
        RaiseEvent RegistrationChanged(RegistrationOutcome.FirstNameInvalid)
        Return False
    End Function

    Private Sub SaveDraft(sender As Object, e As EventArgs) Handles saveButton.Click
        If Not draftOpen Then Return
        If Not CheckName() Then
            firstName.Focus()
            Return
        End If

        SetDraftOpen(False)
        ShowStatus("Simulated save successful. No record was stored.")
        RaiseEvent RegistrationChanged(RegistrationOutcome.PatientSavedSuccessfully)
    End Sub

    Private Sub ShowStatus(message As String, Optional isError As Boolean = False)
        status.Text = message
        status.ForeColor = If(isError, Color.DarkRed, ForeColor)
        status.BackColor = If(isError, Color.MistyRose, Color.FromArgb(235, 245, 247))
    End Sub

    Private Sub StartTutorial(sender As Object, e As EventArgs) Handles startButton.Click
        StopGuidance()
        SetDraftOpen(False)
        firstName.Clear()
        ShowStatus("Tutorial in progress. You can end it at any time.")
        endButton.Enabled = True
        AddHandler RegistrationChanged, AddressOf tutorial.Observe
        tutorial.Start()
    End Sub

    Private Sub ShowInstruction(target As String, instruction As String, number As Integer, total As Integer)
        If guide Is Nothing Then guide = New GuideView(Me)
        guide.ShowStep(targets(target), instruction, number, total)
    End Sub

    Private Sub StopGuidance()
        RemoveHandler RegistrationChanged, AddressOf tutorial.Observe
        guide?.Dismiss()
        endButton.Enabled = False
    End Sub

    Private Sub EndTutorial(sender As Object, e As EventArgs) Handles endButton.Click
        StopGuidance()
        ShowStatus("Tutorial ended. You can continue practicing on your own.")
    End Sub

    Private Sub CompleteTutorial()
        StopGuidance()
        ShowStatus("Tutorial complete. No record was stored.")
    End Sub
End Class
