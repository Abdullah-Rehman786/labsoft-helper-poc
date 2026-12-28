Imports System.Drawing
Imports System.Windows.Forms

Public Class RegistrationForm
    ' Only one draft can be open. Its value lives in the text box until reset.
    Private draftOpen As Boolean
    Friend Event RegistrationChanged(outcome As RegistrationOutcome)

    Public Sub New()
        InitializeComponent()
        MinimumSize = SizeFromClientSize(New Size(756, 480))
    End Sub

    Protected Overrides Sub OnLayout(e As LayoutEventArgs)
        MyBase.OnLayout(e)
        If status Is Nothing Then Return

        ' Keep the controls aligned and leave room for the overlay's callout.
        newButton.Width = CInt(status.Width * 0.44)
        firstName.Width = newButton.Width
        saveButton.Width = newButton.Width
    End Sub

    Friend Sub ResetDraft()
        SetDraftOpen(False)
        firstName.Clear()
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

    Friend Sub ShowStatus(message As String, Optional isError As Boolean = False)
        status.Text = message
        status.ForeColor = If(isError, Color.DarkRed, ForeColor)
        status.BackColor = If(isError, Color.MistyRose, Color.FromArgb(235, 245, 247))
    End Sub
End Class

Friend Enum RegistrationOutcome
    DraftOpened
    FirstNameAccepted
    FirstNameInvalid
    PatientSavedSuccessfully
End Enum
