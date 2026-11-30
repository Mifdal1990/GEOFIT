Imports Npgsql
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FrmHistoriqueValidation
    Inherits BaseFormModern

    ' ================= VARIABLES =================
    Private id_Operateur As Integer
    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button


    ' ================= CONSTRUCTEUR =================
    Public Sub New(idOperateur As Integer)
        MyBase.New()
        Me.id_Operateur = idOperateur
        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(id_Operateur)

        ' Appliquer header dynamiquement
        SetHeader("Journal des validations", nomComplet)

        InitializeComponent()  ' Obligatoire
        ThemeManager.ApplyFormTheme(Me)

    End Sub

    ' ================= LOAD =================
    Private Sub FrmHistoriqueValidation_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' ===== CONFIGURATION DATA GRID =====
        With dgvHistorique
            .AutoGenerateColumns = True
            .ReadOnly = True
            .AllowUserToAddRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            .Font = New Font("Segoe UI", 10)

            ' Header
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .EnableHeadersVisualStyles = False

            ' Lignes normales
            .RowsDefaultCellStyle.BackColor = Color.White
            .RowsDefaultCellStyle.ForeColor = Color.Black
            .RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 45, 48)
            .RowsDefaultCellStyle.SelectionForeColor = Color.White

            ' Lignes alternées
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)

            ' Bordure et style
            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .RowTemplate.Height = 30
        End With

        ' ===== Configuration DatePickers =====
        dtpDateDebut.Format = DateTimePickerFormat.Short
        dtpDateFin.Format = DateTimePickerFormat.Short
        dtpDateDebut.Value = DateTime.Now.AddMonths(-1)
        dtpDateFin.Value = DateTime.Now

        ' Charger tout l'historique au démarrage
        ChargerHistorique()
        AddHandler dgvHistorique.CellFormatting, AddressOf dgvHistorique_CellFormatting
        CreerLegendStatuts()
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
    "GUIDE D’UTILISATION DU JOURNAL DES VALIDATIONS" & vbCrLf & vbCrLf &
    "1. Le tableau affiche toutes les demandes de congé avec leur statut final." & vbCrLf &
    "2. La colonne 'Demandeur' indique qui a soumis la demande." & vbCrLf &
    "3. La colonne 'Validateur' indique qui a traité la demande." & vbCrLf &
    "4. La colonne 'Statut' indique si la demande est 'VALIDÉE' ou 'REFUSÉE'." & vbCrLf &
    "5. Les colonnes 'Date demande' et 'Date validation' affichent les dates correspondantes." & vbCrLf &
    "6. Vous pouvez filtrer les demandes par période en sélectionnant les dates de début et de fin, puis en cliquant sur 'Filtrer'." & vbCrLf &
    "7. Les lignes sont colorées automatiquement : vert pour 'VALIDÉ', saumon pour 'REFUSÉ', blanc pour les autres statuts." & vbCrLf &
    "8. La légende à droite du tableau vous permet de comprendre rapidement les couleurs des statuts." & vbCrLf &
    "⚠️ Vérifiez toujours que la date de début est antérieure ou égale à la date de fin avant de filtrer."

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

    Private Sub dgvHistorique_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        ' Vérifier que c'est la colonne "statut_final"
        If dgvHistorique.Columns(e.ColumnIndex).Name.ToLower() = "statut_final" AndAlso e.Value IsNot Nothing Then
            Select Case e.Value.ToString().Trim().ToUpper()
                Case "VALIDÉ"
                    dgvHistorique.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightGreen
                Case "REFUSÉ"
                    dgvHistorique.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightSalmon
                Case Else
                    dgvHistorique.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.White
            End Select
        End If
    End Sub
    Private Sub CreerLegendStatuts()
        Dim panelLegend As New Panel()
        panelLegend.Size = New Size(140, 70)
        panelLegend.Location = New Point(dgvHistorique.Right + 60, 135)
        panelLegend.BorderStyle = BorderStyle.FixedSingle
        Me.Controls.Add(panelLegend)

        ' Statuts et couleurs
        Dim statutsColors As New Dictionary(Of String, Color) From {
        {"VALIDÉ", Color.LightGreen},
        {"REFUSÉ", Color.LightSalmon}
    }

        Dim yPos As Integer = 10
        For Each statut In statutsColors.Keys
            ' Rectangle de couleur
            Dim colorBox As New Panel()
            colorBox.BackColor = statutsColors(statut)
            colorBox.Size = New Size(30, 20)
            colorBox.Location = New Point(10, yPos)
            panelLegend.Controls.Add(colorBox)

            ' Label
            Dim lbl As New Label()
            lbl.Text = statut
            lbl.Location = New Point(50, yPos)
            lbl.AutoSize = True
            lbl.Font = New Font("Segoe UI", 10, FontStyle.Bold)

            ' ===== Changer la couleur du texte =====
            lbl.ForeColor = Color.WhiteSmoke ' texte de la même couleur que le rectangle
            ' ou pour une couleur fixe plus lisible : lbl.ForeColor = Color.Black

            panelLegend.Controls.Add(lbl)

            yPos += 25
        Next
    End Sub

    ' ================= CHARGER L'HISTORIQUE =================
    Private Sub ChargerHistorique(Optional dateDebut As DateTime? = Nothing,
                                  Optional dateFin As DateTime? = Nothing)

        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()

                ' Requête avec demandeur et validateur
                Dim sql As String =
                "SELECT 
                    h.id_hist,
                    o_dem.nom || ' ' || o_dem.prenom AS demandeur,
                    o_val.nom || ' ' || o_val.prenom AS validateur,
                    h.statut_final,
                    h.date_demande,
                    h.date_validation
                 FROM historique_conge h
                 JOIN demande_conge d ON d.id_demande = h.id_demande
                 JOIN operateur o_dem ON o_dem.id_operateur = d.id_operateur
                 JOIN operateur o_val ON o_val.id_operateur = h.id_validateur
                 WHERE 1=1"

                ' Filtre par date si fourni
                If dateDebut.HasValue AndAlso dateFin.HasValue Then
                    sql &= " AND h.date_demande >= @date_debut AND h.date_demande < @date_fin"
                End If

                sql &= " ORDER BY h.date_validation DESC"

                Using cmd As New NpgsqlCommand(sql, conn)
                    If dateDebut.HasValue AndAlso dateFin.HasValue Then
                        cmd.Parameters.AddWithValue("@date_debut", dateDebut.Value.Date)
                        ' On ajoute 1 jour pour inclure toute la journée finale
                        cmd.Parameters.AddWithValue("@date_fin", dateFin.Value.Date.AddDays(1))
                    End If

                    Using reader = cmd.ExecuteReader()
                        Dim dt As New DataTable()
                        dt.Load(reader)
                        dgvHistorique.DataSource = Nothing
                        dgvHistorique.DataSource = dt
                    End Using
                End Using
            End Using

            ' Renommer colonnes pour plus de clarté
            If dgvHistorique.Columns.Contains("id_hist") Then dgvHistorique.Columns("id_hist").Visible = False
            If dgvHistorique.Columns.Contains("demandeur") Then dgvHistorique.Columns("demandeur").HeaderText = "Demandeur"
            If dgvHistorique.Columns.Contains("validateur") Then dgvHistorique.Columns("validateur").HeaderText = "Validateur"
            If dgvHistorique.Columns.Contains("statut_final") Then dgvHistorique.Columns("statut_final").HeaderText = "Statut"
            If dgvHistorique.Columns.Contains("date_demande") Then dgvHistorique.Columns("date_demande").HeaderText = "Date demande"
            If dgvHistorique.Columns.Contains("date_validation") Then dgvHistorique.Columns("date_validation").HeaderText = "Date validation"

        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement de l'historique : " & ex.Message,
                            "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ================= BOUTON FILTRER =================
    Private Sub btnFiltrer_Click(sender As Object, e As EventArgs) Handles btnFiltrer.Click
        Dim dateDebut As Date = dtpDateDebut.Value.Date
        Dim dateFin As Date = dtpDateFin.Value.Date

        If dateDebut > dateFin Then
            MessageBox.Show("La date de début doit être antérieure à la date de fin.",
                            "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Charger l'historique avec filtre
        ChargerHistorique(dateDebut, dateFin)
    End Sub





End Class
