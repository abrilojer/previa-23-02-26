<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        RBN_Sofia = New RadioButton()
        BTN_Calcularuno = New Button()
        RBN_Leo = New RadioButton()
        RBN_Laura = New RadioButton()
        RBN_Hector = New RadioButton()
        BTN_deposito = New Button()
        SuspendLayout()
        ' 
        ' RBN_Sofia
        ' 
        RBN_Sofia.AutoSize = True
        RBN_Sofia.Location = New Point(32, 33)
        RBN_Sofia.Name = "RBN_Sofia"
        RBN_Sofia.Size = New Size(118, 19)
        RBN_Sofia.TabIndex = 0
        RBN_Sofia.TabStop = True
        RBN_Sofia.Text = "Sofia - Vendedora"
        RBN_Sofia.UseVisualStyleBackColor = True
        ' 
        ' BTN_Calcularuno
        ' 
        BTN_Calcularuno.Enabled = False
        BTN_Calcularuno.Location = New Point(89, 92)
        BTN_Calcularuno.Name = "BTN_Calcularuno"
        BTN_Calcularuno.Size = New Size(132, 23)
        BTN_Calcularuno.TabIndex = 2
        BTN_Calcularuno.Text = "Calcular salario"
        BTN_Calcularuno.UseVisualStyleBackColor = True
        ' 
        ' RBN_Leo
        ' 
        RBN_Leo.AutoSize = True
        RBN_Leo.Location = New Point(157, 33)
        RBN_Leo.Name = "RBN_Leo"
        RBN_Leo.Size = New Size(136, 19)
        RBN_Leo.TabIndex = 3
        RBN_Leo.TabStop = True
        RBN_Leo.Text = "Leonardo - Vendedor"
        RBN_Leo.UseVisualStyleBackColor = True
        ' 
        ' RBN_Laura
        ' 
        RBN_Laura.AutoSize = True
        RBN_Laura.Location = New Point(157, 67)
        RBN_Laura.Name = "RBN_Laura"
        RBN_Laura.Size = New Size(111, 19)
        RBN_Laura.TabIndex = 4
        RBN_Laura.TabStop = True
        RBN_Laura.Text = "Laura - Directiva"
        RBN_Laura.UseVisualStyleBackColor = True
        ' 
        ' RBN_Hector
        ' 
        RBN_Hector.AutoSize = True
        RBN_Hector.Location = New Point(32, 67)
        RBN_Hector.Name = "RBN_Hector"
        RBN_Hector.Size = New Size(119, 19)
        RBN_Hector.TabIndex = 5
        RBN_Hector.TabStop = True
        RBN_Hector.Text = "Hector - Directivo"
        RBN_Hector.UseVisualStyleBackColor = True
        ' 
        ' BTN_deposito
        ' 
        BTN_deposito.Location = New Point(335, 57)
        BTN_deposito.Name = "BTN_deposito"
        BTN_deposito.Size = New Size(99, 38)
        BTN_deposito.TabIndex = 6
        BTN_deposito.Text = "Calcular monto  a depositar"
        BTN_deposito.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(486, 152)
        Controls.Add(BTN_deposito)
        Controls.Add(RBN_Hector)
        Controls.Add(RBN_Laura)
        Controls.Add(RBN_Leo)
        Controls.Add(BTN_Calcularuno)
        Controls.Add(RBN_Sofia)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents RBN_Sofia As RadioButton
    Friend WithEvents BTN_Calcularuno As Button
    Friend WithEvents RBN_Leo As RadioButton
    Friend WithEvents RBN_Laura As RadioButton
    Friend WithEvents RBN_Hector As RadioButton
    Friend WithEvents BTN_deposito As Button

End Class
