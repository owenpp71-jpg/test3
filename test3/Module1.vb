Module Module1
    Public HP As Integer = 3
    Public m3 As New WMPLib.WindowsMediaPlayer


    Public Sub gameover1(form As Form, m1 As WMPLib.WindowsMediaPlayer, timer As Timer)
        timer.Enabled = False
        m3.URL = My.Application.Info.DirectoryPath & "\wahahahahahah.Mp3"

        MsgBox("GameOver")


        form.Close()
        m1.close()
        m3.controls.play()
    End Sub
End Module
