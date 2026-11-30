Imports Npgsql
Imports System.Data

Public Class FrmAffecterOperateurs

    ' ================= VARIABLES =================
    Private idProjet As Integer
    Private idOperateurConnecte As Integer
    Private overlay As FrmOverlay

    ' DataTables pour filtrage
    Private dtOperateursDisponibles As DataTable
    Private dtOperateursAffectes As DataTable

    ' ================= CONSTRUCTEUR =================
    Public Sub New(_idProjet As Integer, _idOperateur As Integer)
        InitializeComponent()
        idProjet = _idProjet
        idOperateurConnecte = _idOperateur
        ThemeManager.ApplyFormTheme(Me)
    End Sub

    ' ================= FERMETURE =================
    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        If overlay IsNot Nothing Then
            overlay.Close()
            overlay.Dispose()
        End If
        MyBase.OnFormClosed(e)
    End Sub

    ' ================= LOAD =================
    Private Sub FrmAffecterOperateurs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Overlay gris
            overlay = New FrmOverlay(idOperateurConnecte)
            overlay.Show()

            ' Mettre ce formulaire devant
            Me.TopMost = True

            ' Charger les données
            ChargerProjet()
            ChargerOperateursDisponibles()
            ChargerOperateursAffectes()
        Catch ex As Exception
            MessageBox.Show("Erreur au chargement du formulaire : " & ex.Message)
        End Try
    End Sub

    ' ================= INFO PROJET =================
    Private Sub ChargerProjet()
        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()
                Dim sql As String = "SELECT nom_projet FROM projet WHERE id_projet=@id"
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", idProjet)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing Then
                        lblProjet.Text = "Projet : " & result.ToString()
                    Else
                        lblProjet.Text = "Projet : (introuvable)"
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur chargement projet : " & ex.Message)
        End Try
    End Sub

    ' ================= OPERATEURS DISPONIBLES =================
    Private Sub ChargerOperateursDisponibles()
        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()
                Dim sql As String =
                "SELECT id_operateur, nom, prenom, nom || ' ' || prenom AS nom_complet " &
                "FROM operateur " &
                "WHERE statut='ACTIF' AND role<>'ADMIN' " &
                "AND id_operateur NOT IN (SELECT id_operateur FROM projet_operateur_autorise WHERE id_projet=@id) " &
                "ORDER BY nom"

                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", idProjet)
                    Dim dt As New DataTable()
                    Dim da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)

                    ' Convertir les colonnes en minuscules pour RowFilter insensible à la casse
                    dt.Columns.Add("nom_lower", GetType(String))
                    dt.Columns.Add("prenom_lower", GetType(String))
                    dt.Columns.Add("nom_complet_lower", GetType(String))
                    For Each row As DataRow In dt.Rows
                        row("nom_lower") = row("nom").ToString().ToLower()
                        row("prenom_lower") = row("prenom").ToString().ToLower()
                        row("nom_complet_lower") = row("nom_complet").ToString().ToLower()
                    Next

                    dtOperateursDisponibles = dt

                    dgvOperateurs.DataSource = dtOperateursDisponibles
                    dgvOperateurs.Columns("id_operateur").Visible = False
                    dgvOperateurs.Columns("nom").Visible = False
                    dgvOperateurs.Columns("prenom").Visible = False
                    dgvOperateurs.Columns("nom_lower").Visible = False
                    dgvOperateurs.Columns("prenom_lower").Visible = False
                    dgvOperateurs.Columns("nom_complet_lower").Visible = False
                    dgvOperateurs.Columns("nom_complet").HeaderText = "Opérateurs disponibles"
                    dgvOperateurs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                    dgvOperateurs.ReadOnly = True
                    dgvOperateurs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur chargement opérateurs disponibles : " & ex.Message)
        End Try
    End Sub


    ' ================= OPERATEURS AFFECTÉS =================
    Private Sub ChargerOperateursAffectes()
        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()
                Dim sql As String =
                "SELECT o.id_operateur, o.nom, o.prenom, o.nom || ' ' || o.prenom AS nom_complet " &
                "FROM projet_operateur_autorise p " &
                "JOIN operateur o ON o.id_operateur = p.id_operateur " &
                "WHERE p.id_projet=@id " &
                "ORDER BY o.nom"

                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", idProjet)
                    Dim dt As New DataTable()
                    Dim da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)

                    ' Colonnes minuscules pour filtrage insensible à la casse
                    dt.Columns.Add("nom_lower", GetType(String))
                    dt.Columns.Add("prenom_lower", GetType(String))
                    dt.Columns.Add("nom_complet_lower", GetType(String))
                    For Each row As DataRow In dt.Rows
                        row("nom_lower") = row("nom").ToString().ToLower()
                        row("prenom_lower") = row("prenom").ToString().ToLower()
                        row("nom_complet_lower") = row("nom_complet").ToString().ToLower()
                    Next

                    dtOperateursAffectes = dt

                    dgvAffectes.DataSource = dtOperateursAffectes
                    dgvAffectes.Columns("id_operateur").Visible = False
                    dgvAffectes.Columns("nom").Visible = False
                    dgvAffectes.Columns("prenom").Visible = False
                    dgvAffectes.Columns("nom_lower").Visible = False
                    dgvAffectes.Columns("prenom_lower").Visible = False
                    dgvAffectes.Columns("nom_complet_lower").Visible = False
                    dgvAffectes.Columns("nom_complet").HeaderText = "Opérateurs affectés"
                    dgvAffectes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                    dgvAffectes.ReadOnly = True
                    dgvAffectes.SelectionMode = DataGridViewSelectionMode.FullRowSelect
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur chargement opérateurs affectés : " & ex.Message)
        End Try
    End Sub

    ' ================= ENVOI MESSAGE AUTOMATIQUE =================
    Private Sub EnvoyerMessageAutomatique(destId As Integer, action As String)
        ' action = "ajouté" ou "retiré"
        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()
                Dim nomProjet As String = lblProjet.Text.Replace("Projet : ", "")
                Dim msg As String = $"Projet : '{nomProjet}' | Action : {action} | Date : {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}"

                Using cmd As New NpgsqlCommand("
                INSERT INTO message(type_message, contenu, id_expediteur, id_destinataire, date_message, statut)
                VALUES('PRIVE', @contenu, @exp, @dest, NOW(), 'NON_LU')
            ", conn)
                    cmd.Parameters.AddWithValue("@contenu", msg)
                    cmd.Parameters.AddWithValue("@exp", idOperateurConnecte)
                    cmd.Parameters.AddWithValue("@dest", destId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur envoi message automatique : " & ex.Message)
        End Try
    End Sub

    ' ================= AJOUTER OPERATEUR =================
    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        If dgvOperateurs.CurrentRow Is Nothing Then
            MessageBox.Show("Veuillez sélectionner un opérateur.")
            Exit Sub
        End If

        Dim idOp As Integer = CInt(dgvOperateurs.CurrentRow.Cells(0).Value)

        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()

                ' Vérifier si déjà affecté
                Dim checkSql As String = "SELECT COUNT(*) FROM projet_operateur_autorise WHERE id_projet=@p AND id_operateur=@o"
                Using cmdCheck As New NpgsqlCommand(checkSql, conn)
                    cmdCheck.Parameters.AddWithValue("@p", idProjet)
                    cmdCheck.Parameters.AddWithValue("@o", idOp)
                    Dim exists As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())
                    If exists > 0 Then
                        MessageBox.Show("Cet opérateur est déjà affecté à ce projet.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    End If
                End Using

                ' Ajouter
                Dim insertSql As String = "INSERT INTO projet_operateur_autorise (id_projet, id_operateur) VALUES (@p,@o)"
                Using cmdInsert As New NpgsqlCommand(insertSql, conn)
                    cmdInsert.Parameters.AddWithValue("@p", idProjet)
                    cmdInsert.Parameters.AddWithValue("@o", idOp)
                    cmdInsert.ExecuteNonQuery()
                End Using
            End Using

            ' **Envoyer message automatique**
            EnvoyerMessageAutomatique(idOp, "ajouté")

            MessageBox.Show("Opérateur ajouté avec succès !")
            ChargerOperateursDisponibles()
            ChargerOperateursAffectes()
        Catch ex As Exception
            MessageBox.Show("Erreur ajout opérateur : " & ex.Message)
        End Try
    End Sub

    ' ================= RETIRER OPERATEUR =================
    Private Sub btnRetirer_Click(sender As Object, e As EventArgs) Handles btnRetirer.Click
        If dgvAffectes.CurrentRow Is Nothing Then
            MessageBox.Show("Veuillez sélectionner un opérateur affecté.")
            Exit Sub
        End If

        Dim idOp As Integer = CInt(dgvAffectes.CurrentRow.Cells(0).Value)

        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()
                Dim sql As String = "DELETE FROM projet_operateur_autorise WHERE id_projet=@p AND id_operateur=@o"
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@p", idProjet)
                    cmd.Parameters.AddWithValue("@o", idOp)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' **Envoyer message automatique**
            EnvoyerMessageAutomatique(idOp, "retiré")

            MessageBox.Show("Opérateur retiré avec succès !")
            ChargerOperateursDisponibles()
            ChargerOperateursAffectes()
        Catch ex As Exception
            MessageBox.Show("Erreur retrait opérateur : " & ex.Message)
        End Try
    End Sub

    ' ================= FERMER =================
    Private Sub btnFermer_Click(sender As Object, e As EventArgs) Handles btnFermer.Click
        Me.Close()
    End Sub

    ' ================= FILTRE =================
    Private Sub AppliquerFiltre()
        Dim filtre As String = txtFiltre.Text.Trim().ToLower().Replace("'", "''")

        If String.IsNullOrEmpty(filtre) Then
            dgvOperateurs.DataSource = dtOperateursDisponibles
            dgvAffectes.DataSource = dtOperateursAffectes
            Return
        End If

        ' Filtrer opérateurs disponibles
        If dtOperateursDisponibles IsNot Nothing Then
            Dim dv As New DataView(dtOperateursDisponibles)
            dv.RowFilter = $"nom_lower LIKE '*{filtre}*' OR prenom_lower LIKE '*{filtre}*' OR nom_complet_lower LIKE '*{filtre}*'"
            dgvOperateurs.DataSource = dv
        End If

        ' Filtrer opérateurs affectés
        If dtOperateursAffectes IsNot Nothing Then
            Dim dv2 As New DataView(dtOperateursAffectes)
            dv2.RowFilter = $"nom_lower LIKE '*{filtre}*' OR prenom_lower LIKE '*{filtre}*' OR nom_complet_lower LIKE '*{filtre}*'"
            dgvAffectes.DataSource = dv2
        End If
    End Sub



    Private Sub txtFiltre_TextChanged(sender As Object, e As EventArgs) Handles txtFiltre.TextChanged

    End Sub

    Private Sub btnFiltrer_Click(sender As Object, e As EventArgs) Handles btnFiltrer.Click
        AppliquerFiltre()
    End Sub

End Class
