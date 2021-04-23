<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RegUtilities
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(RegUtilities))
        Me.btn_back = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtPercorso = New System.Windows.Forms.TextBox()
        Me.FolderBrowserDialog2 = New System.Windows.Forms.FolderBrowserDialog()
        Me.btn_browse = New System.Windows.Forms.Button()
        Me.btn_doIt = New System.Windows.Forms.Button()
        Me.txt_log = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txt_info = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txt_regquery = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btn_info_copia = New System.Windows.Forms.Button()
        Me.btn_reg_copia = New System.Windows.Forms.Button()
        Me.btn_reg_query_copia = New System.Windows.Forms.Button()
        Me.optButtonSetup = New System.Windows.Forms.RadioButton()
        Me.optButtonUpdate = New System.Windows.Forms.RadioButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.ckBoxHKU = New System.Windows.Forms.CheckBox()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btn_back.Location = New System.Drawing.Point(229, 79)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(93, 64)
        Me.btn_back.TabIndex = 28
        Me.btn_back.Text = "<--"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(398, 70)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(333, 16)
        Me.Label4.TabIndex = 30
        Me.Label4.Text = "Seleziona la cartella sotto U che ha il nome dell'update"
        '
        'txtPercorso
        '
        Me.txtPercorso.Location = New System.Drawing.Point(401, 89)
        Me.txtPercorso.Name = "txtPercorso"
        Me.txtPercorso.Size = New System.Drawing.Size(327, 20)
        Me.txtPercorso.TabIndex = 29
        Me.txtPercorso.Text = "U:\"
        '
        'btn_browse
        '
        Me.btn_browse.Location = New System.Drawing.Point(770, 79)
        Me.btn_browse.Name = "btn_browse"
        Me.btn_browse.Size = New System.Drawing.Size(85, 39)
        Me.btn_browse.TabIndex = 31
        Me.btn_browse.Text = "Browse"
        Me.btn_browse.UseVisualStyleBackColor = True
        '
        'btn_doIt
        '
        Me.btn_doIt.Font = New System.Drawing.Font("Courier New", 15.0!)
        Me.btn_doIt.Location = New System.Drawing.Point(444, 115)
        Me.btn_doIt.Name = "btn_doIt"
        Me.btn_doIt.Size = New System.Drawing.Size(242, 55)
        Me.btn_doIt.TabIndex = 32
        Me.btn_doIt.Text = "VERIFICA REG"
        Me.btn_doIt.UseVisualStyleBackColor = True
        '
        'txt_log
        '
        Me.txt_log.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_log.Font = New System.Drawing.Font("Courier New", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_log.Location = New System.Drawing.Point(26, 209)
        Me.txt_log.Multiline = True
        Me.txt_log.Name = "txt_log"
        Me.txt_log.ReadOnly = True
        Me.txt_log.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txt_log.Size = New System.Drawing.Size(366, 239)
        Me.txt_log.TabIndex = 33
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(23, 190)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(31, 16)
        Me.Label1.TabIndex = 34
        Me.Label1.Text = "Log"
        '
        'txt_info
        '
        Me.txt_info.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_info.Font = New System.Drawing.Font("Courier New", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_info.Location = New System.Drawing.Point(401, 209)
        Me.txt_info.Multiline = True
        Me.txt_info.Name = "txt_info"
        Me.txt_info.ReadOnly = True
        Me.txt_info.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txt_info.Size = New System.Drawing.Size(366, 239)
        Me.txt_info.TabIndex = 35
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(398, 190)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(34, 16)
        Me.Label2.TabIndex = 36
        Me.Label2.Text = "Reg"
        '
        'txt_regquery
        '
        Me.txt_regquery.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_regquery.Font = New System.Drawing.Font("Courier New", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_regquery.Location = New System.Drawing.Point(770, 209)
        Me.txt_regquery.Multiline = True
        Me.txt_regquery.Name = "txt_regquery"
        Me.txt_regquery.ReadOnly = True
        Me.txt_regquery.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txt_regquery.Size = New System.Drawing.Size(366, 239)
        Me.txt_regquery.TabIndex = 37
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(770, 190)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(73, 16)
        Me.Label3.TabIndex = 38
        Me.Label3.Text = "Reg Query"
        '
        'btn_info_copia
        '
        Me.btn_info_copia.Location = New System.Drawing.Point(133, 454)
        Me.btn_info_copia.Name = "btn_info_copia"
        Me.btn_info_copia.Size = New System.Drawing.Size(138, 30)
        Me.btn_info_copia.TabIndex = 39
        Me.btn_info_copia.Text = "COPIA"
        Me.btn_info_copia.UseVisualStyleBackColor = True
        '
        'btn_reg_copia
        '
        Me.btn_reg_copia.Location = New System.Drawing.Point(514, 454)
        Me.btn_reg_copia.Name = "btn_reg_copia"
        Me.btn_reg_copia.Size = New System.Drawing.Size(138, 30)
        Me.btn_reg_copia.TabIndex = 40
        Me.btn_reg_copia.Text = "COPIA"
        Me.btn_reg_copia.UseVisualStyleBackColor = True
        '
        'btn_reg_query_copia
        '
        Me.btn_reg_query_copia.Location = New System.Drawing.Point(884, 454)
        Me.btn_reg_query_copia.Name = "btn_reg_query_copia"
        Me.btn_reg_query_copia.Size = New System.Drawing.Size(138, 30)
        Me.btn_reg_query_copia.TabIndex = 41
        Me.btn_reg_query_copia.Text = "COPIA"
        Me.btn_reg_query_copia.UseVisualStyleBackColor = True
        '
        'optButtonSetup
        '
        Me.optButtonSetup.AutoSize = True
        Me.optButtonSetup.Location = New System.Drawing.Point(13, 12)
        Me.optButtonSetup.Name = "optButtonSetup"
        Me.optButtonSetup.Size = New System.Drawing.Size(53, 17)
        Me.optButtonSetup.TabIndex = 42
        Me.optButtonSetup.Text = "Setup"
        Me.optButtonSetup.UseVisualStyleBackColor = True
        '
        'optButtonUpdate
        '
        Me.optButtonUpdate.AutoSize = True
        Me.optButtonUpdate.Checked = True
        Me.optButtonUpdate.Location = New System.Drawing.Point(13, 35)
        Me.optButtonUpdate.Name = "optButtonUpdate"
        Me.optButtonUpdate.Size = New System.Drawing.Size(60, 17)
        Me.optButtonUpdate.TabIndex = 43
        Me.optButtonUpdate.TabStop = True
        Me.optButtonUpdate.Text = "Update"
        Me.optButtonUpdate.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.optButtonSetup)
        Me.Panel1.Controls.Add(Me.optButtonUpdate)
        Me.Panel1.Location = New System.Drawing.Point(894, 70)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(105, 73)
        Me.Panel1.TabIndex = 44
        '
        'ckBoxHKU
        '
        Me.ckBoxHKU.AutoSize = True
        Me.ckBoxHKU.Checked = True
        Me.ckBoxHKU.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ckBoxHKU.Location = New System.Drawing.Point(907, 153)
        Me.ckBoxHKU.Name = "ckBoxHKU"
        Me.ckBoxHKU.Size = New System.Drawing.Size(124, 17)
        Me.ckBoxHKU.TabIndex = 45
        Me.ckBoxHKU.Text = "Ignora HKEY_USER"
        Me.ckBoxHKU.UseVisualStyleBackColor = True
        '
        'RegUtilities
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.ClientSize = New System.Drawing.Size(1293, 511)
        Me.Controls.Add(Me.ckBoxHKU)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btn_reg_query_copia)
        Me.Controls.Add(Me.btn_reg_copia)
        Me.Controls.Add(Me.btn_info_copia)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txt_regquery)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txt_info)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txt_log)
        Me.Controls.Add(Me.btn_doIt)
        Me.Controls.Add(Me.btn_browse)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtPercorso)
        Me.Controls.Add(Me.btn_back)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "RegUtilities"
        Me.Text = "RegUtilities"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btn_back As System.Windows.Forms.Button
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtPercorso As System.Windows.Forms.TextBox
    Friend WithEvents FolderBrowserDialog2 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents btn_browse As System.Windows.Forms.Button
    Friend WithEvents btn_doIt As System.Windows.Forms.Button
    Friend WithEvents txt_log As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txt_info As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txt_regquery As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents btn_info_copia As System.Windows.Forms.Button
    Friend WithEvents btn_reg_copia As System.Windows.Forms.Button
    Friend WithEvents btn_reg_query_copia As System.Windows.Forms.Button
    Friend WithEvents optButtonSetup As System.Windows.Forms.RadioButton
    Friend WithEvents optButtonUpdate As System.Windows.Forms.RadioButton
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents ckBoxHKU As System.Windows.Forms.CheckBox
End Class
