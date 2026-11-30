Imports Npgsql
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FrmGestionProjetAdmin
    Inherits BaseFormModern

    Private id_Operateur As Integer
    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button


    ' ===== CONSTRUCTEUR =====
    Public Sub New(idOperateur As Integer)
        MyBase.New()
        Me.id_Operateur = idOperateur

        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(id_Operateur)
        SetHeader("Gestion des Projets", nomComplet)

        InitializeComponent()
        ThemeManager.ApplyFormTheme(Me)
        AddHandler dgvProjets.DataBindingComplete, AddressOf dgvProjets_DataBindingComplete
    End Sub

    ' ===== LOAD =====
    Private Sub FrmGestionProjetAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Créer la légende en haut
        CreerLegendeStatut()

        ' Filtre statut
        cbFiltreStatut.DropDownStyle = ComboBoxStyle.DropDownList
        cbFiltreStatut.Items.Clear()
        cbFiltreStatut.Items.AddRange({"Tous", "En cours", "Terminé", "Suspendu"})
        cbFiltreStatut.SelectedIndex = 0

        ChargerProjets()
        CreerOverlayAide()  ' Toujours créer l'overlay avant le bouton
        CreerBoutonAide()   ' Ensuite créer le bouton Aide
        ' 👉 AJOUT IMPORTANT
        Dim roleOperateur As String = DBHelper.GetRoleOperateur(id_Operateur)
        AppliquerRestrictions(roleOperateur)
        ChargerServices()
        txtFiltreNom.Text = ""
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
    Private Sub AppliquerRestrictions(role As String)

        If role = "EMPLOYE_N1" Then
            btnAjouter.Visible = False
            btnModifier.Visible = False
            btnSupprimer.Visible = False
            btnGestionLots.Visible = False
            btnAffecterOperateurs.Visible = True
        End If

    End Sub
    Private Sub dgvProjets_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs)
        ColorerDataGridView()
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
"GUIDE D’UTILISATION DU FORMULAIRE DE GESTION DES PROJETS" & vbCrLf & vbCrLf &
"1. Sélectionnez un projet dans la grille pour effectuer une action." & vbCrLf &
"2. Pour filtrer les projets :" & vbCrLf &
"   - Saisissez un nom de projet dans le champ 'Filtrer par nom'." & vbCrLf &
"   - Sélectionnez un statut dans le menu déroulant 'Filtre Statut'." & vbCrLf &
"   - Cliquez sur 'Filtrer' pour appliquer les critères." & vbCrLf &
"3. Cliquez sur 'Refresh' pour réinitialiser les filtres et recharger tous les projets." & vbCrLf &
"4. Pour ajouter un nouveau projet :" & vbCrLf &
"   - Cliquez sur 'Ajouter'." & vbCrLf &
"   - Remplissez les informations dans la fenêtre qui s'affiche." & vbCrLf &
"   - Cliquez sur 'Enregistrer' pour créer le projet." & vbCrLf &
"5. Pour modifier un projet existant :" & vbCrLf &
"   - Sélectionnez le projet dans la grille." & vbCrLf &
"   - Cliquez sur 'Modifier'." & vbCrLf &
"   - Modifiez les champs nécessaires et cliquez sur 'Enregistrer'." & vbCrLf &
"6. Pour supprimer un projet :" & vbCrLf &
"   - Sélectionnez le projet." & vbCrLf &
"   - Cliquez sur 'Supprimer' et confirmez la suppression." & vbCrLf &
"7. Pour gérer les lots et sous-lots : cliquez sur 'Gestion Lots' après avoir sélectionné un projet." & vbCrLf &
"8. Pour affecter des opérateurs : cliquez sur 'Affecter Opérateurs' après avoir sélectionné un projet." & vbCrLf &
"9. La grille utilise un code couleur pour l’état des projets :" & vbCrLf &
"   - Vert clair : À l'heure" & vbCrLf &
"   - Orange : Bientôt en retard (moins de 7 jours avant la fin)" & vbCrLf &
"   - Rouge indien : En retard (date de fin dépassée)" & vbCrLf &
"   - Jaune : Erreur ou données inconnues" & vbCrLf &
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
     .Location = New Point(5, 113) ' Position à gauche
 }
        btnAide.FlatAppearance.BorderColor = Color.Gray

        AddHandler btnAide.Click, Sub(s, e)
                                      panelOverlay.Visible = True
                                      panelOverlay.BringToFront()
                                  End Sub

        Me.Controls.Add(btnAide)
        btnAide.BringToFront()
    End Sub


    ' ================= FILTRER =================
    Private Sub btnFiltrer_Click(sender As Object, e As EventArgs) Handles btnFiltrer.Click

        Dim statut = ""
        Dim idService As Integer? = Nothing

        If cbFiltreStatut.SelectedItem IsNot Nothing AndAlso cbFiltreStatut.SelectedItem.ToString <> "Tous" Then
            statut = cbFiltreStatut.SelectedItem.ToString
        End If

        If cbServicemaroc.SelectedIndex <> -1 Then
            idService = CInt(cbServicemaroc.SelectedValue)
        End If

        ChargerProjets(txtFiltreNom.Text.Trim, statut, idService)

    End Sub
    ' ================= REFRESH =================
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtFiltreNom.Clear()
        cbFiltreStatut.SelectedIndex = 0
        ChargerProjets()
    End Sub

    ' ================= AJOUTER =================
    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        Dim overlay As New FrmOverlay(id_Operateur)
        overlay.Show(Me)
        Dim frm As New FrmAjouterProjet(id_Operateur)
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.ShowDialog(overlay)
        overlay.Close()
        ChargerProjets()
    End Sub

    ' ================= MODIFIER =================
    Private Sub btnModifier_Click(sender As Object, e As EventArgs) Handles btnModifier.Click
        If dgvProjets.CurrentRow Is Nothing Then Exit Sub
        Dim id As Integer = CInt(dgvProjets.CurrentRow.Cells("id_projet").Value)
        Dim overlay As New FrmOverlay(id_Operateur)
        overlay.Show(Me)
        Dim frm As New FrmModifierProjet(id, id_Operateur)
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.ShowDialog(overlay)
        overlay.Close()
        ChargerProjets()
    End Sub

    ' ================= SUPPRIMER =================
    Private Sub btnSupprimer_Click(sender As Object, e As EventArgs) Handles btnSupprimer.Click
        If dgvProjets.CurrentRow Is Nothing Then Exit Sub
        Dim id As Integer = CInt(dgvProjets.CurrentRow.Cells("id_projet").Value)

        If MessageBox.Show("Voulez-vous supprimer ce projet ?", "Confirmation",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Using conn As NpgsqlConnection = DbConnection.GetConnection()
                    conn.Open()
                    Dim sql As String = "DELETE FROM projet WHERE id_projet=@id"
                    Using cmd As New NpgsqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show("Projet supprimé avec succès")
                ChargerProjets()
            Catch ex As Exception
                MessageBox.Show("Erreur suppression : " & ex.Message)
            End Try
        End If
    End Sub

    ' ================= GESTION LOTS =================
    Private Sub btnGestionLots_Click(sender As Object, e As EventArgs) Handles btnGestionLots.Click
        If dgvProjets.CurrentRow Is Nothing Then
            MessageBox.Show("Veuillez sélectionner un projet")
            Exit Sub
        End If
        Dim idProjet As Integer = CInt(dgvProjets.CurrentRow.Cells("id_projet").Value)
        Dim overlay As New FrmOverlay(id_Operateur)
        overlay.Show(Me)
        Dim frm As New frmGestionLotSouLot(idProjet, id_Operateur)
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.ShowDialog(overlay)
        overlay.Close()
    End Sub

    ' ================= AFFECTER OPERATEURS =================
    Private Sub btnAffecterOperateurs_Click(sender As Object, e As EventArgs) Handles btnAffecterOperateurs.Click
        If dgvProjets.CurrentRow Is Nothing Then
            MessageBox.Show("Veuillez sélectionner un projet", "Information")
            Exit Sub
        End If
        Dim idProjet As Integer = CInt(dgvProjets.CurrentRow.Cells("id_projet").Value)
        Dim overlay As New FrmOverlay(id_Operateur)
        overlay.Show(Me)
        Dim frm As New FrmAffecterOperateurs(idProjet, id_Operateur)
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.ShowDialog(overlay)
        overlay.Close()
    End Sub

    ' ================= CHARGER PROJETS =================
    Private Sub ChargerProjets(Optional filtreNom As String = "",
                            Optional filtreStatut As String = "",
                            Optional idService As Integer? = Nothing)

        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                Dim roleOperateur As String = DBHelper.GetRoleOperateur(id_Operateur)

                Dim sql As String =
"SELECT p.id_projet,
        p.code_analytique,
        p.nom_projet,
        s.nom_service AS service,
        p.site AS Site,
        p.etablissement,
        o.nom || ' ' || o.prenom AS responsable,
        p.nombre_jours_prevu,
        p.statut,
        p.nom_responsable_france,
        p.email_responsable_france,
        p.date_creation,
        p.date_fin_prevue,
        COALESCE(string_agg(oa.nom || ' ' || oa.prenom, ', '), '') AS utilisateurs_autorises
 FROM projet p
 LEFT JOIN operateur o ON o.id_operateur = p.responsable_id
 LEFT JOIN projet_operateur_autorise poa ON poa.id_projet = p.id_projet
 LEFT JOIN service s ON s.id_service = p.id_service
 LEFT JOIN operateur oa ON oa.id_operateur = poa.id_operateur
 WHERE 1=1 "

                ' ================= FILTRES DYNAMIQUES =================
                Dim conditions As New List(Of String)

                If filtreNom <> "" Then
                    conditions.Add("p.nom_projet ILIKE @nom")
                End If

                If filtreStatut <> "" Then
                    conditions.Add("p.statut = @statut")
                End If

                If idService.HasValue Then
                    conditions.Add("p.id_service = @idService")
                End If

                If roleOperateur = "EMPLOYE_N1" Then
                    conditions.Add("p.responsable_id = @idOp")
                End If

                If conditions.Count > 0 Then
                    sql &= " AND " & String.Join(" AND ", conditions)
                End If
                ' =====================================================

                sql &= " GROUP BY p.id_projet, o.nom, o.prenom, s.nom_service
                     ORDER BY p.id_projet"

                Using cmd As New NpgsqlCommand(sql, conn)

                    ' ================= PARAMÈTRES =================
                    If filtreNom <> "" Then
                        cmd.Parameters.AddWithValue("@nom", "%" & filtreNom & "%")
                    End If

                    If filtreStatut <> "" Then
                        cmd.Parameters.AddWithValue("@statut", filtreStatut)
                    End If

                    If idService.HasValue Then
                        cmd.Parameters.AddWithValue("@idService", idService.Value)
                    End If

                    If roleOperateur = "EMPLOYE_N1" Then
                        cmd.Parameters.AddWithValue("@idOp", id_Operateur)
                    End If
                    ' ==============================================

                    Dim dt As New DataTable()
                    Dim da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)

                    ' Calcul automatique date_fin_prevue si NULL
                    For Each row As DataRow In dt.Rows
                        If IsDBNull(row("date_fin_prevue")) AndAlso
                       Not IsDBNull(row("date_creation")) AndAlso
                       Not IsDBNull(row("nombre_jours_prevu")) Then

                            row("date_fin_prevue") =
                            CDate(row("date_creation")).AddDays(CDbl(row("nombre_jours_prevu")))
                        End If
                    Next

                    dgvProjets.DataSource = dt
                    ConfigurerDataGridView()
                    ColorerDataGridView()

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur de chargement : " & ex.Message)
        End Try

    End Sub
    ' ================= CONFIGURATION DATAGRIDVIEW =================
    Private Sub ConfigurerDataGridView()
        With dgvProjets
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .AllowUserToAddRows = False
            .ReadOnly = True
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .BorderStyle = BorderStyle.None
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .ColumnHeadersHeight = 40
            .BackgroundColor = Color.White
            .DefaultCellStyle.BackColor = Color.White
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.Font = New Font("Segoe UI", 9)
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245)
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 45, 48)
            .DefaultCellStyle.SelectionForeColor = Color.White
            .GridColor = Color.LightGray

            Dim colonnes = New Dictionary(Of String, String) From {
                {"id_projet", "ID"},
                {"code_analytique", "Code analytique"},
                {"responsable", "Responsable"},
                {"nombre_jours_prevu", "Jours"},
                {"statut", "Statut"},
                {"etablissement", "Service FRANCE"},
                {"service", "Service MAROC"},
                {"site", "Site"},
                {"nom_projet", "Nom projet"},
                {"nom_responsable_france", "Nom Responsable France"},
                {"email_responsable_france", "Email Responsable France"},
                {"date_creation", "Date création"},
                {"date_fin_prevue", "Fin prévue"},
                {"utilisateurs_autorises", "Utilisateurs Autorisés"}
            }

            For Each col In colonnes
                If .Columns.Contains(col.Key) Then
                    .Columns(col.Key).HeaderText = col.Value
                End If
            Next

            If .Columns.Contains("id_projet") Then
                .Columns("id_projet").Visible = False
            End If
        End With
    End Sub

    ' ================= COLORATION DES LIGNES =================
    Private Sub ColorerDataGridView()
        Dim aujourdHui As Date = Date.Today
        For Each row As DataGridViewRow In dgvProjets.Rows
            If row.IsNewRow Then Continue For

            Try
                Dim colorBack As Color = Color.LightGreen
                Dim colorFore As Color = Color.Black

                If dgvProjets.Columns.Contains("date_fin_prevue") Then
                    Dim dateFinObj = row.Cells("date_fin_prevue").Value
                    Dim dateFin As Date
                    If dateFinObj IsNot Nothing AndAlso Date.TryParse(dateFinObj.ToString(), dateFin) Then
                        Dim joursRestants As Integer = (dateFin - aujourdHui).Days
                        If joursRestants < 0 Then
                            colorBack = Color.IndianRed
                            colorFore = Color.White
                        ElseIf joursRestants <= 7 Then
                            colorBack = Color.Orange
                            colorFore = Color.Black
                        End If
                    End If
                End If

                row.DefaultCellStyle.BackColor = colorBack
                row.DefaultCellStyle.ForeColor = colorFore
            Catch ex As Exception
                row.DefaultCellStyle.BackColor = Color.Yellow
                row.DefaultCellStyle.ForeColor = Color.Black
            End Try
        Next
    End Sub

    ' ================= CREER LEGENDE =================
    Private Sub CreerLegendeStatut()
        Dim panelLegend As New FlowLayoutPanel With {
            .Dock = DockStyle.Top,
            .Height = 40,
            .Padding = New Padding(10),
            .BackColor = Color.White,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = False
        }

        panelLegend.Controls.Add(CreateLegendItem(Color.LightGreen, "À l'heure"))
        panelLegend.Controls.Add(CreateLegendItem(Color.Orange, "Bientôt en retard"))
        panelLegend.Controls.Add(CreateLegendItem(Color.IndianRed, "En retard"))
        panelLegend.Controls.Add(CreateLegendItem(Color.Yellow, "Erreur / Inconnu"))

        Me.Controls.Add(panelLegend)
        panelLegend.BringToFront()
    End Sub

    Private Function CreateLegendItem(color As Color, texte As String) As Panel
        ' Panel principal pour un item de légende
        Dim panel As New FlowLayoutPanel With {
        .Width = 150,
        .Height = 25,
        .FlowDirection = FlowDirection.LeftToRight,
        .Padding = New Padding(0),
        .Margin = New Padding(5),
        .BackColor = Color.Transparent
    }

        ' Carré couleur
        Dim lblColor As New Label With {
        .BackColor = color,
        .Width = 20,
        .Height = 20,
        .Margin = New Padding(0, 3, 10, 3),  ' <-- 10px d’espace à droite
        .Text = "",
        .AutoSize = False
    }

        ' Label texte
        Dim lblText As New Label With {
        .Text = texte,
        .AutoSize = True,
        .Font = New Font("Segoe UI", 9, FontStyle.Bold),
        .TextAlign = ContentAlignment.MiddleLeft,
        .Margin = New Padding(0)  ' pas de marge pour éviter chevauchement
    }

        ' Ajouter contrôle dans le panel
        panel.Controls.Add(lblColor)
        panel.Controls.Add(lblText)

        Return panel
    End Function

    Private Sub btnExporterCSV_Click(sender As Object, e As EventArgs) Handles btnExporterCSV.Click

        If dgvProjets.Rows.Count = 0 Then
            MessageBox.Show("Aucune donnée à exporter.")
            Exit Sub
        End If

        Dim sfd As New SaveFileDialog With {
        .Filter = "Fichier CSV (*.csv)|*.csv",
        .FileName = "Projets.csv"
    }

        If sfd.ShowDialog() <> DialogResult.OK Then Exit Sub

        Try
            Using writer As New IO.StreamWriter(sfd.FileName, False, System.Text.Encoding.UTF8)

                ' ===== ENTÊTES =====
                Dim headers As New List(Of String)
                For Each col As DataGridViewColumn In dgvProjets.Columns
                    If col.Visible Then
                        headers.Add("""" & col.HeaderText.Replace("""", """""") & """")
                    End If
                Next
                writer.WriteLine(String.Join(";", headers))

                ' ===== LIGNES =====
                For Each row As DataGridViewRow In dgvProjets.Rows
                    If Not row.IsNewRow Then

                        Dim cells As New List(Of String)

                        For Each col As DataGridViewColumn In dgvProjets.Columns
                            If col.Visible Then
                                Dim value = row.Cells(col.Index).Value

                                Dim strValue As String = ""
                                If value IsNot Nothing Then
                                    strValue = value.ToString()
                                End If

                                ' Échapper les guillemets
                                strValue = strValue.Replace("""", """""")

                                ' Encadrer avec ""
                                cells.Add("""" & strValue & """")
                            End If
                        Next

                        writer.WriteLine(String.Join(";", cells))
                    End If
                Next

            End Using

            MessageBox.Show("Export CSV réussi !", "Succès")

        Catch ex As Exception
            MessageBox.Show("Erreur lors de l'export : " & ex.Message)
        End Try

    End Sub
End Class