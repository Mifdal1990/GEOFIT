<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmStatEmployeGlobal
    Inherits BaseFormModern
    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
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

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        panelFooter.SuspendLayout()
        SuspendLayout()
        ' 
        ' panelHeader
        ' 
        panelHeader.Size = New Size(800, 70)
        ' 
        ' lblTitle
        ' 
        lblTitle.Location = New Point(323, 0)
        lblTitle.Size = New Size(154, 70)
        ' 
        ' lblUser
        ' 
        lblUser.Size = New Size(140, 70)
        ' 
        ' lblTime
        ' 
        lblTime.Location = New Point(643, 0)
        lblTime.Size = New Size(154, 70)
        lblTime.Text = "14:08:31"
        ' 
        ' lblRamadan
        ' 
        lblRamadan.Location = New Point(483, 0)
        lblRamadan.Size = New Size(154, 70)
        ' 
        ' lblRamadan2
        ' 
        lblRamadan2.Location = New Point(163, 0)
        lblRamadan2.Size = New Size(154, 70)
        ' 
        ' panelFooter
        ' 
        panelFooter.Location = New Point(0, 380)
        panelFooter.Size = New Size(800, 70)
        ' 
        ' lblFooter
        ' 
        lblFooter.Size = New Size(800, 70)
        ' 
        ' FrmStatEmployeGlobal
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Name = "FrmStatEmployeGlobal"
        Text = "FrmStatEmployeGlobal"
        panelFooter.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
End Class
