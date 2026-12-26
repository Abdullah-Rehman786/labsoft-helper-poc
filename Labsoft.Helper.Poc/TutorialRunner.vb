Friend Enum RegistrationOutcome
    DraftOpened
    FirstNameAccepted
    FirstNameInvalid
    PatientSavedSuccessfully
End Enum

Friend Class TutorialRunner
    Private Shared ReadOnly Steps As (Target As String, Instruction As String, AdvanceOn As RegistrationOutcome)() = {
        ("Patient.New", "Select New Patient to begin.", RegistrationOutcome.DraftOpened),
        ("Patient.FirstName", "Enter a first name, such as John, then press Tab.", RegistrationOutcome.FirstNameAccepted),
        ("Patient.Save", "Select Save to finish the practice registration.", RegistrationOutcome.PatientSavedSuccessfully)
    }

    Private currentIndex As Integer

    Public Event StepChanged(target As String, instruction As String, number As Integer, total As Integer)
    Public Event Completed()

    Public Sub Start()
        ShowStep(0)
    End Sub

    Public Sub Observe(outcome As RegistrationOutcome)
        ' Only the current step can consume this notification.
        If outcome = Steps(currentIndex).AdvanceOn Then
            If currentIndex = Steps.Length - 1 Then
                RaiseEvent Completed()
            Else
                ShowStep(currentIndex + 1)
            End If
        ElseIf outcome = RegistrationOutcome.FirstNameInvalid AndAlso currentIndex = 2 Then
            ShowStep(1)
        End If
    End Sub

    Private Sub ShowStep(index As Integer)
        currentIndex = index
        RaiseEvent StepChanged(Steps(index).Target, Steps(index).Instruction, index + 1, Steps.Length)
    End Sub
End Class
