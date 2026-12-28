Imports System.Windows.Forms

Friend Module Program
    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Using form As New RegistrationForm(), tutorial As TutorialCoordinator = AttachTutorial(form)
            Application.Run(form)
        End Using
    End Sub

    Private Function AttachTutorial(form As RegistrationForm) As TutorialCoordinator
        Try
            Return New TutorialCoordinator(form)
        Catch ex As Exception
            Diagnostics.Trace.TraceError("Tutorial setup failed: {0}", ex.GetType().Name)
            form.startButton.Enabled = False
            form.ShowStatus("Tutorial unavailable. You can practice registration on your own.")
            Return Nothing
        End Try
    End Function
End Module
