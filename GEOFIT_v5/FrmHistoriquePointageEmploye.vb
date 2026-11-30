Imports Npgsql
Imports System.Data
Imports System.Drawing

Public Class FrmHistoriquePointageEmploye
    Inherits BaseFormModern

    Private idOperateur As Integer
    Private lblTotalHeures As Label
    Private lblTotalRetard As Label
    Private lblTotalAbsent As Label
    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button

    '================ CONSTRUCTEUR DESIGNER =================
    Public Sub New()
        InitializeComponent()
    End Sub

    '================ CONSTRUCTEUR APPLICATION =================
    Public Sub New(idOperateur As Integer)
        InitializeComponent()
        Me.idOperateur = idOperateur


    End Sub

    '================ LOAD =================
    Private Sub FrmHistoriquePointageEmploye_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If idOperateur <> 0 Then
            Dim nomComplet As String = DBHelper.GetNomCompletOperateur(idOperateur)
            SetHeader("Journal de pointage", nomComplet)
        End If

        dtpDateDebut.Value = DateTime.Now.AddDays(-7)
        dtpDateFin.Value = DateTime.Now

        ' Labels statistiques
        lblTotalHeures = New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 14, FontStyle.Bold),
            .ForeColor = Color.Red,
            .Text = "Total Heures : 0"
        }

        lblTotalRetard = New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 14, FontStyle.Bold),
            .ForeColor = Color.Orange,
            .Text = "Total Retard : 0"
        }

        lblTotalAbsent = New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 14, FontStyle.Bold),
            .ForeColor = Color.DarkRed,
            .Text = "Total Absences : 0"
        }

        Me.Controls.Add(lblTotalHeures)
        Me.Controls.Add(lblTotalRetard)
        Me.Controls.Add(lblTotalAbsent)

        ' Créer le bouton Aide à gauche
        btnAide = New Button With {
    .Text = "?",
    .Width = 40,
    .Height = 30,
    .Location = New Point(5, 115) ' <-- 10 pixels du bord gauche et 10 pixels du haut
}
        AddHandler btnAide.Click, AddressOf BtnAide_Click

        Me.Controls.Add(btnAide)
        btnAide.BringToFront()

        StyliserDGV()
        ChargerHistorique()
        PositionLabels()

        ThemeManager.ApplyFormTheme(Me)
        CreerLegendeStatut()
        CreerOverlayAide()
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

        rtbAide.Text = "GUIDE D’UTILISATION DE L’HISTORIQUE DE POINTAGE" & vbCrLf & vbCrLf &
            "1. Sélectionnez la période à afficher :" & vbCrLf &
            "   - Date début : choisissez la première date" & vbCrLf &
            "   - Date fin   : choisissez la dernière date" & vbCrLf & vbCrLf &
            "2. Cliquez sur 'Filtrer' pour afficher les pointages de la période sélectionnée." & vbCrLf &
            "3. Cliquez sur 'Actualiser' pour réinitialiser les dates et afficher les 7 derniers jours." & vbCrLf & vbCrLf &
            "Les colonnes 'Heures Travail', 'Statut Global', et les codes couleur sont calculés automatiquement." & vbCrLf &
            "Suivez l’ordre des étapes pour une utilisation correcte."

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
    '================ POSITION LABELS =================
    Private Sub PositionLabels()

        lblTotalHeures.Location = New Point(dgvHistorique.Left, dgvHistorique.Bottom + 10)
        lblTotalRetard.Location = New Point(dgvHistorique.Left + 300, dgvHistorique.Bottom + 10)
        lblTotalAbsent.Location = New Point(dgvHistorique.Left + 600, dgvHistorique.Bottom + 10)

    End Sub

    '================ STYLE DATAGRIDVIEW =================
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
            .AutoGenerateColumns = True

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 11, FontStyle.Bold)
            .ColumnHeadersHeight = 40

            .DefaultCellStyle.Font = New Font("Segoe UI", 10)
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250)

        End With

    End Sub

    '================ CHARGER HISTORIQUE =================
    '================ CHARGER HISTORIQUE =================
    Private Sub ChargerHistorique()

        Try

            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                ' Vérifier si le mode Ramadan est actif
                Dim ramadanActif As Boolean = False
                Using cmdRamadan As New NpgsqlCommand("SELECT ramadan_actif FROM parametre_global LIMIT 1", conn)
                    Dim res = cmdRamadan.ExecuteScalar()
                    If res IsNot Nothing Then ramadanActif = Convert.ToBoolean(res)
                End Using

                Dim sql As String = "
WITH dates AS (
    SELECT generate_series(@debut::date,@fin::date,'1 day')::date AS date_pointage
),
base AS (
    SELECT
        o.id_operateur,
        o.nom,
        o.prenom,
        d.date_pointage,

        MIN(CASE WHEN p.type_pointage='ENTREE_MATIN' THEN p.heure END) entree_matin,
        MAX(CASE WHEN p.type_pointage='SORTIE_DEJEUNER' THEN p.heure END) sortie_dejeuner,
        MIN(CASE WHEN p.type_pointage='ENTREE_DEJEUNER' THEN p.heure END) entree_dejeuner,
        MAX(CASE WHEN p.type_pointage='SORTIE_FIN' THEN p.heure END) sortie_fin,

        ph.heure_entree,
        ph.heure_sortie,

        jf.date_ferie,
        jf.description ferie_description,

        EXTRACT(DOW FROM d.date_pointage) AS jour_semaine

    FROM operateur o
    CROSS JOIN dates d
    LEFT JOIN pointage p
        ON p.id_operateur=o.id_operateur
        AND p.date_pointage=d.date_pointage
    LEFT JOIN parametrehorairetravail ph
        ON ph.jour=EXTRACT(DOW FROM d.date_pointage)::int
        AND ph.mode=CASE WHEN @ramadan THEN 'RAMADAN' ELSE 'NORMAL' END
    LEFT JOIN jours_feries jf
        ON jf.date_ferie=d.date_pointage
    WHERE o.id_operateur=@id
    GROUP BY
        o.id_operateur,
        o.nom,
        o.prenom,
        d.date_pointage,
        ph.heure_entree,
        ph.heure_sortie,
        jf.date_ferie,
        jf.description
)
SELECT
    (nom||' '||prenom) AS ""Employé"",
    date_pointage AS ""Date"",
    ferie_description AS ""Jour Férié"",
    entree_matin::time AS ""Entrée Matin"",
    sortie_dejeuner::time AS ""Sortie Déjeuner"",
    entree_dejeuner::time AS ""Entrée Déjeuner"",
    sortie_fin::time AS ""Sortie Fin"",
    heure_entree::time AS ""Heure Entree"",
    ROUND(
        CASE
            WHEN date_ferie IS NOT NULL THEN 0
            WHEN (@ramadan AND jour_semaine=0) THEN 0         -- Dimanche repos pendant Ramadan
            WHEN (NOT @ramadan AND jour_semaine IN (0,6)) THEN 0 -- Samedi+Dimanche repos en mode normal
            WHEN entree_matin IS NOT NULL AND sortie_fin IS NOT NULL THEN
                (EXTRACT(EPOCH FROM(sortie_fin-entree_matin)) - COALESCE(EXTRACT(EPOCH FROM(entree_dejeuner-sortie_dejeuner)),0))/3600
            ELSE 0
        END,2
    ) AS ""Heures Travail"",
    CASE
        WHEN date_ferie IS NOT NULL THEN 'FERIE'
        WHEN (@ramadan AND jour_semaine=0) THEN 'REPOS'           -- Dimanche repos
        WHEN (NOT @ramadan AND jour_semaine IN (0,6)) THEN 'REPOS' -- Samedi+Dimanche repos
        WHEN entree_matin IS NULL THEN 'ABSENT'
        WHEN entree_matin::time > (heure_entree::time + interval '4 minutes 59 seconds') THEN 'EN RETARD'
        ELSE 'A L HEURE'
    END AS ""Statut Global""
FROM base
ORDER BY date_pointage;
"

                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", idOperateur)
                    cmd.Parameters.AddWithValue("@debut", NpgsqlTypes.NpgsqlDbType.Date, dtpDateDebut.Value.Date)
                    cmd.Parameters.AddWithValue("@fin", NpgsqlTypes.NpgsqlDbType.Date, dtpDateFin.Value.Date)
                    cmd.Parameters.AddWithValue("@ramadan", ramadanActif)

                    Dim adapter As New NpgsqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    dgvHistorique.DataSource = dt
                End Using

            End Using

            ' Calculer les statistiques après le chargement
            CalculStatistiques()

        Catch ex As Exception
            MessageBox.Show("Erreur chargement : " & ex.Message)
        End Try

    End Sub

    '================ CALCUL STATISTIQUES =================
    Private Sub CalculStatistiques()


        ' Sécuriser le DataGridView
        dgvHistorique.EndEdit()
        Application.DoEvents()

        Dim totalHeures As Decimal = 0D
        Dim totalRetardMinutes As Integer = 0
        Dim totalAbsent As Integer = 0

        For Each row As DataGridViewRow In dgvHistorique.Rows

            If row.IsNewRow Then Continue For

            Dim statut As String = ""

            '================ STATUT =================
            If row.Cells("Statut Global").Value IsNot Nothing AndAlso
       row.Cells("Statut Global").Value IsNot DBNull.Value Then

                statut = row.Cells("Statut Global").Value.ToString().Trim()

            End If

            '================ HEURES =================
            Dim heures As Decimal = 0D

            If row.Cells("Heures Travail").Value IsNot Nothing AndAlso
       row.Cells("Heures Travail").Value IsNot DBNull.Value Then

                Decimal.TryParse(row.Cells("Heures Travail").Value.ToString(), heures)

            End If

            totalHeures += heures


            '================ RETARD =================
            If statut = "EN RETARD" Then

                If row.Cells("Entrée Matin").Value IsNot Nothing AndAlso
           row.Cells("Entrée Matin").Value IsNot DBNull.Value AndAlso
           row.Cells("Heure Entree").Value IsNot Nothing AndAlso
           row.Cells("Heure Entree").Value IsNot DBNull.Value Then

                    Try
                        Dim entreeMatin As TimeSpan
                        Dim heurePrevue As TimeSpan

                        ' Entrée matin
                        If TypeOf row.Cells("Entrée Matin").Value Is TimeSpan Then
                            entreeMatin = CType(row.Cells("Entrée Matin").Value, TimeSpan)
                        ElseIf TypeOf row.Cells("Entrée Matin").Value Is DateTime Then
                            entreeMatin = CType(row.Cells("Entrée Matin").Value, DateTime).TimeOfDay
                        Else
                            entreeMatin = TimeSpan.Parse(row.Cells("Entrée Matin").Value.ToString())
                        End If

                        ' Heure prévue
                        If TypeOf row.Cells("Heure Entree").Value Is TimeSpan Then
                            heurePrevue = CType(row.Cells("Heure Entree").Value, TimeSpan)
                        ElseIf TypeOf row.Cells("Heure Entree").Value Is DateTime Then
                            heurePrevue = CType(row.Cells("Heure Entree").Value, DateTime).TimeOfDay
                        Else
                            heurePrevue = TimeSpan.Parse(row.Cells("Heure Entree").Value.ToString())
                        End If

                        Dim diff As TimeSpan = entreeMatin - heurePrevue

                        If diff.TotalMinutes > 0 Then
                            totalRetardMinutes += CInt(diff.TotalMinutes)
                        End If

                    Catch ex As Exception
                        ' Ignorer erreur conversion
                    End Try

                End If

            End If


            '================ ABSENCE =================
            If statut = "ABSENT" Then
                totalAbsent += 1
            End If

        Next


        '================ FORMAT HEURES =================

        Dim tsHeures As TimeSpan = TimeSpan.FromHours(CDbl(totalHeures))
        Dim tsRetard As TimeSpan = TimeSpan.FromMinutes(totalRetardMinutes)

        ' Format sans limite 24h
        Dim heuresFormat As String =
    Math.Floor(tsHeures.TotalHours).ToString("00") & ":" &
    tsHeures.Minutes.ToString("00")

        Dim retardFormat As String =
    Math.Floor(tsRetard.TotalHours).ToString("00") & ":" &
    tsRetard.Minutes.ToString("00")


        '================ AFFICHAGE =================
        lblTotalHeures.Text = "Total Heures : " & heuresFormat
        lblTotalRetard.Text = "Total Retard : " & retardFormat
        lblTotalAbsent.Text = "Total Absences : " & totalAbsent


    End Sub

    '================ COLORATION STATUT =================
    Private Sub dgvHistorique_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvHistorique.CellFormatting

        If dgvHistorique.Columns(e.ColumnIndex).Name = "Statut Global" AndAlso e.Value IsNot Nothing Then

            Dim statut As String = e.Value.ToString()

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

                Case "FERIE"
                    bgColor = Color.LightBlue

                Case "REPOS"
                    bgColor = Color.LightGray

            End Select

            dgvHistorique.Rows(e.RowIndex).DefaultCellStyle.BackColor = bgColor
            dgvHistorique.Rows(e.RowIndex).DefaultCellStyle.ForeColor = fgColor

        End If

    End Sub

    '================ FILTRER =================
    Private Sub btnFiltrer_Click(sender As Object, e As EventArgs) Handles btnFiltrer.Click
        ChargerHistorique()
    End Sub

    '================ ACTUALISER =================
    Private Sub btnActualiser_Click(sender As Object, e As EventArgs) Handles btnActualiser.Click

        dtpDateDebut.Value = DateTime.Now.AddDays(-7)
        dtpDateFin.Value = DateTime.Now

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

        Dim circle As New CircleColor
        circle.BackColor = color
        circle.Location = New Point(5, 5)

        Dim lbl As New Label
        lbl.Text = texte
        lbl.AutoSize = True
        lbl.Location = New Point(28, 4)
        lbl.Font = New Font("Segoe UI", 9, FontStyle.Bold)

        container.Controls.Add(circle)
        container.Controls.Add(lbl)

        Return container

    End Function
End Class