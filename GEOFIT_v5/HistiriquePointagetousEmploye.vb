Imports Npgsql
Imports System.Drawing

Public Class HistiriquePointagetousEmploye
    Inherits BaseFormModern

    Private lblTotalHeure As New Label()
    Private lblTotalRetard As New Label()
    Private lblTotalAbsent As New Label()
    Private lblTauxPresence As New Label()
    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button


    Public Sub New(id_Operateur As Integer)

        MyBase.New()

        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(id_Operateur)
        SetHeader("Journal des Pointage", nomComplet)

        InitializeComponent()
        ThemeManager.ApplyFormTheme(Me)
        ' À ajouter dans HistiriquePointagetousEmploye_Load
        cbFiltreStatut.Items.Clear()
        cbFiltreStatut.Items.Add("Tous les statuts")
        cbFiltreStatut.Items.Add("A L HEURE")
        cbFiltreStatut.Items.Add("EN RETARD")
        cbFiltreStatut.Items.Add("ABSENT")
        cbFiltreStatut.Items.Add("CONGE")
        cbFiltreStatut.Items.Add("REPOS")
        cbFiltreStatut.Items.Add("FERIE")
        cbFiltreStatut.SelectedIndex = 0
    End Sub

    '================ LOAD =================
    Private Sub HistiriquePointagetousEmploye_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dtpDateDebut.Value = DateTime.Now.AddDays(1)
        dtpDateFin.Value = DateTime.Now

        ChargerOperateurs()
        StyliserDGV()
        ChargerHistorique()

        InitialiserLabelsDashboard()
        CreerLegendeStatut()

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
    "GUIDE D’UTILISATION – HISTORIQUE DES POINTAGES" & vbCrLf & vbCrLf &
    "1. À l’ouverture, l’historique des pointages des employés s’affiche automatiquement." & vbCrLf &
    "2. Par défaut, la période affichée correspond aux 30 derniers jours." & vbCrLf &
    "3. Utilisez les filtres pour affiner la recherche :" & vbCrLf &
    "   - Sélectionnez une date de début et une date de fin" & vbCrLf &
    "   - Sélectionnez un opérateur (optionnel)" & vbCrLf &
    "4. Cliquez sur le bouton 'Filtrer' pour afficher les résultats." & vbCrLf &
    "5. Cliquez sur le bouton 'Actualiser' pour réinitialiser les filtres." & vbCrLf &
    "6. Le tableau affiche les informations suivantes :" & vbCrLf &
    "   - Heures d’entrée et de sortie" & vbCrLf &
    "   - Heures travaillées" & vbCrLf &
    "   - Statut (À l’heure, En retard, Absent, Repos, Férié)" & vbCrLf &
    "7. Les couleurs facilitent la lecture :" & vbCrLf &
    "   - Vert : À l’heure" & vbCrLf &
    "   - Orange : En retard" & vbCrLf &
    "   - Rouge : Absent" & vbCrLf &
    "   - Gris : Repos ou jour férié" & vbCrLf &
    "8. Les indicateurs en bas affichent automatiquement :" & vbCrLf &
    "   - Total des heures travaillées" & vbCrLf &
    "   - Nombre de jours de retard" & vbCrLf &
    "   - Nombre de jours d’absence" & vbCrLf &
    "   - Taux de présence (%)" & vbCrLf &
    "⚠️ Les jours fériés et week-ends sont pris en compte automatiquement dans le calcul."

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
     .Location = New Point(5, 115) ' Position à gauche
 }
        btnAide.FlatAppearance.BorderColor = Color.Gray

        AddHandler btnAide.Click, Sub(s, e)
                                      panelOverlay.Visible = True
                                      panelOverlay.BringToFront()
                                  End Sub

        Me.Controls.Add(btnAide)
        btnAide.BringToFront()
    End Sub


    '================ LABELS STATISTIQUES =================
    Private Sub InitialiserLabelsDashboard()
        Dim fnt As New Font("Segoe UI", 14, FontStyle.Bold)
        Dim marginLeft As Integer = 200 ' marge à gauche
        Dim spacingX As Integer = 380   ' espacement horizontal entre les labels

        ' Ajouter les labels au formulaire si ce n'est pas déjà fait
        For Each lbl In {lblTotalHeure, lblTotalRetard, lblTotalAbsent, lblTauxPresence}
            If Not Me.Controls.Contains(lbl) Then
                Me.Controls.Add(lbl)
            End If

            lbl.Font = fnt
            lbl.AutoSize = True
            lbl.ForeColor = Color.Gold
            lbl.BringToFront()
        Next

        ' Position Y : juste au-dessus du DGV avec 20 px d'espace
        Dim yPos As Integer = dgvHistorique.Bottom + 20 + lblTotalHeure.Height

        ' Position X : alignement horizontal avec espacement
        lblTotalHeure.Location = New Point(marginLeft, yPos)
        lblTotalRetard.Location = New Point(marginLeft + spacingX, yPos)
        lblTotalAbsent.Location = New Point(marginLeft + spacingX * 2, yPos)
        lblTauxPresence.Location = New Point(marginLeft + spacingX * 3, yPos)

        ' Texte initial
        lblTotalHeure.Text = "Total heures : 0 h 0 min"
        lblTotalRetard.Text = "Total retard : 0 jours"
        lblTotalAbsent.Text = "Total absences : 0 jours"
        lblTauxPresence.Text = "Taux présence : 0 %"
    End Sub

    '================ STYLE DGV =================
    Private Sub StyliserDGV()

        With dgvHistorique

            .BorderStyle = BorderStyle.None
            .BackgroundColor = Color.White
            .EnableHeadersVisualStyles = False
            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .AllowUserToResizeRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .ReadOnly = True
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .ColumnHeadersHeight = 40

            .DefaultCellStyle.Font = New Font("Segoe UI", 10)
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250)

        End With

    End Sub


    '================ CHARGER OPERATEURS =================
    Private Sub ChargerOperateurs()

        Try

            Using conn As NpgsqlConnection = DbConnection.GetConnection()

                conn.Open()

                Dim sql As String =
                "SELECT id_operateur,
                 nom || ' ' || prenom AS nom_complet
                 FROM operateur
                 WHERE role<>'ADMIN'
                 ORDER BY nom"

                Using cmd As New NpgsqlCommand(sql, conn)

                    Using reader = cmd.ExecuteReader()

                        Dim dt As New DataTable
                        dt.Load(reader)

                        cboOperateur.DataSource = dt
                        cboOperateur.DisplayMember = "nom_complet"
                        cboOperateur.ValueMember = "nom_complet"
                        cboOperateur.SelectedIndex = -1

                    End Using

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub


    '================ CHARGER HISTORIQUE =================
    '================ CHARGER HISTORIQUE AVEC FILTRE STATUT COMPLET =================
    Private Sub ChargerHistorique()

        Try

            Using conn As NpgsqlConnection = DbConnection.GetConnection()

                conn.Open()

                Dim ramadanActif As Boolean = False

                Using cmdRamadan As New NpgsqlCommand("SELECT ramadan_actif FROM parametre_global LIMIT 1", conn)
                    Dim res = cmdRamadan.ExecuteScalar()
                    If res IsNot Nothing Then
                        ramadanActif = Convert.ToBoolean(res)
                    End If
                End Using

                Dim sql As String = "
WITH dates AS (
    SELECT generate_series(@debut::date, @fin::date, '1 day')::date AS date_pointage
),
base AS (
    SELECT
        o.nom || ' ' || o.prenom AS nom_complet,
        d.date_pointage,

        MIN(CASE WHEN p.type_pointage='ENTREE_MATIN' THEN p.heure END) AS entree_matin,
        MAX(CASE WHEN p.type_pointage='SORTIE_DEJEUNER' THEN p.heure END) AS sortie_dejeuner,
        MIN(CASE WHEN p.type_pointage='ENTREE_DEJEUNER' THEN p.heure END) AS entree_dejeuner,
        MAX(CASE WHEN p.type_pointage='SORTIE_FIN' THEN p.heure END) AS sortie_fin,

        ph.heure_entree,
        ph.heure_sortie,

        jf.date_ferie,
        jf.description AS ferie_description,

        vc.statut AS statut_conge,
        dc.type_conge,

        EXTRACT(DOW FROM d.date_pointage) AS jour_semaine

    FROM operateur o
    CROSS JOIN dates d

    LEFT JOIN pointage p 
        ON p.id_operateur = o.id_operateur 
        AND p.date_pointage = d.date_pointage

    LEFT JOIN parametrehorairetravail ph 
        ON ph.jour = EXTRACT(DOW FROM d.date_pointage)::int
        AND ph.mode = CASE WHEN @ramadan THEN 'RAMADAN' ELSE 'NORMAL' END

    LEFT JOIN jours_feries jf 
        ON jf.date_ferie = d.date_pointage

    LEFT JOIN demande_conge dc 
        ON dc.id_operateur = o.id_operateur
        AND d.date_pointage BETWEEN dc.date_debut AND dc.date_fin

    LEFT JOIN validation_conge vc 
        ON vc.id_demande = dc.id_demande
        AND vc.statut = 'VALIDÉ'

    GROUP BY 
        o.nom, o.prenom, d.date_pointage,
        ph.heure_entree, ph.heure_sortie,
        jf.date_ferie, jf.description,
        vc.statut,
        dc.type_conge
),
resultat_final AS (
    SELECT
        nom_complet AS ""Employé"",
        date_pointage AS ""Date"",

        CASE 
            WHEN statut_conge = 'VALIDÉ' THEN COALESCE(type_conge, 'CONGE')
            WHEN date_ferie IS NOT NULL THEN ferie_description
            ELSE NULL
        END AS ""Jour Férié"",

        entree_matin::time AS ""Entrée Matin"",
        sortie_dejeuner::time AS ""Sortie Déjeuner"",
        entree_dejeuner::time AS ""Entrée Déjeuner"",
        sortie_fin::time AS ""Sortie Fin"",
        heure_entree::time AS ""Heure Entree"",

        ROUND(CASE
            WHEN statut_conge = 'VALIDÉ' THEN 0
            WHEN date_ferie IS NOT NULL THEN 0
            WHEN (@ramadan AND jour_semaine=0) THEN 0
            WHEN (NOT @ramadan AND jour_semaine IN(0,6)) THEN 0
            WHEN entree_matin IS NOT NULL AND sortie_fin IS NOT NULL THEN
                (EXTRACT(EPOCH FROM(sortie_fin-entree_matin)) 
                - COALESCE(EXTRACT(EPOCH FROM(entree_dejeuner-sortie_dejeuner)),0))/3600
            ELSE 0
        END, 2) AS ""Heures Travail"",

        CASE
            WHEN statut_conge = 'VALIDÉ' THEN COALESCE(type_conge, 'CONGE')
            WHEN date_ferie IS NOT NULL THEN 'FERIE'
            WHEN (@ramadan AND jour_semaine=0) THEN 'REPOS'
            WHEN (NOT @ramadan AND jour_semaine IN(0,6)) THEN 'REPOS'
            WHEN entree_matin IS NULL THEN 'ABSENT'
            WHEN entree_matin::time > heure_entree + interval '5 minutes' THEN 'EN RETARD'
            ELSE 'A L HEURE'
        END AS ""Statut Global"",

        -- ✅ champ technique pour filtre CONGE
        CASE 
            WHEN statut_conge = 'VALIDÉ' THEN COALESCE(type_conge, 'CONGE')
            ELSE NULL
        END AS TypeConge

    FROM base
)

SELECT * FROM resultat_final
WHERE (@nom IS NULL OR ""Employé"" = @nom)
  AND (
        @statut IS NULL 
        OR ""Statut Global"" = @statut
        OR (@statut = 'CONGE' AND TypeConge IS NOT NULL)
      )
ORDER BY ""Date"" DESC, ""Employé""
"

                Using cmd As New NpgsqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@debut", NpgsqlTypes.NpgsqlDbType.Date, dtpDateDebut.Value.Date)
                    cmd.Parameters.AddWithValue("@fin", NpgsqlTypes.NpgsqlDbType.Date, dtpDateFin.Value.Date)
                    cmd.Parameters.AddWithValue("@ramadan", NpgsqlTypes.NpgsqlDbType.Boolean, ramadanActif)

                    Dim pNom As New NpgsqlParameter("@nom", NpgsqlTypes.NpgsqlDbType.Varchar)
                    If cboOperateur.SelectedIndex <> -1 Then
                        pNom.Value = cboOperateur.SelectedValue.ToString()
                    Else
                        pNom.Value = DBNull.Value
                    End If
                    cmd.Parameters.Add(pNom)

                    Dim pStatut As New NpgsqlParameter("@statut", NpgsqlTypes.NpgsqlDbType.Varchar)

                    If cbFiltreStatut.SelectedIndex > 0 Then
                        Dim valeur As String = cbFiltreStatut.SelectedItem.ToString().ToUpper()

                        If valeur = "CONGE" Then
                            pStatut.Value = "CONGE"
                        Else
                            pStatut.Value = valeur
                        End If
                    Else
                        pStatut.Value = DBNull.Value
                    End If

                    cmd.Parameters.Add(pStatut)

                    Dim adapter As New NpgsqlDataAdapter(cmd)
                    Dim dt As New DataTable

                    adapter.Fill(dt)
                    dgvHistorique.DataSource = dt

                End Using

            End Using

            CalculerTotalHeuresDepuisDGV()

        Catch ex As Exception
            MessageBox.Show("Erreur chargement : " & ex.Message)
        End Try

    End Sub


    '================ CALCUL STATISTIQUES =================
    Private Sub CalculerTotalHeuresDepuisDGV()

        Dim totalH As Double = 0
        Dim totalRetard As Integer = 0
        Dim totalAbsent As Integer = 0
        Dim totalLignes As Integer = 0

        For Each row As DataGridViewRow In dgvHistorique.Rows

            If row.IsNewRow Then Continue For

            totalLignes += 1

            Dim h As Double

            If Double.TryParse(row.Cells("Heures Travail").Value.ToString, h) Then
                totalH += h
            End If

            Dim statut As String = row.Cells("Statut Global").Value.ToString.ToUpper

            If statut = "EN RETARD" Then totalRetard += 1
            If statut = "ABSENT" Then totalAbsent += 1

        Next

        Dim heures As Integer = Math.Floor(totalH)
        Dim minutes As Integer = Math.Round((totalH - heures) * 60)

        lblTotalHeure.Text = "Total heures : " & heures & " h " & minutes & " min"
        lblTotalRetard.Text = "Total retard : " & totalRetard & " jours"
        lblTotalAbsent.Text = "Total absences : " & totalAbsent & " jours"

        Dim taux As Double = 0

        If totalLignes > 0 Then
            taux = ((totalLignes - totalAbsent) / totalLignes) * 100
        End If

        lblTauxPresence.Text = "Taux présence : " & Math.Round(taux, 2) & " %"

    End Sub


    '================ COLORATION =================
    Private Sub dgvHistorique_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvHistorique.CellFormatting

        If dgvHistorique.Rows(e.RowIndex).IsNewRow Then Exit Sub

        Dim statut As String = dgvHistorique.Rows(e.RowIndex).Cells("Statut Global").Value.ToString

        Dim bgColor As Color = Color.White
        Dim fgColor As Color = Color.Black

        Select Case statut

            Case "A L HEURE"
                bgColor = Color.LightGreen

            Case "EN RETARD"
                bgColor = Color.Orange
                fgColor = Color.White

            Case "ABSENT"
                bgColor = Color.Red
                fgColor = Color.White

            Case "REPOS", "FERIE"
                bgColor = Color.LightGray
                fgColor = Color.Black

        ' ✅ AJOUT CONGE
            Case "CONGE"
                bgColor = Color.MediumPurple
                fgColor = Color.White

        End Select

        dgvHistorique.Rows(e.RowIndex).DefaultCellStyle.BackColor = bgColor
        dgvHistorique.Rows(e.RowIndex).DefaultCellStyle.ForeColor = fgColor

    End Sub

    '================ FILTRER =================
    Private Sub btnFiltrer_Click(sender As Object, e As EventArgs) Handles btnFiltrer.Click
        ChargerHistorique()
    End Sub


    '================ ACTUALISER =================
    Private Sub btnActualiser_Click(sender As Object, e As EventArgs) Handles btnActualiser.Click

        dtpDateDebut.Value = DateTime.Now.AddDays(-30)
        dtpDateFin.Value = DateTime.Now
        cboOperateur.SelectedIndex = -1

        ChargerHistorique()

    End Sub
    Private Sub CreerLegendeStatut()

        Dim panelLegend As New FlowLayoutPanel

        panelLegend.Dock = DockStyle.Top
        panelLegend.Height = 40
        panelLegend.Padding = New Padding(10)
        panelLegend.BackColor = Color.White
        panelLegend.FlowDirection = FlowDirection.LeftToRight
        panelLegend.WrapContents = False

        panelLegend.Controls.Add(CreateLegendItem(Color.LightGreen, "A L HEURE"))
        panelLegend.Controls.Add(CreateLegendItem(Color.Orange, "EN RETARD"))
        panelLegend.Controls.Add(CreateLegendItem(Color.Red, "ABSENT"))
        panelLegend.Controls.Add(CreateLegendItem(Color.LightGray, "REPOS / FERIE"))

        Me.Controls.Add(panelLegend)

        ' placer au dessus du header
        Me.Controls.SetChildIndex(panelLegend, 0)

    End Sub
    Private Function CreateLegendItem(color As Color, texte As String) As Panel

        Dim container As New Panel
        container.Width = 180
        container.Height = 25

        ' === Remplacer le cercle par un carré coloré ===
        Dim square As New Panel
        square.BackColor = color
        square.Size = New Size(18, 18) ' carré de 18x18 pixels
        square.Location = New Point(5, 4) ' positionner à gauche

        Dim lbl As New Label
        lbl.Text = texte
        lbl.AutoSize = True
        lbl.Location = New Point(28, 4)
        lbl.Font = New Font("Segoe UI", 9, FontStyle.Bold)

        container.Controls.Add(square)
        container.Controls.Add(lbl)

        Return container

    End Function
    Private Sub ExporterDataGridViewCSV(dgv As DataGridView)

        Try

            Dim sfd As New SaveFileDialog()
            sfd.Filter = "Fichier CSV (*.csv)|*.csv"
            sfd.FileName = "Historique_Pointage_Statistiques.csv"

            If sfd.ShowDialog() <> DialogResult.OK Then Exit Sub

            Dim sb As New System.Text.StringBuilder()

            ' =========================
            ' 1. CALCUL STATISTIQUES
            ' =========================
            Dim totalHeures As Double = 0
            Dim totalRetard As Integer = 0
            Dim totalAbsent As Integer = 0
            Dim totalLignes As Integer = 0

            For Each row As DataGridViewRow In dgv.Rows

                If row.IsNewRow Then Continue For

                totalLignes += 1

                ' Heures
                Dim h As Double = 0
                If Double.TryParse(row.Cells("Heures Travail").Value?.ToString(), h) Then
                    totalHeures += h
                End If

                ' Statut
                Dim statut As String = row.Cells("Statut Global").Value?.ToString().ToUpper()

                If statut = "EN RETARD" Then totalRetard += 1
                If statut = "ABSENT" Then totalAbsent += 1

            Next

            Dim heures As Integer = Math.Floor(totalHeures)
            Dim minutes As Integer = Math.Round((totalHeures - heures) * 60)

            Dim taux As Double = 0
            If totalLignes > 0 Then
                taux = ((totalLignes - totalAbsent) / totalLignes) * 100
            End If




            sb.AppendLine("===== DETAIL POINTAGES =====")

            ' =========================
            ' 3. EN-TÊTES TABLEAU
            ' =========================
            Dim headers As New List(Of String)

            For Each col As DataGridViewColumn In dgv.Columns
                headers.Add(col.HeaderText)
            Next

            sb.AppendLine(String.Join(";", headers))

            ' =========================
            ' 4. DONNÉES TABLEAU
            ' =========================
            For Each row As DataGridViewRow In dgv.Rows

                If row.IsNewRow Then Continue For

                Dim cells As New List(Of String)

                For Each cell As DataGridViewCell In row.Cells

                    Dim value As String = ""

                    If cell.Value IsNot Nothing Then
                        value = cell.Value.ToString()
                    End If

                    ' nettoyage CSV
                    value = value.Replace(";", ",").Replace(vbCrLf, " ")

                    cells.Add(value)

                Next

                sb.AppendLine(String.Join(";", cells))

            Next
            ' =========================
            ' 2. STATISTIQUES EN TÊTE
            ' =========================
            sb.AppendLine("")
            sb.AppendLine("===== STATISTIQUES GLOBALES =====")
            sb.AppendLine("Total heures;" & heures & " h " & minutes & " min")
            sb.AppendLine("Total retards (jours);" & totalRetard)
            sb.AppendLine("Total absences (jours);" & totalAbsent)
            sb.AppendLine("Taux de présence (%);" & Math.Round(taux, 2))

            ' =========================
            ' 5. SAUVEGARDE FICHIER
            ' =========================
            System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), System.Text.Encoding.UTF8)

            MessageBox.Show("Export CSV avec statistiques réussi !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Erreur export CSV : " & ex.Message)
        End Try

    End Sub
    Private Sub btnExporterCSV_Click(sender As Object, e As EventArgs) Handles btnExporterCSV.Click
        ExporterDataGridViewCSV(dgvHistorique)
    End Sub

    Private Sub cbFiltreStatut_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbFiltreStatut.SelectedIndexChanged
        ChargerHistorique()
    End Sub

    Private Sub dtpDateDebut_ValueChanged(sender As Object, e As EventArgs) Handles dtpDateDebut.ValueChanged

    End Sub
End Class