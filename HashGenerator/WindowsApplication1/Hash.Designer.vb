<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Hash
    Inherits System.Windows.Forms.Form

    'Form esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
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

    'Richiesto da Progettazione Windows Form
    Private components As System.ComponentModel.IContainer

    'NOTA: la procedura che segue è richiesta da Progettazione Windows Form
    'Può essere modificata in Progettazione Windows Form.  
    'Non modificarla nell'editor del codice.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Hash))
        Me.Button2 = New System.Windows.Forms.Button()
        Me.txtPercorso = New System.Windows.Forms.TextBox()
        Me.ListBox1 = New System.Windows.Forms.ListBox()
        Me.ListBox2 = New System.Windows.Forms.ListBox()
        Me.ListBox3 = New System.Windows.Forms.ListBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.ListBox4 = New System.Windows.Forms.ListBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.Button7 = New System.Windows.Forms.Button()
        Me.exeCheckBox = New System.Windows.Forms.CheckBox()
        Me.cmdCheckBox = New System.Windows.Forms.CheckBox()
        Me.batCheckBox = New System.Windows.Forms.CheckBox()
        Me.ps1CheckBox = New System.Windows.Forms.CheckBox()
        Me.Button8 = New System.Windows.Forms.Button()
        Me.ListBox6 = New System.Windows.Forms.ListBox()
        Me.Button9 = New System.Windows.Forms.Button()
        Me.ListBox5 = New System.Windows.Forms.ListBox()
        Me.Button10 = New System.Windows.Forms.Button()
        Me.regCheckBox = New System.Windows.Forms.CheckBox()
        Me.ListBox7 = New System.Windows.Forms.ListBox()
        Me.Button11 = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.ckboxMD5 = New System.Windows.Forms.CheckBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.ListBox8 = New System.Windows.Forms.ListBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Button12 = New System.Windows.Forms.Button()
        Me.ckboxSHA256 = New System.Windows.Forms.CheckBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(292, 93)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(261, 66)
        Me.Button2.TabIndex = 1
        Me.Button2.Text = "GENERATORE SHA256"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'txtPercorso
        '
        Me.txtPercorso.Location = New System.Drawing.Point(119, 44)
        Me.txtPercorso.Name = "txtPercorso"
        Me.txtPercorso.Size = New System.Drawing.Size(327, 20)
        Me.txtPercorso.TabIndex = 2
        Me.txtPercorso.Text = "U:\"
        '
        'ListBox1
        '
        Me.ListBox1.FormattingEnabled = True
        Me.ListBox1.HorizontalScrollbar = True
        Me.ListBox1.Location = New System.Drawing.Point(39, 198)
        Me.ListBox1.Name = "ListBox1"
        Me.ListBox1.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListBox1.Size = New System.Drawing.Size(147, 108)
        Me.ListBox1.TabIndex = 3
        '
        'ListBox2
        '
        Me.ListBox2.FormattingEnabled = True
        Me.ListBox2.HorizontalScrollbar = True
        Me.ListBox2.Location = New System.Drawing.Point(212, 198)
        Me.ListBox2.Name = "ListBox2"
        Me.ListBox2.Size = New System.Drawing.Size(147, 108)
        Me.ListBox2.TabIndex = 4
        '
        'ListBox3
        '
        Me.ListBox3.FormattingEnabled = True
        Me.ListBox3.HorizontalScrollbar = True
        Me.ListBox3.Location = New System.Drawing.Point(406, 198)
        Me.ListBox3.Name = "ListBox3"
        Me.ListBox3.Size = New System.Drawing.Size(147, 108)
        Me.ListBox3.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(209, 173)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(51, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Nome file"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(36, 173)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(65, 13)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Percorso file"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(405, 173)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(50, 13)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "SHA 256"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(116, 28)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(49, 13)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Percorso"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(55, 312)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(104, 22)
        Me.Button1.TabIndex = 10
        Me.Button1.Text = "COPIA"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(225, 312)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(104, 22)
        Me.Button3.TabIndex = 11
        Me.Button3.Text = "COPIA"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(421, 312)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(104, 22)
        Me.Button4.TabIndex = 12
        Me.Button4.Text = "COPIA"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Location = New System.Drawing.Point(196, 360)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(203, 44)
        Me.Button5.TabIndex = 13
        Me.Button5.Text = "PULISCI LISTBOX"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'ListBox4
        '
        Me.ListBox4.FormattingEnabled = True
        Me.ListBox4.HorizontalScrollbar = True
        Me.ListBox4.Location = New System.Drawing.Point(782, 44)
        Me.ListBox4.Name = "ListBox4"
        Me.ListBox4.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListBox4.Size = New System.Drawing.Size(130, 290)
        Me.ListBox4.TabIndex = 14
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(779, 28)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(45, 13)
        Me.Label5.TabIndex = 15
        Me.Label5.Text = "Lista .dll"
        '
        'Button6
        '
        Me.Button6.Location = New System.Drawing.Point(452, 44)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(101, 20)
        Me.Button6.TabIndex = 16
        Me.Button6.Text = "Browse"
        Me.Button6.UseVisualStyleBackColor = True
        '
        'Button7
        '
        Me.Button7.Location = New System.Drawing.Point(782, 340)
        Me.Button7.Name = "Button7"
        Me.Button7.Size = New System.Drawing.Size(104, 22)
        Me.Button7.TabIndex = 17
        Me.Button7.Text = "COPIA"
        Me.Button7.UseVisualStyleBackColor = True
        '
        'exeCheckBox
        '
        Me.exeCheckBox.AutoSize = True
        Me.exeCheckBox.Checked = True
        Me.exeCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.exeCheckBox.Location = New System.Drawing.Point(153, 128)
        Me.exeCheckBox.Name = "exeCheckBox"
        Me.exeCheckBox.Size = New System.Drawing.Size(46, 17)
        Me.exeCheckBox.TabIndex = 18
        Me.exeCheckBox.Text = ".exe"
        Me.exeCheckBox.UseVisualStyleBackColor = True
        '
        'cmdCheckBox
        '
        Me.cmdCheckBox.AutoSize = True
        Me.cmdCheckBox.Checked = True
        Me.cmdCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cmdCheckBox.Location = New System.Drawing.Point(98, 128)
        Me.cmdCheckBox.Name = "cmdCheckBox"
        Me.cmdCheckBox.Size = New System.Drawing.Size(49, 17)
        Me.cmdCheckBox.TabIndex = 19
        Me.cmdCheckBox.Text = ".cmd"
        Me.cmdCheckBox.UseVisualStyleBackColor = True
        '
        'batCheckBox
        '
        Me.batCheckBox.AutoSize = True
        Me.batCheckBox.Checked = True
        Me.batCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.batCheckBox.Location = New System.Drawing.Point(48, 128)
        Me.batCheckBox.Name = "batCheckBox"
        Me.batCheckBox.Size = New System.Drawing.Size(44, 17)
        Me.batCheckBox.TabIndex = 20
        Me.batCheckBox.Text = ".bat"
        Me.batCheckBox.UseVisualStyleBackColor = True
        '
        'ps1CheckBox
        '
        Me.ps1CheckBox.AutoSize = True
        Me.ps1CheckBox.Checked = True
        Me.ps1CheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ps1CheckBox.Location = New System.Drawing.Point(205, 128)
        Me.ps1CheckBox.Name = "ps1CheckBox"
        Me.ps1CheckBox.Size = New System.Drawing.Size(46, 17)
        Me.ps1CheckBox.TabIndex = 21
        Me.ps1CheckBox.Text = ".ps1"
        Me.ps1CheckBox.UseVisualStyleBackColor = True
        '
        'Button8
        '
        Me.Button8.Location = New System.Drawing.Point(962, 340)
        Me.Button8.Name = "Button8"
        Me.Button8.Size = New System.Drawing.Size(104, 22)
        Me.Button8.TabIndex = 23
        Me.Button8.Text = "COPIA"
        Me.Button8.UseVisualStyleBackColor = True
        '
        'ListBox6
        '
        Me.ListBox6.FormattingEnabled = True
        Me.ListBox6.HorizontalScrollbar = True
        Me.ListBox6.Location = New System.Drawing.Point(1116, 44)
        Me.ListBox6.Name = "ListBox6"
        Me.ListBox6.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListBox6.Size = New System.Drawing.Size(130, 290)
        Me.ListBox6.TabIndex = 24
        '
        'Button9
        '
        Me.Button9.Location = New System.Drawing.Point(1128, 340)
        Me.Button9.Name = "Button9"
        Me.Button9.Size = New System.Drawing.Size(104, 22)
        Me.Button9.TabIndex = 25
        Me.Button9.Text = "COPIA"
        Me.Button9.UseVisualStyleBackColor = True
        '
        'ListBox5
        '
        Me.ListBox5.FormattingEnabled = True
        Me.ListBox5.HorizontalScrollbar = True
        Me.ListBox5.Location = New System.Drawing.Point(953, 44)
        Me.ListBox5.Name = "ListBox5"
        Me.ListBox5.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListBox5.Size = New System.Drawing.Size(130, 290)
        Me.ListBox5.TabIndex = 26
        '
        'Button10
        '
        Me.Button10.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button10.Location = New System.Drawing.Point(30, 44)
        Me.Button10.Name = "Button10"
        Me.Button10.Size = New System.Drawing.Size(47, 37)
        Me.Button10.TabIndex = 27
        Me.Button10.Text = "<--"
        Me.Button10.UseVisualStyleBackColor = False
        '
        'regCheckBox
        '
        Me.regCheckBox.AutoSize = True
        Me.regCheckBox.Checked = True
        Me.regCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.regCheckBox.Location = New System.Drawing.Point(205, 151)
        Me.regCheckBox.Name = "regCheckBox"
        Me.regCheckBox.Size = New System.Drawing.Size(44, 17)
        Me.regCheckBox.TabIndex = 28
        Me.regCheckBox.Text = ".reg"
        Me.regCheckBox.UseVisualStyleBackColor = True
        '
        'ListBox7
        '
        Me.ListBox7.FormattingEnabled = True
        Me.ListBox7.HorizontalScrollbar = True
        Me.ListBox7.Location = New System.Drawing.Point(586, 198)
        Me.ListBox7.Name = "ListBox7"
        Me.ListBox7.Size = New System.Drawing.Size(147, 108)
        Me.ListBox7.TabIndex = 29
        '
        'Button11
        '
        Me.Button11.Location = New System.Drawing.Point(600, 312)
        Me.Button11.Name = "Button11"
        Me.Button11.Size = New System.Drawing.Size(104, 22)
        Me.Button11.TabIndex = 30
        Me.Button11.Text = "COPIA"
        Me.Button11.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(597, 173)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(30, 13)
        Me.Label6.TabIndex = 31
        Me.Label6.Text = "MD5"
        '
        'ckboxMD5
        '
        Me.ckboxMD5.AutoSize = True
        Me.ckboxMD5.Checked = True
        Me.ckboxMD5.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ckboxMD5.Location = New System.Drawing.Point(586, 119)
        Me.ckboxMD5.Name = "ckboxMD5"
        Me.ckboxMD5.Size = New System.Drawing.Size(87, 17)
        Me.ckboxMD5.TabIndex = 32
        Me.ckboxMD5.Text = "Calcola MD5"
        Me.ckboxMD5.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(1113, 28)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(50, 13)
        Me.Label7.TabIndex = 33
        Me.Label7.Text = "SHA 256"
        '
        'ListBox8
        '
        Me.ListBox8.FormattingEnabled = True
        Me.ListBox8.HorizontalScrollbar = True
        Me.ListBox8.Location = New System.Drawing.Point(1277, 44)
        Me.ListBox8.Name = "ListBox8"
        Me.ListBox8.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListBox8.Size = New System.Drawing.Size(130, 290)
        Me.ListBox8.TabIndex = 34
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(1274, 28)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(30, 13)
        Me.Label8.TabIndex = 35
        Me.Label8.Text = "MD5"
        '
        'Button12
        '
        Me.Button12.Location = New System.Drawing.Point(1288, 340)
        Me.Button12.Name = "Button12"
        Me.Button12.Size = New System.Drawing.Size(104, 22)
        Me.Button12.TabIndex = 36
        Me.Button12.Text = "COPIA"
        Me.Button12.UseVisualStyleBackColor = True
        '
        'ckboxSHA256
        '
        Me.ckboxSHA256.AutoSize = True
        Me.ckboxSHA256.Checked = True
        Me.ckboxSHA256.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ckboxSHA256.Location = New System.Drawing.Point(586, 142)
        Me.ckboxSHA256.Name = "ckboxSHA256"
        Me.ckboxSHA256.Size = New System.Drawing.Size(104, 17)
        Me.ckboxSHA256.TabIndex = 37
        Me.ckboxSHA256.Text = "Calcola SHA256"
        Me.ckboxSHA256.UseVisualStyleBackColor = True
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(950, 28)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(51, 13)
        Me.Label9.TabIndex = 38
        Me.Label9.Text = "Nome file"
        '
        'Hash
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.ClientSize = New System.Drawing.Size(1506, 432)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.ckboxSHA256)
        Me.Controls.Add(Me.Button12)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.ListBox8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.ckboxMD5)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Button11)
        Me.Controls.Add(Me.ListBox7)
        Me.Controls.Add(Me.regCheckBox)
        Me.Controls.Add(Me.Button10)
        Me.Controls.Add(Me.ListBox5)
        Me.Controls.Add(Me.Button9)
        Me.Controls.Add(Me.ListBox6)
        Me.Controls.Add(Me.Button8)
        Me.Controls.Add(Me.ps1CheckBox)
        Me.Controls.Add(Me.batCheckBox)
        Me.Controls.Add(Me.cmdCheckBox)
        Me.Controls.Add(Me.exeCheckBox)
        Me.Controls.Add(Me.Button7)
        Me.Controls.Add(Me.Button6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.ListBox4)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ListBox3)
        Me.Controls.Add(Me.ListBox2)
        Me.Controls.Add(Me.ListBox1)
        Me.Controls.Add(Me.txtPercorso)
        Me.Controls.Add(Me.Button2)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Hash"
        Me.Text = "Hash Generator v 2.6.0.1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents txtPercorso As System.Windows.Forms.TextBox
    Friend WithEvents ListBox1 As System.Windows.Forms.ListBox
    Friend WithEvents ListBox2 As System.Windows.Forms.ListBox
    Friend WithEvents ListBox3 As System.Windows.Forms.ListBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents ListBox4 As System.Windows.Forms.ListBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents Button6 As System.Windows.Forms.Button
    Friend WithEvents Button7 As System.Windows.Forms.Button
    Friend WithEvents exeCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents cmdCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents batCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents ps1CheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents Button8 As System.Windows.Forms.Button
    Friend WithEvents ListBox6 As System.Windows.Forms.ListBox
    Friend WithEvents Button9 As System.Windows.Forms.Button
    Friend WithEvents ListBox5 As System.Windows.Forms.ListBox
    Friend WithEvents Button10 As System.Windows.Forms.Button
    Friend WithEvents regCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents ListBox7 As ListBox
    Friend WithEvents Button11 As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents ckboxMD5 As CheckBox
    Friend WithEvents Label7 As Label
    Friend WithEvents ListBox8 As ListBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Button12 As Button
    Friend WithEvents ckboxSHA256 As CheckBox
    Friend WithEvents Label9 As Label
End Class
