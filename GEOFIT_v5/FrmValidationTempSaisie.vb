Imports Npgsql
Imports System.Data
Imports System.Drawing

Public Class FrmValidationTempSaisie
    Inherits BaseFormModern

    Private id_Operateur As Integer

    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button
    Private lblTotalAbsence As Label
    Private lblQuantiteParHeure As Label

    Public Sub New(idOperateur As Integer)
        MyBase.New()
        Me.id_Operateur = idOperateur
        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(id_Operateur)

        ' Appliquer header dynamiquement  
        SetHeader("Validation des activités", nomComplet)

        InitializeComponent()
        ThemeManager.ApplyFormTheme(Me)
    End Sub
    Private Sub CreerLabelQuantiteParHeure()

        If lblTotalHeures Is Nothing Then Exit Sub

        If lblQuantiteParHeure Is Nothing Then
            lblQuantiteParHeure = New Label()
            Me.Controls.Add(lblQuantiteParHeure)
        End If


        lblQuantiteParHeure.AutoSize = True
        lblQuantiteParHeure.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblQuantiteParHeure.ForeColor = Color.Gold

        ' Position à côté du total absence
        lblQuantiteParHeure.Location = New Point(lblTotalAbsence.Right + 80, lblTotalHeures.Top)

        lblQuantiteParHeure.Text = "Qte/Heure : 0"

    End Sub
    Private Sub AfficherQuantiteParHeure()

        If lblQuantiteParHeure Is Nothing Then Exit Sub

        Dim totalHeures As Decimal = 0
        Dim totalQuantite As Decimal = 0

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String =
"SELECT 
    COALESCE(SUM(t.heures_travaillees),0),
    COALESCE(SUM(t.quantite_realisee),0)
FROM temps_saisie t
JOIN operateur o ON t.id_operateur = o.id_operateur
JOIN activite a ON t.id_activite = a.id_activite
JOIN souslot sl ON a.id_sous_lot = sl.id_sous_lot
JOIN lot l ON sl.id_lot = l.id_lot
JOIN projet p ON l.id_projet = p.id_projet
JOIN service s ON p.id_service = s.id_service
WHERE t.date_saisie BETWEEN @debut AND @fin"

            Dim cmd As New NpgsqlCommand()
            cmd.Connection = conn

            cmd.Parameters.AddWithValue("@debut", dtpDebut.Value.Date)
            cmd.Parameters.AddWithValue("@fin", dtpFin.Value.Date)

            ' ===== FILTRES =====
            If GetComboBoxValue(cbServicemaroc) <> -1 Then
                sql &= " AND p.id_service=@service"
                cmd.Parameters.AddWithValue("@service", GetComboBoxValue(cbServicemaroc))
            End If

            If GetComboBoxValue(cbProjet) <> -1 Then
                sql &= " AND p.id_projet=@projet"
                cmd.Parameters.AddWithValue("@projet", GetComboBoxValue(cbProjet))
            End If

            If GetComboBoxValue(cbLot) <> -1 Then
                sql &= " AND l.id_lot=@lot"
                cmd.Parameters.AddWithValue("@lot", GetComboBoxValue(cbLot))
            End If

            If GetComboBoxValue(cbSousLot) <> -1 Then
                sql &= " AND sl.id_sous_lot=@souslot"
                cmd.Parameters.AddWithValue("@souslot", GetComboBoxValue(cbSousLot))
            End If

            If GetComboBoxValue(cbActivite) <> -1 Then
                sql &= " AND a.id_activite=@activite"
                cmd.Parameters.AddWithValue("@activite", GetComboBoxValue(cbActivite))
            End If

            If GetComboBoxValue(cbOperateur) <> -1 Then
                sql &= " AND t.id_operateur=@operateur"
                cmd.Parameters.AddWithValue("@operateur", GetComboBoxValue(cbOperateur))
            End If
            Dim statut As Integer = GetStatutValue()

            If statut <> -1 Then
                sql &= " AND t.valide = @statut"
                cmd.Parameters.AddWithValue("@statut", statut = 1)
            End If

            cmd.CommandText = sql

            Using reader = cmd.ExecuteReader()
                If reader.Read() Then
                    totalHeures = Convert.ToDecimal(reader(0))
                    totalQuantite = Convert.ToDecimal(reader(1))
                End If
            End Using
        End Using

        Dim rendement As Decimal = 0
        If totalHeures > 0 Then
            rendement = totalQuantite / totalHeures
        End If

        lblQuantiteParHeure.Text = "Qte/Heure : " & rendement.ToString("0.##")

    End Sub

    ' ================= LOAD =================
    Private Sub FrmValidationAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' ================= INIT FILTRES =================
        InitialiserFiltres()

        ' ================= CHARGEMENT DATA =================
        ChargerDgvTemps()

        ' ================= CONFIG GRID =================
        dgvTemps.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTemps.MultiSelect = True
        dgvTemps.ReadOnly = False
        dgvTemps.AllowUserToAddRows = False

        For Each col As DataGridViewColumn In dgvTemps.Columns
            If col.Name <> "heures_travaillees" AndAlso col.Name <> "quantite_realisee" Then
                col.ReadOnly = True
            Else
                col.ReadOnly = False
            End If
        Next
        If lblTotalHeures Is Nothing Then
            MessageBox.Show("lblTotalHeures n'est pas initialisé")
            Exit Sub
        End If
        ' ================= UI =================
        CreerLegendeCouleurs()
        CreerOverlayAide()
        CreerBoutonAide()
        ChargerServices()

        ' ================= TOTALS =================
        AfficherTotalHeures()

        CreerLabelTotalAbsence()
        AfficherTotalAbsence()
        CreerLabelQuantiteParHeure()
        AfficherQuantiteParHeure()

    End Sub
    Private Function GetStatutValue() As Integer
        If cbStatut.SelectedItem Is Nothing Then Return -1

        Select Case cbStatut.SelectedItem.ToString()
            Case "Validé"
                Return 1
            Case "Non validé"
                Return 0
            Case Else
                Return -1 ' Tous
        End Select
    End Function
    Private Sub CreerLabelTotalAbsence()

        If lblTotalHeures Is Nothing Then Exit Sub

        If lblTotalAbsence Is Nothing Then
            lblTotalAbsence = New Label()
            Me.Controls.Add(lblTotalAbsence)
        End If

        lblTotalAbsence.AutoSize = True
        lblTotalAbsence.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTotalAbsence.ForeColor = Color.Red

        lblTotalAbsence.Location = New Point(lblTotalHeures.Right + 40, lblTotalHeures.Top)
        lblTotalAbsence.Text = "Total absence : 0"

    End Sub
    Private Sub AfficherTotalAbsence()

        ' ================= SECURITE =================
        If dtpDebut Is Nothing OrElse dtpFin Is Nothing Then Exit Sub
        If lblTotalAbsence Is Nothing Then Exit Sub

        ' Si aucun opérateur sélectionné → rien à calculer
        Dim idOperateur As Integer = GetComboBoxValue(cbOperateur)
        If idOperateur = -1 Then
            lblTotalAbsence.Text = "Total absence : 0 j"
            Exit Sub
        End If

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String =
"SELECT COUNT(*)
 FROM generate_series(@debut, @fin, interval '1 day') d(date_jour)
 WHERE NOT EXISTS (
     SELECT 1
     FROM pointage p
     WHERE p.id_operateur = @operateur
       AND DATE(p.date_pointage) = d.date_jour
 )"

            Using cmd As New NpgsqlCommand(sql, conn)

                cmd.Parameters.AddWithValue("@debut", dtpDebut.Value.Date)
                cmd.Parameters.AddWithValue("@fin", dtpFin.Value.Date)
                cmd.Parameters.AddWithValue("@operateur", idOperateur)

                Dim result = cmd.ExecuteScalar()

                Dim total As Integer = 0
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    total = Convert.ToInt32(result)
                End If
                Dim statut As Integer = GetStatutValue()

                If statut <> -1 Then
                    sql &= " AND t.valide = @statut"
                    cmd.Parameters.AddWithValue("@statut", statut = 1)
                End If

                lblTotalAbsence.Text = "Total absence : " & total & " jour(s)"

            End Using

        End Using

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
"GUIDE D’UTILISATION - VALIDATION DES ACTIVITÉS" & vbCrLf & vbCrLf &
"1. Sélection des filtres :" & vbCrLf &
"   - Choisissez une date de début et une date de fin." & vbCrLf &
"   - Sélectionnez un projet, lot, sous-lot ou activité (optionnel)." & vbCrLf &
"   - Sélectionnez un opérateur si nécessaire." & vbCrLf & vbCrLf &
"2. Filtrer les données :" & vbCrLf &
"   - Cliquez sur 'Filtrer' pour afficher les résultats." & vbCrLf &
"   - Le tableau affiche les activités saisies selon les critères." & vbCrLf & vbCrLf &
"3. Visualisation du tableau :" & vbCrLf &
"   - Chaque ligne correspond à une activité saisie." & vbCrLf &
"   - Les colonnes affichent : opérateur, projet, lot, sous-lot, activité, heures et quantité." & vbCrLf &
"   - Les lignes sont colorées selon le statut :" & vbCrLf &
"       • Vert : activité validée" & vbCrLf &
"       • Rouge : activité non validée" & vbCrLf &
"       • Gris : activité sans statut" & vbCrLf & vbCrLf &
"4. Modification des données :" & vbCrLf &
"   - Vous pouvez modifier directement :" & vbCrLf &
"       • les heures travaillées" & vbCrLf &
"       • la quantité réalisée" & vbCrLf &
"   - Processus métier :" & vbCrLf &
"       • Double-cliquez sur la valeur puis saisissez la nouvelle valeur." & vbCrLf &
"       • Cliquez sur le bouton 'Modifier' pour effectuer l’opération." & vbCrLf &
"5. Validation des activités :" & vbCrLf &
"   - Sélectionnez une ou plusieurs lignes." & vbCrLf &
"   - Cliquez sur 'Valider' pour confirmer les activités." & vbCrLf & vbCrLf &
"6. Invalidation des activités :" & vbCrLf &
"   - Sélectionnez les lignes concernées." & vbCrLf &
"   - Cliquez sur 'Invalider' pour annuler la validation." & vbCrLf & vbCrLf &
"7. Suppression des activités :" & vbCrLf &
"   - Sélectionnez une ou plusieurs lignes." & vbCrLf &
"   - Cliquez sur 'Supprimer' puis confirmez." & vbCrLf &
"   - Les données seront supprimées définitivement." & vbCrLf & vbCrLf &
"8. Total des heures :" & vbCrLf &
"   - Le total des heures s’affiche automatiquement selon les filtres." & vbCrLf &
"   - Il est recalculé après chaque modification ou validation." & vbCrLf & vbCrLf &
"9. Réinitialisation :" & vbCrLf &
"   - Cliquez sur 'Actualiser' pour remettre les filtres à zéro." & vbCrLf &
"   - Les données seront rechargées automatiquement." & vbCrLf & vbCrLf &
"⚠️ Vérifiez toujours vos filtres avant de valider ou supprimer des données." & vbCrLf &
"✔️ Vous pouvez sélectionner plusieurs lignes pour un traitement rapide."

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
     .Location = New Point(5, 120) ' Position à gauche
 }
        btnAide.FlatAppearance.BorderColor = Color.Gray

        AddHandler btnAide.Click, Sub(s, e)
                                      panelOverlay.Visible = True
                                      panelOverlay.BringToFront()
                                  End Sub

        Me.Controls.Add(btnAide)
        btnAide.BringToFront()
    End Sub

    ' ================= INITIALISATION FILTRES =================
    Private Sub InitialiserFiltres()

        ChargerComboProjets()
        ChargerComboOperateurs()

        cbLot.DataSource = Nothing
        cbSousLot.DataSource = Nothing
        cbActivite.DataSource = Nothing

        dtpDebut.Value = Date.Today
        dtpFin.Value = Date.Today

        cbProjet.SelectedIndex = -1
        cbLot.SelectedIndex = -1
        cbSousLot.SelectedIndex = -1
        cbActivite.SelectedIndex = -1
        cbOperateur.SelectedIndex = -1
        cbServicemaroc.SelectedIndex = -1
        cbStatut.Items.Clear()
        cbStatut.Items.Add("Tous")
        cbStatut.Items.Add("Validé")
        cbStatut.Items.Add("Non validé")
        cbStatut.SelectedIndex = 0

    End Sub

    ' ================= MÉTHODE SÉCURISÉE POUR COMBOBOX =================
    Private Function GetComboBoxValue(cb As ComboBox) As Integer
        If cb.SelectedValue Is Nothing Then Return -1
        Try
            Return Convert.ToInt32(cb.SelectedValue)
        Catch ex As Exception
            Return -1
        End Try
    End Function

    ' ================= CHARGER COMBO AVEC LES NOMS =================
    Private Sub ChargerComboOperateurs()

        Dim idProjet As Integer = GetComboBoxValue(cbProjet)

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String =
"SELECT DISTINCT o.id_operateur,
        (o.nom || ' ' || o.prenom) AS nom_complet
 FROM operateur o
 LEFT JOIN projet_operateur_autorise poa 
        ON o.id_operateur = poa.id_operateur
 WHERE o.role <> 'ADMIN'"

            Dim cmd As New NpgsqlCommand()
            cmd.Connection = conn

            ' 👉 Filtrer SEULEMENT si projet sélectionné
            If idProjet <> -1 Then
                sql &= " AND poa.id_projet = @idProjet"
                cmd.Parameters.AddWithValue("@idProjet", idProjet)
            End If

            sql &= " ORDER BY nom_complet"
            cmd.CommandText = sql

            Dim dt As New DataTable
            Using da As New NpgsqlDataAdapter(cmd)
                da.Fill(dt)
            End Using

            cbOperateur.DataSource = dt
            cbOperateur.DisplayMember = "nom_complet"
            cbOperateur.ValueMember = "id_operateur"
            cbOperateur.SelectedIndex = -1

        End Using

    End Sub

    Private Sub ChargerComboProjets()

        Dim idService As Integer = GetComboBoxValue(cbServicemaroc)

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String =
        "SELECT id_projet, nom_projet
         FROM projet
         WHERE (@service = -1 OR id_service = @service)
         ORDER BY nom_projet"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@service", idService)

                Dim dt As New DataTable
                Using da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using

                cbProjet.DataSource = dt
                cbProjet.DisplayMember = "nom_projet"
                cbProjet.ValueMember = "id_projet"
                cbProjet.SelectedIndex = -1
            End Using
        End Using

    End Sub

    Private Sub ChargerComboLot()
        If cbProjet.SelectedIndex = -1 Then
            cbLot.DataSource = Nothing
            cbLot.SelectedIndex = -1
            Return
        End If

        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql = "SELECT id_lot, nom AS nom_affichage FROM lot WHERE id_projet=@projet ORDER BY nom"
            Dim cmd As New NpgsqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@projet", GetComboBoxValue(cbProjet))
            Dim da As New NpgsqlDataAdapter(cmd)
            Dim dt As New DataTable
            da.Fill(dt)

            cbLot.DataSource = dt
            cbLot.DisplayMember = "nom_affichage"
            cbLot.ValueMember = "id_lot"
            cbLot.SelectedIndex = -1
        End Using
    End Sub

    Private Sub ChargerComboSousLot()
        If cbLot.SelectedIndex = -1 Then
            cbSousLot.DataSource = Nothing
            cbSousLot.SelectedIndex = -1
            Return
        End If

        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql = "SELECT id_sous_lot, nom AS nom_affichage FROM souslot WHERE id_lot=@lot ORDER BY nom"
            Dim cmd As New NpgsqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@lot", GetComboBoxValue(cbLot))
            Dim da As New NpgsqlDataAdapter(cmd)
            Dim dt As New DataTable
            da.Fill(dt)

            cbSousLot.DataSource = dt
            cbSousLot.DisplayMember = "nom_affichage"
            cbSousLot.ValueMember = "id_sous_lot"
            cbSousLot.SelectedIndex = -1
        End Using
    End Sub

    Private Sub ChargerComboActivite()
        If cbSousLot.SelectedIndex = -1 Then
            cbActivite.DataSource = Nothing
            cbActivite.SelectedIndex = -1
            Return
        End If

        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql = "SELECT id_activite, nom FROM activite WHERE id_sous_lot=@souslot ORDER BY nom"
            Dim cmd As New NpgsqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@souslot", GetComboBoxValue(cbSousLot))
            Dim da As New NpgsqlDataAdapter(cmd)
            Dim dt As New DataTable
            da.Fill(dt)

            cbActivite.DataSource = dt
            cbActivite.DisplayMember = "nom"
            cbActivite.ValueMember = "id_activite"
            cbActivite.SelectedIndex = -1
        End Using
    End Sub

    ' ================= FILTRE DYNAMIQUE COMBOBOX =================
    Private Sub cbProjet_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbProjet.SelectedIndexChanged

        ChargerComboLot()
        cbSousLot.DataSource = Nothing
        cbActivite.DataSource = Nothing

        ' 🔥 recharge opérateurs selon projet
        ChargerComboOperateurs()

        cbOperateur.SelectedIndex = -1

    End Sub

    Private Sub cbLot_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbLot.SelectedIndexChanged
        ChargerComboSousLot()
        cbActivite.DataSource = Nothing
    End Sub

    Private Sub cbSousLot_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbSousLot.SelectedIndexChanged
        ChargerComboActivite()
    End Sub
    Private Sub cbServicemaroc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbServicemaroc.SelectedIndexChanged

        ChargerComboProjets()

        cbLot.DataSource = Nothing
        cbSousLot.DataSource = Nothing
        cbActivite.DataSource = Nothing

        ' 🔥 CORRECTION ICI
        ChargerComboOperateurs()

    End Sub

    ' ================= AFFICHER TOTAL HEURES =================
    Private Sub AfficherTotalHeures()
        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String =
"SELECT COALESCE(SUM(t.heures_travaillees), 0)
FROM temps_saisie t
JOIN operateur o ON t.id_operateur = o.id_operateur
JOIN activite a ON t.id_activite = a.id_activite
JOIN souslot sl ON a.id_sous_lot = sl.id_sous_lot
JOIN lot l ON sl.id_lot = l.id_lot
JOIN projet p ON l.id_projet = p.id_projet
JOIN service s ON p.id_service = s.id_service
WHERE t.date_saisie BETWEEN @debut AND @fin"

            Dim cmd As New NpgsqlCommand()
            cmd.Connection = conn

            cmd.Parameters.AddWithValue("@debut", dtpDebut.Value.Date)
            cmd.Parameters.AddWithValue("@fin", dtpFin.Value.Date)

            ' ================= FILTRES =================
            If GetComboBoxValue(cbServicemaroc) <> -1 Then
                sql &= " AND p.id_service=@service"
                cmd.Parameters.AddWithValue("@service", GetComboBoxValue(cbServicemaroc))
            End If

            If GetComboBoxValue(cbProjet) <> -1 Then
                sql &= " AND p.id_projet=@projet"
                cmd.Parameters.AddWithValue("@projet", GetComboBoxValue(cbProjet))
            End If

            If GetComboBoxValue(cbLot) <> -1 Then
                sql &= " AND l.id_lot=@lot"
                cmd.Parameters.AddWithValue("@lot", GetComboBoxValue(cbLot))
            End If

            If GetComboBoxValue(cbSousLot) <> -1 Then
                sql &= " AND sl.id_sous_lot=@souslot"
                cmd.Parameters.AddWithValue("@souslot", GetComboBoxValue(cbSousLot))
            End If

            If GetComboBoxValue(cbActivite) <> -1 Then
                sql &= " AND a.id_activite=@activite"
                cmd.Parameters.AddWithValue("@activite", GetComboBoxValue(cbActivite))
            End If

            If GetComboBoxValue(cbOperateur) <> -1 Then
                sql &= " AND t.id_operateur=@operateur"
                cmd.Parameters.AddWithValue("@operateur", GetComboBoxValue(cbOperateur))
            End If
            Dim statut As Integer = GetStatutValue()

            If statut <> -1 Then
                sql &= " AND t.valide = @statut"
                cmd.Parameters.AddWithValue("@statut", statut = 1)
            End If

            cmd.CommandText = sql

            Dim total As Decimal = Convert.ToDecimal(cmd.ExecuteScalar())
            lblTotalHeures.Text = "Total heures : " & total.ToString("0.##") & " h"
        End Using
    End Sub
    ' ================= CHARGER DATAGRIDVIEW =================
    Private Sub ChargerDgvTemps()
        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String =
"SELECT 
    t.id_temps, 
    (o.nom || ' ' || o.prenom) AS operateur, 
    p.nom_projet, 
    s.nom_service AS service,
    l.nom AS lot, 
    sl.nom AS sous_lot, 
    a.nom AS activité, 
    t.heures_travaillees, 
    t.quantite_realisee,
    t.valide,
    t.date_saisie
FROM temps_saisie t
JOIN operateur o ON t.id_operateur = o.id_operateur
JOIN activite a ON t.id_activite = a.id_activite
JOIN souslot sl ON a.id_sous_lot = sl.id_sous_lot
JOIN lot l ON sl.id_lot = l.id_lot
JOIN projet p ON l.id_projet = p.id_projet
JOIN service s ON p.id_service = s.id_service
WHERE t.date_saisie BETWEEN @debut AND @fin"

            Dim cmd As New NpgsqlCommand()
            cmd.Connection = conn

            ' Paramètres obligatoires
            cmd.Parameters.AddWithValue("@debut", dtpDebut.Value.Date)
            cmd.Parameters.AddWithValue("@fin", dtpFin.Value.Date)

            ' ================= FILTRES =================
            If GetComboBoxValue(cbServicemaroc) <> -1 Then
                sql &= " AND p.id_service=@service"
                cmd.Parameters.AddWithValue("@service", GetComboBoxValue(cbServicemaroc))
            End If

            If GetComboBoxValue(cbProjet) <> -1 Then
                sql &= " AND p.id_projet=@projet"
                cmd.Parameters.AddWithValue("@projet", GetComboBoxValue(cbProjet))
            End If

            If GetComboBoxValue(cbLot) <> -1 Then
                sql &= " AND l.id_lot=@lot"
                cmd.Parameters.AddWithValue("@lot", GetComboBoxValue(cbLot))
            End If

            If GetComboBoxValue(cbSousLot) <> -1 Then
                sql &= " AND sl.id_sous_lot=@souslot"
                cmd.Parameters.AddWithValue("@souslot", GetComboBoxValue(cbSousLot))
            End If

            If GetComboBoxValue(cbActivite) <> -1 Then
                sql &= " AND a.id_activite=@activite"
                cmd.Parameters.AddWithValue("@activite", GetComboBoxValue(cbActivite))
            End If

            If GetComboBoxValue(cbOperateur) <> -1 Then
                sql &= " AND t.id_operateur=@operateur"
                cmd.Parameters.AddWithValue("@operateur", GetComboBoxValue(cbOperateur))
            End If
            Dim statut As Integer = GetStatutValue()

            If statut <> -1 Then
                sql &= " AND t.valide = @statut"
                cmd.Parameters.AddWithValue("@statut", statut = 1)
            End If

            cmd.CommandText = sql

            ' ================= DATA =================
            Dim da As New NpgsqlDataAdapter(cmd)
            Dim dt As New DataTable
            da.Fill(dt)

            dgvTemps.DataSource = dt

            ' ================= CONFIG GRID =================
            With dgvTemps
                If .Columns.Contains("id_temps") Then .Columns("id_temps").Visible = False

                For Each col As DataGridViewColumn In .Columns
                    col.ReadOnly = True
                Next

                If .Columns.Contains("heures_travaillees") Then .Columns("heures_travaillees").ReadOnly = False
                If .Columns.Contains("quantite_realisee") Then .Columns("quantite_realisee").ReadOnly = False

                .EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            End With

            If dgvTemps.Rows.Count > 0 Then
                Dim firstVisibleCol As DataGridViewColumn =
                dgvTemps.Columns.Cast(Of DataGridViewColumn)().
                FirstOrDefault(Function(c) c.Visible)

                If firstVisibleCol IsNot Nothing Then
                    dgvTemps.CurrentCell = dgvTemps.Rows(0).Cells(firstVisibleCol.Index)
                End If
            End If

        End Using
        AfficherTotalAbsence()
    End Sub
    ' ================= MODIFICATION DIRECTE DANS DGV =================
    Private Sub dgvTemps_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTemps.CellEndEdit
        If e.RowIndex < 0 Or e.ColumnIndex < 0 Then Exit Sub
        Dim row As DataGridViewRow = dgvTemps.Rows(e.RowIndex)

        ' Vérifier que l'ID existe
        If row.Cells("id_temps").Value Is Nothing OrElse IsDBNull(row.Cells("id_temps").Value) Then Exit Sub
        Dim idTemps As Integer = Convert.ToInt32(row.Cells("id_temps").Value)

        Using conn = DbConnection.GetConnection()
            conn.Open()
            Select Case dgvTemps.Columns(e.ColumnIndex).Name
                Case "heures_travaillees"
                    Dim newHeures As Decimal
                    If Decimal.TryParse(row.Cells("heures_travaillees").Value?.ToString(), newHeures) Then
                        Dim sql = "UPDATE temps_saisie SET heures_travaillees=@heures WHERE id_temps=@id"
                        Using cmd As New NpgsqlCommand(sql, conn)
                            cmd.Parameters.AddWithValue("@heures", newHeures)
                            cmd.Parameters.AddWithValue("@id", idTemps)
                            cmd.ExecuteNonQuery()
                        End Using
                        AfficherTotalHeures()
                    Else
                        MessageBox.Show("Valeur invalide pour les heures.", "Erreur")
                        ChargerDgvTemps()
                    End If

                Case "quantite_realisee"
                    Dim newQ As Decimal
                    If Decimal.TryParse(row.Cells("quantite_realisee").Value?.ToString(), newQ) Then
                        Dim sql = "UPDATE temps_saisie SET quantite_realisee=@q WHERE id_temps=@id"
                        Using cmd As New NpgsqlCommand(sql, conn)
                            cmd.Parameters.AddWithValue("@q", newQ)
                            cmd.Parameters.AddWithValue("@id", idTemps)
                            cmd.ExecuteNonQuery()
                        End Using
                    Else
                        MessageBox.Show("Valeur invalide pour la quantité réalisée.", "Erreur")
                        ChargerDgvTemps()
                    End If
            End Select
        End Using
        AfficherQuantiteParHeure()
    End Sub



    ' ================= COLORATION LIGNE =================
    Private Sub dgvTemps_RowPrePaint(sender As Object, e As DataGridViewRowPrePaintEventArgs) Handles dgvTemps.RowPrePaint
        Dim row = dgvTemps.Rows(e.RowIndex)

        If row.Cells("valide").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("valide").Value) Then
            If Convert.ToBoolean(row.Cells("valide").Value) Then
                row.DefaultCellStyle.BackColor = Color.FromArgb(220, 245, 228)
                row.DefaultCellStyle.ForeColor = Color.FromArgb(0, 97, 0)
            Else
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 230)
                row.DefaultCellStyle.ForeColor = Color.FromArgb(156, 0, 6)
            End If
        Else
            row.DefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245)
            row.DefaultCellStyle.ForeColor = Color.Black
        End If
    End Sub

    ' ================= BOUTONS FILTRER / ACTUALISER =================
    Private Sub btnFiltrer_Click(sender As Object, e As EventArgs) Handles btnFiltrer.Click
        ChargerDgvTemps()
        AfficherTotalHeures()
        AfficherTotalHeures()
        AfficherTotalAbsence()
        AfficherQuantiteParHeure()
    End Sub

    Private Sub btnActualiser_Click(sender As Object, e As EventArgs) Handles btnActualiser.Click
        InitialiserFiltres()
        ChargerDgvTemps()
        AfficherTotalHeures()
        AfficherTotalHeures()
        AfficherTotalAbsence()
        AfficherQuantiteParHeure()
    End Sub

    ' ================= BOUTON VALIDER =================
    Private Sub btnValider_Click(sender As Object, e As EventArgs) Handles btnValider.Click
        If dgvTemps.SelectedRows.Count = 0 Then
            MessageBox.Show("Sélectionnez au moins une ligne.", "Info")
            Exit Sub
        End If

        Using conn = DbConnection.GetConnection()
            conn.Open()
            For Each row As DataGridViewRow In dgvTemps.SelectedRows
                Dim idTemps = Convert.ToInt32(row.Cells("id_temps").Value)
                Dim sql = "UPDATE temps_saisie SET valide = TRUE WHERE id_temps=@id"
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", idTemps)
                    cmd.ExecuteNonQuery()
                End Using
            Next
        End Using

        MessageBox.Show("Validation effectuée ✔")
        ChargerDgvTemps()
        AfficherTotalHeures()
    End Sub

    ' ================= BOUTON INVALIDER =================
    Private Sub btnInvlider_Click(sender As Object, e As EventArgs) Handles btnInvlider.Click
        If dgvTemps.SelectedRows.Count = 0 Then
            MessageBox.Show("Sélectionnez au moins une ligne.", "Info")
            Exit Sub
        End If

        Using conn = DbConnection.GetConnection()
            conn.Open()
            For Each row As DataGridViewRow In dgvTemps.SelectedRows
                Dim idTemps As Integer = Convert.ToInt32(row.Cells("id_temps").Value)
                Dim sql As String = "UPDATE temps_saisie SET valide = FALSE WHERE id_temps=@id"
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", idTemps)
                    cmd.ExecuteNonQuery()
                End Using
            Next
        End Using

        MessageBox.Show("Invalidation effectuée ❌")
        ChargerDgvTemps()
        AfficherTotalHeures()
    End Sub

    ' ================= BOUTON SUPPRIMER =================
    Private Sub btnSupprimer_Click(sender As Object, e As EventArgs) Handles btnSupprimer.Click
        If dgvTemps.SelectedRows.Count = 0 Then
            MessageBox.Show("Sélectionnez au moins une ligne.", "Information")
            Exit Sub
        End If

        If MessageBox.Show("Confirmer la suppression ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Exit Sub

        Using conn = DbConnection.GetConnection()
            conn.Open()
            Using trans = conn.BeginTransaction()
                Try
                    For Each row As DataGridViewRow In dgvTemps.SelectedRows
                        Dim idTemps As Integer = Convert.ToInt32(row.Cells("id_temps").Value)
                        Dim sql As String = "DELETE FROM temps_saisie WHERE id_temps=@id"
                        Using cmd As New NpgsqlCommand(sql, conn, trans)
                            cmd.Parameters.AddWithValue("@id", idTemps)
                            cmd.ExecuteNonQuery()
                        End Using
                    Next
                    trans.Commit()
                    MessageBox.Show("Suppression multi lignes réussie ✔")
                Catch ex As Exception
                    trans.Rollback()
                    MessageBox.Show("Erreur suppression : " & ex.Message)
                End Try
            End Using
        End Using

        ChargerDgvTemps()
        AfficherTotalHeures()
    End Sub

    ' ================= MODIFICATION DIRECTE DANS DGV =================

    Private Sub CreerLegendeCouleurs()

        Dim panelLegend As New FlowLayoutPanel

        panelLegend.Dock = DockStyle.Top
        panelLegend.Height = 40
        panelLegend.Padding = New Padding(10)
        panelLegend.BackColor = Color.White
        panelLegend.FlowDirection = FlowDirection.LeftToRight
        panelLegend.WrapContents = False
        panelLegend.AutoSize = False

        panelLegend.Controls.Add(CreateLegendItem(Color.FromArgb(220, 245, 228), "Activité validée"))
        panelLegend.Controls.Add(CreateLegendItem(Color.FromArgb(255, 230, 230), "Non validée"))

        Me.Controls.Add(panelLegend)

        ' placer AU DESSUS du header
        Me.Controls.SetChildIndex(panelLegend, 0)

    End Sub
    Private Function CreateLegendItem(color As Color, texte As String) As Panel

        Dim container As New Panel

        container.Width = 200
        container.Height = 22

        Dim circle As New CircleColor
        circle.BackColor = color
        circle.Location = New Point(5, 3)

        Dim lbl As New Label
        lbl.Text = texte
        lbl.AutoSize = True
        lbl.Location = New Point(28, 2)
        lbl.Font = New Font("Segoe UI", 9, FontStyle.Regular)
        lbl.ForeColor = Color.Black

        container.Controls.Add(circle)
        container.Controls.Add(lbl)

        Return container

    End Function

    Private Sub btnExporterCSV_Click(sender As Object, e As EventArgs) Handles btnExporterCSV.Click

        If dgvTemps.Rows.Count = 0 Then
            MessageBox.Show("Aucune donnée à exporter.")
            Exit Sub
        End If

        Dim sfd As New SaveFileDialog()
        sfd.Filter = "Fichier CSV (*.csv)|*.csv"
        sfd.FileName = "export_temps.csv"

        If sfd.ShowDialog() <> DialogResult.OK Then Exit Sub

        ' ================= TOTALS =================
        Dim totalHeures As Decimal = 0
        Dim totalQuantite As Decimal = 0
        Dim totalAbsence As Integer = GetTotalAbsence()

        Try
            Using writer As New IO.StreamWriter(sfd.FileName, False, System.Text.Encoding.UTF8)

                ' ================= EN-TÊTES =================
                Dim headers As New List(Of String)
                For Each col As DataGridViewColumn In dgvTemps.Columns
                    If col.Visible Then
                        headers.Add(col.HeaderText)
                    End If
                Next
                writer.WriteLine(String.Join(";", headers))

                ' ================= LIGNES =================
                For Each row As DataGridViewRow In dgvTemps.Rows
                    If Not row.IsNewRow Then

                        Dim cells As New List(Of String)

                        For Each col As DataGridViewColumn In dgvTemps.Columns
                            If col.Visible Then

                                Dim value = row.Cells(col.Name).Value

                                ' ===== HEURES =====
                                If col.Name = "heures_travaillees" AndAlso value IsNot Nothing AndAlso Not IsDBNull(value) Then
                                    Dim h As Decimal
                                    If Decimal.TryParse(value.ToString(), h) Then
                                        totalHeures += h
                                    End If
                                End If

                                ' ===== QUANTITE =====
                                If col.Name = "quantite_realisee" AndAlso value IsNot Nothing AndAlso Not IsDBNull(value) Then
                                    Dim q As Decimal
                                    If Decimal.TryParse(value.ToString(), q) Then
                                        totalQuantite += q
                                    End If
                                End If

                                cells.Add(value?.ToString())

                            End If
                        Next

                        writer.WriteLine(String.Join(";", cells))

                    End If
                Next

                ' ================= TOTAUX =================
                writer.WriteLine("")
                writer.WriteLine("TOTAL HEURES;" & totalHeures.ToString("0.##"))
                writer.WriteLine("TOTAL QUANTITE;" & totalQuantite.ToString("0.##"))

                ' ===== ABSENCE =====
                writer.WriteLine("TOTAL ABSENCE (jours);" & totalAbsence)

                ' ================= MOYENNE =================
                Dim moyenne As Decimal = 0
                If totalHeures > 0 Then
                    moyenne = totalQuantite / totalHeures
                End If

                writer.WriteLine("MOYENNE (Quantité/Heure);" & moyenne.ToString("0.##"))

            End Using

            MessageBox.Show("Export CSV réussi ✔")

        Catch ex As Exception
            MessageBox.Show("Erreur export : " & ex.Message)
        End Try

    End Sub
    Private Function GetTotalAbsence() As Integer

        If dtpDebut Is Nothing OrElse dtpFin Is Nothing Then Return 0

        Dim idOperateur As Integer = GetComboBoxValue(cbOperateur)
        If idOperateur = -1 Then Return 0

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String =
    "SELECT COUNT(*)
 FROM generate_series(@debut, @fin, interval '1 day') d(date_jour)
 WHERE NOT EXISTS (
     SELECT 1
     FROM pointage p
     WHERE p.id_operateur = @operateur
       AND DATE(p.date_pointage) = d.date_jour
 )"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@debut", dtpDebut.Value.Date)
                cmd.Parameters.AddWithValue("@fin", dtpFin.Value.Date)
                cmd.Parameters.AddWithValue("@operateur", idOperateur)

                Dim result = cmd.ExecuteScalar()

                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    Return Convert.ToInt32(result)
                End If
            End Using
        End Using

        Return 0

    End Function

    Private Sub cbStatut_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbStatut.SelectedIndexChanged
        ChargerDgvTemps()
        AfficherTotalHeures()
        AfficherQuantiteParHeure()
    End Sub
End Class