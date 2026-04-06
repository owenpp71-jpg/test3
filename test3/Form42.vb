Imports System.ComponentModel


Public Class Form42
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
        Dim obs1 As PictureBox()
    Dim m1 As New WMPLib.WindowsMediaPlayer
    Dim m2 As New WMPLib.WindowsMediaPlayer
        Dim roadspeed As Integer = 10
        Dim road1 As Integer = 1

        Dim enemySpeed As Integer = 10
        Dim enemySpeed2 As Integer = 10
        Dim enemySpeed3 As Integer = -10
        Dim enemySpeed4 As Integer = 10
        Dim enemySpeed5 As Integer = -10
        Dim enemySpeed6 As Integer = 10
        Dim enemySpeed7 As Integer = -5

        Dim aaa As Integer = 0


    Private Sub Form42_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        resetplayer()
        StartPosition = FormStartPosition.CenterScreen
        m1.URL = My.Application.Info.DirectoryPath & "\back music.Mp3"
        m2.URL = My.Application.Info.DirectoryPath & "\OMG.Mp3"
        m2.controls.stop()
        m1.settings.setMode("loop", True)
        m1.controls.play()
        Me.Width = 1300
        Me.Height = 700
        PictureBox1.Image = My.Resources.cotton3
        PictureBox1.Width = 1280
        PictureBox1.Height = 660
        PictureBox1.Top = 0
        PictureBox1.Left = 0
        PictureBox1.Dock = DockStyle.Fill

        road.Enabled = True
        EN.Enabled = True
        EN2.Enabled = True
        EN3.Enabled = True
        EN4.Enabled = True
        EN5.Enabled = True
        EN6.Enabled = True
        EN7.Enabled = True
        HPtimer.Enabled = True
        Label1.Visible = False
        Label2.Visible = False
        PictureBox34.Visible = True
        If HP = 2 Then
            PictureBox33.Visible = False
        ElseIf HP = 1 Then
            PictureBox33.Visible = False
            PictureBox32.Visible = False
        End If

    End Sub

    Private Sub resetplayer()
            player = PictureBox2
            player.Width = 50
            player.Height = 70
            player.Top = PictureBox1.Height - 70
            player.Left = 50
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
            If PictureBox2.Left < 0 Then
                PictureBox2.Left = 0
            End If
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
            If PictureBox2.Left + PictureBox2.Width > PictureBox1.Left + PictureBox1.Width Then

            bosshe.Show()
            Me.Hide()
            R.Enabled = False
            m1.close()


            End If
        End Sub

        Private Sub EN_Tick(sender As Object, e As EventArgs) Handles EN.Tick
            PictureBox22.Left += enemySpeed

            If PictureBox22.Left + PictureBox22.Width >= PictureBox10.Left Then
                enemySpeed = -10
            ElseIf PictureBox22.Left <= PictureBox3.Left + PictureBox3.Width Then
                enemySpeed = 10
            End If


        End Sub

        Private Sub EN2_Tick(sender As Object, e As EventArgs) Handles EN2.Tick
            PictureBox23.Left += enemySpeed2


            If PictureBox23.Left + PictureBox23.Width >= PictureBox10.Left Then
                enemySpeed2 = -10
            ElseIf PictureBox23.Left <= PictureBox3.Left + PictureBox3.Width Then
                enemySpeed2 = 10
            End If



        End Sub
        Private Sub EN3_Tick(sender As Object, e As EventArgs) Handles EN3.Tick
            PictureBox24.Left += enemySpeed3


            If PictureBox24.Left + PictureBox24.Width >= PictureBox10.Left Then
                enemySpeed3 = -10
            ElseIf PictureBox24.Left <= PictureBox3.Left + PictureBox3.Width Then
                enemySpeed3 = 10
            End If


        End Sub
        Private Sub EN4_Tick(sender As Object, e As EventArgs) Handles EN4.Tick
            PictureBox27.Left += enemySpeed4


            If PictureBox27.Left + PictureBox27.Width >= PictureBox14.Left + PictureBox14.Width Then
                enemySpeed4 = -10
            ElseIf PictureBox27.Left <= PictureBox14.Left Then
                enemySpeed4 = 10
            End If


        End Sub
        Private Sub EN5_Tick(sender As Object, e As EventArgs) Handles EN5.Tick
            PictureBox28.Left += enemySpeed5


            If PictureBox28.Left + PictureBox28.Width >= PictureBox14.Left + PictureBox14.Width Then
                enemySpeed5 = -10
            ElseIf PictureBox28.Left <= PictureBox14.Left Then
                enemySpeed5 = 10
            End If

        End Sub

        Private Sub EN6_Tick(sender As Object, e As EventArgs) Handles EN6.Tick
            PictureBox25.Left += enemySpeed6


            If PictureBox25.Left + PictureBox25.Width >= PictureBox6.Left + PictureBox6.Width Then
                enemySpeed6 = -10
            ElseIf PictureBox25.Left <= PictureBox7.Left Then
                enemySpeed6 = 10
            End If


        End Sub
        Private Sub EN7_Tick(sender As Object, e As EventArgs) Handles EN7.Tick
            PictureBox26.Left += enemySpeed7


            If PictureBox26.Left + PictureBox26.Width >= PictureBox12.Left Then
                enemySpeed7 = -10
            ElseIf PictureBox26.Left <= PictureBox10.Left + PictureBox10.Width Then
                enemySpeed7 = 10
            End If


        End Sub
        Private Sub obsry()
            obs1 = {PictureBox3, PictureBox4, PictureBox5, PictureBox6, PictureBox7, PictureBox8, PictureBox9, PictureBox10, PictureBox11, PictureBox12, PictureBox13, PictureBox14, PictureBox15, PictureBox16, PictureBox17, PictureBox18, PictureBox19, PictureBox20, PictureBox21, PictureBox29, PictureBox30}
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
            obs1 = {PictureBox3, PictureBox4, PictureBox5, PictureBox6, PictureBox7, PictureBox8, PictureBox9, PictureBox10, PictureBox11, PictureBox12, PictureBox13, PictureBox14, PictureBox15, PictureBox16, PictureBox17, PictureBox18, PictureBox19, PictureBox20, PictureBox21, PictureBox29, PictureBox30}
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



    Private Sub road_Tick(sender As Object, e As EventArgs) Handles road.Tick
            If PictureBox9.Left < PictureBox3.Left + PictureBox3.Width AndAlso PictureBox9.Top > 513 Then
                road1 = 1
                PictureBox9.Top = 513
            ElseIf PictureBox9.Left + PictureBox9.Width >= PictureBox10.Left Then
                road1 = 2
                PictureBox9.Left = PictureBox10.Left - PictureBox9.Width - 1
            ElseIf PictureBox9.Top = 253 Then
                road1 = 3
                PictureBox9.Top = 254
            ElseIf PictureBox9.Left < 149 AndAlso PictureBox9.Top < 513 Then
                road1 = 4

            End If
            If road1 = 1 Then
                PictureBox9.Left += roadspeed
            ElseIf road1 = 2 Then
                PictureBox9.Top -= roadspeed
            ElseIf road1 = 3 Then
                PictureBox9.Left -= roadspeed
            ElseIf road1 = 4 Then
                PictureBox9.Top += roadspeed
            End If
        End Sub

        Private Sub HPtimer_Tick(sender As Object, e As EventArgs) Handles HPtimer.Tick
            If HP = 2 Then
                PictureBox33.Visible = False
            ElseIf HP = 1 Then
                PictureBox32.Visible = False
            ElseIf HP = 0 Then
                PictureBox31.Visible = False
                gameover1(Me, m1, HPtimer)
            End If

            If player.Bounds.IntersectsWith(PictureBox26.Bounds) Then
            HP -= 1
            m2.controls.play()
            If HP = 2 Then
                    PictureBox33.Visible = False
                ElseIf HP = 1 Then
                    PictureBox33.Visible = False
                    PictureBox32.Visible = False
                ElseIf HP = 0 Then
                    PictureBox33.Visible = False
                    PictureBox32.Visible = False
                    PictureBox31.Visible = False
                    gameover1(Me, m1, HPtimer)
                End If
                HPtimer.Enabled = False
                supertime.Enabled = True
            End If
            If player.Bounds.IntersectsWith(PictureBox25.Bounds) Then
            HP -= 1
            m2.controls.play()
            If HP = 2 Then
                    PictureBox33.Visible = False
                ElseIf HP = 1 Then
                    PictureBox33.Visible = False
                    PictureBox32.Visible = False
                ElseIf HP = 0 Then
                    PictureBox33.Visible = False
                    PictureBox32.Visible = False
                    PictureBox31.Visible = False
                    gameover1(Me, m1, HPtimer)
                End If
                HPtimer.Enabled = False
                supertime.Enabled = True
            End If
            If player.Bounds.IntersectsWith(PictureBox24.Bounds) Then
            HP -= 1
            m2.controls.play()
            If HP = 2 Then
                    PictureBox33.Visible = False
                ElseIf HP = 1 Then
                    PictureBox33.Visible = False
                    PictureBox32.Visible = False
                ElseIf HP = 0 Then
                    PictureBox33.Visible = False
                    PictureBox32.Visible = False
                    PictureBox31.Visible = False
                    gameover1(Me, m1, HPtimer)
                End If
                HPtimer.Enabled = False
                supertime.Enabled = True
            End If
            If player.Bounds.IntersectsWith(PictureBox23.Bounds) Then
            HP -= 1
            m2.controls.play()
            If HP = 2 Then
                    PictureBox33.Visible = False
                ElseIf HP = 1 Then
                    PictureBox33.Visible = False
                    PictureBox32.Visible = False
                ElseIf HP = 0 Then
                    PictureBox33.Visible = False
                    PictureBox32.Visible = False
                    PictureBox31.Visible = False
                    gameover1(Me, m1, HPtimer)
                End If
                HPtimer.Enabled = False
                supertime.Enabled = True
            End If
            If player.Bounds.IntersectsWith(PictureBox22.Bounds) Then
            HP -= 1
            m2.controls.play()
            If HP = 2 Then
                    PictureBox33.Visible = False
                ElseIf HP = 1 Then
                    PictureBox33.Visible = False
                    PictureBox32.Visible = False
                ElseIf HP = 0 Then
                    PictureBox33.Visible = False
                    PictureBox32.Visible = False
                    PictureBox31.Visible = False
                    gameover1(Me, m1, HPtimer)
                End If
                HPtimer.Enabled = False
                supertime.Enabled = True
            End If
            If player.Bounds.IntersectsWith(PictureBox27.Bounds) Then
            HP -= 1
            m2.controls.play()
            If HP = 2 Then
                    PictureBox33.Visible = False
                ElseIf HP = 1 Then
                    PictureBox33.Visible = False
                    PictureBox32.Visible = False
                ElseIf HP = 0 Then
                    PictureBox33.Visible = False
                    PictureBox32.Visible = False
                    PictureBox31.Visible = False
                    gameover1(Me, m1, HPtimer)
                End If
                HPtimer.Enabled = False
                supertime.Enabled = True
            End If
            If player.Bounds.IntersectsWith(PictureBox28.Bounds) Then
            HP -= 1
            m2.controls.play()
            If HP = 2 Then
                    PictureBox33.Visible = False
                ElseIf HP = 1 Then
                    PictureBox33.Visible = False
                    PictureBox32.Visible = False
                ElseIf HP = 0 Then
                    PictureBox33.Visible = False
                    PictureBox32.Visible = False
                    PictureBox31.Visible = False
                    gameover1(Me, m1, HPtimer)
                End If
                HPtimer.Enabled = False
                supertime.Enabled = True
            End If
        End Sub

        Private Sub supertime_Tick(sender As Object, e As EventArgs) Handles supertime.Tick
            supertime.Interval = 1000
            aaa += 1

            If aaa = 1 Then
                Label2.Text = 3
            ElseIf aaa = 2 Then
                Label2.Text = 2
            ElseIf aaa = 3 Then
                Label2.Text = 1
            End If


            Label1.Visible = True
            Label2.Visible = True
            If aaa = 4 Then
                HPtimer.Enabled = True
                aaa = 0
                supertime.Enabled = False
                Label2.Text = 4
                Label1.Visible = False
                Label2.Visible = False
            End If
        End Sub

    Private Sub Form42_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        m1.close()
        Form1.Close()
    End Sub
End Class


