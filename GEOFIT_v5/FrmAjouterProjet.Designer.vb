<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAjouterProjet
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
        txtCodeAnalytique = New TextBox()
        txtNomProjet = New TextBox()
        txtNombreJours = New TextBox()
        cbResponsable = New ComboBox()
        cbStatut = New ComboBox()
        btnEnregistrer = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        txtNomResponsableFrance = New TextBox()
        Label13 = New Label()
        Label14 = New Label()
        txtEmailResponsableFrance = New TextBox()
        btnAnnuler = New Button()
        cbEtablissement = New ComboBox()
        cbSite = New ComboBox()
        cbServicemaroc = New ComboBox()
        Label15 = New Label()
        SuspendLayout()
        ' 
        ' txtCodeAnalytique
        ' 
        txtCodeAnalytique.Location = New Point(214, 150)
        txtCodeAnalytique.Name = "txtCodeAnalytique"
        txtCodeAnalytique.Size = New Size(100, 23)
        txtCodeAnalytique.TabIndex = 13
        ' 
        ' txtNomProjet
        ' 
        txtNomProjet.Location = New Point(461, 150)
        txtNomProjet.Name = "txtNomProjet"
        txtNomProjet.Size = New Size(100, 23)
        txtNomProjet.TabIndex = 15
        ' 
        ' txtNombreJours
        ' 
        txtNombreJours.Location = New Point(275, 251)
        txtNombreJours.Name = "txtNombreJours"
        txtNombreJours.Size = New Size(94, 23)
        txtNombreJours.TabIndex = 16
        ' 
        ' cbResponsable
        ' 
        cbResponsable.FormattingEnabled = True
        cbResponsable.Location = New Point(953, 201)
        cbResponsable.Name = "cbResponsable"
        cbResponsable.Size = New Size(121, 23)
        cbResponsable.TabIndex = 17
        ' 
        ' cbStatut
        ' 
        cbStatut.FormattingEnabled = True
        cbStatut.Location = New Point(523, 253)
        cbStatut.Name = "cbStatut"
        cbStatut.Size = New Size(121, 23)
        cbStatut.TabIndex = 18
        ' 
        ' btnEnregistrer
        ' 
        btnEnregistrer.BackColor = Color.LimeGreen
        btnEnregistrer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnEnregistrer.ForeColor = SystemColors.ButtonHighlight
        btnEnregistrer.Location = New Point(391, 359)
        btnEnregistrer.Name = "btnEnregistrer"
        btnEnregistrer.Size = New Size(101, 35)
        btnEnregistrer.TabIndex = 20
        btnEnregistrer.Text = "Enregistrer"
        btnEnregistrer.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(73, 151)
        Label1.Name = "Label1"
        Label1.Size = New Size(137, 21)
        Label1.TabIndex = 22
        Label1.Text = "Code Analytique"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(823, 151)
        Label2.Name = "Label2"
        Label2.Size = New Size(66, 21)
        Label2.TabIndex = 23
        Label2.Text = "Service"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(329, 151)
        Label3.Name = "Label3"
        Label3.Size = New Size(122, 21)
        Label3.TabIndex = 24
        Label3.Text = "Nom du projet"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(73, 251)
        Label4.Name = "Label4"
        Label4.Size = New Size(193, 21)
        Label4.TabIndex = 25
        Label4.Text = "Nombre de jours prévus"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(817, 199)
        Label5.Name = "Label5"
        Label5.Size = New Size(106, 21)
        Label5.TabIndex = 26
        Label5.Text = "Responsable"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(450, 254)
        Label6.Name = "Label6"
        Label6.Size = New Size(56, 21)
        Label6.TabIndex = 27
        Label6.Text = "Statut"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = SystemColors.ButtonHighlight
        Label8.BorderStyle = BorderStyle.Fixed3D
        Label8.Font = New Font("Segoe UI Semibold", 36F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = SystemColors.ActiveCaptionText
        Label8.Location = New Point(421, 20)
        Label8.Name = "Label8"
        Label8.Size = New Size(397, 67)
        Label8.TabIndex = 29
        Label8.Text = "Ajouter un Projet"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = SystemColors.ButtonHighlight
        Label9.Location = New Point(591, 151)
        Label9.Name = "Label9"
        Label9.Size = New Size(39, 21)
        Label9.TabIndex = 35
        Label9.Text = "Site"
        ' 
        ' txtNomResponsableFrance
        ' 
        txtNomResponsableFrance.Location = New Point(301, 196)
        txtNomResponsableFrance.Name = "txtNomResponsableFrance"
        txtNomResponsableFrance.Size = New Size(127, 23)
        txtNomResponsableFrance.TabIndex = 40
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.BackColor = Color.Transparent
        Label13.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label13.ForeColor = SystemColors.ButtonHighlight
        Label13.Location = New Point(75, 198)
        Label13.Name = "Label13"
        Label13.Size = New Size(222, 21)
        Label13.TabIndex = 41
        Label13.Text = "Nom du responsable France"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.BackColor = Color.Transparent
        Label14.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label14.ForeColor = SystemColors.ButtonHighlight
        Label14.Location = New Point(434, 198)
        Label14.Name = "Label14"
        Label14.Size = New Size(227, 21)
        Label14.TabIndex = 43
        Label14.Text = "Email du responsable France"
        ' 
        ' txtEmailResponsableFrance
        ' 
        txtEmailResponsableFrance.Location = New Point(675, 196)
        txtEmailResponsableFrance.Name = "txtEmailResponsableFrance"
        txtEmailResponsableFrance.Size = New Size(127, 23)
        txtEmailResponsableFrance.TabIndex = 76
        ' 
        ' btnAnnuler
        ' 
        btnAnnuler.BackColor = Color.Red
        btnAnnuler.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAnnuler.ForeColor = SystemColors.ButtonHighlight
        btnAnnuler.Location = New Point(698, 359)
        btnAnnuler.Name = "btnAnnuler"
        btnAnnuler.Size = New Size(101, 35)
        btnAnnuler.TabIndex = 77
        btnAnnuler.Text = "RETOUR"
        btnAnnuler.UseVisualStyleBackColor = False
        ' 
        ' cbEtablissement
        ' 
        cbEtablissement.FormattingEnabled = True
        cbEtablissement.Location = New Point(953, 149)
        cbEtablissement.Name = "cbEtablissement"
        cbEtablissement.Size = New Size(121, 23)
        cbEtablissement.TabIndex = 78
        ' 
        ' cbSite
        ' 
        cbSite.FormattingEnabled = True
        cbSite.Location = New Point(675, 149)
        cbSite.Name = "cbSite"
        cbSite.Size = New Size(121, 23)
        cbSite.TabIndex = 79
        ' 
        ' cbServicemaroc
        ' 
        cbServicemaroc.FormattingEnabled = True
        cbServicemaroc.Location = New Point(802, 249)
        cbServicemaroc.Name = "cbServicemaroc"
        cbServicemaroc.Size = New Size(121, 23)
        cbServicemaroc.TabIndex = 81
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.BackColor = Color.Transparent
        Label15.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label15.ForeColor = SystemColors.ButtonHighlight
        Label15.Location = New Point(672, 251)
        Label15.Name = "Label15"
        Label15.Size = New Size(118, 21)
        Label15.TabIndex = 80
        Label15.Text = "Service maroc"
        ' 
        ' FrmAjouterProjet
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(1171, 450)
        Controls.Add(cbServicemaroc)
        Controls.Add(Label15)
        Controls.Add(cbSite)
        Controls.Add(cbEtablissement)
        Controls.Add(btnAnnuler)
        Controls.Add(txtEmailResponsableFrance)
        Controls.Add(Label14)
        Controls.Add(Label13)
        Controls.Add(txtNomResponsableFrance)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnEnregistrer)
        Controls.Add(cbStatut)
        Controls.Add(cbResponsable)
        Controls.Add(txtNombreJours)
        Controls.Add(txtNomProjet)
        Controls.Add(txtCodeAnalytique)
        FormBorderStyle = FormBorderStyle.None
        Name = "FrmAjouterProjet"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmAjouterProjet"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents txtCodeAnalytique As TextBox
    Friend WithEvents txtNomProjet As TextBox
    Friend WithEvents txtNombreJours As TextBox
    Friend WithEvents cbResponsable As ComboBox
    Friend WithEvents cbStatut As ComboBox
    Friend WithEvents cbFacturation As ComboBox
    Friend WithEvents btnEnregistrer As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtCodeProjet As TextBox
    Friend WithEvents txtTypeActivite As TextBox
    Friend WithEvents txtTotalHeures As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents txtNomResponsableFrance As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents txtEmailResponsableFrance As TextBox
    Friend WithEvents btnAnnuler As Button
    Friend WithEvents cbEtablissement As ComboBox
    Friend WithEvents cbSite As ComboBox
    Friend WithEvents cbServicemaroc As ComboBox
    Friend WithEvents Label15 As Label
End Class
