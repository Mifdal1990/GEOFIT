<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmValidationTempSaisie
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
        dgvTemps = New DataGridView()
        btnSupprimer = New Button()
        btnValider = New Button()
        cbProjet = New ComboBox()
        cbActivite = New ComboBox()
        cbSousLot = New ComboBox()
        cbLot = New ComboBox()
        dtpDebut = New DateTimePicker()
        dtpFin = New DateTimePicker()
        btnFiltrer = New Button()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Opérateurs = New Label()
        cbOperateur = New ComboBox()
        lblTotalHeures = New Label()
        btnActualiser = New Button()
        btnInvlider = New Button()
        btnModifierSaisi = New Button()
        cbServicemaroc = New ComboBox()
        Label15 = New Label()
        btnExporterCSV = New Button()
        cbStatut = New ComboBox()
        Label1 = New Label()
        panelFooter.SuspendLayout()
        CType(dgvTemps, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' panelHeader
        ' 
        panelHeader.Size = New Size(1523, 70)
        ' 
        ' lblTitle
        ' 
        lblTitle.Location = New Point(611, 0)
        lblTitle.Size = New Size(298, 70)
        ' 
        ' lblUser
        ' 
        lblUser.Size = New Size(284, 70)
        ' 
        ' lblTime
        ' 
        lblTime.Location = New Point(1219, 0)
        lblTime.Size = New Size(301, 70)
        lblTime.Text = "16:24:25"
        ' 
        ' lblRamadan
        ' 
        lblRamadan.Location = New Point(915, 0)
        lblRamadan.Size = New Size(298, 70)
        ' 
        ' lblRamadan2
        ' 
        lblRamadan2.Location = New Point(307, 0)
        lblRamadan2.Size = New Size(298, 70)
        ' 
        ' panelFooter
        ' 
        panelFooter.Location = New Point(0, 924)
        panelFooter.Size = New Size(1523, 70)
        ' 
        ' lblFooter
        ' 
        lblFooter.Size = New Size(1523, 70)
        ' 
        ' dgvTemps
        ' 
        dgvTemps.AllowUserToAddRows = False
        dgvTemps.AllowUserToDeleteRows = False
        dgvTemps.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTemps.Location = New Point(336, 274)
        dgvTemps.Name = "dgvTemps"
        dgvTemps.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTemps.Size = New Size(1001, 528)
        dgvTemps.TabIndex = 0
        ' 
        ' btnSupprimer
        ' 
        btnSupprimer.BackColor = Color.Red
        btnSupprimer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSupprimer.ForeColor = SystemColors.ButtonHighlight
        btnSupprimer.Location = New Point(968, 840)
        btnSupprimer.Name = "btnSupprimer"
        btnSupprimer.Size = New Size(164, 36)
        btnSupprimer.TabIndex = 1
        btnSupprimer.Text = "Supprimer la saisie"
        btnSupprimer.UseVisualStyleBackColor = False
        ' 
        ' btnValider
        ' 
        btnValider.BackColor = Color.LimeGreen
        btnValider.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnValider.ForeColor = SystemColors.ButtonHighlight
        btnValider.Location = New Point(336, 840)
        btnValider.Name = "btnValider"
        btnValider.Size = New Size(155, 36)
        btnValider.TabIndex = 2
        btnValider.Text = "Valider la saisie"
        btnValider.UseVisualStyleBackColor = False
        ' 
        ' cbProjet
        ' 
        cbProjet.FormattingEnabled = True
        cbProjet.Location = New Point(390, 226)
        cbProjet.Name = "cbProjet"
        cbProjet.Size = New Size(187, 23)
        cbProjet.TabIndex = 4
        ' 
        ' cbActivite
        ' 
        cbActivite.FormattingEnabled = True
        cbActivite.Location = New Point(1072, 226)
        cbActivite.Name = "cbActivite"
        cbActivite.Size = New Size(121, 23)
        cbActivite.TabIndex = 5
        ' 
        ' cbSousLot
        ' 
        cbSousLot.FormattingEnabled = True
        cbSousLot.Location = New Point(854, 226)
        cbSousLot.Name = "cbSousLot"
        cbSousLot.Size = New Size(135, 23)
        cbSousLot.TabIndex = 6
        ' 
        ' cbLot
        ' 
        cbLot.FormattingEnabled = True
        cbLot.Location = New Point(617, 226)
        cbLot.Name = "cbLot"
        cbLot.Size = New Size(149, 23)
        cbLot.TabIndex = 7
        ' 
        ' dtpDebut
        ' 
        dtpDebut.Format = DateTimePickerFormat.Short
        dtpDebut.Location = New Point(455, 184)
        dtpDebut.Name = "dtpDebut"
        dtpDebut.Size = New Size(84, 23)
        dtpDebut.TabIndex = 8
        ' 
        ' dtpFin
        ' 
        dtpFin.Format = DateTimePickerFormat.Short
        dtpFin.Location = New Point(660, 184)
        dtpFin.Name = "dtpFin"
        dtpFin.Size = New Size(87, 23)
        dtpFin.TabIndex = 9
        ' 
        ' btnFiltrer
        ' 
        btnFiltrer.BackColor = Color.Aquamarine
        btnFiltrer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnFiltrer.ForeColor = SystemColors.ButtonHighlight
        btnFiltrer.Location = New Point(1099, 178)
        btnFiltrer.Name = "btnFiltrer"
        btnFiltrer.Size = New Size(99, 36)
        btnFiltrer.TabIndex = 10
        btnFiltrer.Text = "Filtrer"
        btnFiltrer.UseVisualStyleBackColor = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(333, 228)
        Label5.Name = "Label5"
        Label5.Size = New Size(56, 21)
        Label5.TabIndex = 45
        Label5.Text = "Projet"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(999, 228)
        Label4.Name = "Label4"
        Label4.Size = New Size(69, 21)
        Label4.TabIndex = 44
        Label4.Text = "Activité"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(773, 228)
        Label3.Name = "Label3"
        Label3.Size = New Size(77, 21)
        Label3.TabIndex = 43
        Label3.Text = "Sous_Lot"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(580, 228)
        Label2.Name = "Label2"
        Label2.Size = New Size(34, 21)
        Label2.TabIndex = 42
        Label2.Text = "Lot"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = SystemColors.ButtonHighlight
        Label7.Location = New Point(334, 186)
        Label7.Name = "Label7"
        Label7.Size = New Size(97, 21)
        Label7.TabIndex = 47
        Label7.Text = "Date Début"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(563, 186)
        Label6.Name = "Label6"
        Label6.Size = New Size(73, 21)
        Label6.TabIndex = 48
        Label6.Text = "Date Fin"
        ' 
        ' Opérateurs
        ' 
        Opérateurs.AutoSize = True
        Opérateurs.BackColor = Color.Transparent
        Opérateurs.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Opérateurs.ForeColor = SystemColors.ButtonHighlight
        Opérateurs.Location = New Point(774, 186)
        Opérateurs.Name = "Opérateurs"
        Opérateurs.Size = New Size(94, 21)
        Opérateurs.TabIndex = 49
        Opérateurs.Text = "Opérateurs"
        ' 
        ' cbOperateur
        ' 
        cbOperateur.FormattingEnabled = True
        cbOperateur.Location = New Point(894, 184)
        cbOperateur.Name = "cbOperateur"
        cbOperateur.Size = New Size(162, 23)
        cbOperateur.TabIndex = 50
        ' 
        ' lblTotalHeures
        ' 
        lblTotalHeures.AutoSize = True
        lblTotalHeures.BackColor = Color.Transparent
        lblTotalHeures.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotalHeures.ForeColor = Color.Red
        lblTotalHeures.Location = New Point(599, 129)
        lblTotalHeures.Name = "lblTotalHeures"
        lblTotalHeures.Size = New Size(0, 32)
        lblTotalHeures.TabIndex = 51
        ' 
        ' btnActualiser
        ' 
        btnActualiser.BackColor = Color.Gold
        btnActualiser.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnActualiser.ForeColor = SystemColors.ButtonHighlight
        btnActualiser.Location = New Point(1236, 176)
        btnActualiser.Name = "btnActualiser"
        btnActualiser.Size = New Size(100, 38)
        btnActualiser.TabIndex = 52
        btnActualiser.Text = "Actualiser"
        btnActualiser.UseVisualStyleBackColor = False
        ' 
        ' btnInvlider
        ' 
        btnInvlider.BackColor = Color.LimeGreen
        btnInvlider.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnInvlider.ForeColor = SystemColors.ButtonHighlight
        btnInvlider.Location = New Point(524, 840)
        btnInvlider.Name = "btnInvlider"
        btnInvlider.Size = New Size(155, 36)
        btnInvlider.TabIndex = 53
        btnInvlider.Text = "Invlider la saisie"
        btnInvlider.UseVisualStyleBackColor = False
        ' 
        ' btnModifierSaisi
        ' 
        btnModifierSaisi.BackColor = Color.LimeGreen
        btnModifierSaisi.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnModifierSaisi.ForeColor = SystemColors.ButtonHighlight
        btnModifierSaisi.Location = New Point(754, 840)
        btnModifierSaisi.Name = "btnModifierSaisi"
        btnModifierSaisi.Size = New Size(155, 36)
        btnModifierSaisi.TabIndex = 54
        btnModifierSaisi.Text = "Modifier la saisie"
        btnModifierSaisi.UseVisualStyleBackColor = False
        ' 
        ' cbServicemaroc
        ' 
        cbServicemaroc.FormattingEnabled = True
        cbServicemaroc.Location = New Point(466, 150)
        cbServicemaroc.Name = "cbServicemaroc"
        cbServicemaroc.Size = New Size(121, 23)
        cbServicemaroc.TabIndex = 85
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.BackColor = Color.Transparent
        Label15.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label15.ForeColor = SystemColors.ButtonHighlight
        Label15.Location = New Point(334, 152)
        Label15.Name = "Label15"
        Label15.Size = New Size(118, 21)
        Label15.TabIndex = 84
        Label15.Text = "Service maroc"
        ' 
        ' btnExporterCSV
        ' 
        btnExporterCSV.BackColor = Color.Aquamarine
        btnExporterCSV.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExporterCSV.ForeColor = SystemColors.ButtonHighlight
        btnExporterCSV.Location = New Point(1171, 840)
        btnExporterCSV.Name = "btnExporterCSV"
        btnExporterCSV.Size = New Size(166, 36)
        btnExporterCSV.TabIndex = 86
        btnExporterCSV.Text = "ExporterCSV"
        btnExporterCSV.UseVisualStyleBackColor = False
        ' 
        ' cbStatut
        ' 
        cbStatut.FormattingEnabled = True
        cbStatut.Location = New Point(1267, 226)
        cbStatut.Name = "cbStatut"
        cbStatut.Size = New Size(70, 23)
        cbStatut.TabIndex = 87
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(1203, 228)
        Label1.Name = "Label1"
        Label1.Size = New Size(56, 21)
        Label1.TabIndex = 88
        Label1.Text = "Statut"
        ' 
        ' FrmValidationTempSaisie
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(1523, 994)
        Controls.Add(Label1)
        Controls.Add(cbStatut)
        Controls.Add(btnExporterCSV)
        Controls.Add(cbServicemaroc)
        Controls.Add(Label15)
        Controls.Add(btnModifierSaisi)
        Controls.Add(btnInvlider)
        Controls.Add(btnActualiser)
        Controls.Add(lblTotalHeures)
        Controls.Add(cbOperateur)
        Controls.Add(Opérateurs)
        Controls.Add(Label6)
        Controls.Add(Label7)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(btnFiltrer)
        Controls.Add(dtpFin)
        Controls.Add(dtpDebut)
        Controls.Add(cbLot)
        Controls.Add(cbSousLot)
        Controls.Add(cbActivite)
        Controls.Add(cbProjet)
        Controls.Add(btnValider)
        Controls.Add(btnSupprimer)
        Controls.Add(dgvTemps)
        Name = "FrmValidationTempSaisie"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form1"
        Controls.SetChildIndex(dgvTemps, 0)
        Controls.SetChildIndex(btnSupprimer, 0)
        Controls.SetChildIndex(btnValider, 0)
        Controls.SetChildIndex(cbProjet, 0)
        Controls.SetChildIndex(cbActivite, 0)
        Controls.SetChildIndex(cbSousLot, 0)
        Controls.SetChildIndex(cbLot, 0)
        Controls.SetChildIndex(dtpDebut, 0)
        Controls.SetChildIndex(dtpFin, 0)
        Controls.SetChildIndex(btnFiltrer, 0)
        Controls.SetChildIndex(Label2, 0)
        Controls.SetChildIndex(Label3, 0)
        Controls.SetChildIndex(Label4, 0)
        Controls.SetChildIndex(Label5, 0)
        Controls.SetChildIndex(Label7, 0)
        Controls.SetChildIndex(Label6, 0)
        Controls.SetChildIndex(Opérateurs, 0)
        Controls.SetChildIndex(cbOperateur, 0)
        Controls.SetChildIndex(lblTotalHeures, 0)
        Controls.SetChildIndex(btnActualiser, 0)
        Controls.SetChildIndex(panelFooter, 0)
        Controls.SetChildIndex(panelHeader, 0)
        Controls.SetChildIndex(btnInvlider, 0)
        Controls.SetChildIndex(btnModifierSaisi, 0)
        Controls.SetChildIndex(Label15, 0)
        Controls.SetChildIndex(cbServicemaroc, 0)
        Controls.SetChildIndex(btnExporterCSV, 0)
        Controls.SetChildIndex(cbStatut, 0)
        Controls.SetChildIndex(Label1, 0)
        panelFooter.ResumeLayout(False)
        CType(dgvTemps, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvTemps As DataGridView
    Friend WithEvents btnSupprimer As Button
    Friend WithEvents btnValider As Button

    Friend WithEvents cbProjet As ComboBox
    Friend WithEvents cbActivite As ComboBox
    Friend WithEvents cbSousLot As ComboBox
    Friend WithEvents cbLot As ComboBox
    Friend WithEvents dtpDebut As DateTimePicker
    Friend WithEvents dtpFin As DateTimePicker
    Friend WithEvents btnFiltrer As Button
    Friend WithEvents btnClose1 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Opérateurs As Label
    Friend WithEvents cbOperateur As ComboBox
    Friend WithEvents lblTotalHeures As Label
    Friend WithEvents btnActualiser As Button
    Friend WithEvents btnInvlider As Button
    Friend WithEvents btnModifierSaisi As Button
    Friend WithEvents cbServicemaroc As ComboBox
    Friend WithEvents Label15 As Label
    Friend WithEvents btnExporterCSV As Button
    Friend WithEvents cbStatut As ComboBox
    Friend WithEvents Label1 As Label
End Class
