<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmGestionProjetAdmin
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
        dgvProjets = New DataGridView()
        btnAjouter = New Button()
        btnModifier = New Button()
        btnSupprimer = New Button()
        btnRefresh = New Button()
        btnFiltrer = New Button()
        txtFiltreNom = New TextBox()
        Label1 = New Label()
        cbFiltreStatut = New ComboBox()
        Label2 = New Label()
        btnGestionLots = New Button()
        btnAffecterOperateurs = New Button()
        cbServicemaroc = New ComboBox()
        Label15 = New Label()
        btnExporterCSV = New Button()
        panelFooter.SuspendLayout()
        CType(dgvProjets, ComponentModel.ISupportInitialize).BeginInit()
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
        lblTime.Text = "09:03:13"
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
        panelFooter.Location = New Point(0, 924)
        panelFooter.Size = New Size(1730, 70)
        ' 
        ' lblFooter
        ' 
        lblFooter.Size = New Size(1730, 70)
        ' 
        ' dgvProjets
        ' 
        dgvProjets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvProjets.Location = New Point(94, 215)
        dgvProjets.Name = "dgvProjets"
        dgvProjets.ReadOnly = True
        dgvProjets.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvProjets.Size = New Size(1507, 661)
        dgvProjets.TabIndex = 12
        ' 
        ' btnAjouter
        ' 
        btnAjouter.BackColor = Color.LimeGreen
        btnAjouter.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAjouter.ForeColor = SystemColors.ButtonHighlight
        btnAjouter.Location = New Point(94, 885)
        btnAjouter.Name = "btnAjouter"
        btnAjouter.Size = New Size(124, 33)
        btnAjouter.TabIndex = 13
        btnAjouter.Text = "Ajouter"
        btnAjouter.UseVisualStyleBackColor = False
        ' 
        ' btnModifier
        ' 
        btnModifier.BackColor = Color.DeepSkyBlue
        btnModifier.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnModifier.ForeColor = SystemColors.ButtonHighlight
        btnModifier.Location = New Point(433, 885)
        btnModifier.Name = "btnModifier"
        btnModifier.Size = New Size(124, 33)
        btnModifier.TabIndex = 14
        btnModifier.Text = "Modifier"
        btnModifier.UseVisualStyleBackColor = False
        ' 
        ' btnSupprimer
        ' 
        btnSupprimer.BackColor = Color.Red
        btnSupprimer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSupprimer.ForeColor = SystemColors.ButtonHighlight
        btnSupprimer.Location = New Point(777, 885)
        btnSupprimer.Name = "btnSupprimer"
        btnSupprimer.Size = New Size(124, 33)
        btnSupprimer.TabIndex = 15
        btnSupprimer.Text = "Supprimer"
        btnSupprimer.UseVisualStyleBackColor = False
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.Aquamarine
        btnRefresh.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRefresh.ForeColor = SystemColors.ButtonHighlight
        btnRefresh.Location = New Point(1180, 885)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(124, 33)
        btnRefresh.TabIndex = 16
        btnRefresh.Text = "Actualiser"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' btnFiltrer
        ' 
        btnFiltrer.BackColor = Color.DarkOrange
        btnFiltrer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnFiltrer.ForeColor = SystemColors.ButtonHighlight
        btnFiltrer.Location = New Point(939, 149)
        btnFiltrer.Name = "btnFiltrer"
        btnFiltrer.Size = New Size(124, 33)
        btnFiltrer.TabIndex = 17
        btnFiltrer.Text = "Filtrer"
        btnFiltrer.UseVisualStyleBackColor = False
        ' 
        ' txtFiltreNom
        ' 
        txtFiltreNom.Location = New Point(236, 158)
        txtFiltreNom.Name = "txtFiltreNom"
        txtFiltreNom.PlaceholderText = " "
        txtFiltreNom.Size = New Size(156, 23)
        txtFiltreNom.TabIndex = 18
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(94, 159)
        Label1.Name = "Label1"
        Label1.Size = New Size(121, 21)
        Label1.TabIndex = 19
        Label1.Text = "Nom de Projet"
        ' 
        ' cbFiltreStatut
        ' 
        cbFiltreStatut.FormattingEnabled = True
        cbFiltreStatut.Location = New Point(777, 157)
        cbFiltreStatut.Name = "cbFiltreStatut"
        cbFiltreStatut.Size = New Size(121, 23)
        cbFiltreStatut.TabIndex = 20
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(711, 161)
        Label2.Name = "Label2"
        Label2.Size = New Size(56, 21)
        Label2.TabIndex = 22
        Label2.Text = "Statut"
        ' 
        ' btnGestionLots
        ' 
        btnGestionLots.BackColor = Color.Gold
        btnGestionLots.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnGestionLots.ForeColor = SystemColors.ButtonHighlight
        btnGestionLots.Location = New Point(1453, 147)
        btnGestionLots.Name = "btnGestionLots"
        btnGestionLots.Size = New Size(147, 35)
        btnGestionLots.TabIndex = 31
        btnGestionLots.Text = "Gestion des Lots"
        btnGestionLots.UseVisualStyleBackColor = False
        ' 
        ' btnAffecterOperateurs
        ' 
        btnAffecterOperateurs.BackColor = Color.Magenta
        btnAffecterOperateurs.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAffecterOperateurs.ForeColor = SystemColors.ButtonHighlight
        btnAffecterOperateurs.Location = New Point(1146, 148)
        btnAffecterOperateurs.Name = "btnAffecterOperateurs"
        btnAffecterOperateurs.Size = New Size(205, 34)
        btnAffecterOperateurs.TabIndex = 47
        btnAffecterOperateurs.Text = "Affecter des Operateurs"
        btnAffecterOperateurs.UseVisualStyleBackColor = False
        ' 
        ' cbServicemaroc
        ' 
        cbServicemaroc.FormattingEnabled = True
        cbServicemaroc.Location = New Point(564, 158)
        cbServicemaroc.Name = "cbServicemaroc"
        cbServicemaroc.Size = New Size(121, 23)
        cbServicemaroc.TabIndex = 83
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.BackColor = Color.Transparent
        Label15.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label15.ForeColor = SystemColors.ButtonHighlight
        Label15.Location = New Point(420, 160)
        Label15.Name = "Label15"
        Label15.Size = New Size(118, 21)
        Label15.TabIndex = 82
        Label15.Text = "Service maroc"
        ' 
        ' btnExporterCSV
        ' 
        btnExporterCSV.BackColor = Color.DarkOrange
        btnExporterCSV.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExporterCSV.ForeColor = SystemColors.ButtonHighlight
        btnExporterCSV.Location = New Point(1476, 885)
        btnExporterCSV.Name = "btnExporterCSV"
        btnExporterCSV.Size = New Size(124, 33)
        btnExporterCSV.TabIndex = 84
        btnExporterCSV.Text = "ExporterCSV"
        btnExporterCSV.UseVisualStyleBackColor = False
        ' 
        ' FrmGestionProjetAdmin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(1730, 994)
        Controls.Add(btnExporterCSV)
        Controls.Add(cbServicemaroc)
        Controls.Add(Label15)
        Controls.Add(btnAffecterOperateurs)
        Controls.Add(btnGestionLots)
        Controls.Add(Label2)
        Controls.Add(cbFiltreStatut)
        Controls.Add(Label1)
        Controls.Add(txtFiltreNom)
        Controls.Add(btnFiltrer)
        Controls.Add(btnRefresh)
        Controls.Add(btnSupprimer)
        Controls.Add(btnModifier)
        Controls.Add(btnAjouter)
        Controls.Add(dgvProjets)
        Name = "FrmGestionProjetAdmin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmListeProjet"
        Controls.SetChildIndex(dgvProjets, 0)
        Controls.SetChildIndex(btnAjouter, 0)
        Controls.SetChildIndex(btnModifier, 0)
        Controls.SetChildIndex(btnSupprimer, 0)
        Controls.SetChildIndex(btnRefresh, 0)
        Controls.SetChildIndex(btnFiltrer, 0)
        Controls.SetChildIndex(txtFiltreNom, 0)
        Controls.SetChildIndex(Label1, 0)
        Controls.SetChildIndex(cbFiltreStatut, 0)
        Controls.SetChildIndex(Label2, 0)
        Controls.SetChildIndex(btnGestionLots, 0)
        Controls.SetChildIndex(btnAffecterOperateurs, 0)
        Controls.SetChildIndex(panelFooter, 0)
        Controls.SetChildIndex(panelHeader, 0)
        Controls.SetChildIndex(Label15, 0)
        Controls.SetChildIndex(cbServicemaroc, 0)
        Controls.SetChildIndex(btnExporterCSV, 0)
        panelFooter.ResumeLayout(False)
        CType(dgvProjets, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents dgvProjets As DataGridView
    Friend WithEvents btnAjouter As Button
    Friend WithEvents btnModifier As Button
    Friend WithEvents btnSupprimer As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnFiltrer As Button
    Friend WithEvents txtFiltreNom As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cbFiltreStatut As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents btnGestionLots As Button
    Friend WithEvents btnAffecterOperateurs As Button
    Friend WithEvents cbServicemaroc As ComboBox
    Friend WithEvents Label15 As Label
    Friend WithEvents btnExporterCSV As Button
End Class
