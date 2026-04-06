Imports System.ComponentModel
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class boss
    Dim player As New PictureBox
    Dim speed As Integer

    Dim jump As Integer = 0
    Dim right2 As Integer = 0
    Dim left2 As Integer = 0
    Dim movestep As Integer = 30

    Dim Jumping As Boolean = False
    Dim jumpSpeed As Integer = -5
    Dim gravity As Integer = 10

    Dim initialTop As Integer
    Dim ground As Integer
    Dim heighlimit As Integer
    Dim onobs As Boolean = False

    Dim aaa As Integer = 0

    Dim obs1 As PictureBox()
    Dim m1 As New WMPLib.WindowsMediaPlayer
    Dim m2 As New WMPLib.WindowsMediaPlayer


    Private Sub boss_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        StartPosition = FormStartPosition.CenterScreen
        resetboss()
        m1.URL = My.Application.Info.DirectoryPath & "\back music.Mp3"
        m2.URL = My.Application.Info.DirectoryPath & "\off.Mp3"

        m1.settings.setMode("loop", True)
        m1.controls.play()
        Me.Width = 1300
        Me.Height = 700
        PictureBox1.Image = My.Resources.cotton1
        resetplayer()

        PictureBox1.Width = 1280
        PictureBox1.Height = 660
        PictureBox1.Top = 0
        PictureBox1.Left = 0
        PictureBox1.Dock = DockStyle.Fill

        resetplayer()
        MsgBox("是白人警官 他在釋放毒氣 ")
        MsgBox("碰到警官來攻擊他 玩家生命會隨時間減少 盡快打敗它吧 ")

        playerh.Enabled = True
        If HP = 3 Then
            playerhe.Value = 100
        ElseIf HP = 2 Then
            playerhe.Value = 70
        ElseIf HP = 1 Then
            playerhe.Value = 50
        End If
        Timer1.Enabled = True
        Timer2.Enabled = True
    End Sub
    Private Sub resetplayer()
        player = PictureBox2
        player.Width = 50
        player.Height = 70
        player.Top = PictureBox1.Height - 70
        player.Left = 100
        J.Interval = 20
        J.Enabled = False
        G.Enabled = True
    End Sub
    Private Sub PictureBox2_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.A Then
            L.Enabled = True

        ElseIf e.KeyCode = Keys.D Then
            R.Enabled = True

        ElseIf e.KeyCode = Keys.Space AndAlso Jumping = False AndAlso onobs = True Then
            Jumping = True
            initialTop = player.Top
            J.Enabled = True
            G.Enabled = False
        End If



    End Sub

    Private Sub PictureBox2_KeyUp(sender As Object, e As KeyEventArgs) Handles Me.KeyUp
        If e.KeyCode = Keys.A Then

            L.Enabled = False
        End If
        If e.KeyCode = Keys.D Then

            R.Enabled = False
        End If

    End Sub




    Private Sub resetboss()
        Dim bbb As Boolean
        Randomize ()
        obs1 = {PictureBox3, PictureBox4, PictureBox5, PictureBox6, PictureBox7, PictureBox8, PictureBox9, PictureBox10, PictureBox11, PictureBox12, PictureBox13, PictureBox14, PictureBox15}
        Do
            bbb = False
            PictureBox16.Left = Int((1220 * Rnd()) + 0)
            PictureBox16.Top = Int((560 * Rnd()) + 0)
            For Each obs As PictureBox In obs1
                If PictureBox16.Bounds.IntersectsWith(obs.Bounds) Then

                    bbb = True
                    Exit For
                End If
            Next
        Loop While bbb
        cuphe.Left = PictureBox16.Left + PictureBox16.Width / 2 - cuphe.Width / 2
        cuphe.Top = PictureBox16.Top - 20
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        Timer1.Interval = 5000
        aaa += 1
        If aaa = 2 Then
            resetboss()
            aaa = 0
        End If
    End Sub
    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        If player.Bounds.IntersectsWith(PictureBox16.Bounds) Then
            m2.controls.play()
            resetboss()
            Timer1.Enabled = False
            Timer1.Enabled = True
            If cuphe.Value > cuphe.Minimum Then
                cuphe.Value -= 5


            ElseIf cuphe.Value = cuphe.Minimum Then
                Me.Hide()
                m1.close()
                playerh.Enabled = False
                formend.Show()
            End If
        End If




    End Sub
    Private Sub G_Tick(sender As Object, e As EventArgs) Handles G.Tick
        G.Interval = 20
        player.Top += gravity
        ground = Me.Height - 40 - player.Height
        If player.Top > ground Then
            player.Top = ground
            Jumping = False
            onobs = True
        End If
        obsud()

    End Sub

    Private Sub J_Tick(sender As Object, e As EventArgs) Handles J.Tick
        J.Interval = 10
        heighlimit = initialTop - 180
        player.Top += jumpSpeed
        obsud()
        If Jumping = True AndAlso player.Top <= heighlimit Then
            J.Enabled = False
            G.Enabled = True
            Jumping = False
        End If

    End Sub

    Private Sub L_Tick(sender As Object, e As EventArgs) Handles L.Tick
        L.Interval = 100
        player.Left -= movestep

        left2 += 1
        If left2 = 1 Then
            player.Image = My.Resources.player_walk_l
        ElseIf left2 = 2 Then
            player.Image = My.Resources.player_walk2_l
            left2 = 0
        End If
        obsry()


    End Sub

    Private Sub R_Tick(sender As Object, e As EventArgs) Handles R.Tick
        R.Interval = 100
        player.Left += movestep

        right2 += 1
        If right2 = 1 Then
            player.Image = My.Resources.player_walk_r
        ElseIf right2 = 2 Then
            player.Image = My.Resources.player_walk2_r
            right2 = 0
        End If
        obsry()


    End Sub


    Private Sub obsry()
        obs1 = {PictureBox3, PictureBox4, PictureBox5, PictureBox6, PictureBox7, PictureBox8, PictureBox9, PictureBox10, PictureBox11, PictureBox12, PictureBox13, PictureBox14, PictureBox15}
        For Each obs As PictureBox In obs1
            If player.Bounds.IntersectsWith(obs.Bounds) Then

                If player.Right > obs.Left AndAlso player.Left < obs.Left AndAlso player.Bottom > obs.Top AndAlso player.Top < obs.Bottom Then
                    player.Left = obs.Left - player.Width
                ElseIf player.Left < obs.Right AndAlso player.Right > obs.Right AndAlso player.Bottom > obs.Top AndAlso player.Top < obs.Bottom Then
                    player.Left = obs.Right
                End If
            End If
        Next
    End Sub

    Private Sub obsud()
        obs1 = {PictureBox3, PictureBox4, PictureBox5, PictureBox6, PictureBox7, PictureBox8, PictureBox9, PictureBox10, PictureBox11, PictureBox12, PictureBox13, PictureBox14, PictureBox15}
        onobs = False
        For Each obs As PictureBox In obs1
            If player.Bounds.IntersectsWith(obs.Bounds) Then

                If player.Bottom > obs.Top AndAlso player.Top < obs.Top AndAlso player.Right > obs.Left AndAlso player.Left < obs.Right Then
                    player.Top = obs.Top - player.Height
                    Jumping = False
                    onobs = True
                    J.Enabled = False
                    G.Enabled = True
                ElseIf player.Top < obs.Bottom AndAlso player.Bottom > obs.Bottom AndAlso player.Right > obs.Left AndAlso player.Left < obs.Right Then
                    player.Top = obs.Bottom
                    Jumping = False
                    onobs = False
                    J.Enabled = False
                    G.Enabled = True
                End If
            End If
        Next

        ground = Me.Height - 40 - player.Height
        If player.Top >= ground Then
            onobs = True
        End If
    End Sub

    Private Sub boss_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

        m1.close()
        Form1.Close()
    End Sub


    Private Sub playerh_Tick(sender As Object, e As EventArgs) Handles playerh.Tick
        playerh.Interval = 3000
        If playerhe.Value > playerhe.Minimum Then
            playerhe.Value -= 2

        ElseIf playerhe.Value <= playerhe.Minimum Then
            gameover1(Me, m1, playerh)
        End If


    End Sub


End Class