Public Class kenya
    Dim m1 As New WMPLib.WindowsMediaPlayer
    Private Sub kenya_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        StartPosition = FormStartPosition.CenterScreen
        m1.URL = My.Application.Info.DirectoryPath & "\ah shit here we go again.Mp3"
        m1.settings.setMode("loop", True)
    End Sub

    Private Sub kenya_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        m1.close()
        Form1.Close()

    End Sub
End Class