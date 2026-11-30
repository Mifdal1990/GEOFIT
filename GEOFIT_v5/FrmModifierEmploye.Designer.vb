<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmModifierEmploye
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
        Label10 = New Label()
        Label9 = New Label()
        Label8 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        btnEnregistrer = New Button()
        cbRole = New ComboBox()
        cbStatut = New ComboBox()
        dtpDateEmbauche = New DateTimePicker()
        txtEmail = New TextBox()
        txtTelephone = New TextBox()
        txtAdresse = New TextBox()
        txtPrenom = New TextBox()
        txtMatricule = New TextBox()
        txtNom = New TextBox()
        GestionEmployes = New Label()
        Label11 = New Label()
        txtMotPasse = New TextBox()
        btnAnnuler = New Button()
        SuspendLayout()
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.Transparent
        Label10.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = SystemColors.ButtonHighlight
        Label10.Location = New Point(232, 255)
        Label10.Name = "Label10"
        Label10.Size = New Size(145, 21)
        Label10.TabIndex = 54
        Label10.Text = "Date d'Embauche"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = SystemColors.ButtonHighlight
        Label9.Location = New Point(41, 254)
        Label9.Name = "Label9"
        Label9.Size = New Size(56, 21)
        Label9.TabIndex = 53
        Label9.Text = "Statut"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = SystemColors.ButtonHighlight
        Label8.Location = New Point(588, 255)
        Label8.Name = "Label8"
        Label8.Size = New Size(44, 21)
        Label8.TabIndex = 52
        Label8.Text = "Role"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(295, 202)
        Label6.Name = "Label6"
        Label6.Size = New Size(69, 21)
        Label6.TabIndex = 50
        Label6.Text = "Adresse"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(40, 203)
        Label5.Name = "Label5"
        Label5.Size = New Size(83, 21)
        Label5.TabIndex = 49
        Label5.Text = "Matricule"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(591, 157)
        Label4.Name = "Label4"
        Label4.Size = New Size(53, 21)
        Label4.TabIndex = 48
        Label4.Text = "Email"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(378, 157)
        Label3.Name = "Label3"
        Label3.Size = New Size(90, 21)
        Label3.TabIndex = 47
        Label3.Text = "Téléphone"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(198, 157)
        Label2.Name = "Label2"
        Label2.Size = New Size(70, 21)
        Label2.TabIndex = 46
        Label2.Text = "Prenom"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(40, 157)
        Label1.Name = "Label1"
        Label1.Size = New Size(48, 21)
        Label1.TabIndex = 45
        Label1.Text = "Nom"
        ' 
        ' btnEnregistrer
        ' 
        btnEnregistrer.BackColor = Color.LimeGreen
        btnEnregistrer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnEnregistrer.ForeColor = SystemColors.ButtonHighlight
        btnEnregistrer.Location = New Point(271, 357)
        btnEnregistrer.Name = "btnEnregistrer"
        btnEnregistrer.Size = New Size(108, 34)
        btnEnregistrer.TabIndex = 44
        btnEnregistrer.Text = "Enregistrer"
        btnEnregistrer.UseVisualStyleBackColor = False
        ' 
        ' cbRole
        ' 
        cbRole.FormattingEnabled = True
        cbRole.Location = New Point(642, 255)
        cbRole.Name = "cbRole"
        cbRole.Size = New Size(121, 23)
        cbRole.TabIndex = 42
        ' 
        ' cbStatut
        ' 
        cbStatut.FormattingEnabled = True
        cbStatut.Location = New Point(109, 253)
        cbStatut.Name = "cbStatut"
        cbStatut.Size = New Size(121, 23)
        cbStatut.TabIndex = 41
        ' 
        ' dtpDateEmbauche
        ' 
        dtpDateEmbauche.Format = DateTimePickerFormat.Short
        dtpDateEmbauche.Location = New Point(378, 253)
        dtpDateEmbauche.Name = "dtpDateEmbauche"
        dtpDateEmbauche.Size = New Size(200, 23)
        dtpDateEmbauche.TabIndex = 40
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(663, 155)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(100, 23)
        txtEmail.TabIndex = 39
        ' 
        ' txtTelephone
        ' 
        txtTelephone.Location = New Point(472, 156)
        txtTelephone.Name = "txtTelephone"
        txtTelephone.Size = New Size(100, 23)
        txtTelephone.TabIndex = 37
        ' 
        ' txtAdresse
        ' 
        txtAdresse.Location = New Point(398, 201)
        txtAdresse.Multiline = True
        txtAdresse.Name = "txtAdresse"
        txtAdresse.Size = New Size(100, 23)
        txtAdresse.TabIndex = 36
        ' 
        ' txtPrenom
        ' 
        txtPrenom.Location = New Point(272, 156)
        txtPrenom.Name = "txtPrenom"
        txtPrenom.Size = New Size(100, 23)
        txtPrenom.TabIndex = 35
        ' 
        ' txtMatricule
        ' 
        txtMatricule.Location = New Point(151, 201)
        txtMatricule.Name = "txtMatricule"
        txtMatricule.Size = New Size(100, 23)
        txtMatricule.TabIndex = 34
        ' 
        ' txtNom
        ' 
        txtNom.Location = New Point(94, 157)
        txtNom.Name = "txtNom"
        txtNom.Size = New Size(100, 23)
        txtNom.TabIndex = 33
        ' 
        ' GestionEmployes
        ' 
        GestionEmployes.AutoSize = True
        GestionEmployes.BackColor = SystemColors.ButtonHighlight
        GestionEmployes.BorderStyle = BorderStyle.Fixed3D
        GestionEmployes.Font = New Font("Segoe UI Semibold", 36F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GestionEmployes.ForeColor = SystemColors.ActiveCaptionText
        GestionEmployes.Location = New Point(165, 25)
        GestionEmployes.Name = "GestionEmployes"
        GestionEmployes.Size = New Size(497, 67)
        GestionEmployes.TabIndex = 56
        GestionEmployes.Text = "Modifier un Employés"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.BackColor = Color.Transparent
        Label11.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = SystemColors.ButtonHighlight
        Label11.Location = New Point(551, 203)
        Label11.Name = "Label11"
        Label11.Size = New Size(105, 21)
        Label11.TabIndex = 86
        Label11.Text = "Mot de Pass "
        ' 
        ' txtMotPasse
        ' 
        txtMotPasse.Location = New Point(663, 201)
        txtMotPasse.Name = "txtMotPasse"
        txtMotPasse.Size = New Size(100, 23)
        txtMotPasse.TabIndex = 85
        ' 
        ' btnAnnuler
        ' 
        btnAnnuler.BackColor = Color.Red
        btnAnnuler.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAnnuler.ForeColor = SystemColors.ButtonHighlight
        btnAnnuler.Location = New Point(471, 357)
        btnAnnuler.Name = "btnAnnuler"
        btnAnnuler.Size = New Size(108, 34)
        btnAnnuler.TabIndex = 87
        btnAnnuler.Text = "Retour"
        btnAnnuler.UseVisualStyleBackColor = False
        ' 
        ' FrmModifierEmploye
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(814, 450)
        Controls.Add(btnAnnuler)
        Controls.Add(Label11)
        Controls.Add(txtMotPasse)
        Controls.Add(GestionEmployes)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnEnregistrer)
        Controls.Add(cbRole)
        Controls.Add(cbStatut)
        Controls.Add(dtpDateEmbauche)
        Controls.Add(txtEmail)
        Controls.Add(txtTelephone)
        Controls.Add(txtAdresse)
        Controls.Add(txtPrenom)
        Controls.Add(txtMatricule)
        Controls.Add(txtNom)
        FormBorderStyle = FormBorderStyle.None
        Name = "FrmModifierEmploye"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmModifierOperateur"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnEnregistrer As Button
    Friend WithEvents cbRole As ComboBox
    Friend WithEvents cbStatut As ComboBox
    Friend WithEvents dtpDateEmbauche As DateTimePicker
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtTelephone As TextBox
    Friend WithEvents txtAdresse As TextBox
    Friend WithEvents txtPrenom As TextBox
    Friend WithEvents txtMatricule As TextBox
    Friend WithEvents txtNom As TextBox
    Friend WithEvents GestionEmployes As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtMotPasse As TextBox
    Friend WithEvents btnAnnuler As Button
End Class
