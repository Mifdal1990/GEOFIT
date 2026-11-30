Imports Npgsql
Imports System.Data
Imports System.Drawing

Public Class FrmSuivieActivite
    Inherits BaseFormModern
    ' ================= VARIABLES =================
    Private idOperateur As Integer
    Private idTempsSelectionne As Integer = -1
    Private isLoading As Boolean = False
    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button


    ' ================= CONSTRUCTEUR =================
    Public Sub New(idOperateur As Integer)
        Me.idOperateur = idOperateur
        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(idOperateur)

        ' Appliquer header dynamiquement
        SetHeader("Suivie de Temps d'Activité", nomComplet)

        InitializeComponent()
        ThemeManager.ApplyFormTheme(Me)

    End Sub

    ' ================= LOAD =================
    Private Sub FrmSuivieActivite_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AppliquerThemeDgvTemps()

        Dim role As String = GetRoleOperateur().ToUpper()
        Dim sqlProjet As String
        Dim paramName As String = "@id"
        Dim paramValue As Object = idOperateur

        If role = "EMPLOYE_N1" OrElse role = "EMPLOYE_N2" Then
            ' Affiche seulement les projets dont il est responsable
            sqlProjet = "SELECT id_projet, nom_projet 
                     FROM projet 
                     WHERE responsable_id=@id 
                     ORDER BY nom_projet"
        Else
            ' Comportement normal pour les autres rôles
            sqlProjet = "SELECT DISTINCT p.id_projet, p.nom_projet 
                     FROM projet p 
                     INNER JOIN projet_operateur_autorise poa ON p.id_projet = poa.id_projet 
                     WHERE poa.id_operateur = @id 
                     ORDER BY p.nom_projet"
        End If

        ChargerCombo("projet", cbProjet, sqlProjet, paramName, paramValue)
        ChargerDgvTemps()
        CalculerTotalHeures()

        CreerOverlayAide()  ' Toujours créer l'overlay avant le bouton
        CreerBoutonAide()   ' Ensuite créer le bouton Aide

    End Sub

    Private Sub CreerOverlayAide()
        ' Panel principal semi-transparent (Dark Mode)
        panelOverlay = New Panel With {
     .Dock = DockStyle.Fill,
     .BackColor = Color.FromArgb(180, 30, 30, 30), ' noir semi-transparent foncé
     .Visible = False
 }

        ' Ajouter le panel à la form avant de centrer le contenu
        Me.Controls.Add(panelOverlay)
        panelOverlay.BringToFront()

        ' Dimensions du contenu
        Dim largeurRtb As Integer = 550
        Dim hauteurRtb As Integer = 300
        Dim hauteurBtn As Integer = 35
        Dim espacement As Integer = 10

        ' Calcul position centrée
        Dim posX As Integer = 600
        Dim posY As Integer = (panelOverlay.ClientSize.Height - (hauteurRtb + espacement + hauteurBtn)) \ 2

        ' RichTextBox pour texte d’aide (Dark Mode)
        rtbAide = New RichTextBox With {
     .Width = largeurRtb,
     .Height = hauteurRtb,
     .Font = New Font("Segoe UI", 12),
     .ReadOnly = True,
     .BackColor = Color.FromArgb(45, 45, 48), ' gris foncé
     .ForeColor = Color.White,
     .BorderStyle = BorderStyle.FixedSingle,
     .Location = New Point(posX, 300)
 }

        rtbAide.Text =
     "GUIDE D’UTILISATION DU FORMULAIRE DE SUIVI D'ACTIVITÉ" & vbCrLf & vbCrLf &
"1. Sélectionnez le projet, le lot, le sous-lot et l’activité." & vbCrLf &
"2. Identifiez la date de début et la date de fin." & vbCrLf &
"3. Cliquez sur le bouton 'Filtrer' pour lancer la recherche." & vbCrLf &
"4. Visualisez les résultats du filtre dans le tableau." & vbCrLf &
"5. Consultez la somme des heures travaillées pour les activités." & vbCrLf &
"   - Cliquez sur le bouton 'Actualiser' pour revenir à l’état initial." & vbCrLf & vbCrLf &
"⚠️ Suivez l’ordre des étapes pour une utilisation correcte."

        ' Bouton fermer (Dark Mode)
        btnFermerOverlay = New Button With {
     .Text = "Fermer",
     .Width = 120,
     .Height = hauteurBtn,
     .BackColor = Color.FromArgb(70, 70, 70),
     .ForeColor = Color.White,
     .FlatStyle = FlatStyle.Flat,
     .Location = New Point(posX + (largeurRtb - 120) \ 2, 700)
 }
        btnFermerOverlay.FlatAppearance.BorderColor = Color.Gray
        AddHandler btnFermerOverlay.Click, Sub(s, e) panelOverlay.Visible = False

        ' Ajouter les contrôles au panel
        panelOverlay.Controls.Add(rtbAide)
        panelOverlay.Controls.Add(btnFermerOverlay)
    End Sub

    Private Sub BtnAide_Click(sender As Object, e As EventArgs)
        panelOverlay.Visible = True
        panelOverlay.BringToFront()
    End Sub
    Private Sub CreerBoutonAide()
        btnAide = New Button With {
      .Text = "?",
      .Width = 40,
      .Height = 30,
      .BackColor = Color.FromArgb(0, 122, 204),
      .ForeColor = Color.White,                ' texte blanc
      .FlatStyle = FlatStyle.Flat,
      .Location = New Point(5, 70) ' Position à gauche
  }
        btnAide.FlatAppearance.BorderColor = Color.Gray

        AddHandler btnAide.Click, Sub(s, e)
                                      panelOverlay.Visible = True
                                      panelOverlay.BringToFront()
                                  End Sub

        Me.Controls.Add(btnAide)
        btnAide.BringToFront()
    End Sub

    ' ================= THEME DGV =================
    Private Sub AppliquerThemeDgvTemps()
        With dgvTemps
            .ScrollBars = ScrollBars.Both
            .EnableHeadersVisualStyles = False
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 16, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader
            .ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False
            .ColumnHeadersHeight = 40
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing

            .DefaultCellStyle.Font = New Font("Segoe UI", 10)
            .DefaultCellStyle.BackColor = Color.White
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 70, 73)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250)
            .RowTemplate.Height = 34
            .RowHeadersVisible = False
            .GridColor = Color.LightGray

            ' 🔥 CORRECTION ICI
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = True   ' ✅ IMPORTANT (au lieu de False)

            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False
        End With
    End Sub

    ' ================= CHARGEMENT COMBO =================
    Private Sub ChargerCombo(type As String, cb As ComboBox, sql As String, paramName As String, paramValue As Object)
        Using conn = DbConnection.GetConnection()
            conn.Open()
            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue(paramName, paramValue)
                Dim dt As New DataTable
                Using da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
                cb.DataSource = dt
                cb.DisplayMember = If(type = "activite", "nom", If(type = "projet", "nom_projet", "nom"))
                cb.ValueMember = If(type = "activite", "id_activite",
                                    If(type = "projet", "id_projet",
                                    If(type = "lot", "id_lot", "id_sous_lot")))
                cb.SelectedIndex = -1
            End Using
        End Using
    End Sub

    ' ================= COMBOS EN CASCADE =================
    Private Sub cbProjet_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbProjet.SelectedIndexChanged
        If isLoading OrElse cbProjet.SelectedValue Is Nothing OrElse TypeOf cbProjet.SelectedValue Is DataRowView Then Exit Sub
        ChargerCombo("lot", cbLot, "SELECT id_lot, nom FROM lot WHERE id_projet=@id", "@id", cbProjet.SelectedValue)
    End Sub

    Private Sub cbLot_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbLot.SelectedIndexChanged
        If isLoading OrElse cbLot.SelectedValue Is Nothing OrElse TypeOf cbLot.SelectedValue Is DataRowView Then Exit Sub
        ChargerCombo("souslot", cbSousLot, "SELECT id_sous_lot, nom FROM souslot WHERE id_lot=@id", "@id", cbLot.SelectedValue)
    End Sub

    Private Sub cbSousLot_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbSousLot.SelectedIndexChanged
        If isLoading OrElse cbSousLot.SelectedValue Is Nothing OrElse TypeOf cbSousLot.SelectedValue Is DataRowView Then Exit Sub
        ChargerCombo("activite", cbActivite, "SELECT id_activite, nom FROM activite WHERE id_sous_lot=@id", "@id", cbSousLot.SelectedValue)
    End Sub

    ' ================= REGLES HEURES =================
    Private Function LimiteHeuresDuJour(d As Date) As Decimal
        Return If(d.DayOfWeek = DayOfWeek.Friday, 8.6667D, 8.8333D)
    End Function

    Private Function GetTotalHeuresJour(conn As NpgsqlConnection, idOp As Integer, d As Date, Optional idExclu As Integer = -1) As Decimal
        Dim sql = "SELECT COALESCE(SUM(heures_travaillees),0) FROM temps_saisie WHERE id_operateur=@op AND date_saisie=@date"
        If idExclu <> -1 Then sql &= " AND id_temps<>@id"
        Using cmd As New NpgsqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@op", idOp)
            cmd.Parameters.AddWithValue("@date", d)
            If idExclu <> -1 Then cmd.Parameters.AddWithValue("@id", idExclu)
            Return Convert.ToDecimal(cmd.ExecuteScalar())
        End Using
    End Function


    ' ================= DGV =================
    Private Sub ChargerDgvTemps()

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim role As String = GetRoleOperateur()

            Dim sql As String =
        "SELECT 
            t.id_temps,
            p.id_projet,
            l.id_lot,
            sl.id_sous_lot,
            a.id_activite,
            p.nom_projet AS Projets,
            l.nom AS Lots,
            sl.nom AS Sous_lots,
            a.nom AS Activite,
            COALESCE(t.heures_travaillees,0) AS Heures,
            t.quantite_realisee,
            t.valide,
            t.date_saisie
         FROM temps_saisie t
         JOIN activite a ON t.id_activite = a.id_activite
         JOIN souslot sl ON a.id_sous_lot = sl.id_sous_lot
         JOIN lot l ON sl.id_lot = l.id_lot
         JOIN projet p ON l.id_projet = p.id_projet
         WHERE t.valide = FALSE
           AND t.id_operateur = @idOp"

            ' 🔹 Filtrer selon le rôle
            If role = "EMPLOYE_N1" OrElse role = "EMPLOYE_N2" Then
                sql &= " AND p.responsable_id = @idOp"
            End If

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@idOp", idOperateur)

                Dim dt As New DataTable
                Using da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using

                dgvTemps.DataSource = dt
            End Using

            ' 🔹 Masquer colonnes techniques
            For Each c In {"id_temps", "id_projet", "id_lot", "id_sous_lot", "id_activite", "valide"}
                If dgvTemps.Columns.Contains(c) Then
                    dgvTemps.Columns(c).Visible = False
                End If
            Next

            ' 🔹 Mode remplissage automatique
            dgvTemps.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            ' 🔹 Agrandir colonne Projet
            If dgvTemps.Columns.Contains("Projets") Then
                dgvTemps.Columns("Projets").FillWeight = 200
                dgvTemps.Columns("Projets").DefaultCellStyle.WrapMode = DataGridViewTriState.True
            End If

            ' 🔹 Agrandir un peu Activité
            If dgvTemps.Columns.Contains("Activite") Then
                dgvTemps.Columns("Activite").FillWeight = 150
            End If

            ' 🔹 Format date
            If dgvTemps.Columns.Contains("date_saisie") Then
                dgvTemps.Columns("date_saisie").DefaultCellStyle.Format = "dd/MM/yyyy"
            End If

            ' 🔹 Ajuster hauteur automatique si texte long
            dgvTemps.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

            ' 🔹 Couleur des lignes
            For Each r As DataGridViewRow In dgvTemps.Rows
                r.DefaultCellStyle.BackColor = Color.LightSalmon
            Next

        End Using

    End Sub



    Private Sub CalculerTotalHeures()
        Dim total As Decimal = 0D

        ' Somme des heures travaillées
        For Each r As DataGridViewRow In dgvTemps.Rows
            If r.Cells("heures").Value IsNot DBNull.Value Then
                total += Convert.ToDecimal(r.Cells("heures").Value)
            End If
        Next

        ' Conversion en heures et minutes
        Dim heures As Integer = Math.Floor(total)
        Dim minutes As Integer = Math.Round((total - heures) * 60)

        ' Ajuster si minutes = 60
        If minutes = 60 Then
            heures += 1
            minutes = 0
        End If

        lblTotalHeures.Text = $"Total heures : {heures}h {minutes}min"
    End Sub

    ' ================= ACTUALISER =================
    Private Sub ResetFiltres()
        isLoading = True

        ' Reset ComboBox
        cbProjet.DataSource = Nothing
        cbLot.DataSource = Nothing
        cbSousLot.DataSource = Nothing
        cbActivite.DataSource = Nothing

        cbProjet.SelectedIndex = -1
        cbLot.SelectedIndex = -1
        cbSousLot.SelectedIndex = -1
        cbActivite.SelectedIndex = -1

        ' Recharger uniquement le combo Projet
        Dim role As String = GetRoleOperateur()

        If role = "EMPLOYE_N1" OrElse role = "EMPLOYE_N2" Then

            ChargerCombo("projet", cbProjet,
        "SELECT id_projet, nom_projet
         FROM projet
         WHERE responsable_id = @id
         ORDER BY nom_projet",
        "@id", idOperateur)

        Else

            ChargerCombo("projet", cbProjet,
        "SELECT DISTINCT p.id_projet, p.nom_projet 
         FROM projet p 
         INNER JOIN projet_operateur_autorise poa ON p.id_projet = poa.id_projet 
         WHERE poa.id_operateur = @id 
         ORDER BY p.nom_projet",
        "@id", idOperateur)

        End If


        ' Reset DateTimePicker (si présents)
        dtpDebut.Value = Date.Today
        dtpFin.Value = Date.Today

        ' Reset sélection
        idTempsSelectionne = -1

        isLoading = False
    End Sub

    Private Sub btnActualiser_Click(sender As Object, e As EventArgs) Handles btnActualiser.Click
        ResetFiltres()
        ' Simplement recharger le DGV sans filtre
        ChargerDgvTemps()
        CalculerTotalHeures()

    End Sub

    ' ================= FILTRER =================
    Private Sub btnFiltrer_Click(sender As Object, e As EventArgs) Handles btnFiltrer.Click
        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String =
            "SELECT 
                t.id_temps,
                p.id_projet,
                l.id_lot,
                sl.id_sous_lot,
                a.id_activite,
                p.nom_projet,
                l.nom  AS Lot,
                sl.nom  AS Sous_Lot,
                a.nom AS activite,
                COALESCE(t.heures_travaillees,0) AS heures,
                t.quantite_realisee,
                t.valide,
                t.date_saisie,
                t.id_operateur
             FROM temps_saisie t
             JOIN activite a ON t.id_activite=a.id_activite
             JOIN souslot sl ON a.id_sous_lot=sl.id_sous_lot
             JOIN lot l ON sl.id_lot=l.id_lot
             JOIN projet p ON l.id_projet=p.id_projet
             WHERE t.valide=FALSE"

            Dim role As String = GetRoleOperateur() ' fonction existante qui retourne le rôle connecté
            Dim cmd As New NpgsqlCommand()
            cmd.Connection = conn

            ' ===== Filtrage selon rôle =====


            If role = "EMPLOYE_N1" OrElse role = "EMPLOYE_N2" Then
                ' N1/N2 voit uniquement leurs propres activités enregistrées
                sql &= " AND t.id_operateur=@idOp"
                cmd.Parameters.AddWithValue("@idOp", idOperateur)
            Else
                ' Utilisateur normal : ne voit que ses propres temps
                sql &= " AND t.id_operateur=@idOp"
                cmd.Parameters.AddWithValue("@idOp", idOperateur)
            End If


            ' ===== Filtre dates =====
            sql &= " AND t.date_saisie >= @dateDebut AND t.date_saisie <= @dateFin"
            cmd.Parameters.AddWithValue("@dateDebut", dtpDebut.Value.Date)
            cmd.Parameters.AddWithValue("@dateFin", dtpFin.Value.Date.AddDays(1).AddSeconds(-1))

            ' ===== Autres filtres =====
            If cbProjet.SelectedValue IsNot Nothing AndAlso Not TypeOf cbProjet.SelectedValue Is DataRowView Then
                sql &= " AND p.id_projet=@projet"
                cmd.Parameters.AddWithValue("@projet", cbProjet.SelectedValue)
            End If

            If cbLot.SelectedValue IsNot Nothing AndAlso Not TypeOf cbLot.SelectedValue Is DataRowView Then
                sql &= " AND l.id_lot=@lot"
                cmd.Parameters.AddWithValue("@lot", cbLot.SelectedValue)
            End If

            If cbSousLot.SelectedValue IsNot Nothing AndAlso Not TypeOf cbSousLot.SelectedValue Is DataRowView Then
                sql &= " AND sl.id_sous_lot=@souslot"
                cmd.Parameters.AddWithValue("@souslot", cbSousLot.SelectedValue)
            End If

            If cbActivite.SelectedValue IsNot Nothing AndAlso Not TypeOf cbActivite.SelectedValue Is DataRowView Then
                sql &= " AND a.id_activite=@activite"
                cmd.Parameters.AddWithValue("@activite", cbActivite.SelectedValue)
            End If

            cmd.CommandText = sql

            ' ===== Charger DGV =====
            Dim dt As New DataTable
            Using da As New NpgsqlDataAdapter(cmd)
                da.Fill(dt)
            End Using

            dgvTemps.DataSource = dt

            ' ===== Masquer colonnes inutiles =====
            For Each c In {"id_temps", "id_projet", "id_lot", "id_sous_lot", "id_activite", "valide", "id_operateur"}
                If dgvTemps.Columns.Contains(c) Then dgvTemps.Columns(c).Visible = False
            Next

            dgvTemps.AutoResizeColumns()

            ' ===== Style lignes =====
            For Each r As DataGridViewRow In dgvTemps.Rows
                r.DefaultCellStyle.BackColor = Color.LightSalmon
            Next

            ' ===== Calcul total heures =====
            CalculerTotalHeures()

        End Using
    End Sub


    Private Function GetRoleOperateur() As String

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Using cmd As New NpgsqlCommand(
            "SELECT role FROM operateur WHERE id_operateur=@id", conn)

                cmd.Parameters.AddWithValue("@id", idOperateur)

                Dim result = cmd.ExecuteScalar()

                If result IsNot Nothing Then
                    Return result.ToString().ToUpper()
                End If

            End Using
        End Using

        Return ""

    End Function

    Private Sub dgvTemps_SelectionChanged(sender As Object, e As EventArgs) Handles dgvTemps.SelectionChanged
        If dgvTemps.CurrentRow IsNot Nothing Then
            If dgvTemps.CurrentRow.Cells("id_temps").Value IsNot DBNull.Value Then
                idTempsSelectionne = Convert.ToInt32(dgvTemps.CurrentRow.Cells("id_temps").Value)
            Else
                idTempsSelectionne = -1
            End If
        Else
            idTempsSelectionne = -1
        End If
    End Sub
    Private Sub btnSupprimer_Click(sender As Object, e As EventArgs) Handles btnSupprimer.Click

        If dgvTemps.SelectedRows.Count = 0 Then
            MessageBox.Show("Veuillez sélectionner au moins une ligne.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If MessageBox.Show("Supprimer les lignes sélectionnées ?", "Confirmation", MessageBoxButtons.YesNo) = DialogResult.No Then Exit Sub

        Using conn = DbConnection.GetConnection()
            conn.Open()

            For Each row As DataGridViewRow In dgvTemps.SelectedRows

                If row.Cells("id_temps").Value IsNot DBNull.Value Then

                    Dim id As Integer = Convert.ToInt32(row.Cells("id_temps").Value)

                    Using cmd As New NpgsqlCommand("DELETE FROM temps_saisie WHERE id_temps=@id", conn)
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using

                End If

            Next

        End Using

        ' Refresh
        idTempsSelectionne = -1
        btnFiltrer.PerformClick()


    End Sub

End Class
