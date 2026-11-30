<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAffecterOperateurs
    Inherits System.Windows.Forms.Form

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
        Label1 = New Label()
        lblProjet = New Label()
        dgvOperateurs = New DataGridView()
        btnAjouter = New Button()
        btnRetirer = New Button()
        btnFermer = New Button()
        dgvAffectes = New DataGridView()
        btnFiltrer = New Button()
        txtFiltre = New TextBox()
        CType(dgvOperateurs, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvAffectes, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = SystemColors.ButtonHighlight
        Label1.BorderStyle = BorderStyle.Fixed3D
        Label1.Font = New Font("Segoe UI Semibold", 36F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ActiveCaptionText
        Label1.Location = New Point(52, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(803, 67)
        Label1.TabIndex = 0
        Label1.Text = "Affectation des opérateurs au projet"
        ' 
        ' lblProjet
        ' 
        lblProjet.AutoSize = True
        lblProjet.BackColor = SystemColors.ActiveCaptionText
        lblProjet.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblProjet.ForeColor = SystemColors.ButtonHighlight
        lblProjet.Location = New Point(390, 86)
        lblProjet.Name = "lblProjet"
        lblProjet.Size = New Size(0, 21)
        lblProjet.TabIndex = 2
        ' 
        ' dgvOperateurs
        ' 
        dgvOperateurs.AllowUserToAddRows = False
        dgvOperateurs.AllowUserToDeleteRows = False
        dgvOperateurs.BorderStyle = BorderStyle.Fixed3D
        dgvOperateurs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvOperateurs.Location = New Point(26, 172)
        dgvOperateurs.Name = "dgvOperateurs"
        dgvOperateurs.ReadOnly = True
        dgvOperateurs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvOperateurs.Size = New Size(378, 295)
        dgvOperateurs.TabIndex = 3
        ' 
        ' btnAjouter
        ' 
        btnAjouter.BackColor = Color.LimeGreen
        btnAjouter.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAjouter.ForeColor = SystemColors.ButtonHighlight
        btnAjouter.Location = New Point(418, 250)
        btnAjouter.Name = "btnAjouter"
        btnAjouter.Size = New Size(83, 41)
        btnAjouter.TabIndex = 4
        btnAjouter.Text = ">>"
        btnAjouter.UseVisualStyleBackColor = False
        ' 
        ' btnRetirer
        ' 
        btnRetirer.BackColor = Color.DarkOrange
        btnRetirer.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRetirer.ForeColor = SystemColors.ButtonHighlight
        btnRetirer.Location = New Point(418, 328)
        btnRetirer.Name = "btnRetirer"
        btnRetirer.Size = New Size(83, 40)
        btnRetirer.TabIndex = 5
        btnRetirer.Text = "<<"
        btnRetirer.UseVisualStyleBackColor = False
        ' 
        ' btnFermer
        ' 
        btnFermer.BackColor = Color.Red
        btnFermer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnFermer.ForeColor = SystemColors.ButtonHighlight
        btnFermer.Location = New Point(418, 432)
        btnFermer.Name = "btnFermer"
        btnFermer.Size = New Size(83, 35)
        btnFermer.TabIndex = 6
        btnFermer.Text = "Fermer"
        btnFermer.UseVisualStyleBackColor = False
        ' 
        ' dgvAffectes
        ' 
        dgvAffectes.AllowUserToAddRows = False
        dgvAffectes.AllowUserToDeleteRows = False
        dgvAffectes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvAffectes.Location = New Point(510, 172)
        dgvAffectes.Name = "dgvAffectes"
        dgvAffectes.Size = New Size(345, 295)
        dgvAffectes.TabIndex = 7
        ' 
        ' btnFiltrer
        ' 
        btnFiltrer.BackColor = Color.Red
        btnFiltrer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnFiltrer.ForeColor = SystemColors.ButtonHighlight
        btnFiltrer.Location = New Point(418, 172)
        btnFiltrer.Name = "btnFiltrer"
        btnFiltrer.Size = New Size(83, 35)
        btnFiltrer.TabIndex = 8
        btnFiltrer.Text = "Filtrer"
        btnFiltrer.UseVisualStyleBackColor = False
        ' 
        ' txtFiltre
        ' 
        txtFiltre.Location = New Point(409, 143)
        txtFiltre.Name = "txtFiltre"
        txtFiltre.Size = New Size(100, 23)
        txtFiltre.TabIndex = 9
        ' 
        ' FrmAffecterOperateurs
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(900, 500)
        Controls.Add(txtFiltre)
        Controls.Add(btnFiltrer)
        Controls.Add(dgvAffectes)
        Controls.Add(btnFermer)
        Controls.Add(btnRetirer)
        Controls.Add(btnAjouter)
        Controls.Add(dgvOperateurs)
        Controls.Add(lblProjet)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "FrmAffecterOperateurs"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form2"
        CType(dgvOperateurs, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvAffectes, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lblProjet As Label
    Friend WithEvents dgvOperateurs As DataGridView
    Friend WithEvents btnAjouter As Button
    Friend WithEvents btnRetirer As Button
    Friend WithEvents btnFermer As Button
    Friend WithEvents dgvAffectes As DataGridView
    Friend WithEvents btnFiltrer As Button
    Friend WithEvents txtFiltre As TextBox
End Class
