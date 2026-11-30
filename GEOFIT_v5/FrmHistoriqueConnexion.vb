Imports Npgsql
Imports System.Data
Imports System.Drawing

Public Class FrmHistoriqueConnexion
    Inherits BaseFormModern
    Private idOperateur As Integer

    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button
    Public Sub New(idOperateur As Integer)
        MyBase.New()
        Me.idOperateur = idOperateur
        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(idOperateur)

        ' Appliquer header dynamiquement
        SetHeader("Journal des connexions", nomComplet)

        InitializeComponent()
        ThemeManager.ApplyFormTheme(Me)


    End Sub

    ' Chargement du formulaire
    Private Sub FrmHistoriqueConnexion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' ===== CONFIGURATION DATA GRID HISTORIQUE =====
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
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48)   ' sombre
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .EnableHeadersVisualStyles = False

            ' Lignes normales
            .RowsDefaultCellStyle.BackColor = Color.White
            .RowsDefaultCellStyle.ForeColor = Color.Black
            .RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 45, 48)   ' bleu sombre pour sélection
            .RowsDefaultCellStyle.SelectionForeColor = Color.White

            ' Lignes alternées
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)

            ' Bordure
            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .RowTemplate.Height = 30


        End With


        ' Charger historique
        ChargerHistorique()
        CreerLegendConnexion()
        AddHandler dgvHistorique.CellFormatting, AddressOf dgvHistorique_CellFormatting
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
"GUIDE D’UTILISATION - HISTORIQUE DES CONNEXIONS" & vbCrLf & vbCrLf &
"📌 OBJECTIF :" & vbCrLf &
"Ce module permet de consulter l'historique des connexions des utilisateurs." & vbCrLf & vbCrLf &
"🔎 FILTRER LES DONNÉES :" & vbCrLf &
"1. Sélectionnez une date de début." & vbCrLf &
"2. Sélectionnez une date de fin." & vbCrLf &
"3. Cliquez sur 'Filtrer' pour afficher les résultats." & vbCrLf & vbCrLf &
"🔄 ACTUALISER :" & vbCrLf &
"- Cliquez sur 'Actualiser' pour recharger toutes les données." & vbCrLf &
"- Les filtres seront réinitialisés automatiquement." & vbCrLf & vbCrLf &
"📊 LECTURE DU TABLEAU :" & vbCrLf &
"- Matricule : identifiant de l'utilisateur" & vbCrLf &
"- Nom / Prénom : informations utilisateur" & vbCrLf &
"- Rôle : type d'accès (admin, user...)" & vbCrLf &
"- Date connexion : date et heure de connexion" & vbCrLf &
"- Statut : succès ou échec" & vbCrLf &
"- Adresse IP : machine utilisée" & vbCrLf & vbCrLf &
"🎨 SIGNIFICATION DES COULEURS :" & vbCrLf &
"🟩 Vert : Connexion réussie" & vbCrLf &
"🟥 Rouge : Échec de connexion" & vbCrLf & vbCrLf &
"⚠️ CONSEILS :" & vbCrLf &
"- Vérifiez régulièrement les échecs de connexion." & vbCrLf &
"- Des tentatives répétées peuvent indiquer un problème de sécurité." & vbCrLf & vbCrLf &
"💡 ASTUCE :" & vbCrLf &
"Utilisez les filtres de date pour analyser une période précise."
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


    Private Sub btnFiltrerDate_Click(sender As Object, e As EventArgs) Handles btnFiltrerDate.Click
        Dim dateDebut As DateTime = dtpDateDebut.Value
        Dim dateFin As DateTime = dtpDateFin.Value

        If dateDebut > dateFin Then
            MessageBox.Show("La date de début doit être inférieure ou égale à la date de fin.", "Erreur")
            Return
        End If

        ChargerHistorique(dateDebut, dateFin)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        Try
            ' Réinitialiser les dates pour afficher tout
            dtpDateDebut.Value = DateTime.Now.AddMonths(-1) ' exemple : début = 1 mois avant
            dtpDateFin.Value = DateTime.Now                ' fin = aujourd'hui

            ' Vider le DataGridView avant de recharger
            dgvHistorique.DataSource = Nothing
            dgvHistorique.Rows.Clear()

            ' Recharger toutes les données
            ChargerHistorique()

        Catch ex As Exception
            MessageBox.Show("Erreur lors de l'actualisation : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ' ============================== CHARGER HISTORIQUE ==============================
    Private Sub ChargerHistorique(Optional dateDebut As DateTime? = Nothing, Optional dateFin As DateTime? = Nothing)
        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                Dim sql As String = "
                SELECT 
                    l.matricule,
                    o.nom,
                    o.prenom,
                    l.role,
                    l.date_connexion,
                    l.statut,
                    l.adresse_ip
                FROM public.log_connexion l
                INNER JOIN public.operateur o ON o.matricule = l.matricule
            "

                If dateDebut.HasValue And dateFin.HasValue Then
                    sql &= " WHERE l.date_connexion BETWEEN @debut AND @fin "
                End If

                sql &= " ORDER BY l.date_connexion DESC"

                Using cmd As New NpgsqlCommand(sql, conn)
                    If dateDebut.HasValue And dateFin.HasValue Then
                        cmd.Parameters.AddWithValue("@debut", dateDebut.Value.Date)
                        cmd.Parameters.AddWithValue("@fin", dateFin.Value.Date.AddDays(1).AddSeconds(-1))
                    End If

                    Dim da As New NpgsqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)

                    dgvHistorique.DataSource = dt
                End Using

                ' Coloration selon statut + sombre
                ' Coloration selon statut
                For Each row As DataGridViewRow In dgvHistorique.Rows
                    If row.Cells("statut").Value IsNot Nothing Then
                        Dim statut As String = row.Cells("statut").Value.ToString().ToLower()
                        If statut.Contains("succ") Then
                            row.DefaultCellStyle.BackColor = Color.FromArgb(0, 122, 204)
                            row.DefaultCellStyle.ForeColor = Color.White
                        Else
                            row.DefaultCellStyle.BackColor = Color.FromArgb(220, 50, 50)
                            row.DefaultCellStyle.ForeColor = Color.White
                        End If
                    End If
                Next


            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CreerLegendConnexion()
        ' Panel pour la légende
        Dim panelLegend As New Panel()
        panelLegend.Size = New Size(130, 70)
        panelLegend.Location = New Point(dgvHistorique.Right + 70, 100)
        panelLegend.BorderStyle = BorderStyle.FixedSingle
        Me.Controls.Add(panelLegend)

        ' Statuts et couleurs
        Dim statutsColors As New Dictionary(Of String, Color) From {
        {"SUCCÈS", Color.LightGreen},
        {"ÉCHEC", Color.FromArgb(220, 50, 50)}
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
            ' Option 1 : même couleur que le rectangle
            ' lbl.ForeColor = statutsColors(statut)

            ' Option 2 : couleur fixe plus lisible (recommandée)
            lbl.ForeColor = Color.WhiteSmoke

            panelLegend.Controls.Add(lbl)

            yPos += 25
        Next
    End Sub






    Private Sub dgvHistorique_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
    ' Vérifier que c'est la colonne "statut"
    If dgvHistorique.Columns(e.ColumnIndex).Name.ToLower() = "statut" AndAlso e.Value IsNot Nothing Then
        Dim statut As String = e.Value.ToString().ToLower()

        Select Case True
            Case statut.Contains("succ")   ' succès
                    dgvHistorique.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightGreen
                    dgvHistorique.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.Black
                Case statut.Contains("éch")    ' échec
                dgvHistorique.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.FromArgb(220, 50, 50)
                dgvHistorique.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.White
            Case Else                       ' autre
                dgvHistorique.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.White
                dgvHistorique.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.Black
        End Select
    End If
End Sub
End Class
