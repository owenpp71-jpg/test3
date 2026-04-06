<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class say
    Inherits System.Windows.Forms.Form

    'Form 覆寫 Dispose 以清除元件清單。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    '為 Windows Form 設計工具的必要項
    Private components As System.ComponentModel.IContainer

    '注意: 以下為 Windows Form 設計工具所需的程序
    '可以使用 Windows Form 設計工具進行修改。
    '請勿使用程式碼編輯器進行修改。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(339, 115)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(53, 12)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "遊戲說明"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.test3.My.Resources.Resources.th__6_
        Me.PictureBox1.Location = New System.Drawing.Point(12, 259)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(163, 179)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("新細明體", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Label2.Location = New System.Drawing.Point(132, 166)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(518, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "移動:A向左D向右空白鍵跳(魔王關wasd移動空白鍵開槍)"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("新細明體", 16.0!)
        Me.Label3.Location = New System.Drawing.Point(141, 213)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(484, 22)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "目標:一直往右邊走 碰到右邊邊框即可通往下一關"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("新細明體", 16.0!)
        Me.Label4.Location = New System.Drawing.Point(82, 259)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(650, 22)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = " 中途不要碰到怪物  只有三條命 但盡量不要掉血不然魔王關會很難"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("新細明體", 16.0!)
        Me.Label5.Location = New System.Drawing.Point(123, 299)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(554, 22)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "中途有好幾個彩蛋 還有兩個結局  努力尋找吧 玩得開心!!"
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("新細明體", 10.0!)
        Me.Button1.Location = New System.Drawing.Point(675, 384)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(71, 43)
        Me.Button1.TabIndex = 6
        Me.Button1.Text = "開始 =>"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'say
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label1)
        Me.Name = "say"
        Me.Text = "say"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Button1 As Button
End Class
