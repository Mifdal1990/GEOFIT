Imports Npgsql
Imports System.Data
Imports System.Text.RegularExpressions

Public Class FrmModifierProjet
    Private id As Integer
    Private id_Operateur As Integer

    ' ================= CONSTRUCTEUR =================
    Public Sub New(id As Integer, idOperateur As Integer)
        InitializeComponent()
        ThemeManager.ApplyFormTheme(Me)
        Me.id = id
        Me.id_Operateur = idOperateur
    End Sub

    ' ================= LOAD =================
    Private Sub FrmModifierProjet_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialisation ComboBox Statut
        cbStatut.Items.Clear()
        cbStatut.Items.AddRange({"En cours", "Terminé", "Suspendu"})
        cbStatut.SelectedIndex = 0
        cbStatut.DropDownStyle = ComboBoxStyle.DropDownList

        ' Initialisation DropDownList pour cbSite, cbEtablissement, cbResponsable
        cbSite.DropDownStyle = ComboBoxStyle.DropDownList
        cbEtablissement.DropDownStyle = ComboBoxStyle.DropDownList
        cbResponsable.DropDownStyle = ComboBoxStyle.DropDownList

        ' Charger ComboBox responsables, sites et établissements
        ChargerResponsables()
        ChargerSites()
        ChargerEtablissements()
        ChargerServices()
        ' Charger les données du projet
        ChargerProjet()

    End Sub
    Private Sub ChargerServices()

        Try

            Using conn As NpgsqlConnection = DbConnection.GetConnection()

                conn.Open()

                Dim sql As String = "SELECT id_service, nom_service
                                 FROM service
                                 ORDER BY nom_service;"

                Dim dt As New DataTable()

                Using cmd As New NpgsqlCommand(sql, conn)

                    Dim da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)

                End Using

                cbServicemaroc.DataSource = dt
                cbServicemaroc.DisplayMember = "nom_service"
                cbServicemaroc.ValueMember = "id_service"
                cbServicemaroc.SelectedIndex = -1

            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement des services : " & ex.Message)
        End Try

    End Sub

    ' ================= CHARGER LE PROJET =================
    Private Sub ChargerProjet()
        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                Dim sql As String = "SELECT id_projet, code_analytique, nom_projet, 
                                       nombre_jours_prevu, statut, site, etablissement,
                                       responsable_id, nom_responsable_france, email_responsable_france,
                                       id_service
                                FROM projet
                                WHERE id_projet = @id"

                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", id)

                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then

                            txtCodeAnalytique.Text = reader("code_analytique").ToString()
                            txtNomProjet.Text = reader("nom_projet").ToString()
                            txtNombreJours.Text = reader("nombre_jours_prevu").ToString()

                            ' Site
                            Dim siteValue As String = If(reader("site") Is DBNull.Value, "", reader("site").ToString())
                            Dim siteIndex As Integer = cbSite.FindStringExact(siteValue)
                            cbSite.SelectedIndex = If(siteIndex >= 0, siteIndex, -1)

                            ' Établissement
                            Dim etabValue As String = If(reader("etablissement") Is DBNull.Value, "", reader("etablissement").ToString())
                            Dim etabIndex As Integer = cbEtablissement.FindStringExact(etabValue)
                            cbEtablissement.SelectedIndex = If(etabIndex >= 0, etabIndex, -1)

                            ' Statut
                            Dim statutValue As String = If(reader("statut") Is DBNull.Value, "", reader("statut").ToString())
                            Dim statutIndex As Integer = cbStatut.Items.IndexOf(statutValue)
                            cbStatut.SelectedIndex = If(statutIndex >= 0, statutIndex, 0)

                            ' Responsable
                            Dim idResp As Integer = If(reader("responsable_id") Is DBNull.Value, 0, Convert.ToInt32(reader("responsable_id")))
                            For i As Integer = 0 To cbResponsable.Items.Count - 1
                                If CType(cbResponsable.Items(i), ComboBoxItem).Tag = idResp Then
                                    cbResponsable.SelectedIndex = i
                                    Exit For
                                End If
                            Next

                            ' Responsable France
                            txtNomResponsableFrance.Text = If(reader("nom_responsable_france") Is DBNull.Value, "", reader("nom_responsable_france").ToString())
                            txtEmailResponsableFrance.Text = If(reader("email_responsable_france") Is DBNull.Value, "", reader("email_responsable_france").ToString())

                            ' ✅ SERVICE
                            If Not IsDBNull(reader("id_service")) Then
                                cbServicemaroc.SelectedValue = Convert.ToInt32(reader("id_service"))
                            End If

                        Else
                            MessageBox.Show("Projet introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Me.Close()
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement du projet : " & ex.Message)
        End Try
    End Sub
    ' ================= CHARGER RESPONSABLES =================
    Private Sub ChargerResponsables()
        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()
                Dim sql As String = "SELECT id_operateur, nom || ' ' || prenom AS nom_complet
                                     FROM operateur
                                     WHERE role<>'EMPLOYE'
                                     ORDER BY nom;"
                Using cmd As New NpgsqlCommand(sql, conn)
                    Using reader = cmd.ExecuteReader()
                        cbResponsable.Items.Clear()
                        While reader.Read()
                            Dim item As New ComboBoxItem
                            item.Text = reader("nom_complet").ToString()
                            item.Tag = reader("id_operateur")
                            cbResponsable.Items.Add(item)
                        End While
                    End Using
                End Using
            End Using
            If cbResponsable.Items.Count > 0 Then cbResponsable.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement des responsables : " & ex.Message)
        End Try
    End Sub

    ' ================= CHARGER SITES =================
    Private Sub ChargerSites()
        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()
                Dim sql As String = "SELECT nom_site FROM site ORDER BY nom_site;"
                Dim dt As New DataTable()
                Using cmd As New NpgsqlCommand(sql, conn)
                    Dim da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using

                cbSite.Items.Clear()
                For Each row As DataRow In dt.Rows
                    cbSite.Items.Add(row("nom_site").ToString())
                Next
                cbSite.SelectedIndex = -1
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur chargement sites : " & ex.Message)
        End Try
    End Sub

    ' ================= CHARGER ETABLISSEMENTS =================
    Private Sub ChargerEtablissements()
        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()
                Dim sql As String = "SELECT nom_etablissement FROM etablissement ORDER BY nom_etablissement;"
                Dim dt As New DataTable()
                Using cmd As New NpgsqlCommand(sql, conn)
                    Dim da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using

                cbEtablissement.Items.Clear()
                For Each row As DataRow In dt.Rows
                    cbEtablissement.Items.Add(row("nom_etablissement").ToString())
                Next
                cbEtablissement.SelectedIndex = -1
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur chargement établissements : " & ex.Message)
        End Try
    End Sub

    ' ================= VALIDATION ET ENREGISTREMENT =================
    Private Sub btnEnregistrer_Click(sender As Object, e As EventArgs) Handles btnEnregistrer.Click

        ' Vérification champs
        If String.IsNullOrWhiteSpace(txtCodeAnalytique.Text) OrElse
       String.IsNullOrWhiteSpace(txtNomProjet.Text) OrElse
       cbResponsable.SelectedIndex = -1 OrElse
       cbSite.SelectedIndex = -1 OrElse
       cbEtablissement.SelectedIndex = -1 OrElse
       cbServicemaroc.SelectedIndex = -1 Then

            MessageBox.Show("Veuillez remplir tous les champs obligatoires !")
            Exit Sub
        End If

        ' Regex
        Dim regexAlfaNum As New Regex("^.+$")
        Dim regexAlpha As New Regex("^[a-zA-ZÀ-ÿ]+([ '-][a-zA-ZÀ-ÿ]+)*$")
        Dim regexEmail As New Regex("^[^@\s]+@[^@\s]+\.[^@\s]+$")

        If Not regexAlfaNum.IsMatch(txtCodeAnalytique.Text) Then
            MessageBox.Show("Code Analytique invalide !")
            Exit Sub
        End If

        If Not regexAlfaNum.IsMatch(txtNomProjet.Text) Then
            MessageBox.Show("Nom du projet invalide !")
            Exit Sub
        End If

        If Not regexAlpha.IsMatch(txtNomResponsableFrance.Text) Then
            MessageBox.Show("Nom responsable France invalide !")
            Exit Sub
        End If

        If Not regexEmail.IsMatch(txtEmailResponsableFrance.Text) Then
            MessageBox.Show("Email invalide !")
            Exit Sub
        End If

        Dim nombreJours As Decimal
        If Not Decimal.TryParse(txtNombreJours.Text, nombreJours) Then
            MessageBox.Show("Nombre de jours invalide !")
            Exit Sub
        End If

        ' ================= UPDATE =================
        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                Dim sql As String = "UPDATE projet SET 
                code_analytique=@code_analytique,
                responsable_id=@responsable_id,
                nombre_jours_prevu=@nombre_jours_prevu,
                statut=@statut,
                site=@site,
                etablissement=@etablissement,
                nom_projet=@nom_projet,
                nom_responsable_france=@nom_responsable_france,
                email_responsable_france=@email_responsable_france,
                id_service=@id_service,
                date_fin_prevue = CURRENT_DATE + (@nombre_jours_prevu * INTERVAL '1 day')
            WHERE id_projet=@id"

                Using cmd As New NpgsqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@code_analytique", txtCodeAnalytique.Text.Trim())
                    cmd.Parameters.AddWithValue("@responsable_id", CType(cbResponsable.SelectedItem, ComboBoxItem).Tag)
                    cmd.Parameters.AddWithValue("@nombre_jours_prevu", nombreJours)
                    cmd.Parameters.AddWithValue("@statut", cbStatut.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@site", cbSite.Text.Trim())
                    cmd.Parameters.AddWithValue("@etablissement", cbEtablissement.Text.Trim())
                    cmd.Parameters.AddWithValue("@nom_projet", txtNomProjet.Text.Trim())
                    cmd.Parameters.AddWithValue("@nom_responsable_france", txtNomResponsableFrance.Text.Trim())
                    cmd.Parameters.AddWithValue("@email_responsable_france", txtEmailResponsableFrance.Text.Trim())

                    ' ✅ SERVICE
                    cmd.Parameters.AddWithValue("@id_service", CInt(cbServicemaroc.SelectedValue))

                    cmd.Parameters.AddWithValue("@id", id)

                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Projet modifié avec succès !")
                Me.Close()

            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur lors de la modification : " & ex.Message)
        End Try

    End Sub
    ' ================= ANNULER =================
    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click
        Me.Close()
    End Sub
End Class

' ================= CLASSE COMBOBOX ITEM =================
Public Class ComboBoxItem
    Public Property Text As String
    Public Property Tag As Object
    Public Overrides Function ToString() As String
        Return Text
    End Function
End Class