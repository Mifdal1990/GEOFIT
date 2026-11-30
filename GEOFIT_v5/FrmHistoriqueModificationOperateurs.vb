Imports Npgsql
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FrmHistoriqueModificationOperateurs
    Inherits BaseFormModern

    Private id_Operateur As Integer
    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button


    ' ===== CONSTRUCTEUR =====
    Public Sub New(id_Operateur As Integer)
        MyBase.New()
        Me.id_Operateur = id_Operateur
        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(id_Operateur)

        ' Appliquer header dynamiquement
        SetHeader("Modifications", nomComplet)

        InitializeComponent()
        ThemeManager.ApplyFormTheme(Me)
    End Sub

    ' ===== LOAD FORM =====
    Private Sub FrmHistoriqueModificationOperateurs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' ===== CONFIGURATION DATA GRID =====
        With dgvHistorique
            .AutoGenerateColumns = True
            .ReadOnly = True
            .AllowUserToAddRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            .Font = New Font("Segoe UI", 10)
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .EnableHeadersVisualStyles = False
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)
            .RowsDefaultCellStyle.BackColor = Color.White
            .RowsDefaultCellStyle.ForeColor = Color.Black
            .RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 45, 48)
            .RowsDefaultCellStyle.SelectionForeColor = Color.White
            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .RowTemplate.Height = 30
        End With

        ' ===== CONFIGURATION FILTRES =====
        cbFiltreAction.DropDownStyle = ComboBoxStyle.DropDownList
        cbFiltreAction.Items.Clear()
        cbFiltreAction.Items.AddRange({"TOUS", "AJOUTER", "MODIFIER", "SUPPRIMER"})
        cbFiltreAction.SelectedIndex = 0

        dtpDateDebut.Value = DateTime.Now.AddMonths(-1)
        dtpDateFin.Value = DateTime.Now

        ' Charger données initiales
        ChargerHistorique()

        ' Créer légende
        CreerLegend()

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
"GUIDE D’UTILISATION DU FORMULAIRE D’HISTORIQUE DES MODIFICATIONS" & vbCrLf & vbCrLf &
"1. Sélectionnez un opérateur pour afficher son historique." & vbCrLf &
"2. Utilisez le filtre 'Action' pour sélectionner : TOUS, AJOUTER, MODIFIER, SUPPRIMER." & vbCrLf &
"3. Définissez la période avec les champs 'Date début' et 'Date fin' pour filtrer les modifications." & vbCrLf &
"4. Cliquez sur 'Filtrer' pour appliquer les critères." & vbCrLf &
"5. Cliquez sur 'Reset' pour réinitialiser les filtres et afficher tout l’historique." & vbCrLf &
"6. Les lignes sont colorées automatiquement selon le type d’action :" & vbCrLf &
"   - Vert clair : AJOUT" & vbCrLf &
"   - Bleu clair : MODIFICATION" & vbCrLf &
"   - Rouge clair : SUPPRESSION" & vbCrLf &
"7. Pour voir les détails, consultez les colonnes : 'Ancienne valeur', 'Nouvelle valeur', 'Modifié par', 'Date modification'." & vbCrLf &
"⚠️ Suivez l'ordre des étapes pour un usage correct."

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


    ' ===== CHARGER HISTORIQUE =====
    Private Sub ChargerHistorique(Optional action As String = "TOUS",
                                  Optional dateDebut As DateTime? = Nothing,
                                  Optional dateFin As DateTime? = Nothing)
        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()

                Dim sql As String =
            "SELECT 
                COALESCE(o.nom || ' ' || o.prenom, 'Inconnu') AS ""Opérateur modifié"",
                h.champ_modifie AS ""Action"",
                h.valeur_ancienne AS ""Ancienne valeur"",
                h.valeur_nouvelle AS ""Nouvelle valeur"",
                COALESCE(u.nom || ' ' || u.prenom, 'Système') AS ""Modifié par"",
                h.date_modif AS ""Date modification""
             FROM historique_operateur h
             LEFT JOIN operateur u ON u.id_operateur = h.id_utilisateur_modif
             LEFT JOIN operateur o ON o.id_operateur = h.id_operateur
             WHERE 1=1"

                ' ===== FILTRE ACTION =====
                If action <> "TOUS" Then
                    Select Case action
                        Case "AJOUTER"
                            sql &= " AND h.valeur_ancienne = 'N/A'"
                        Case "SUPPRIMER"
                            sql &= " AND h.valeur_nouvelle = 'INACTIF'"
                        Case "MODIFIER"
                            sql &= " AND h.valeur_ancienne <> 'N/A' AND h.valeur_nouvelle <> 'INACTIF'"
                    End Select
                End If

                ' ===== FILTRE DATES =====
                If dateDebut.HasValue Then sql &= " AND h.date_modif >= @dateDebut"
                If dateFin.HasValue Then sql &= " AND h.date_modif <= @dateFin"

                sql &= " ORDER BY h.date_modif DESC"

                Using cmd As New NpgsqlCommand(sql, conn)
                    If dateDebut.HasValue Then cmd.Parameters.AddWithValue("@dateDebut", dateDebut.Value)
                    If dateFin.HasValue Then cmd.Parameters.AddWithValue("@dateFin", dateFin.Value)

                    Using da As New NpgsqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        da.Fill(dt)
                        dgvHistorique.DataSource = dt
                    End Using
                End Using

                ' Formater la colonne date
                If dgvHistorique.Columns.Contains("Date modification") Then
                    dgvHistorique.Columns("Date modification").DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"
                    dgvHistorique.Columns("Date modification").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                End If

            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur chargement historique : " & ex.Message,
                        "Erreur",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===== COLORER LES LIGNES VIA ROW =====
    Private Sub ColorerLignes()
        For Each row As DataGridViewRow In dgvHistorique.Rows
            If row.IsNewRow Then Continue For

            Dim ancienne As String = If(row.Cells("Ancienne valeur").Value?.ToString(), "")
            Dim nouvelle As String = If(row.Cells("Nouvelle valeur").Value?.ToString(), "")

            ' AJOUT
            If ancienne = "N/A" Then
                row.DefaultCellStyle.BackColor = Color.LightGreen
                ' SUPPRESSION
            ElseIf nouvelle.ToUpper() = "INACTIF" Then
                row.DefaultCellStyle.BackColor = Color.LightCoral
                ' MODIFICATION
            Else
                row.DefaultCellStyle.BackColor = Color.LightBlue
            End If
        Next
    End Sub

    ' ===== FIXER LA LARGEUR DES COLONNES =====
    Private Sub FixerLargeurColonnes()
        If dgvHistorique.Columns.Count = 0 Then Return

        dgvHistorique.Columns("Opérateur modifié").Width = 180
        dgvHistorique.Columns("Action").Width = 100
        dgvHistorique.Columns("Ancienne valeur").Width = 150
        dgvHistorique.Columns("Nouvelle valeur").Width = 150
        dgvHistorique.Columns("Modifié par").Width = 150
        dgvHistorique.Columns("Date modification").Width = 130
    End Sub

    ' ===== EVENT DATA BINDING COMPLETE =====
    Private Sub dgvHistorique_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles dgvHistorique.DataBindingComplete
        ColorerLignes()
        FixerLargeurColonnes()
    End Sub

    ' ===== BOUTON FILTRER =====
    Private Sub btnFiltrer_Click(sender As Object, e As EventArgs) Handles btnFiltrer.Click
        ChargerHistorique(cbFiltreAction.SelectedItem.ToString(),
                          dtpDateDebut.Value,
                          dtpDateFin.Value)
    End Sub

    ' ===== BOUTON RESET =====
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        cbFiltreAction.SelectedIndex = 0
        dtpDateDebut.Value = DateTime.Now.AddMonths(-1)
        dtpDateFin.Value = DateTime.Now
        ChargerHistorique()
    End Sub

    ' ===== CRÉER LÉGENDE DYNAMIQUE =====
    Private Sub CreerLegend()
        Dim panelLegend As New Panel()
        panelLegend.Size = New Size(150, 90)
        panelLegend.Location = New Point(dgvHistorique.Right + 60, 80)
        panelLegend.BorderStyle = BorderStyle.FixedSingle
        Me.Controls.Add(panelLegend)

        ' Définir couleurs des cases et du texte
        Dim actionsColors As New Dictionary(Of String, Color) From {
        {"AJOUTER", Color.LightGreen},
        {"MODIFIER", Color.LightBlue},
        {"SUPPRIMER", Color.LightCoral}
    }

        Dim labelColors As New Dictionary(Of String, Color) From {
        {"AJOUTER", Color.Green},
        {"MODIFIER", Color.Blue},
        {"SUPPRIMER", Color.Red}
    }

        Dim yPos As Integer = 10
        For Each key In actionsColors.Keys
            ' Case de couleur
            Dim colorBox As New Panel()
            colorBox.BackColor = actionsColors(key)
            colorBox.Size = New Size(30, 20)
            colorBox.Location = New Point(10, yPos)
            panelLegend.Controls.Add(colorBox)

            ' Label avec couleur personnalisée
            Dim lbl As New Label()
            lbl.Text = key
            lbl.Location = New Point(50, yPos)
            lbl.AutoSize = True
            lbl.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            lbl.ForeColor = Color.WhiteSmoke
            ' <-- couleur du texte
            panelLegend.Controls.Add(lbl)

            yPos += 25
        Next
    End Sub

End Class