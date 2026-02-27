<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Resultado = New System.Windows.Forms.Button()
        Me.TBX1 = New System.Windows.Forms.TextBox()
        Me.TBX2 = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Montserrat", 48.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(197, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(365, 88)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Promedio"
        '
        'Resultado
        '
        Me.Resultado.Location = New System.Drawing.Point(545, 299)
        Me.Resultado.Name = "Resultado"
        Me.Resultado.Size = New System.Drawing.Size(158, 63)
        Me.Resultado.TabIndex = 1
        Me.Resultado.Text = "Calcular"
        Me.Resultado.UseVisualStyleBackColor = True
        '
        'TBX1
        '
        Me.TBX1.Location = New System.Drawing.Point(166, 161)
        Me.TBX1.Name = "TBX1"
        Me.TBX1.Size = New System.Drawing.Size(100, 20)
        Me.TBX1.TabIndex = 2
        '
        'TBX2
        '
        Me.TBX2.Location = New System.Drawing.Point(166, 215)
        Me.TBX2.Name = "TBX2"
        Me.TBX2.Size = New System.Drawing.Size(100, 20)
        Me.TBX2.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("ScriptC", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(23, 149)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(118, 40)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Materia1"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("ScriptC", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(23, 210)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(122, 40)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Materia2"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(486, 215)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(0, 37)
        Me.Label4.TabIndex = 6
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightBlue
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.TBX2)
        Me.Controls.Add(Me.TBX1)
        Me.Controls.Add(Me.Resultado)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Resultado As Button
    Friend WithEvents TBX1 As TextBox
    Friend WithEvents TBX2 As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
End Class
