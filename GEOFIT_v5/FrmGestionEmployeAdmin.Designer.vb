<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmGestionEmployeAdmin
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
        cbFiltreStatut = New ComboBox()
        btnAjouter = New Button()
        btnModifier = New Button()
        btnSupprimer = New Button()
        btnFiltrer = New Button()
        txtFiltreNom = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        dgvOperateurs = New DataGridView()
        cbFiltreRole = New ComboBox()
        btnActualiser = New Button()
        btnExporterCSV = New Button()
        panelFooter.SuspendLayout()
        CType(dgvOperateurs, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' panelHeader
        ' 
        panelHeader.Size = New Size(1730, 70)
        ' 
        ' lblTitle
        ' 
        lblTitle.Location = New Point(695, 0)
        lblTitle.Size = New Size(340, 70)
        ' 
        ' lblUser
        ' 
        lblUser.Size = New Size(326, 70)
        ' 
        ' lblTime
        ' 
        lblTime.Location = New Point(1387, 0)
        lblTime.Size = New Size(340, 70)
        lblTime.Text = "08:59:57"
        ' 
        ' lblRamadan
        ' 
        lblRamadan.Location = New Point(1041, 0)
        lblRamadan.Size = New Size(340, 70)
        ' 
        ' lblRamadan2
        ' 
        lblRamadan2.Location = New Point(349, 0)
        lblRamadan2.Size = New Size(340, 70)
        ' 
        ' panelFooter
        ' 
        panelFooter.Location = New Point(0, 927)
        panelFooter.Size = New Size(1730, 67)
        ' 
        ' lblFooter
        ' 
        lblFooter.Size = New Size(1730, 67)
        ' 
        ' cbFiltreStatut
        ' 
        cbFiltreStatut.FormattingEnabled = True
        cbFiltreStatut.Location = New Point(669, 121)
        cbFiltreStatut.Name = "cbFiltreStatut"
        cbFiltreStatut.Size = New Size(121, 23)
        cbFiltreStatut.TabIndex = 31
        ' 
        ' btnAjouter
        ' 
        btnAjouter.BackColor = Color.LimeGreen
        btnAjouter.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAjouter.ForeColor = SystemColors.ButtonHighlight
        btnAjouter.Location = New Point(435, 874)
        btnAjouter.Name = "btnAjouter"
        btnAjouter.Size = New Size(118, 37)
        btnAjouter.TabIndex = 16
        btnAjouter.Text = "Ajouter"
        btnAjouter.UseVisualStyleBackColor = False
        ' 
        ' btnModifier
        ' 
        btnModifier.BackColor = Color.DeepSkyBlue
        btnModifier.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnModifier.ForeColor = SystemColors.ButtonHighlight
        btnModifier.Location = New Point(632, 874)
        btnModifier.Name = "btnModifier"
        btnModifier.Size = New Size(112, 37)
        btnModifier.TabIndex = 17
        btnModifier.Text = "Modifier"
        btnModifier.UseVisualStyleBackColor = False
        ' 
        ' btnSupprimer
        ' 
        btnSupprimer.BackColor = Color.Red
        btnSupprimer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSupprimer.ForeColor = SystemColors.ButtonHighlight
        btnSupprimer.Location = New Point(865, 874)
        btnSupprimer.Name = "btnSupprimer"
        btnSupprimer.Size = New Size(123, 37)
        btnSupprimer.TabIndex = 18
        btnSupprimer.Text = "Supprimer"
        btnSupprimer.UseVisualStyleBackColor = False
        ' 
        ' btnFiltrer
        ' 
        btnFiltrer.BackColor = Color.DarkOrange
        btnFiltrer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnFiltrer.ForeColor = SystemColors.ButtonHighlight
        btnFiltrer.Location = New Point(985, 120)
        btnFiltrer.Name = "btnFiltrer"
        btnFiltrer.Size = New Size(85, 28)
        btnFiltrer.TabIndex = 20
        btnFiltrer.Text = "Filtrer"
        btnFiltrer.UseVisualStyleBackColor = False
        ' 
        ' txtFiltreNom
        ' 
        txtFiltreNom.Location = New Point(492, 120)
        txtFiltreNom.Name = "txtFiltreNom"
        txtFiltreNom.Size = New Size(100, 23)
        txtFiltreNom.TabIndex = 22
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(435, 121)
        Label2.Name = "Label2"
        Label2.Size = New Size(48, 21)
        Label2.TabIndex = 25
        Label2.Text = "Nom"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonFace
        Label3.Location = New Point(603, 122)
        Label3.Name = "Label3"
        Label3.Size = New Size(56, 21)
        Label3.TabIndex = 26
        Label3.Text = "Statut"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(801, 123)
        Label4.Name = "Label4"
        Label4.Size = New Size(44, 21)
        Label4.TabIndex = 27
        Label4.Text = "Role"
        ' 
        ' dgvOperateurs
        ' 
        dgvOperateurs.AllowUserToAddRows = False
        dgvOperateurs.AllowUserToDeleteRows = False
        dgvOperateurs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvOperateurs.Location = New Point(435, 164)
        dgvOperateurs.Name = "dgvOperateurs"
        dgvOperateurs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvOperateurs.Size = New Size(741, 704)
        dgvOperateurs.TabIndex = 15
        ' 
        ' cbFiltreRole
        ' 
        cbFiltreRole.FormattingEnabled = True
        cbFiltreRole.Location = New Point(855, 121)
        cbFiltreRole.Name = "cbFiltreRole"
        cbFiltreRole.Size = New Size(121, 23)
        cbFiltreRole.TabIndex = 30
        ' 
        ' btnActualiser
        ' 
        btnActualiser.BackColor = Color.DarkOrange
        btnActualiser.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnActualiser.ForeColor = SystemColors.ButtonHighlight
        btnActualiser.Location = New Point(1079, 120)
        btnActualiser.Name = "btnActualiser"
        btnActualiser.Size = New Size(97, 28)
        btnActualiser.TabIndex = 32
        btnActualiser.Text = "Actualiser"
        btnActualiser.UseVisualStyleBackColor = False
        ' 
        ' btnExporterCSV
        ' 
        btnExporterCSV.BackColor = Color.DarkOrange
        btnExporterCSV.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExporterCSV.ForeColor = SystemColors.ButtonHighlight
        btnExporterCSV.Location = New Point(1050, 874)
        btnExporterCSV.Name = "btnExporterCSV"
        btnExporterCSV.Size = New Size(126, 37)
        btnExporterCSV.TabIndex = 33
        btnExporterCSV.Text = "Exporter CSV"
        btnExporterCSV.UseVisualStyleBackColor = False
        ' 
        ' FrmGestionEmployeAdmin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(1730, 994)
        Controls.Add(btnExporterCSV)
        Controls.Add(btnActualiser)
        Controls.Add(cbFiltreStatut)
        Controls.Add(cbFiltreRole)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtFiltreNom)
        Controls.Add(btnFiltrer)
        Controls.Add(btnSupprimer)
        Controls.Add(btnModifier)
        Controls.Add(btnAjouter)
        Controls.Add(dgvOperateurs)
        Name = "FrmGestionEmployeAdmin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form1"
        Controls.SetChildIndex(dgvOperateurs, 0)
        Controls.SetChildIndex(btnAjouter, 0)
        Controls.SetChildIndex(btnModifier, 0)
        Controls.SetChildIndex(btnSupprimer, 0)
        Controls.SetChildIndex(btnFiltrer, 0)
        Controls.SetChildIndex(txtFiltreNom, 0)
        Controls.SetChildIndex(Label2, 0)
        Controls.SetChildIndex(Label3, 0)
        Controls.SetChildIndex(Label4, 0)
        Controls.SetChildIndex(cbFiltreRole, 0)
        Controls.SetChildIndex(cbFiltreStatut, 0)
        Controls.SetChildIndex(panelFooter, 0)
        Controls.SetChildIndex(panelHeader, 0)
        Controls.SetChildIndex(btnActualiser, 0)
        Controls.SetChildIndex(btnExporterCSV, 0)
        panelFooter.ResumeLayout(False)
        CType(dgvOperateurs, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnRefresh As Button
    Friend WithEvents cbFiltreStatut As ComboBox
    Friend WithEvents btnAjouter As Button
    Friend WithEvents btnModifier As Button
    Friend WithEvents btnSupprimer As Button
    Friend WithEvents btnFiltrer As Button
    Friend WithEvents txtFiltreNom As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents dgvOperateurs As DataGridView
    Friend WithEvents cbFiltreRole As ComboBox
    Friend WithEvents btnActualiser As Button
    Friend WithEvents btnExporterCSV As Button
End Class
