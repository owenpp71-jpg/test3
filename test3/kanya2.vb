Imports System.ComponentModel

Public Class kanya2
    Dim a As Integer = 0
    Dim m1 As New WMPLib.WindowsMediaPlayer

    Private Sub kanya2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        m1.URL = My.Application.Info.DirectoryPath & "\ok lets go.Mp3"
        m1.settings.setMode("loop", True)
        Me.Height = 700
        Me.Width = 1300
        Label1.Visible = False
        Label2.Visible = False
        Label3.Visible = False
        PictureBox4.Visible = False
        PictureBox5.Visible = False
        PictureBox6.Visible = False
        PictureBox7.Visible = False
        Timer1.Enabled = True

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Interval = 2000
        a += 1
        If a = 2 Then
            PictureBox4.Visible = True
            PictureBox5.Visible = True
            PictureBox6.Visible = True
            Label3.Visible = True

        End If
        If a = 3 Then
            Label1.Visible = True
            Label2.Visible = True
            Label3.Visible = False
            PictureBox7.Visible = True

            Timer2.Enabled = True
            Timer1.Enabled = False
        End If
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        PictureBox7.Left += 10
        If PictureBox7.Right > PictureBox1.Right Then
            Me.Hide()
            m1.close()
            Form22.Show()
            Timer2.Enabled = False

        End If
    End Sub

    Private Sub kanya2_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Form1.Close()

        m1.close()
    End Sub
End Class