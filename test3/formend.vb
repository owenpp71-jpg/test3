Imports System.ComponentModel

Public Class formend
    Dim m1 As New WMPLib.WindowsMediaPlayer
    Dim m2 As New WMPLib.WindowsMediaPlayer
    Private Sub formend_Load(sender As Object, e As EventArgs) Handles Me.Load
        MsgBox("你打敗警官了 恭喜你(結局1) ")
        StartPosition = FormStartPosition.CenterScreen
        m1.URL = My.Application.Info.DirectoryPath & "\back music.Mp3"
        m2.URL = My.Application.Info.DirectoryPath & "\wahahahahahah .Mp3"
        m2.controls.play()
        m1.settings.setMode("loop", True)
        m1.controls.play()
        PictureBox1.Height = Me.Height
        PictureBox1.Width = Me.Width
        PictureBox1.Left = 0
        PictureBox1.Top = 0
        PictureBox2.Height = 50
        PictureBox2.Width = 30
        PictureBox2.Left = 100
        PictureBox2.Top = Me.Height - 40 - PictureBox2.Height
        Timer1.Enabled = True


    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        PictureBox2.Left += 10
        If PictureBox2.Bounds.IntersectsWith(PictureBox3.Bounds) Then
            m1.close()
            m2.controls.play()
            Timer1.Enabled = False

            MsgBox("到巴黎了你贏了!!")

            Me.Close 
        End If
    End Sub

    Private Sub formend_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        m1.close()
        Form1.Show()

    End Sub
End Class