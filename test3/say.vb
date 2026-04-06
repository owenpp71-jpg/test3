Imports System.ComponentModel

Public Class say


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        Form2.Show()
    End Sub

    Private Sub say_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Form1.Close()
    End Sub

    Private Sub say_Load(sender As Object, e As EventArgs) Handles Me.Load
        StartPosition = FormStartPosition.CenterScreen
    End Sub
End Class