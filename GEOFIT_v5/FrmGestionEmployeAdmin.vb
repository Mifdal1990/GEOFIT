Imports System.Data
Imports System.Drawing
Imports Npgsql
Imports NpgsqlTypes

Public Class FrmGestionEmployeAdmin
    Inherits BaseFormModern

    ' ================= VARIABLES =================
    Private idUtilisateurConnecte As Integer
    Private idOperateurSelectionne As Integer = 0

    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button

    ' ================= CONSTRUCTEUR =================
    Public Sub New(idOperateurConnecte As Integer)
        MyBase.New()
        Me.idUtilisateurConnecte = idOperateurConnecte
        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(idUtilisateurConnecte)

        ' Appliquer header dynamiquement
        SetHeader("Gestion des Employes", nomComplet)

        InitializeComponent()
        ThemeManager.ApplyFormTheme(Me)
        txtFiltreNom.Text = ""
    End Sub

    ' ================= LOAD =================
    Private Sub FrmGestionEmployeAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' ===== ComboBox filtres =====
        cbFiltreStatut.DropDownStyle = ComboBoxStyle.DropDownList
        cbFiltreRole.DropDownStyle = ComboBoxStyle.DropDownList
        cbFiltreStatut.Items.Clear()
        cbFiltreRole.Items.Clear()
        cbFiltreStatut.Items.AddRange({"TOUS", "ACTIF", "INACTIF"})
        cbFiltreRole.Items.AddRange({"TOUS", "ADMIN", "EMPLOYE", "EMPLOYE_N1", "EMPLOYE_N2"})
        cbFiltreStatut.SelectedIndex = 0
        cbFiltreRole.SelectedIndex = 0

        ' ===== Style DGV =====
        ConfigurerDgvOperateurs()

        ' ===== Charger données =====
        ChargerOperateurs()

        ' ===== Handler coloration lignes =====
        AddHandler dgvOperateurs.CellFormatting, AddressOf dgvOperateurs_CellFormatting

        ' ===== Créer légende =====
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
"GUIDE D’UTILISATION - GESTION DES EMPLOYÉS (ADMIN)" & vbCrLf & vbCrLf &
"1. Visualisation des employés :" & vbCrLf &
"   - La liste affiche tous les employés enregistrés." & vbCrLf &
"   - Chaque ligne contient : Nom, Prénom, Email, Téléphone, Rôle et Statut." & vbCrLf &
"   - Les lignes sont colorées selon le rôle de l’employé." & vbCrLf & vbCrLf &
"2. Filtrer les données :" & vbCrLf &
"   - Saisissez un nom ou prénom dans la zone de recherche." & vbCrLf &
"   - Sélectionnez un statut (ACTIF / INACTIF / TOUS)." & vbCrLf &
"   - Sélectionnez un rôle (ADMIN, EMPLOYE, EMPLOYE_N1, EMPLOYE_N2 ou TOUS)." & vbCrLf &
"   - Cliquez sur 'Filtrer' pour appliquer les critères." & vbCrLf & vbCrLf &
"3. Réinitialiser :" & vbCrLf &
"   - Cliquez sur 'Actualiser' pour afficher tous les employés." & vbCrLf &
"   - Les filtres seront remis à zéro." & vbCrLf & vbCrLf &
"4. Ajouter un employé :" & vbCrLf &
"   - Cliquez sur 'Ajouter'." & vbCrLf &
"   - Remplissez les informations demandées." & vbCrLf &
"   - Validez pour enregistrer le nouvel employé." & vbCrLf &
"   - L’ajout est automatiquement enregistré dans l’historique." & vbCrLf & vbCrLf &
"5. Modifier un employé :" & vbCrLf &
"   - Sélectionnez un employé dans le tableau." & vbCrLf &
"   - Cliquez sur 'Modifier'." & vbCrLf &
"   - Modifiez les informations puis validez." & vbCrLf &
"   - Toutes les modifications sont enregistrées dans l’historique (ancien / nouveau)." & vbCrLf & vbCrLf &
"6. Désactiver un employé :" & vbCrLf &
"   - Sélectionnez un employé." & vbCrLf &
"   - Cliquez sur 'Supprimer'." & vbCrLf &
"   - L’employé sera marqué comme INACTIF (suppression logique)." & vbCrLf &
"   - L’action est enregistrée dans l’historique." & vbCrLf & vbCrLf &
"7. Sélection :" & vbCrLf &
"   - Cliquez sur une ligne pour sélectionner un employé." & vbCrLf &
"   - Les actions Modifier et Supprimer nécessitent une sélection." & vbCrLf & vbCrLf &
"8. Légende des couleurs :" & vbCrLf &
"   - ADMIN : Couleur rouge clair." & vbCrLf &
"   - EMPLOYE : Couleur verte." & vbCrLf &
"   - EMPLOYE_N1 : Couleur bleue." & vbCrLf &
"   - EMPLOYE_N2 : Couleur jaune." & vbCrLf & vbCrLf &
"9. Historique des modifications :" & vbCrLf &
"   - Toutes les actions (ajout, modification, désactivation) sont tracées." & vbCrLf &
"   - Les informations enregistrées : champ modifié, ancienne valeur, nouvelle valeur et date." & vbCrLf & vbCrLf &
"⚠️ Vérifiez toujours la sélection avant toute modification ou suppression." & vbCrLf &
"✔️ Utilisez les filtres pour rechercher rapidement un employé."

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


    ' ================= STYLE DGV =================
    Private Sub ConfigurerDgvOperateurs()
        With dgvOperateurs
            .AutoGenerateColumns = True
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .ReadOnly = True
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .AllowUserToAddRows = False
            .Font = New Font("Segoe UI", 10)
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 14, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .EnableHeadersVisualStyles = False
            .RowsDefaultCellStyle.BackColor = Color.White
            .RowsDefaultCellStyle.ForeColor = Color.Black
            .RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 45, 48)
            .RowsDefaultCellStyle.SelectionForeColor = Color.White
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)
            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .RowTemplate.Height = 30
        End With
    End Sub

    ' ================= CHARGER OPERATEURS =================
    Private Sub ChargerOperateurs(Optional filtreNom As String = "",
                                  Optional filtreStatut As String = "TOUS",
                                  Optional filtreRole As String = "TOUS")
        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()
                Dim sql As String =
            "SELECT id_operateur, nom, prenom, email, telephone, role, statut
             FROM operateur
             WHERE 1=1 "

                ' ===== FILTRE NOM =====
                If filtreNom <> "" Then
                    sql &= "AND (LOWER(nom) LIKE @nom OR LOWER(prenom) LIKE @nom) "
                End If

                ' ===== FILTRE STATUT =====
                If filtreStatut <> "TOUS" Then
                    sql &= "AND UPPER(TRIM(statut)) = @statut "
                End If

                ' ===== FILTRE ROLE =====
                If filtreRole <> "TOUS" Then
                    sql &= "AND UPPER(TRIM(role)) = @role "
                End If

                sql &= "ORDER BY id_operateur"

                Dim dt As New DataTable()
                Using cmd As New NpgsqlCommand(sql, conn)
                    If filtreNom <> "" Then cmd.Parameters.AddWithValue("@nom", "%" & filtreNom.ToLower().Trim() & "%")
                    If filtreStatut <> "TOUS" Then cmd.Parameters.AddWithValue("@statut", filtreStatut.Trim().ToUpper())
                    If filtreRole <> "TOUS" Then cmd.Parameters.AddWithValue("@role", filtreRole.Trim().ToUpper())
                    Using da As New NpgsqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                End Using

                dgvOperateurs.DataSource = dt

                ' Cacher id
                If dgvOperateurs.Columns.Contains("id_operateur") Then
                    dgvOperateurs.Columns("id_operateur").Visible = False
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur chargement : " & ex.Message)
        End Try
    End Sub

    ' ================= COLORATION PAR ROLE =================
    Private Sub dgvOperateurs_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If dgvOperateurs.Columns(e.ColumnIndex).Name.ToLower() = "role" AndAlso e.Value IsNot Nothing Then
            Select Case e.Value.ToString().Trim().ToUpper()
                Case "ADMIN"
                    dgvOperateurs.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightSalmon
                Case "EMPLOYE"
                    dgvOperateurs.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightGreen
                Case "EMPLOYE_N1"
                    dgvOperateurs.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightBlue
                Case "EMPLOYE_N2"
                    dgvOperateurs.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.Khaki
                Case Else
                    dgvOperateurs.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.White
            End Select
        End If
    End Sub

    ' ================= CREER LEGENDE =================
    Private Sub CreerLegend()
        Dim panelLegend As New Panel()
        panelLegend.Size = New Size(180, 120)
        panelLegend.Location = New Point(dgvOperateurs.Right + 60, 80)
        panelLegend.BorderStyle = BorderStyle.FixedSingle
        Me.Controls.Add(panelLegend)

        ' Dictionnaire Rôle -> Couleur
        Dim rolesColors As New Dictionary(Of String, Color) From {
        {"ADMIN", Color.LightSalmon},
        {"EMPLOYE", Color.LightGreen},
        {"EMPLOYE_N1", Color.LightBlue},
        {"EMPLOYE_N2", Color.Khaki}
    }

        Dim yPos As Integer = 10
        For Each role In rolesColors.Keys
            ' Petite case de couleur
            Dim colorBox As New Panel()
            colorBox.BackColor = rolesColors(role)
            colorBox.Size = New Size(30, 20)
            colorBox.Location = New Point(10, yPos)
            panelLegend.Controls.Add(colorBox)

            ' Label texte
            Dim lbl As New Label()
            lbl.Text = role
            lbl.Location = New Point(50, yPos)
            lbl.AutoSize = True
            lbl.Font = New Font("Segoe UI", 10, FontStyle.Bold)

            ' ===== Changer la couleur du texte =====
            lbl.ForeColor = Color.WhiteSmoke ' Texte de la même couleur que la case
            ' ou mettre une couleur fixe, ex : lbl.ForeColor = Color.Black

            panelLegend.Controls.Add(lbl)

            yPos += 25
        Next
    End Sub

    ' ================= SELECTION DGV =================
    Private Sub dgvOperateurs_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvOperateurs.CellClick
        If e.RowIndex >= 0 Then
            idOperateurSelectionne = CInt(dgvOperateurs.Rows(e.RowIndex).Cells("id_operateur").Value)
        End If
    End Sub

    ' ================= BOUTONS =================

    ' ===== ACTUALISER =====
    Private Sub btnActualiser_Click(sender As Object, e As EventArgs) Handles btnActualiser.Click
        txtFiltreNom.Text = ""
        cbFiltreStatut.SelectedIndex = 0
        cbFiltreRole.SelectedIndex = 0
        ChargerOperateurs()
    End Sub

    ' ===== FILTRER =====
    Private Sub btnFiltrer_Click(sender As Object, e As EventArgs) Handles btnFiltrer.Click
        ChargerOperateurs(txtFiltreNom.Text.Trim,
                          cbFiltreStatut.SelectedItem.ToString,
                          cbFiltreRole.SelectedItem.ToString)
    End Sub

    ' ===== AJOUTER =====
    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        Dim overlay As New FrmOverlay(idUtilisateurConnecte)
        overlay.Show(Me)

        Dim frm As New FrmAjouterEmploye(idUtilisateurConnecte)
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.ShowDialog(overlay)

        ' ===== HISTORIQUE AJOUT =====
        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()
                Dim sqlDernier As String =
            "SELECT id_operateur, nom, prenom, email, telephone, role, statut
             FROM operateur
             ORDER BY id_operateur DESC
             LIMIT 1"

                Dim dtDernier As New DataTable()
                Using cmd As New NpgsqlCommand(sqlDernier, conn)
                    Using da As New NpgsqlDataAdapter(cmd)
                        da.Fill(dtDernier)
                    End Using
                End Using

                If dtDernier.Rows.Count > 0 Then
                    Dim row = dtDernier.Rows(0)
                    Dim idDernier As Integer = CInt(row("id_operateur"))
                    For i As Integer = 0 To dtDernier.Columns.Count - 1
                        Dim col = dtDernier.Columns(i).ColumnName
                        Dim valeur = If(IsDBNull(row(i)), "", row(i).ToString())
                        EnregistrerHistorique(conn, idDernier, col, "N/A", valeur)
                    Next
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur historique ajout : " & ex.Message)
        End Try

        overlay.Close()
        ChargerOperateurs()
    End Sub

    ' ===== MODIFIER =====
    Private Sub btnModifier_Click(sender As Object, e As EventArgs) Handles btnModifier.Click
        If idOperateurSelectionne = 0 Then
            MessageBox.Show("Veuillez sélectionner un employé")
            Exit Sub
        End If

        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                ' ================== Récupérer anciennes valeurs ==================
                Dim anciennesValeurs As New Dictionary(Of String, String)
                Using cmdAncien As New NpgsqlCommand("SELECT nom, prenom, email, telephone, role, statut FROM operateur WHERE id_operateur=@id", conn)
                    cmdAncien.Parameters.AddWithValue("@id", idOperateurSelectionne)
                    Using da As New NpgsqlDataAdapter(cmdAncien)
                        Dim dtAncien As New DataTable()
                        da.Fill(dtAncien)
                        If dtAncien.Rows.Count > 0 Then
                            For Each col As DataColumn In dtAncien.Columns
                                anciennesValeurs(col.ColumnName) = If(dtAncien.Rows(0)(col.ColumnName) IsNot DBNull.Value, dtAncien.Rows(0)(col.ColumnName).ToString(), "")
                            Next
                        End If
                    End Using
                End Using

                ' ================== Formulaire modification ==================
                Dim overlay As New FrmOverlay(idOperateurSelectionne)
                overlay.Show(Me)
                Dim frm As New FrmModifierEmploye(idOperateurSelectionne, idUtilisateurConnecte)
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.ShowDialog(overlay)
                overlay.Close()

                ' ================== Récupérer nouvelles valeurs ==================
                Using cmdNouv As New NpgsqlCommand("SELECT nom, prenom, email, telephone, role, statut FROM operateur WHERE id_operateur=@id", conn)
                    cmdNouv.Parameters.AddWithValue("@id", idOperateurSelectionne)
                    Using da As New NpgsqlDataAdapter(cmdNouv)
                        Dim dtNouv As New DataTable()
                        da.Fill(dtNouv)

                        If dtNouv.Rows.Count > 0 Then
                            For Each col As DataColumn In dtNouv.Columns
                                ' Valeurs anciennes et nouvelles sûres
                                Dim ancienneValeur As String = ""
                                anciennesValeurs.TryGetValue(col.ColumnName, ancienneValeur)
                                Dim nouvelleValeur As String = If(dtNouv.Rows(0)(col.ColumnName) IsNot DBNull.Value, dtNouv.Rows(0)(col.ColumnName).ToString(), "")

                                ' Debug : pour vérifier les changements
                                Debug.Print($"Colonne: {col.ColumnName}, Ancienne: '{ancienneValeur}', Nouvelle: '{nouvelleValeur}'")

                                ' Comparer et enregistrer si différent
                                If String.Compare(ancienneValeur.Trim(), nouvelleValeur.Trim(), False) <> 0 Then
                                    EnregistrerHistorique(conn, idOperateurSelectionne, col.ColumnName, ancienneValeur, nouvelleValeur)
                                End If
                            Next
                        End If
                    End Using
                End Using

            End Using

            ' Recharger les opérateurs après modification
            ChargerOperateurs()

        Catch ex As Exception
            MessageBox.Show("Erreur modification : " & ex.Message)
        End Try
    End Sub
    ' ===== SUPPRIMER =====
    Private Sub btnSupprimer_Click(sender As Object, e As EventArgs) Handles btnSupprimer.Click
        If idOperateurSelectionne = 0 Then Exit Sub

        If MessageBox.Show("Désactiver cet employé ?", "Confirmation", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Try
                Using conn = DbConnection.GetConnection()
                    conn.Open()

                    ' ===== Ancien statut =====
                    Dim ancienStatut As String = ""

                    Using cmdSelect As New NpgsqlCommand("SELECT statut FROM operateur WHERE id_operateur=@id", conn)
                        cmdSelect.Parameters.AddWithValue("@id", idOperateurSelectionne)
                        Dim result = cmdSelect.ExecuteScalar()
                        If result IsNot Nothing Then
                            ancienStatut = result.ToString()
                        End If
                    End Using

                    ' ===== UPDATE (soft delete) =====
                    Dim sqlUpdate As String =
                "UPDATE operateur 
                 SET statut='INACTIF'
                 WHERE id_operateur=@id"

                    Using cmdUpdate As New NpgsqlCommand(sqlUpdate, conn)
                        cmdUpdate.Parameters.AddWithValue("@id", idOperateurSelectionne)
                        cmdUpdate.ExecuteNonQuery()
                    End Using

                    ' ===== HISTORIQUE =====
                    EnregistrerHistorique(conn,
                                      idOperateurSelectionne,
                                      "statut",
                                      ancienStatut,
                                      "INACTIF")

                End Using

                MessageBox.Show("Employé désactivé ✔")
                ChargerOperateurs()

            Catch ex As Exception
                MessageBox.Show("Erreur : " & ex.Message)
            End Try
        End If
    End Sub
    ' ================= ENREGISTRER HISTORIQUE =================
    Private Sub EnregistrerHistorique(conn As NpgsqlConnection,
                                      idOp As Integer,
                                      champ As String,
                                      ancienneValeur As String,
                                      nouvelleValeur As String)
        Dim sql As String =
        "INSERT INTO historique_operateur
        (id_operateur, id_utilisateur_modif, champ_modifie, valeur_ancienne, valeur_nouvelle, date_modif)
        VALUES (@idOp, @idUser, @champ, @old, @new, NOW())"

        Using cmd As New NpgsqlCommand(sql, conn)
            cmd.Parameters.Add("@idOp", NpgsqlDbType.Integer).Value = idOp
            cmd.Parameters.Add("@idUser", NpgsqlDbType.Integer).Value = idUtilisateurConnecte
            cmd.Parameters.Add("@champ", NpgsqlDbType.Varchar).Value = champ
            cmd.Parameters.Add("@old", NpgsqlDbType.Text).Value = ancienneValeur
            cmd.Parameters.Add("@new", NpgsqlDbType.Text).Value = nouvelleValeur
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub btnExporterCSV_Click(sender As Object, e As EventArgs) Handles btnExporterCSV.Click
        If dgvOperateurs.Rows.Count = 0 Then
            MessageBox.Show("Aucune donnée à exporter.")
            Exit Sub
        End If

        Dim sfd As New SaveFileDialog()
        sfd.Filter = "Fichier CSV (*.csv)|*.csv"
        sfd.FileName = "Employes_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".csv"

        If sfd.ShowDialog() = DialogResult.OK Then
            Try
                Dim sb As New System.Text.StringBuilder()

                ' ===== ENTÊTES =====
                For Each col As DataGridViewColumn In dgvOperateurs.Columns
                    If col.Visible Then
                        sb.Append(col.HeaderText & ";")
                    End If
                Next
                sb.AppendLine()

                ' ===== DONNÉES =====
                For Each row As DataGridViewRow In dgvOperateurs.Rows
                    If Not row.IsNewRow Then
                        For Each col As DataGridViewColumn In dgvOperateurs.Columns
                            If col.Visible Then
                                Dim value = If(row.Cells(col.Index).Value, "").ToString()

                                ' Nettoyage des séparateurs et retours ligne
                                value = value.Replace(";", ",").Replace(vbCrLf, " ").Replace(vbLf, " ")

                                sb.Append(value & ";")
                            End If
                        Next
                        sb.AppendLine()
                    End If
                Next

                ' ===== ÉCRITURE FICHIER =====
                System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), System.Text.Encoding.UTF8)

                MessageBox.Show("Export CSV réussi ✔", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Catch ex As Exception
                MessageBox.Show("Erreur export : " & ex.Message)
            End Try
        End If
    End Sub
End Class