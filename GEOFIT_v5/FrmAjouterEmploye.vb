Imports Npgsql
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions
Public Class FrmAjouterEmploye
    Private id_Operateur As Integer ' ← ID de l'utilisateur connecté (celui qui fait l'ajout)
    Private overlay As FrmOverlay


    ' ===== Constructeur =====
    Public Sub New(idOperateur As Integer)
        InitializeComponent()
        Me.id_Operateur = idOperateur
        ThemeManager.ApplyFormTheme(Me)
    End Sub

    ' ===== Load =====
    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)

        If overlay IsNot Nothing Then
            overlay.Close()
            overlay.Dispose()
        End If

        MyBase.OnFormClosed(e)

    End Sub

    Private Sub FrmAjouterEmploye_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        '===== Overlay gris =====
        overlay = New FrmOverlay(id_Operateur)
        overlay.Show()

        ' Mettre ce formulaire devant
        Me.TopMost = True



        cbStatut.DropDownStyle = ComboBoxStyle.DropDownList
        cbRole.DropDownStyle = ComboBoxStyle.DropDownList

        cbStatut.Items.Clear()
        cbStatut.Items.AddRange({"ACTIF", "INACTIF"})
        cbStatut.SelectedIndex = 0

        cbRole.Items.Clear()
        cbRole.Items.AddRange({"ADMIN", "EMPLOYE", "EMPLOYE_N1", "EMPLOYE_N2"})
        cbRole.SelectedIndex = 0
    End Sub

    ' ===== HASH SHA256 =====
    Private Function HashPassword(password As String) As String
        Using sha As SHA256 = SHA256.Create()
            Dim bytes = Encoding.UTF8.GetBytes(password)
            Dim hash = sha.ComputeHash(bytes)
            Return BitConverter.ToString(hash).Replace("-", "").ToLower()
        End Using
    End Function
    ' ================= VALIDATIONS =================

    Private Function ValiderNom(nom As String) As Boolean
        Return Regex.IsMatch(nom, "^[A-Z]+( [A-Z]+)*$")
    End Function

    Private Function ValiderPrenom(prenom As String) As Boolean
        Return Regex.IsMatch(prenom, "^[A-Z][a-zA-Z]*$")
    End Function

    Private Function ValiderTelephone(telephone As String) As Boolean
        Return Regex.IsMatch(telephone, "^(0[67]\d{8}|\+212[67]\d{8})$")
    End Function

    Private Function ValiderEmail(email As String) As Boolean
        Return Regex.IsMatch(email, "^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$")
    End Function

    Private Function EmailExiste(email As String) As Boolean
        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql = "SELECT COUNT(*) FROM operateur WHERE email=@email"
            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@email", email)
                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

    Private Function ValiderMatricule(matricule As String) As Boolean
        Return Regex.IsMatch(matricule, "^[A-Za-z0-9]+$")
    End Function

    Private Function ValiderAdresse(adresse As String) As Boolean
        Return Regex.IsMatch(adresse, "^[A-Za-z0-9\s,.-]+$")
    End Function

    Private Function ValiderMotDePasse(mdp As String) As Boolean
        Return mdp.Length > 5
    End Function


    ' ===== Enregistrer =====
    Private Sub btnEnregistrer_Click(sender As Object, e As EventArgs) Handles btnEnregistrer.Click

        ' ===== Champs obligatoires =====
        If txtNom.Text.Trim = "" OrElse txtPrenom.Text.Trim = "" OrElse
           txtMatricule.Text.Trim = "" OrElse txtMotDePasse.Text.Trim = "" Then


            MessageBox.Show("Veuillez remplir tous les champs obligatoires.", "Attention")
            Exit Sub
        End If

        ' ===== VALIDATIONS =====
        If Not ValiderNom(txtNom.Text.Trim.ToUpper()) Then
            MessageBox.Show("Nom doit être alphabétique en MAJUSCULE.")
            Exit Sub
        End If

        If Not ValiderPrenom(txtPrenom.Text.Trim) Then
            MessageBox.Show("Prenom doit commencer par Majuscule.")
            Exit Sub
        End If

        If Not ValiderTelephone(txtTelephone.Text.Trim) Then
            MessageBox.Show("Téléphone Maroc invalide.")
            Exit Sub
        End If
        If TelephoneExiste(txtTelephone.Text.Trim) Then
            MessageBox.Show("Téléphone déjà utilisé.", "Validation")
            Exit Sub
        End If


        If Not ValiderEmail(txtEmail.Text.Trim) Then
            MessageBox.Show("Email invalide.")
            Exit Sub
        End If

        If EmailExiste(txtEmail.Text.Trim) Then
            MessageBox.Show("Email déjà utilisé.")
            Exit Sub
        End If

        If Not ValiderMatricule(txtMatricule.Text.Trim) Then
            MessageBox.Show("Matricule doit être alphanumérique.")
            Exit Sub
        End If
        If MatriculeExiste(txtMatricule.Text.Trim) Then
            MessageBox.Show("Matricule déjà utilisé.", "Validation")
            Exit Sub
        End If

        If Not ValiderAdresse(txtAdresse.Text.Trim) Then
            MessageBox.Show("Adresse invalide.")
            Exit Sub
        End If

        If Not ValiderMotDePasse(txtMotDePasse.Text.Trim) Then
            MessageBox.Show("Mot de passe > 5 caractères.")
            Exit Sub
        End If

        Try
            Using conn = DbConnection.GetConnection
                conn.Open()

                Dim hashedPwd = HashPassword(txtMotDePasse.Text.Trim)


                Dim sql = "INSERT INTO operateur " &
                          "(nom, prenom, matricule, date_embauche, mot_de_passe,email, telephone, adresse, statut, role) " &
                          "VALUES (@nom,@prenom,@matricule,@date,@pwd,@email,@tel,@adr,@statut,@role) RETURNING id_operateur"

                Dim idOperateurAjoute As Integer

                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@nom", txtNom.Text.ToUpper())
                    cmd.Parameters.AddWithValue("@prenom", txtPrenom.Text)
                    cmd.Parameters.AddWithValue("@matricule", txtMatricule.Text)
                    cmd.Parameters.AddWithValue("@date", dtpDateEmbauche.Value.Date)
                    cmd.Parameters.AddWithValue("@pwd", hashedPwd)
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text)
                    cmd.Parameters.AddWithValue("@tel", txtTelephone.Text)
                    cmd.Parameters.AddWithValue("@adr", txtAdresse.Text)
                    cmd.Parameters.AddWithValue("@statut", cbStatut.Text)
                    cmd.Parameters.AddWithValue("@role", cbRole.Text)

                    idOperateurAjoute = Convert.ToInt32(cmd.ExecuteScalar())
                End Using

                EnregistrerHistorique(idOperateurAjoute, "Ajout", "N/A",
                                      "Nom:" & txtNom.Text & " Prenom:" & txtPrenom.Text)

            End Using

            MessageBox.Show("Opérateur ajouté avec succès !")
            Close()

        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try

    End Sub
    ' ===== Fonction pour enregistrer l'historique =====
    Private Sub EnregistrerHistorique(idOperateur As Integer, action As String, valeurAncienne As String, valeurNouvelle As String)
        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()
                Dim sql = "INSERT INTO historique_operateur " &
                          "(id_operateur, id_utilisateur_modif, champ_modifie, valeur_ancienne, valeur_nouvelle, date_modif) " &
                          "VALUES (@idOperateur, @idUtilisateurModif, @champModifie, @valeurAncienne, @valeurNouvelle, @dateModif)"

                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@idOperateur", idOperateur)
                    cmd.Parameters.AddWithValue("@idUtilisateurModif", id_Operateur)
                    cmd.Parameters.AddWithValue("@champModifie", action)
                    cmd.Parameters.AddWithValue("@valeurAncienne", valeurAncienne)
                    cmd.Parameters.AddWithValue("@valeurNouvelle", valeurNouvelle)
                    cmd.Parameters.AddWithValue("@dateModif", DateTime.Now)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur lors de l'enregistrement de l'historique : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ================= AUTO FORMAT =================

    Private Sub txtNom_Leave(sender As Object, e As EventArgs) Handles txtNom.Leave
        txtNom.Text = txtNom.Text.ToUpper()
    End Sub

    Private Sub txtPrenom_Leave(sender As Object, e As EventArgs) Handles txtPrenom.Leave
        If txtPrenom.Text.Length > 0 Then
            txtPrenom.Text =
                Char.ToUpper(txtPrenom.Text(0)) &
                txtPrenom.Text.Substring(1).ToLower()
        End If
    End Sub

    Private Function MatriculeExiste(matricule As String) As Boolean
        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql = "SELECT COUNT(*) FROM operateur WHERE matricule=@matricule"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@matricule", matricule)
                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using

        End Using
    End Function

    Private Function TelephoneExiste(telephone As String) As Boolean
        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql = "SELECT COUNT(*) FROM operateur WHERE telephone=@telephone"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@telephone", telephone)
                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using

        End Using
    End Function

    ' ===== Annuler =====
    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click
        Me.Close()
    End Sub




    Private Sub InitializeComponent()
        GestionEmployes = New Label()
        Label10 = New Label()
        Label9 = New Label()
        Label8 = New Label()
        Label7 = New Label()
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
        txtMotDePasse = New TextBox()
        txtTelephone = New TextBox()
        txtAdresse = New TextBox()
        txtPrenom = New TextBox()
        txtMatricule = New TextBox()
        txtNom = New TextBox()
        Button1 = New Button()
        SuspendLayout()
        ' 
        ' GestionEmployes
        ' 
        GestionEmployes.AutoSize = True
        GestionEmployes.BackColor = SystemColors.ButtonHighlight
        GestionEmployes.BorderStyle = BorderStyle.Fixed3D
        GestionEmployes.Font = New Font("Segoe UI Semibold", 36F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GestionEmployes.ForeColor = SystemColors.ActiveCaptionText
        GestionEmployes.Location = New Point(183, 20)
        GestionEmployes.Name = "GestionEmployes"
        GestionEmployes.Size = New Size(474, 67)
        GestionEmployes.TabIndex = 81
        GestionEmployes.Text = "Ajouter un Employés"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.Transparent
        Label10.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = SystemColors.ButtonHighlight
        Label10.Location = New Point(236, 249)
        Label10.Name = "Label10"
        Label10.Size = New Size(147, 21)
        Label10.TabIndex = 79
        Label10.Text = "Date D'Embauche"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = SystemColors.ButtonHighlight
        Label9.Location = New Point(41, 248)
        Label9.Name = "Label9"
        Label9.Size = New Size(56, 21)
        Label9.TabIndex = 78
        Label9.Text = "Statut"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = SystemColors.ButtonHighlight
        Label8.Location = New Point(594, 249)
        Label8.Name = "Label8"
        Label8.Size = New Size(44, 21)
        Label8.TabIndex = 77
        Label8.Text = "Role"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = SystemColors.ButtonHighlight
        Label7.Location = New Point(531, 193)
        Label7.Name = "Label7"
        Label7.Size = New Size(112, 21)
        Label7.TabIndex = 76
        Label7.Text = "Mot De Passe"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(296, 192)
        Label6.Name = "Label6"
        Label6.Size = New Size(69, 21)
        Label6.TabIndex = 75
        Label6.Text = "Adresse"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(41, 193)
        Label5.Name = "Label5"
        Label5.Size = New Size(83, 21)
        Label5.TabIndex = 74
        Label5.Text = "Matricule"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(582, 147)
        Label4.Name = "Label4"
        Label4.Size = New Size(53, 21)
        Label4.TabIndex = 73
        Label4.Text = "Email"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(379, 147)
        Label3.Name = "Label3"
        Label3.Size = New Size(90, 21)
        Label3.TabIndex = 72
        Label3.Text = "Telephone"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(199, 147)
        Label2.Name = "Label2"
        Label2.Size = New Size(70, 21)
        Label2.TabIndex = 71
        Label2.Text = "Prenom"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(41, 147)
        Label1.Name = "Label1"
        Label1.Size = New Size(48, 21)
        Label1.TabIndex = 70
        Label1.Text = "Nom"
        ' 
        ' btnEnregistrer
        ' 
        btnEnregistrer.BackColor = Color.LimeGreen
        btnEnregistrer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnEnregistrer.ForeColor = SystemColors.ButtonHighlight
        btnEnregistrer.Location = New Point(257, 381)
        btnEnregistrer.Name = "btnEnregistrer"
        btnEnregistrer.Size = New Size(108, 34)
        btnEnregistrer.TabIndex = 69
        btnEnregistrer.Text = "Enregistrer"
        btnEnregistrer.UseVisualStyleBackColor = False
        ' 
        ' cbRole
        ' 
        cbRole.FormattingEnabled = True
        cbRole.Items.AddRange(New Object() {"ADMIN", "EMPLOYE_N2", "EMPLOYE_N1", "EMPLOYE"})
        cbRole.Location = New Point(644, 249)
        cbRole.Name = "cbRole"
        cbRole.Size = New Size(121, 23)
        cbRole.TabIndex = 67
        ' 
        ' cbStatut
        ' 
        cbStatut.FormattingEnabled = True
        cbStatut.Items.AddRange(New Object() {"ACTIF", "INACTIF"})
        cbStatut.Location = New Point(109, 247)
        cbStatut.Name = "cbStatut"
        cbStatut.Size = New Size(121, 23)
        cbStatut.TabIndex = 66
        ' 
        ' dtpDateEmbauche
        ' 
        dtpDateEmbauche.Format = DateTimePickerFormat.Short
        dtpDateEmbauche.Location = New Point(388, 247)
        dtpDateEmbauche.Name = "dtpDateEmbauche"
        dtpDateEmbauche.Size = New Size(200, 23)
        dtpDateEmbauche.TabIndex = 65
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(664, 145)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(100, 23)
        txtEmail.TabIndex = 64
        ' 
        ' txtMotDePasse
        ' 
        txtMotDePasse.Location = New Point(665, 193)
        txtMotDePasse.Name = "txtMotDePasse"
        txtMotDePasse.PasswordChar = "*"c
        txtMotDePasse.Size = New Size(100, 23)
        txtMotDePasse.TabIndex = 63
        txtMotDePasse.UseSystemPasswordChar = True
        ' 
        ' txtTelephone
        ' 
        txtTelephone.Location = New Point(473, 146)
        txtTelephone.Name = "txtTelephone"
        txtTelephone.Size = New Size(100, 23)
        txtTelephone.TabIndex = 62
        ' 
        ' txtAdresse
        ' 
        txtAdresse.Location = New Point(399, 191)
        txtAdresse.Multiline = True
        txtAdresse.Name = "txtAdresse"
        txtAdresse.Size = New Size(100, 23)
        txtAdresse.TabIndex = 61
        ' 
        ' txtPrenom
        ' 
        txtPrenom.Location = New Point(273, 146)
        txtPrenom.Name = "txtPrenom"
        txtPrenom.Size = New Size(100, 23)
        txtPrenom.TabIndex = 60
        ' 
        ' txtMatricule
        ' 
        txtMatricule.Location = New Point(152, 191)
        txtMatricule.Name = "txtMatricule"
        txtMatricule.Size = New Size(100, 23)
        txtMatricule.TabIndex = 59
        ' 
        ' txtNom
        ' 
        txtNom.Location = New Point(95, 147)
        txtNom.Name = "txtNom"
        txtNom.Size = New Size(100, 23)
        txtNom.TabIndex = 58
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Red
        Button1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = SystemColors.ButtonHighlight
        Button1.Location = New Point(451, 381)
        Button1.Name = "Button1"
        Button1.Size = New Size(108, 34)
        Button1.TabIndex = 85
        Button1.Text = "Retour"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' FrmAjouterEmploye
        ' 
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(800, 450)
        Controls.Add(Button1)
        Controls.Add(GestionEmployes)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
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
        Controls.Add(txtMotDePasse)
        Controls.Add(txtTelephone)
        Controls.Add(txtAdresse)
        Controls.Add(txtPrenom)
        Controls.Add(txtMatricule)
        Controls.Add(txtNom)
        FormBorderStyle = FormBorderStyle.None
        Name = "FrmAjouterEmploye"
        StartPosition = FormStartPosition.CenterScreen
        ResumeLayout(False)
        PerformLayout()

    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub cbRole_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbRole.SelectedIndexChanged

    End Sub
End Class
