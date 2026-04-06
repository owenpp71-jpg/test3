Imports System.ComponentModel

Public Class formend2
    Public m1 As New WMPLib.WindowsMediaPlayer
    Private Sub formend2_Load(sender As Object, e As EventArgs) Handles Me.Load
        m1.URL = My.Application.Info.DirectoryPath & "\back music.Mp3"
        m1.settings.setMode("loop", True)
        m1.controls.play()
        PictureBox1.Left = 0
        PictureBox1.Top = 0
        PictureBox1.Height = Me.Height - 40
        PictureBox1.Width = Me.Width
        MsgBox("你和巴黎鐵塔過著幸福快樂的日子")
    End Sub

    Private Sub formend2_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Form1.Close()
        m1.close()

    End Sub
End Class