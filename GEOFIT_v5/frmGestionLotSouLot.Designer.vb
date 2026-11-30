<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmGestionLotSouLot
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
        lblProjet = New Label()
        dgvLots = New DataGridView()
        dgvSousLots = New DataGridView()
        txtNomLot = New TextBox()
        txtNomSousLot = New TextBox()
        btnAjouterLot = New Button()
        btnAjouterSousLot = New Button()
        Label2 = New Label()
        Label4 = New Label()
        btnModifierLot = New Button()
        btnModifierSousLot = New Button()
        btnSupprimerLot = New Button()
        btnSupprimerSousLot = New Button()
        btnAnnuler = New Button()
        txtStatutLivraison = New ComboBox()
        Label5 = New Label()
        dpDateLivraison = New DateTimePicker()
        Label6 = New Label()
        Prix = New Label()
        Label8 = New Label()
        Description = New Label()
        Nom = New Label()
        Label9 = New Label()
        btnSupprimer = New Button()
        btnModifier = New Button()
        btnAjouter = New Button()
        dgvActivites = New DataGridView()
        cbStatut = New ComboBox()
        txtNombrePrevu = New TextBox()
        txtDescription = New TextBox()
        lblSousLot = New Label()
        lblLot = New Label()
        Label10 = New Label()
        txtPrix = New TextBox()
        Label7 = New Label()
        cbUnite = New ComboBox()
        cbNom = New ComboBox()
        CType(dgvLots, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvSousLots, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvActivites, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblProjet
        ' 
        lblProjet.AutoSize = True
        lblProjet.BackColor = SystemColors.ButtonHighlight
        lblProjet.Font = New Font("Segoe UI Semibold", 36F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblProjet.ForeColor = SystemColors.ActiveCaptionText
        lblProjet.Location = New Point(615, 27)
        lblProjet.Name = "lblProjet"
        lblProjet.Size = New Size(0, 65)
        lblProjet.TabIndex = 0
        ' 
        ' dgvLots
        ' 
        dgvLots.AllowUserToAddRows = False
        dgvLots.AllowUserToDeleteRows = False
        dgvLots.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvLots.Location = New Point(38, 205)
        dgvLots.Name = "dgvLots"
        dgvLots.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLots.Size = New Size(207, 150)
        dgvLots.TabIndex = 1
        ' 
        ' dgvSousLots
        ' 
        dgvSousLots.AllowUserToAddRows = False
        dgvSousLots.AllowUserToDeleteRows = False
        dgvSousLots.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvSousLots.Location = New Point(283, 204)
        dgvSousLots.Name = "dgvSousLots"
        dgvSousLots.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvSousLots.Size = New Size(494, 150)
        dgvSousLots.TabIndex = 2
        ' 
        ' txtNomLot
        ' 
        txtNomLot.Location = New Point(77, 170)
        txtNomLot.Multiline = True
        txtNomLot.Name = "txtNomLot"
        txtNomLot.Size = New Size(131, 28)
        txtNomLot.TabIndex = 4
        ' 
        ' txtNomSousLot
        ' 
        txtNomSousLot.Location = New Point(283, 174)
        txtNomSousLot.Name = "txtNomSousLot"
        txtNomSousLot.Size = New Size(126, 23)
        txtNomSousLot.TabIndex = 6
        ' 
        ' btnAjouterLot
        ' 
        btnAjouterLot.BackColor = Color.LimeGreen
        btnAjouterLot.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAjouterLot.ForeColor = SystemColors.ButtonHighlight
        btnAjouterLot.Location = New Point(27, 369)
        btnAjouterLot.Name = "btnAjouterLot"
        btnAjouterLot.Size = New Size(109, 36)
        btnAjouterLot.TabIndex = 7
        btnAjouterLot.Text = "Ajouter Lot"
        btnAjouterLot.UseVisualStyleBackColor = False
        ' 
        ' btnAjouterSousLot
        ' 
        btnAjouterSousLot.Anchor = AnchorStyles.None
        btnAjouterSousLot.BackColor = Color.LimeGreen
        btnAjouterSousLot.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAjouterSousLot.ForeColor = SystemColors.ButtonHighlight
        btnAjouterSousLot.Location = New Point(373, 370)
        btnAjouterSousLot.Name = "btnAjouterSousLot"
        btnAjouterSousLot.Size = New Size(159, 36)
        btnAjouterSousLot.TabIndex = 8
        btnAjouterSousLot.Text = "Ajouter Sous_Lot"
        btnAjouterSousLot.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(129, 140)
        Label2.Name = "Label2"
        Label2.Size = New Size(34, 21)
        Label2.TabIndex = 10
        Label2.Text = "Lot"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(283, 140)
        Label4.Name = "Label4"
        Label4.Size = New Size(77, 21)
        Label4.TabIndex = 12
        Label4.Text = "Sous_Lot"
        ' 
        ' btnModifierLot
        ' 
        btnModifierLot.BackColor = Color.DeepSkyBlue
        btnModifierLot.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnModifierLot.ForeColor = SystemColors.ButtonHighlight
        btnModifierLot.Location = New Point(142, 369)
        btnModifierLot.Name = "btnModifierLot"
        btnModifierLot.Size = New Size(114, 36)
        btnModifierLot.TabIndex = 32
        btnModifierLot.Text = "Modifier Lot"
        btnModifierLot.UseVisualStyleBackColor = False
        ' 
        ' btnModifierSousLot
        ' 
        btnModifierSousLot.BackColor = Color.DeepSkyBlue
        btnModifierSousLot.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnModifierSousLot.ForeColor = SystemColors.ButtonHighlight
        btnModifierSousLot.Location = New Point(538, 370)
        btnModifierSousLot.Name = "btnModifierSousLot"
        btnModifierSousLot.Size = New Size(155, 36)
        btnModifierSousLot.TabIndex = 33
        btnModifierSousLot.Text = "Modifier Sous_Lot"
        btnModifierSousLot.UseVisualStyleBackColor = False
        ' 
        ' btnSupprimerLot
        ' 
        btnSupprimerLot.BackColor = Color.Red
        btnSupprimerLot.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSupprimerLot.ForeColor = SystemColors.ButtonHighlight
        btnSupprimerLot.Location = New Point(73, 411)
        btnSupprimerLot.Name = "btnSupprimerLot"
        btnSupprimerLot.Size = New Size(130, 36)
        btnSupprimerLot.TabIndex = 34
        btnSupprimerLot.Text = "Supprimer Lot"
        btnSupprimerLot.UseVisualStyleBackColor = False
        ' 
        ' btnSupprimerSousLot
        ' 
        btnSupprimerSousLot.Anchor = AnchorStyles.None
        btnSupprimerSousLot.BackColor = Color.Red
        btnSupprimerSousLot.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSupprimerSousLot.ForeColor = SystemColors.ButtonHighlight
        btnSupprimerSousLot.Location = New Point(451, 411)
        btnSupprimerSousLot.Name = "btnSupprimerSousLot"
        btnSupprimerSousLot.Size = New Size(170, 36)
        btnSupprimerSousLot.TabIndex = 35
        btnSupprimerSousLot.Text = "Supprimer Sous_Lot"
        btnSupprimerSousLot.UseVisualStyleBackColor = False
        ' 
        ' btnAnnuler
        ' 
        btnAnnuler.BackColor = Color.Red
        btnAnnuler.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAnnuler.ForeColor = SystemColors.ButtonHighlight
        btnAnnuler.Location = New Point(656, 523)
        btnAnnuler.Name = "btnAnnuler"
        btnAnnuler.Size = New Size(130, 36)
        btnAnnuler.TabIndex = 37
        btnAnnuler.Text = "Retour"
        btnAnnuler.UseVisualStyleBackColor = False
        ' 
        ' txtStatutLivraison
        ' 
        txtStatutLivraison.FormattingEnabled = True
        txtStatutLivraison.Location = New Point(656, 172)
        txtStatutLivraison.Name = "txtStatutLivraison"
        txtStatutLivraison.Size = New Size(121, 23)
        txtStatutLivraison.TabIndex = 38
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(687, 140)
        Label5.Name = "Label5"
        Label5.Size = New Size(56, 21)
        Label5.TabIndex = 39
        Label5.Text = "Statut"
        ' 
        ' dpDateLivraison
        ' 
        dpDateLivraison.Format = DateTimePickerFormat.Short
        dpDateLivraison.Location = New Point(472, 172)
        dpDateLivraison.Name = "dpDateLivraison"
        dpDateLivraison.Size = New Size(119, 23)
        dpDateLivraison.TabIndex = 40
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(436, 139)
        Label6.Name = "Label6"
        Label6.Size = New Size(176, 21)
        Label6.TabIndex = 41
        Label6.Text = "Date_livraison prévue"
        ' 
        ' Prix
        ' 
        Prix.AutoSize = True
        Prix.BackColor = Color.Transparent
        Prix.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Prix.ForeColor = SystemColors.ButtonHighlight
        Prix.Location = New Point(1364, 140)
        Prix.Name = "Prix"
        Prix.Size = New Size(40, 21)
        Prix.TabIndex = 58
        Prix.Text = "Prix"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = SystemColors.ButtonHighlight
        Label8.Location = New Point(1169, 140)
        Label8.Name = "Label8"
        Label8.Size = New Size(56, 21)
        Label8.TabIndex = 56
        Label8.Text = "Statut"
        ' 
        ' Description
        ' 
        Description.AutoSize = True
        Description.BackColor = Color.Transparent
        Description.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Description.ForeColor = SystemColors.ButtonHighlight
        Description.Location = New Point(936, 139)
        Description.Name = "Description"
        Description.Size = New Size(98, 21)
        Description.TabIndex = 55
        Description.Text = "Description"
        ' 
        ' Nom
        ' 
        Nom.AutoSize = True
        Nom.BackColor = Color.Transparent
        Nom.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Nom.ForeColor = SystemColors.ButtonHighlight
        Nom.Location = New Point(833, 139)
        Nom.Name = "Nom"
        Nom.Size = New Size(69, 21)
        Nom.TabIndex = 54
        Nom.Text = "Activité"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = SystemColors.ButtonHighlight
        Label9.Location = New Point(1035, 140)
        Label9.Name = "Label9"
        Label9.Size = New Size(121, 21)
        Label9.TabIndex = 53
        Label9.Text = "Nombre Prevu"
        ' 
        ' btnSupprimer
        ' 
        btnSupprimer.BackColor = Color.Red
        btnSupprimer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSupprimer.ForeColor = SystemColors.ButtonHighlight
        btnSupprimer.Location = New Point(1033, 411)
        btnSupprimer.Name = "btnSupprimer"
        btnSupprimer.Size = New Size(163, 33)
        btnSupprimer.TabIndex = 52
        btnSupprimer.Text = "Supprimer Activité"
        btnSupprimer.UseVisualStyleBackColor = False
        ' 
        ' btnModifier
        ' 
        btnModifier.BackColor = Color.DeepSkyBlue
        btnModifier.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnModifier.ForeColor = SystemColors.ButtonHighlight
        btnModifier.Location = New Point(1117, 372)
        btnModifier.Name = "btnModifier"
        btnModifier.Size = New Size(148, 33)
        btnModifier.TabIndex = 51
        btnModifier.Text = "Modifier Activité"
        btnModifier.UseVisualStyleBackColor = False
        ' 
        ' btnAjouter
        ' 
        btnAjouter.BackColor = Color.LimeGreen
        btnAjouter.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAjouter.ForeColor = SystemColors.ButtonHighlight
        btnAjouter.Location = New Point(971, 372)
        btnAjouter.Name = "btnAjouter"
        btnAjouter.Size = New Size(140, 33)
        btnAjouter.TabIndex = 50
        btnAjouter.Text = "Ajouter Activité"
        btnAjouter.UseVisualStyleBackColor = False
        ' 
        ' dgvActivites
        ' 
        dgvActivites.AllowUserToAddRows = False
        dgvActivites.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvActivites.Location = New Point(810, 205)
        dgvActivites.Name = "dgvActivites"
        dgvActivites.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvActivites.Size = New Size(604, 150)
        dgvActivites.TabIndex = 49
        ' 
        ' cbStatut
        ' 
        cbStatut.FormattingEnabled = True
        cbStatut.Items.AddRange(New Object() {"En cours", "Terminée", "À facturer"})
        cbStatut.Location = New Point(1158, 174)
        cbStatut.Name = "cbStatut"
        cbStatut.Size = New Size(86, 23)
        cbStatut.TabIndex = 48
        ' 
        ' txtNombrePrevu
        ' 
        txtNombrePrevu.Location = New Point(1045, 175)
        txtNombrePrevu.Name = "txtNombrePrevu"
        txtNombrePrevu.Size = New Size(100, 23)
        txtNombrePrevu.TabIndex = 47
        ' 
        ' txtDescription
        ' 
        txtDescription.Location = New Point(937, 175)
        txtDescription.Name = "txtDescription"
        txtDescription.Size = New Size(100, 23)
        txtDescription.TabIndex = 46
        ' 
        ' lblSousLot
        ' 
        lblSousLot.AutoSize = True
        lblSousLot.BackColor = SystemColors.ActiveCaptionText
        lblSousLot.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSousLot.ForeColor = SystemColors.ButtonHighlight
        lblSousLot.Location = New Point(927, 132)
        lblSousLot.Name = "lblSousLot"
        lblSousLot.Size = New Size(0, 21)
        lblSousLot.TabIndex = 44
        ' 
        ' lblLot
        ' 
        lblLot.AutoSize = True
        lblLot.BackColor = SystemColors.ActiveCaptionText
        lblLot.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblLot.ForeColor = SystemColors.ButtonHighlight
        lblLot.Location = New Point(927, 100)
        lblLot.Name = "lblLot"
        lblLot.Size = New Size(0, 21)
        lblLot.TabIndex = 43
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = SystemColors.ActiveCaptionText
        Label10.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = SystemColors.ButtonHighlight
        Label10.Location = New Point(927, 62)
        Label10.Name = "Label10"
        Label10.Size = New Size(0, 21)
        Label10.TabIndex = 42
        ' 
        ' txtPrix
        ' 
        txtPrix.Location = New Point(1355, 174)
        txtPrix.Name = "txtPrix"
        txtPrix.Size = New Size(59, 23)
        txtPrix.TabIndex = 60
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = SystemColors.ButtonHighlight
        Label7.Location = New Point(1239, 140)
        Label7.Name = "Label7"
        Label7.Size = New Size(120, 21)
        Label7.TabIndex = 61
        Label7.Text = "Unité d’œuvre"
        ' 
        ' cbUnite
        ' 
        cbUnite.FormattingEnabled = True
        cbUnite.Location = New Point(1257, 174)
        cbUnite.Name = "cbUnite"
        cbUnite.Size = New Size(86, 23)
        cbUnite.TabIndex = 62
        ' 
        ' cbNom
        ' 
        cbNom.FormattingEnabled = True
        cbNom.Location = New Point(810, 176)
        cbNom.Name = "cbNom"
        cbNom.Size = New Size(121, 23)
        cbNom.TabIndex = 63
        ' 
        ' frmGestionLotSouLot
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(1450, 571)
        Controls.Add(cbNom)
        Controls.Add(cbUnite)
        Controls.Add(Label7)
        Controls.Add(txtPrix)
        Controls.Add(Prix)
        Controls.Add(Label8)
        Controls.Add(Description)
        Controls.Add(Nom)
        Controls.Add(Label9)
        Controls.Add(btnSupprimer)
        Controls.Add(btnModifier)
        Controls.Add(btnAjouter)
        Controls.Add(dgvActivites)
        Controls.Add(cbStatut)
        Controls.Add(txtNombrePrevu)
        Controls.Add(txtDescription)
        Controls.Add(lblSousLot)
        Controls.Add(lblLot)
        Controls.Add(Label10)
        Controls.Add(Label6)
        Controls.Add(dpDateLivraison)
        Controls.Add(Label5)
        Controls.Add(txtStatutLivraison)
        Controls.Add(btnAnnuler)
        Controls.Add(btnSupprimerSousLot)
        Controls.Add(btnSupprimerLot)
        Controls.Add(btnModifierSousLot)
        Controls.Add(btnModifierLot)
        Controls.Add(Label4)
        Controls.Add(Label2)
        Controls.Add(btnAjouterSousLot)
        Controls.Add(btnAjouterLot)
        Controls.Add(txtNomSousLot)
        Controls.Add(txtNomLot)
        Controls.Add(dgvSousLots)
        Controls.Add(dgvLots)
        Controls.Add(lblProjet)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmGestionLotSouLot"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmGestionLotSouLot"
        CType(dgvLots, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvSousLots, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvActivites, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblProjet As Label
    Friend WithEvents dgvLots As DataGridView
    Friend WithEvents dgvSousLots As DataGridView
    Friend WithEvents txtNomLot As TextBox
    Friend WithEvents txtNomSousLot As TextBox
    Friend WithEvents btnAjouterLot As Button
    Friend WithEvents btnAjouterSousLot As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnModifierLot As Button
    Friend WithEvents btnModifierSousLot As Button
    Friend WithEvents btnSupprimerLot As Button
    Friend WithEvents btnSupprimerSousLot As Button
    Friend WithEvents btnAnnuler As Button
    Friend WithEvents txtStatutLivraison As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents dpDateLivraison As DateTimePicker
    Friend WithEvents Label6 As Label
    Friend WithEvents Prix As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Description As Label
    Friend WithEvents Nom As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents btnSupprimer As Button
    Friend WithEvents btnModifier As Button
    Friend WithEvents btnAjouter As Button
    Friend WithEvents dgvActivites As DataGridView
    Friend WithEvents cbStatut As ComboBox
    Friend WithEvents txtNombrePrevu As TextBox
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents lblSousLot As Label
    Friend WithEvents lblLot As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents txtPrix As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents cbUnite As ComboBox
    Friend WithEvents cbNom As ComboBox
End Class
