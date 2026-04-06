Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load
        StartPosition = FormStartPosition.CenterScreen
        PictureBox1.Left = 0a
        PictureBox1.Top = 0
        PictureBox1.Height = Me.Height - 40
        PictureBox1.Width = Me.Width - 20



    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        say.Show()
        Me.Hide()
    End Sub


    End Classd