<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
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

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.rdbFeminino = New System.Windows.Forms.RadioButton()
        Me.rdbMasculino = New System.Windows.Forms.RadioButton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.nupPeso = New System.Windows.Forms.NumericUpDown()
        Me.nupAltura = New System.Windows.Forms.NumericUpDown()
        Me.txtPeso = New System.Windows.Forms.Label()
        Me.txtAltura = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.LblObs = New System.Windows.Forms.Label()
        Me.LblValor = New System.Windows.Forms.Label()
        Me.txtObservações = New System.Windows.Forms.Label()
        Me.txtValor = New System.Windows.Forms.Label()
        Me.btnCalcular = New System.Windows.Forms.Button()
        Me.btnLimpar = New System.Windows.Forms.Button()
        Me.btnSair = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.nupPeso, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nupAltura, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rdbFeminino)
        Me.GroupBox1.Controls.Add(Me.rdbMasculino)
        Me.GroupBox1.Font = New System.Drawing.Font("Times New Roman", 20.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.DarkRed
        Me.GroupBox1.Location = New System.Drawing.Point(48, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(386, 71)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Sexo"
        '
        'rdbFeminino
        '
        Me.rdbFeminino.AutoSize = True
        Me.rdbFeminino.Font = New System.Drawing.Font("Times New Roman", 18.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdbFeminino.Location = New System.Drawing.Point(203, 35)
        Me.rdbFeminino.Name = "rdbFeminino"
        Me.rdbFeminino.Size = New System.Drawing.Size(127, 32)
        Me.rdbFeminino.TabIndex = 1
        Me.rdbFeminino.TabStop = True
        Me.rdbFeminino.Text = "Feminino"
        Me.rdbFeminino.UseVisualStyleBackColor = True
        '
        'rdbMasculino
        '
        Me.rdbMasculino.AutoSize = True
        Me.rdbMasculino.Font = New System.Drawing.Font("Times New Roman", 18.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdbMasculino.Location = New System.Drawing.Point(23, 35)
        Me.rdbMasculino.Name = "rdbMasculino"
        Me.rdbMasculino.Size = New System.Drawing.Size(135, 32)
        Me.rdbMasculino.TabIndex = 0
        Me.rdbMasculino.TabStop = True
        Me.rdbMasculino.Text = "Masculino"
        Me.rdbMasculino.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.nupPeso)
        Me.GroupBox2.Controls.Add(Me.nupAltura)
        Me.GroupBox2.Controls.Add(Me.txtPeso)
        Me.GroupBox2.Controls.Add(Me.txtAltura)
        Me.GroupBox2.Font = New System.Drawing.Font("Times New Roman", 20.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.ForeColor = System.Drawing.Color.Maroon
        Me.GroupBox2.Location = New System.Drawing.Point(48, 111)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(386, 79)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Medições"
        '
        'nupPeso
        '
        Me.nupPeso.Location = New System.Drawing.Point(323, 25)
        Me.nupPeso.Name = "nupPeso"
        Me.nupPeso.Size = New System.Drawing.Size(48, 39)
        Me.nupPeso.TabIndex = 3
        '
        'nupAltura
        '
        Me.nupAltura.DecimalPlaces = 1
        Me.nupAltura.Location = New System.Drawing.Point(125, 30)
        Me.nupAltura.Name = "nupAltura"
        Me.nupAltura.Size = New System.Drawing.Size(72, 39)
        Me.nupAltura.TabIndex = 2
        '
        'txtPeso
        '
        Me.txtPeso.Font = New System.Drawing.Font("Times New Roman", 18.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPeso.Location = New System.Drawing.Point(203, 28)
        Me.txtPeso.Name = "txtPeso"
        Me.txtPeso.Size = New System.Drawing.Size(114, 37)
        Me.txtPeso.TabIndex = 1
        Me.txtPeso.Text = "Peso (Kg)"
        '
        'txtAltura
        '
        Me.txtAltura.Font = New System.Drawing.Font("Times New Roman", 18.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAltura.Location = New System.Drawing.Point(6, 35)
        Me.txtAltura.Name = "txtAltura"
        Me.txtAltura.Size = New System.Drawing.Size(128, 32)
        Me.txtAltura.TabIndex = 0
        Me.txtAltura.Text = "Altura (m)"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.LblObs)
        Me.GroupBox3.Controls.Add(Me.LblValor)
        Me.GroupBox3.Controls.Add(Me.txtObservações)
        Me.GroupBox3.Controls.Add(Me.txtValor)
        Me.GroupBox3.Font = New System.Drawing.Font("Times New Roman", 18.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.ForeColor = System.Drawing.Color.Green
        Me.GroupBox3.Location = New System.Drawing.Point(48, 214)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(386, 129)
        Me.GroupBox3.TabIndex = 1
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Indice de Massa Corporal"
        '
        'LblObs
        '
        Me.LblObs.BackColor = System.Drawing.Color.White
        Me.LblObs.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblObs.Font = New System.Drawing.Font("Times New Roman", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblObs.ForeColor = System.Drawing.Color.Black
        Me.LblObs.Location = New System.Drawing.Point(183, 72)
        Me.LblObs.Name = "LblObs"
        Me.LblObs.Size = New System.Drawing.Size(188, 37)
        Me.LblObs.TabIndex = 3
        '
        'LblValor
        '
        Me.LblValor.BackColor = System.Drawing.Color.White
        Me.LblValor.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblValor.Font = New System.Drawing.Font("Times New Roman", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblValor.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.LblValor.Location = New System.Drawing.Point(281, 28)
        Me.LblValor.Name = "LblValor"
        Me.LblValor.Size = New System.Drawing.Size(90, 37)
        Me.LblValor.TabIndex = 2
        '
        'txtObservações
        '
        Me.txtObservações.Font = New System.Drawing.Font("Times New Roman", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtObservações.ImageAlign = System.Drawing.ContentAlignment.TopLeft
        Me.txtObservações.Location = New System.Drawing.Point(6, 73)
        Me.txtObservações.Name = "txtObservações"
        Me.txtObservações.Size = New System.Drawing.Size(127, 37)
        Me.txtObservações.TabIndex = 1
        Me.txtObservações.Text = "Observações"
        Me.txtObservações.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'txtValor
        '
        Me.txtValor.Font = New System.Drawing.Font("Times New Roman", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtValor.ImageAlign = System.Drawing.ContentAlignment.TopLeft
        Me.txtValor.Location = New System.Drawing.Point(7, 29)
        Me.txtValor.Name = "txtValor"
        Me.txtValor.Size = New System.Drawing.Size(115, 33)
        Me.txtValor.TabIndex = 0
        Me.txtValor.Text = "Valor"
        '
        'btnCalcular
        '
        Me.btnCalcular.BackColor = System.Drawing.Color.DarkSeaGreen
        Me.btnCalcular.Font = New System.Drawing.Font("Times New Roman", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCalcular.Location = New System.Drawing.Point(48, 378)
        Me.btnCalcular.Name = "btnCalcular"
        Me.btnCalcular.Size = New System.Drawing.Size(105, 51)
        Me.btnCalcular.TabIndex = 2
        Me.btnCalcular.Text = "Calcular"
        Me.btnCalcular.UseVisualStyleBackColor = False
        '
        'btnLimpar
        '
        Me.btnLimpar.BackColor = System.Drawing.Color.Teal
        Me.btnLimpar.Font = New System.Drawing.Font("Times New Roman", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLimpar.Location = New System.Drawing.Point(188, 378)
        Me.btnLimpar.Name = "btnLimpar"
        Me.btnLimpar.Size = New System.Drawing.Size(105, 51)
        Me.btnLimpar.TabIndex = 3
        Me.btnLimpar.Text = "Limpar"
        Me.btnLimpar.UseVisualStyleBackColor = False
        '
        'btnSair
        '
        Me.btnSair.BackColor = System.Drawing.Color.Red
        Me.btnSair.Font = New System.Drawing.Font("Times New Roman", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSair.Location = New System.Drawing.Point(329, 378)
        Me.btnSair.Name = "btnSair"
        Me.btnSair.Size = New System.Drawing.Size(105, 51)
        Me.btnSair.TabIndex = 4
        Me.btnSair.Text = "Sair"
        Me.btnSair.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(488, 457)
        Me.Controls.Add(Me.btnSair)
        Me.Controls.Add(Me.btnLimpar)
        Me.Controls.Add(Me.btnCalcular)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "Form1"
        Me.Text = "IMC V1.0"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.nupPeso, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nupAltura, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents rdbFeminino As RadioButton
    Friend WithEvents rdbMasculino As RadioButton
    Friend WithEvents btnCalcular As Button
    Friend WithEvents btnLimpar As Button
    Friend WithEvents btnSair As Button
    Friend WithEvents nupPeso As NumericUpDown
    Friend WithEvents nupAltura As NumericUpDown
    Friend WithEvents txtPeso As Label
    Friend WithEvents txtAltura As Label
    Friend WithEvents txtObservações As Label
    Friend WithEvents txtValor As Label
    Friend WithEvents LblObs As Label
    Friend WithEvents LblValor As Label
End Class
