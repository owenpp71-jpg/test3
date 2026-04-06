Public Class bosshe
    Dim player As PictureBox
    Dim colddown As Boolean = False
    Dim colddown2 As Integer = 0
    Dim obs1 As PictureBox()
    Public m1 As New WMPLib.WindowsMediaPlayer
    Public shoot As New WMPLib.WindowsMediaPlayer
    Public m2 As New WMPLib.WindowsMediaPlayer
    Dim aaa As Integer = 0

    Private Sub bosshe_Load(sender As Object, e As EventArgs) Handles Me.Load
        StartPosition = FormStartPosition.CenterScreen
        m1.URL = My.Application.Info.DirectoryPath & "\back music.Mp3"
        shoot.URL = My.Application.Info.DirectoryPath & "\dan.Mp3"
        m2.URL = My.Application.Info.DirectoryPath & "\ shit.Mp3"
        m1.settings.setMode("loop", True)
        m1.controls.play()
        Me.Width = 1300
        Me.Height = 700
        PictureBox2.Height = 50
        PictureBox2.Width = 50
        PictureBox2.Image = My.Resources.th__10__removebg_preview1
        colddowntimer.Enabled = False


        MsgBox("是超級白人 他在阻止我們到倫敦 在時間到之前打敗它吧")
        MsgBox("使用wsad來移動準心空白鍵開槍 每發子彈有一秒冷卻時間 祝你好運")
        boss.Enabled = True
        ProgressBar1.Value = 100
        ProgressBar2.Value = 100

        playerhe.Enabled = True
    End Sub

    Private Sub bosshe_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.A Then
            L.Enabled = True
        ElseIf e.KeyCode = Keys.D Then
            R.Enabled = True
        ElseIf e.KeyCode = Keys.W Then
            U.Enabled = True
        ElseIf e.KeyCode = Keys.S Then
            D.Enabled = True
        ElseIf e.KeyCode = Keys.Space AndAlso colddown = False Then
            colddowntimer.Enabled = True
            shoot.controls.play()
            colddown = True
            PictureBox2.Image = My.Resources.準心2_fotor_bg_remover_2024061021732

            If PictureBox2.Bounds.IntersectsWith(PictureBox1.Bounds) Then
                resetboss()
                boss.Enabled = False
                boss.Enabled = True
                If ProgressBar1.Value > 0 Then
                    ProgressBar1.Value -= 5
                    m2.controls.play()
                ElseIf ProgressBar1.Value = 0 Then
                    Me.Hide()
                    MsgBox("你打敗鞭子白人了 恭喜你(結局2)")
                    playerhe.Enabled = False
                    m1.close()
                    formend2.Show()
                End If
            End If
        End If
    End Sub

    Private Sub colddowntimer_Tick(sender As Object, e As EventArgs) Handles colddowntimer.Tick
        colddowntimer.Interval = 500
        colddown2 += 1
        If colddown2 = 2 Then
            colddown = False
            colddowntimer.Enabled = False
            PictureBox2.Image = My.Resources.th__10__removebg_preview1
            colddown2 = 0
        End If
    End Sub

    Private Sub bosshe_KeyUp(sender As Object, e As KeyEventArgs) Handles Me.KeyUp
        If e.KeyCode = Keys.A Then
            L.Enabled = False
        ElseIf e.KeyCode = Keys.D Then
            R.Enabled = False
        ElseIf e.KeyCode = Keys.W Then
            U.Enabled = False
        ElseIf e.KeyCode = Keys.S Then
            D.Enabled = False
        End If
    End Sub

    Private Sub U_Tick(sender As Object, e As EventArgs) Handles U.Tick
        PictureBox2.Top -= 30
        obsry()
        If PictureBox2.Top < Me.Height - 700 Then
            PictureBox2.Top = Me.Height - 700
        End If
    End Sub

    Private Sub D_Tick(sender As Object, e As EventArgs) Handles D.Tick
        PictureBox2.Top += 30
        obsry()
        If PictureBox2.Bottom > Me.Height - 40 Then
            PictureBox2.Top = Me.Height - 50 - 40
        End If
    End Sub

    Private Sub R_Tick(sender As Object, e As EventArgs) Handles R.Tick
        PictureBox2.Left += 30
        obsry()
        If PictureBox2.Right > Me.Width Then
            PictureBox2.Left = Me.Width - 50 - 20
        End If
    End Sub

    Private Sub L_Tick(sender As Object, e As EventArgs) Handles L.Tick
        PictureBox2.Left -= 30
        obsry()
        If PictureBox2.Left < 0 Then
            PictureBox2.Left = 0
        End If
    End Sub

    Private Sub bosshe_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        m1.close()
        Form1.Close()
    End Sub

    Private Sub obsry()
        obs1 = {PictureBox3, PictureBox4, PictureBox5, PictureBox6, PictureBox7, boss2, PictureBox9, PictureBox10, PictureBox11, PictureBox13, PictureBox14, PictureBox15, PictureBox16, PictureBox17, PictureBox18, PictureBox19, PictureBox20, PictureBox12}
        For Each obs As PictureBox In obs1
            If PictureBox2.Bounds.IntersectsWith(obs.Bounds) Then
                If PictureBox2.Right > obs.Left AndAlso PictureBox2.Left < obs.Left AndAlso PictureBox2.Bottom > obs.Top AndAlso PictureBox2.Top < obs.Bottom Then
                    PictureBox2.Left = obs.Left - PictureBox2.Width
                ElseIf PictureBox2.Left < obs.Right AndAlso PictureBox2.Right > obs.Right AndAlso PictureBox2.Bottom > obs.Top AndAlso PictureBox2.Top < obs.Bottom Then
                    PictureBox2.Left = obs.Right
                ElseIf PictureBox2.Bottom > obs.Top AndAlso PictureBox2.Top < obs.Top AndAlso PictureBox2.Right > obs.Left AndAlso PictureBox2.Left < obs.Right Then
                    PictureBox2.Top = obs.Top - PictureBox2.Height
                ElseIf PictureBox2.Top < obs.Bottom AndAlso PictureBox2.Bottom > obs.Bottom AndAlso PictureBox2.Right > obs.Left AndAlso PictureBox2.Left < obs.Right Then
                    PictureBox2.Top = obs.Bottom
                End If
            End If
        Next
    End Sub

    Private Sub resetboss()
        Dim bbb As Boolean
        obs1 = {PictureBox3, PictureBox4, PictureBox5, PictureBox6, PictureBox7, boss2, PictureBox9, PictureBox10, PictureBox11, PictureBox13, PictureBox14, PictureBox15, PictureBox16, PictureBox17, PictureBox18, PictureBox19, PictureBox20, PictureBox12}
        Do
            bbb = False
            PictureBox1.Left = Int((1220 * Rnd()) + 0)
            PictureBox1.Top = Int((560 * Rnd()) + 0)
            For Each obs As PictureBox In obs1
                If PictureBox1.Bounds.IntersectsWith(obs.Bounds) Then
                    bbb = True
                    Exit For
                End If
            Next
        Loop While bbb
        ProgressBar1.Left = PictureBox1.Left + PictureBox1.Width / 2 - ProgressBar1.Width / 2
        ProgressBar1.Top = PictureBox1.Top - 20
    End Sub

    Private Sub boss_Tick(sender As Object, e As EventArgs) Handles boss.Tick
        boss.Interval = 5000
        aaa += 1
        If aaa = 2 Then
            resetboss()
            aaa = 0
        End If
    End Sub

    Private Sub playerhe_Tick(sender As Object, e As EventArgs) Handles playerhe.Tick
        playerhe.Interval = 3000
        If ProgressBar2.Value > 0 Then
            ProgressBar2.Value -= 4
        ElseIf ProgressBar2.Value = 0 Then
            gameover1(Me, m1, playerhe)
            Form1.Close()
            playerhe.Enabled = False
        End If
    End Sub

End Class
