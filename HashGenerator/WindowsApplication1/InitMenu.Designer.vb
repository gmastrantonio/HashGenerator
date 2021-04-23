<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InitMenu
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(InitMenu))
        Me.btn_Hash = New System.Windows.Forms.Button()
        Me.btn_Reg = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btn_Hash
        '
        Me.btn_Hash.Location = New System.Drawing.Point(68, 43)
        Me.btn_Hash.Name = "btn_Hash"
        Me.btn_Hash.Size = New System.Drawing.Size(148, 56)
        Me.btn_Hash.TabIndex = 0
        Me.btn_Hash.Text = "Hash Generator"
        Me.btn_Hash.UseVisualStyleBackColor = True
        '
        'btn_Reg
        '
        Me.btn_Reg.Location = New System.Drawing.Point(68, 122)
        Me.btn_Reg.Name = "btn_Reg"
        Me.btn_Reg.Size = New System.Drawing.Size(148, 56)
        Me.btn_Reg.TabIndex = 1
        Me.btn_Reg.Text = "Registry"
        Me.btn_Reg.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.Label1.Location = New System.Drawing.Point(111, 204)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(71, 17)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = " v. 2.6.0.1"
        '
        'InitMenu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.ClientSize = New System.Drawing.Size(284, 261)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btn_Reg)
        Me.Controls.Add(Me.btn_Hash)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "InitMenu"
        Me.Text = "Hash & Utilities"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btn_Hash As System.Windows.Forms.Button
    Friend WithEvents btn_Reg As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
End Class
