Imports Npgsql
Imports NpgsqlTypes
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions

Public Class FrmModifierEmploye

    Private idOperateurSelectionne As Integer
    Private idUtilisateurConnecte As Integer
    Private overlay As FrmOverlay

    ' ================= CONSTRUCTEUR =================
    Public Sub New(idSelectionne As Integer, idConnecte As Integer)
        InitializeComponent()
        ThemeManager.ApplyFormTheme(Me)
        idOperateurSelectionne = idSelectionne
        idUtilisateurConnecte = idConnecte
    End Sub

    ' ================= LOAD =================
    Private Sub FrmModifierEmploye_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        overlay = New FrmOverlay(idOperateurSelectionne)
        overlay.Show()
        Me.TopMost = True

        cbStatut.DropDownStyle = ComboBoxStyle.DropDownList
        cbStatut.Items.AddRange({"ACTIF", "INACTIF"})

        cbRole.DropDownStyle = ComboBoxStyle.DropDownList
        cbRole.Items.AddRange({"ADMIN", "EMPLOYE", "EMPLOYE_N1", "EMPLOYE_N2"})

        ChargerDonnees()
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        If overlay IsNot Nothing Then
            overlay.Close()
            overlay.Dispose()
        End If
        MyBase.OnFormClosed(e)
    End Sub

    ' ================= HASH PASSWORD =================
    Private Function HashPassword(password As String) As String
        Using sha As SHA256 = SHA256.Create()
            Dim bytes = Encoding.UTF8.GetBytes(password)
            Return Convert.ToHexString(sha.ComputeHash(bytes)).ToLower()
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

    Private Function ValiderMatricule(matricule As String) As Boolean
        Return Regex.IsMatch(matricule, "^[A-Za-z0-9]+$")
    End Function

    Private Function ValiderAdresse(adresse As String) As Boolean
        Return Regex.IsMatch(adresse, "^[A-Za-z0-9\s,.\-'/éèàçÉÈÀÇ]+$")
    End Function

    ' ================= VALIDATION GLOBALE =================
    Private Function ValiderChamps() As Boolean

        If String.IsNullOrWhiteSpace(txtNom.Text) Then
            MessageBox.Show("Nom obligatoire")
            Return False
        End If

        If Not ValiderNom(txtNom.Text.Trim.ToUpper()) Then
            MessageBox.Show("Nom doit être en MAJUSCULE alphabétique.")
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtPrenom.Text) Then
            MessageBox.Show("Prénom obligatoire")
            Return False
        End If

        If Not ValiderPrenom(txtPrenom.Text.Trim()) Then
            MessageBox.Show("Prénom invalide.")
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtMatricule.Text) OrElse
           Not ValiderMatricule(txtMatricule.Text.Trim()) Then
            MessageBox.Show("Matricule invalide.")
            Return False
        End If

        If ChampExiste("matricule", txtMatricule.Text.Trim()) Then
            MessageBox.Show("Matricule déjà utilisé.")
            Return False
        End If

        If Not ValiderTelephone(txtTelephone.Text.Trim()) Then
            MessageBox.Show("Téléphone Maroc invalide.")
            Return False
        End If

        If ChampExiste("telephone", txtTelephone.Text.Trim()) Then
            MessageBox.Show("Téléphone déjà utilisé.")
            Return False
        End If

        If Not ValiderEmail(txtEmail.Text.Trim()) Then
            MessageBox.Show("Email invalide.")
            Return False
        End If

        If ChampExiste("email", txtEmail.Text.Trim()) Then
            MessageBox.Show("Email déjà utilisé.")
            Return False
        End If

        If Not ValiderAdresse(txtAdresse.Text.Trim()) Then
            MessageBox.Show("Adresse invalide.")
            Return False
        End If

        If cbStatut.SelectedItem Is Nothing Then
            MessageBox.Show("Statut obligatoire.")
            Return False
        End If

        If cbRole.SelectedItem Is Nothing Then
            MessageBox.Show("Rôle obligatoire.")
            Return False
        End If

        Return True
    End Function

    ' ================= CHARGER DONNÉES =================
    Private Sub ChargerDonnees()

        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()

                Dim sql As String =
            "SELECT nom, prenom, matricule, email, telephone,
                    adresse, statut, role, date_embauche
             FROM operateur
             WHERE id_operateur = @id"

                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.Add("@id", NpgsqlDbType.Integer).Value = idOperateurSelectionne

                    Using dr = cmd.ExecuteReader()
                        If dr.Read() Then

                            txtNom.Text = dr("nom").ToString()
                            txtPrenom.Text = dr("prenom").ToString()
                            txtMatricule.Text = dr("matricule").ToString()
                            txtEmail.Text = dr("email").ToString()
                            txtTelephone.Text = dr("telephone").ToString()
                            txtAdresse.Text = dr("adresse").ToString()

                            cbStatut.SelectedItem = dr("statut").ToString()
                            cbRole.SelectedItem = dr("role").ToString()

                            ' ===== CORRECTION DateOnly =====
                            If Not IsDBNull(dr("date_embauche")) Then

                                Dim dateObj = dr("date_embauche")

                                If TypeOf dateObj Is DateOnly Then
                                    dtpDateEmbauche.Value =
                                    CType(dateObj, DateOnly).ToDateTime(TimeOnly.MinValue)

                                ElseIf TypeOf dateObj Is DateTime Then
                                    dtpDateEmbauche.Value =
                                    CType(dateObj, DateTime)

                                Else
                                    dtpDateEmbauche.Value = Date.Today
                                End If

                            Else
                                dtpDateEmbauche.Value = Date.Today
                            End If

                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur chargement : " & ex.Message)
        End Try

    End Sub

    ' ================= VERIFICATION EXISTENCE =================
    Private Function ChampExiste(colonne As String, valeur As String) As Boolean

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String =
            $"SELECT COUNT(*) FROM operateur 
              WHERE {colonne} = @valeur 
              AND id_operateur <> @id"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@valeur", valeur)
                cmd.Parameters.AddWithValue("@id", idOperateurSelectionne)
                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

    ' ================= ENREGISTRER =================
    Private Sub btnEnregistrer_Click(sender As Object, e As EventArgs) Handles btnEnregistrer.Click

        If Not ValiderChamps() Then Exit Sub

        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()

                Dim sql As String

                If Not String.IsNullOrWhiteSpace(txtMotPasse.Text) Then

                    If txtMotPasse.Text.Length < 6 Then
                        MessageBox.Show("Mot de passe doit contenir au moins 6 caractères.")
                        Exit Sub
                    End If

                    sql =
                    "UPDATE operateur SET
                        nom=@nom,
                        prenom=@prenom,
                        matricule=@mat,
                        email=@email,
                        telephone=@tel,
                        adresse=@adr,
                        statut=@statut,
                        role=@role,
                        date_embauche=@date,
                        mot_de_passe=@mdp
                     WHERE id_operateur=@id"
                Else
                    sql =
                    "UPDATE operateur SET
                        nom=@nom,
                        prenom=@prenom,
                        matricule=@mat,
                        email=@email,
                        telephone=@tel,
                        adresse=@adr,
                        statut=@statut,
                        role=@role,
                        date_embauche=@date
                     WHERE id_operateur=@id"
                End If

                Using cmd As New NpgsqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@id", idOperateurSelectionne)
                    cmd.Parameters.AddWithValue("@nom", txtNom.Text.Trim.ToUpper())
                    cmd.Parameters.AddWithValue("@prenom", txtPrenom.Text.Trim())
                    cmd.Parameters.AddWithValue("@mat", txtMatricule.Text.Trim())
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim())
                    cmd.Parameters.AddWithValue("@tel", txtTelephone.Text.Trim())
                    cmd.Parameters.AddWithValue("@adr", txtAdresse.Text.Trim())
                    cmd.Parameters.AddWithValue("@statut", cbStatut.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@role", cbRole.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@date", dtpDateEmbauche.Value.Date)

                    If Not String.IsNullOrWhiteSpace(txtMotPasse.Text) Then
                        cmd.Parameters.AddWithValue("@mdp", HashPassword(txtMotPasse.Text.Trim()))
                    End If

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Employé modifié avec succès ✔")
            Close()

        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub

    ' ================= ANNULER =================
    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click
        Close()
    End Sub

    ' ================= FORMAT AUTO =================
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

End Class
