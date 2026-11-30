Imports Npgsql
Imports System.Data

Public Class FrmAjouterProjet

    Private id_Operateur As Integer ' Utilisateur connecté
    Private overlay As FrmOverlay

    ' ===== CONSTRUCTEUR =====
    Public Sub New(idOperateur As Integer)
        InitializeComponent()
        Me.id_Operateur = idOperateur
        ThemeManager.ApplyFormTheme(Me)
    End Sub


    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)

        If overlay IsNot Nothing Then
            overlay.Close()
            overlay.Dispose()
        End If

        MyBase.OnFormClosed(e)

    End Sub


    ' ================= LOAD =================
    Private Sub FrmAjouterProjet_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        '===== Overlay gris =====
        overlay = New FrmOverlay(id_Operateur)
        overlay.Show()

        ' Mettre ce formulaire devant
        Me.TopMost = True

        ' Initialisation ComboBox Statut
        cbStatut.Items.Clear()
        cbStatut.Items.AddRange({"En cours", "Terminé", "Suspendu"})
        cbStatut.SelectedIndex = 0

        ' Charger la liste des responsables actifs
        ChargerResponsables()
        ChargerEtablissements()
        ChargerSites()
        ChargerServices()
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

                Dim dt As New DataTable()

                Using cmd As New NpgsqlCommand(sql, conn)

                    Dim da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)

                End Using

                cbResponsable.DataSource = dt
                cbResponsable.DisplayMember = "nom_complet"
                cbResponsable.ValueMember = "id_operateur"
                cbResponsable.SelectedIndex = -1

            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement des responsables : " & ex.Message)
        End Try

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

    ' ================= AJOUTER PROJET =================
    Private Sub btnEnregistrer_Click(sender As Object, e As EventArgs) Handles btnEnregistrer.Click

        ' ================= VALIDATION =================

        If String.IsNullOrWhiteSpace(txtCodeAnalytique.Text) OrElse
       String.IsNullOrWhiteSpace(txtNomProjet.Text) OrElse
       cbResponsable.SelectedIndex = -1 OrElse
       cbServicemaroc.SelectedIndex = -1 Then

            MessageBox.Show("Veuillez remplir tous les champs obligatoires !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub

        End If

        ' Regex
        Dim regexAlfaNum As New System.Text.RegularExpressions.Regex("^.+$")
        Dim regexAlpha As New System.Text.RegularExpressions.Regex("^[a-zA-ZÀ-ÿ]+([ '-][a-zA-ZÀ-ÿ]+)*$")
        Dim regexEmail As New System.Text.RegularExpressions.Regex("^[^@\s]+@[^@\s]+\.[^@\s]+$")

        If Not regexAlfaNum.IsMatch(txtCodeAnalytique.Text) Then
            MessageBox.Show("Code Analytique doit être alphanumérique !")
            Exit Sub
        End If

        If cbEtablissement.SelectedIndex = -1 Then
            MessageBox.Show("Veuillez sélectionner un établissement !")
            Exit Sub
        End If

        If Not regexAlfaNum.IsMatch(txtNomProjet.Text) Then
            MessageBox.Show("Nom du projet doit être alphanumérique !")
            Exit Sub
        End If

        If cbSite.SelectedIndex = -1 Then
            MessageBox.Show("Veuillez sélectionner un site !")
            Exit Sub
        End If

        If Not regexAlpha.IsMatch(txtNomResponsableFrance.Text) Then
            MessageBox.Show("Nom du responsable France doit contenir uniquement des lettres !")
            Exit Sub
        End If

        If Not regexEmail.IsMatch(txtEmailResponsableFrance.Text) Then
            MessageBox.Show("Email du responsable France invalide !")
            Exit Sub
        End If

        If cbServicemaroc.SelectedIndex = -1 Then
            MessageBox.Show("Veuillez sélectionner un service !")
            Exit Sub
        End If

        ' Vérifier les nombres
        Dim nombreJours As Decimal

        If Not Decimal.TryParse(txtNombreJours.Text, nombreJours) Then
            MessageBox.Show("Nombre de jours prévu doit être numérique !")
            Exit Sub
        End If

        ' ================= INSERTION =================

        Try

            Using conn As NpgsqlConnection = DbConnection.GetConnection()

                conn.Open()

                Dim sql As String = "INSERT INTO projet
            (code_analytique, responsable_id, nombre_jours_prevu, statut,
             site, etablissement, nom_projet,
             nom_responsable_france, email_responsable_france,
             id_service,
             date_creation, date_fin_prevue)
            VALUES
            (@code_analytique, @responsable_id, @nombre_jours_prevu, @statut,
             @site, @etablissement, @nom_projet,
             @nom_responsable_france, @email_responsable_france,
             @id_service,
             CURRENT_DATE,
             CURRENT_DATE + (@nombre_jours_prevu * INTERVAL '1 day'))
            RETURNING id_projet;"

                Dim idProjet As Integer

                Using cmd As New NpgsqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@code_analytique", txtCodeAnalytique.Text.Trim())
                    cmd.Parameters.AddWithValue("@responsable_id", CInt(cbResponsable.SelectedValue))
                    cmd.Parameters.AddWithValue("@nombre_jours_prevu", nombreJours)
                    cmd.Parameters.AddWithValue("@statut", cbStatut.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@site", cbSite.Text.Trim())
                    cmd.Parameters.AddWithValue("@etablissement", cbEtablissement.Text.Trim())
                    cmd.Parameters.AddWithValue("@nom_projet", txtNomProjet.Text.Trim())
                    cmd.Parameters.AddWithValue("@nom_responsable_france", txtNomResponsableFrance.Text.Trim())
                    cmd.Parameters.AddWithValue("@email_responsable_france", txtEmailResponsableFrance.Text.Trim())

                    ' ✅ AJOUT SERVICE
                    cmd.Parameters.AddWithValue("@id_service", CInt(cbServicemaroc.SelectedValue))

                    idProjet = Convert.ToInt32(cmd.ExecuteScalar())

                End Using

                MessageBox.Show("Projet ajouté avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ViderChamps()

            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur lors de l'ajout du projet : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    ' ================= VIDER LES CHAMPS =================
    Private Sub ViderChamps()

        txtCodeAnalytique.Clear()
        txtNombreJours.Clear()
        cbEtablissement.SelectedIndex = -1
        cbSite.SelectedIndex = -1
        txtNomProjet.Clear()

        txtNomResponsableFrance.Clear()
        txtEmailResponsableFrance.Clear()

        cbResponsable.SelectedIndex = -1
        cbStatut.SelectedIndex = 0

    End Sub


    ' ================= FERMER =================
    Private Sub btnClose1_Click(sender As Object, e As EventArgs)

        Close()

    End Sub


    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)

        Dim f As New FrmGestionProjetAdmin(id_Operateur)
        f.Show()
        Close()

    End Sub


    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click

        Me.Close()

    End Sub
    Private Sub ChargerEtablissements()

        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                Dim sql As String = "SELECT id_etablissement, nom_etablissement 
                                FROM etablissement 
                                ORDER BY nom_etablissement;"

                Dim dt As New DataTable()

                Using cmd As New NpgsqlCommand(sql, conn)
                    Dim da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using

                cbEtablissement.DataSource = dt
                cbEtablissement.DisplayMember = "nom_etablissement"
                cbEtablissement.ValueMember = "id_etablissement"
                cbEtablissement.SelectedIndex = -1

            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur chargement établissements : " & ex.Message)
        End Try

    End Sub
    Private Sub ChargerSites()

        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                Dim sql As String = "SELECT id_site, nom_site 
                                FROM site 
                                ORDER BY nom_site;"

                Dim dt As New DataTable()

                Using cmd As New NpgsqlCommand(sql, conn)
                    Dim da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using

                cbSite.DataSource = dt
                cbSite.DisplayMember = "nom_site"
                cbSite.ValueMember = "id_site"
                cbSite.SelectedIndex = -1

            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur chargement sites : " & ex.Message)
        End Try

    End Sub


End Class