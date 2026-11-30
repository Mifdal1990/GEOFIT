Imports Npgsql
Imports System.Data

Public Class frmGestionLotSouLot

    ' ================= VARIABLES =================

    Dim clbActivites As New CheckedListBox()
    Private idProjet As Integer
    Private idLotSelectionne As Integer = -1
    Private idSousLotSelectionne As Integer = -1
    Private idActiviteSelectionnee As Integer = -1
    Private dgvColFacturer As DataGridViewCheckBoxColumn
    ' Déclaration d’un CheckBox privé pour le formulaire
    Private WithEvents chkFacturerSousLot As New CheckBox()
    Private nomProjet As String
    Private idLot As Integer
    Private nomLot As String
    Private idSousLot1 As Integer
    Private nomSousLot As String
    Private id_Operateur As Integer
    Private overlay As FrmOverlay
    Private isUpdating As Boolean = False

    Public Sub New(idProjet As Integer, id_Operateur As Integer)
        InitializeComponent() ' Très important pour charger le formulaire
        Me.idProjet = idProjet
        Me.id_Operateur = id_Operateur
        ThemeManager.ApplyFormTheme(Me) ' si tu utilises un thème
        AddHandler txtPrix.KeyPress, AddressOf txtPrix_KeyPress
    End Sub


    ' ================= CONSTRUCTEUR =================
    Public Sub New(idProjet As Integer, id_Operateur As Integer, idSousLot As Integer, nomProjet As String, idLot As Integer,
                   nomLot As String, idSousLot1 As Integer,
                   nomSousLot As String)
        InitializeComponent()
        Me.idProjet = idProjet

        Me.nomProjet = nomProjet
        Me.idLot = idLot

        Me.nomLot = nomLot
        Me.idSousLot1 = idSousLot1
        Me.nomSousLot = nomSousLot
        Me.id_Operateur = id_Operateur

        ThemeManager.ApplyFormTheme(Me)

    End Sub
    Private Sub ChargerCombo()

        Using conn As NpgsqlConnection = DbConnection.GetConnection()

            Try
                conn.Open()

                Dim query As String = "SELECT id_activite_ref, nomactiviter FROM public.nomactiviter"
                Dim da As New NpgsqlDataAdapter(query, conn)
                Dim dt As New DataTable()

                da.Fill(dt)

                cbNom.DataSource = dt
                cbNom.DisplayMember = "nomactiviter"
                cbNom.ValueMember = "id_activite_ref"

            Catch ex As Exception
                MessageBox.Show("Erreur : " & ex.Message)
            End Try

        End Using

    End Sub
    Private Sub AfficherListeActivites()
        clbActivites.Visible = True
        clbActivites.BringToFront()
        clbActivites.Width = Me.ClientSize.Width \ 3
        clbActivites.Height = Me.ClientSize.Height \ 2
        clbActivites.Left = (Me.ClientSize.Width - clbActivites.Width) \ 2
        clbActivites.Top = (Me.ClientSize.Height - clbActivites.Height) \ 2
        ' Rafraîchir le contrôle pour qu’il apparaisse immédiatement
        clbActivites.Refresh()
    End Sub
    Private Function VerifierActivitesSelectionnees() As Boolean
        If clbActivites.CheckedItems.Count = 0 Then
            MessageBox.Show("Veuillez sélectionner au moins une activité à créer.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function
    Private Sub CreerActivites(idSousLotCree As Integer, conn As Npgsql.NpgsqlConnection, Optional creerToutes As Boolean = False)
        Dim itemsToCreate As IEnumerable(Of Object)

        If creerToutes Then
            itemsToCreate = clbActivites.Items.Cast(Of Object)()
        Else
            itemsToCreate = clbActivites.CheckedItems.Cast(Of Object)()
        End If

        For Each item In itemsToCreate
            Dim sqlAct = "INSERT INTO activite
                      (id_sous_lot, nom, description, nombre_prevu, statut, prix)
                      VALUES(@souslot, @nom, @desc, 0, 'Non démarré', 0)"

            Using cmdAct As New Npgsql.NpgsqlCommand(sqlAct, conn)
                cmdAct.Parameters.AddWithValue("@souslot", idSousLotCree)
                cmdAct.Parameters.AddWithValue("@nom", item.ToString())
                cmdAct.Parameters.AddWithValue("@desc", "Activité sélectionnée")
                cmdAct.ExecuteNonQuery()
            End Using
        Next
    End Sub
    Private Sub ReinitialiserActivites()
        For i As Integer = 0 To clbActivites.Items.Count - 1
            clbActivites.SetItemChecked(i, False)
        Next
        clbActivites.Visible = False
    End Sub
    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        If overlay IsNot Nothing Then
            overlay.Close()
            overlay.Dispose()
        End If
        MyBase.OnFormClosed(e)
    End Sub

    ' ================= LOAD =================
    Private Sub ChargerUnitesOeuvre()
        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()
                Dim sql As String = "SELECT nom_unite FROM unite_oeuvre ORDER BY nom_unite"
                Using cmd As New NpgsqlCommand(sql, conn)
                    Using reader As NpgsqlDataReader = cmd.ExecuteReader()
                        cbUnite.Items.Clear()
                        While reader.Read()
                            cbUnite.Items.Add(reader("nom_unite").ToString())
                        End While
                    End Using
                End Using
            End Using

            If cbUnite.Items.Count > 0 Then cbUnite.SelectedIndex = 0

        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement des unités d'oeuvre : " & ex.Message)
        End Try
    End Sub
    Private Sub frmGestionLotSouLot_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' ⚠️ TEST : désactiver overlay si bug
            overlay = New FrmOverlay(idLotSelectionne)
            overlay.Show()

            Me.TopMost = True

            ChargerInfoProjet()
            ChargerLots()
            ChargerUnitesOeuvre()
            txtStatutLivraison.Items.Clear()
            txtStatutLivraison.Items.Add("En attente")
            txtStatutLivraison.Items.Add("Partiel")
            txtStatutLivraison.Items.Add("Livré")
            txtStatutLivraison.SelectedIndex = 0

            ActiverSousLot(False)
            ActiverGestionActivites(False)

        Catch ex As Exception
            MessageBox.Show("Erreur Load : " & ex.Message)
        End Try
        chkFacturerSousLot.Text = "À facturer"
        chkFacturerSousLot.Top = txtNomSousLot.Bottom + 10
        chkFacturerSousLot.Left = txtNomSousLot.Left
        Me.Controls.Add(chkFacturerSousLot)

        ChargerCombo()
    End Sub


    ' ================= INFO PROJET =================
    Private Sub ChargerInfoProjet()
        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql = "SELECT nom_projet FROM projet WHERE id_projet=@id"
            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idProjet)
                Dim result = cmd.ExecuteScalar()
                lblProjet.Text = If(result IsNot Nothing, "Projet : " & result.ToString(), "Projet : (Non trouvé)")
            End Using
        End Using
    End Sub

    ' ================= CHARGER LOTS =================
    Private Sub ChargerLots()
        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql = "SELECT id_lot,nom FROM lot WHERE id_projet=@id"
            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idProjet)
                Dim da As New NpgsqlDataAdapter(cmd)
                Dim dt As New DataTable
                da.Fill(dt)
                dgvLots.DataSource = dt
            End Using
        End Using
        ' Masquer la colonne id_lot
        If dgvLots.Columns.Contains("id_lot") Then dgvLots.Columns("id_lot").Visible = False

        ' Faire remplir automatiquement la largeur par les colonnes
        dgvLots.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub
    ' ================= CHARGER SOUS-LOTS =================
    Private Sub ChargerSousLots(idLot As Integer)

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql = "SELECT id_sous_lot, nom, date_livraison, statut_livraison, a_facturer
                   FROM souslot 
                   WHERE id_lot=@id"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idLot)

                Dim da As New NpgsqlDataAdapter(cmd)
                Dim dt As New DataTable
                da.Fill(dt)

                dgvSousLots.DataSource = dt
            End Using
        End Using

        ' Masquer ID
        If dgvSousLots.Columns.Contains("id_sous_lot") Then
            dgvSousLots.Columns("id_sous_lot").Visible = False
        End If

        ' Date
        If dgvSousLots.Columns.Contains("date_livraison") Then
            dgvSousLots.Columns("date_livraison").HeaderText = "Date Livraison"
            dgvSousLots.Columns("date_livraison").DefaultCellStyle.Format = "dd/MM/yyyy"
        End If

        ' Statut
        If dgvSousLots.Columns.Contains("statut_livraison") Then
            dgvSousLots.Columns("statut_livraison").HeaderText = "Statut Livraison"
        End If

        ' Checkbox FACTURER
        If dgvSousLots.Columns.Contains("a_facturer") Then
            With dgvSousLots.Columns("a_facturer")
                .HeaderText = "À facturer"
                .Width = 80
                .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End With
        End If

        ' Faire remplir automatiquement la largeur par les colonnes restantes
        dgvSousLots.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

    End Sub

    ' Pour que la modification d'une checkbox soit immédiatement prise en compte
    Private Sub dgvSousLots_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles dgvSousLots.CurrentCellDirtyStateChanged
        If dgvSousLots.IsCurrentCellDirty Then
            dgvSousLots.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    ' Mise à jour de la base dès qu'on change la checkbox
    Private Sub dgvSousLots_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSousLots.CellValueChanged

        If isUpdating Then Exit Sub

        If e.RowIndex >= 0 AndAlso dgvSousLots.Columns(e.ColumnIndex).Name = "a_facturer" Then

            Try
                isUpdating = True

                Dim idSousLot As Integer = CInt(dgvSousLots.Rows(e.RowIndex).Cells("id_sous_lot").Value)

                Dim val = dgvSousLots.Rows(e.RowIndex).Cells("a_facturer").Value

                Dim facturer As Boolean = False

                If val IsNot Nothing AndAlso Not IsDBNull(val) Then
                    facturer = CBool(val)
                End If

                Using conn = DbConnection.GetConnection()
                    conn.Open()

                    Dim sql = "UPDATE souslot SET a_facturer=@facturer WHERE id_sous_lot=@id"

                    Using cmd As New NpgsqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@facturer", facturer)
                        cmd.Parameters.AddWithValue("@id", idSousLot)
                        cmd.ExecuteNonQuery()
                    End Using

                End Using

            Catch ex As Exception
                MessageBox.Show("Erreur : " & ex.Message)
            Finally
                isUpdating = False
            End Try

        End If

    End Sub
    ' ================= CHARGER UNITES OEUVRE =================



    ' ================= AJOUT / MODIFICATION ACTIVITÉ =================
    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        If idSousLotSelectionne <= 0 Then
            MessageBox.Show("Sélectionnez un sous-lot.")
            Exit Sub
        End If

        If cbNom.SelectedIndex = -1 Then
            MessageBox.Show("Sélectionnez une activité.")
            Exit Sub
        End If

        Dim nbPrevu As Integer
        If Not Integer.TryParse(txtNombrePrevu.Text, nbPrevu) Then
            MessageBox.Show("Nombre invalide.")
            Exit Sub
        End If

        ' --- GESTION DU PRIX (Accepte virgule et point) ---
        Dim prix As Decimal
        Dim prixTexte As String = txtPrix.Text.Replace(",", ".")

        If Not Decimal.TryParse(prixTexte,
                            System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture,
                            prix) Then
            MessageBox.Show("Prix invalide.")
            Exit Sub
        End If
        ' --------------------------------------------------

        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql As String = "INSERT INTO activite(id_sous_lot, nom, description, nombre_prevu, statut, unite_oeuvre, prix) VALUES(@id_sous_lot, @nom, @description, @nombre_prevu, @statut, @uo, @prix)"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id_sous_lot", idSousLotSelectionne)
                cmd.Parameters.AddWithValue("@nom", cbNom.Text.Trim())
                cmd.Parameters.AddWithValue("@description", txtDescription.Text.Trim())
                cmd.Parameters.AddWithValue("@nombre_prevu", nbPrevu)
                cmd.Parameters.AddWithValue("@statut", cbStatut.Text.Trim())
                cmd.Parameters.AddWithValue("@uo", cbUnite.Text.Trim())
                cmd.Parameters.AddWithValue("@prix", prix)

                cmd.ExecuteNonQuery()
            End Using
        End Using

        ChargerActivites(idSousLotSelectionne)
        Nettoyer()
        MessageBox.Show("Activité ajoutée ✔")
    End Sub
    Private Sub btnModifier_Click(sender As Object, e As EventArgs) Handles btnModifier.Click
        If idActiviteSelectionnee = -1 Then
            MessageBox.Show("Sélectionnez une activité à modifier.")
            Exit Sub
        End If

        If cbNom.SelectedIndex = -1 Then
            MessageBox.Show("Sélectionnez une activité.")
            Exit Sub
        End If

        Dim nbPrevu As Integer
        If Not Integer.TryParse(txtNombrePrevu.Text, nbPrevu) Then
            MessageBox.Show("Nombre invalide.")
            Exit Sub
        End If

        ' --- GESTION DU PRIX (Accepte virgule et point) ---
        Dim prix As Decimal
        ' On remplace la virgule par un point pour être sûr du format
        Dim prixTexte As String = txtPrix.Text.Replace(",", ".")

        ' On tente la conversion en utilisant la culture Invariante (format point)
        If Not Decimal.TryParse(prixTexte,
                            System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture,
                            prix) Then
            MessageBox.Show("Prix invalide. Veuillez entrer un nombre (ex: 10.50).")
            Exit Sub
        End If
        ' --------------------------------------------------

        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql As String = "UPDATE activite SET nom=@nom, description=@description, nombre_prevu=@nb, statut=@statut, unite_oeuvre=@uo, prix=@prix WHERE id_activite=@id"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@nom", cbNom.Text.Trim())
                cmd.Parameters.AddWithValue("@description", txtDescription.Text.Trim())
                cmd.Parameters.AddWithValue("@nb", nbPrevu)
                cmd.Parameters.AddWithValue("@statut", cbStatut.Text.Trim())
                cmd.Parameters.AddWithValue("@uo", cbUnite.Text.Trim())
                cmd.Parameters.AddWithValue("@prix", prix) ' Ici prix est un type Decimal, PostgreSQL l'acceptera parfaitement
                cmd.Parameters.AddWithValue("@id", idActiviteSelectionnee)

                cmd.ExecuteNonQuery()
            End Using
        End Using

        ChargerActivites(idSousLotSelectionne)
        Nettoyer()
        MessageBox.Show("Activité modifiée ✔")
    End Sub
    Private Sub btnSupprimer_Click(sender As Object, e As EventArgs) Handles btnSupprimer.Click

        If idActiviteSelectionnee = -1 Then Exit Sub

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql = "DELETE FROM activite WHERE id_activite=@id"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idActiviteSelectionnee)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        ChargerActivites(idSousLotSelectionne)
        Nettoyer()

        MessageBox.Show("Activité supprimée ✔")
    End Sub
    Private Sub Nettoyer()

        cbNom.SelectedIndex = -1
        txtDescription.Clear()
        txtNombrePrevu.Clear()
        txtPrix.Clear()

        cbStatut.SelectedIndex = -1
        cbUnite.SelectedIndex = -1

        idActiviteSelectionnee = -1

    End Sub
    Private Sub dgvActivites_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvActivites.CellClick

        If dgvActivites.CurrentRow Is Nothing Then Exit Sub

        idActiviteSelectionnee = CInt(dgvActivites.CurrentRow.Cells("id_activite").Value)

        ' ✅ ComboBox au lieu de TextBox
        cbNom.Text = dgvActivites.CurrentRow.Cells("nom").Value.ToString()

        txtDescription.Text = dgvActivites.CurrentRow.Cells("description").Value.ToString()
        txtNombrePrevu.Text = dgvActivites.CurrentRow.Cells("nombre_prevu").Value.ToString()
        cbStatut.Text = dgvActivites.CurrentRow.Cells("statut").Value.ToString()
        txtPrix.Text = dgvActivites.CurrentRow.Cells("prix").Value.ToString()

    End Sub

    ' ================= AJOUT LOT =================
    Private Sub btnAjouterLot_Click(sender As Object, e As EventArgs) Handles btnAjouterLot.Click

        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql = "INSERT INTO lot(id_projet,nom) VALUES(@p,@n)"
            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@p", idProjet)
                cmd.Parameters.AddWithValue("@n", txtNomLot.Text)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        ChargerLots()

        txtNomLot.Text = ""
    End Sub

    ' ================= AJOUT SOUS-LOT =================
    Private Sub btnAjouterSousLot_Click(sender As Object, e As EventArgs) Handles btnAjouterSousLot.Click
        Try
            If idLotSelectionne = -1 Then
                MessageBox.Show("Sélectionnez un lot avant d'ajouter un sous-lot.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If String.IsNullOrWhiteSpace(txtNomSousLot.Text) Then
                MessageBox.Show("Veuillez remplir le nom du sous-lot.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Charger les activités
            Dim nomsActivites As New List(Of String)()

            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                Using cmd As New NpgsqlCommand("SELECT nomactiviter FROM nomactiviter ORDER BY nomactiviter", conn)
                    Using reader As NpgsqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            nomsActivites.Add(reader("nomactiviter").ToString())
                        End While
                    End Using
                End Using
            End Using

            ' Overlay
            Dim frmActivites As New FrmOverlayActivites()
            frmActivites.AjouterActivites(nomsActivites)

            If frmActivites.ShowDialog(Me) <> DialogResult.OK Then Exit Sub

            Dim activitesCochees = frmActivites.ActivitesSelectionnees

            If activitesCochees.Count = 0 Then
                MessageBox.Show("Aucune activité sélectionnée.", "Attention")
                Exit Sub
            End If

            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                ' ✅ CORRECTION ICI (@code au lieu de @nom)
                Using cmdCheck As New NpgsqlCommand("SELECT COUNT(*) FROM souslot WHERE nom = @code AND id_lot = @idLot", conn)
                    cmdCheck.Parameters.AddWithValue("@code", txtNomSousLot.Text.Trim())
                    cmdCheck.Parameters.AddWithValue("@idLot", idLotSelectionne)

                    If CInt(cmdCheck.ExecuteScalar()) > 0 Then
                        MessageBox.Show("Un sous-lot avec ce nom existe déjà.", "Attention")
                        Exit Sub
                    End If
                End Using

                Using trans As NpgsqlTransaction = conn.BeginTransaction()
                    Try
                        Dim idSousLotCree As Integer

                        Using cmdSL As New NpgsqlCommand(
                        "INSERT INTO souslot(id_lot, nom, date_livraison, statut_livraison, a_facturer)
                         VALUES(@l,@n, NULL, 'En attente', FALSE)
                         RETURNING id_sous_lot", conn, trans)

                            cmdSL.Parameters.AddWithValue("@l", idLotSelectionne)
                            cmdSL.Parameters.AddWithValue("@n", txtNomSousLot.Text.Trim())

                            idSousLotCree = CInt(cmdSL.ExecuteScalar())
                        End Using

                        For Each act In activitesCochees
                            Using cmdAct As New NpgsqlCommand(
                            "INSERT INTO activite(id_sous_lot, nom, description, nombre_prevu, statut, unite_oeuvre, prix)
                             VALUES(@souslot, @nom, @desc, @nb, @st, @uo, @prix)", conn, trans)

                                cmdAct.Parameters.AddWithValue("@souslot", idSousLotCree)
                                cmdAct.Parameters.AddWithValue("@nom", act.Nom)
                                cmdAct.Parameters.AddWithValue("@desc", If(act.Description, ""))
                                cmdAct.Parameters.AddWithValue("@nb", act.NombrePrevu)
                                cmdAct.Parameters.AddWithValue("@st", If(act.Statut, "Non démarré"))
                                cmdAct.Parameters.AddWithValue("@uo", If(String.IsNullOrWhiteSpace(act.UniteOeuvre), DBNull.Value, act.UniteOeuvre))
                                cmdAct.Parameters.AddWithValue("@prix", act.Prix)

                                cmdAct.ExecuteNonQuery()
                            End Using
                        Next

                        trans.Commit()

                    Catch exTrans As Exception
                        trans.Rollback()
                        MessageBox.Show("Erreur lors de l'insertion : " & exTrans.Message)
                        Exit Sub
                    End Try
                End Using
            End Using

            ChargerSousLots(idLotSelectionne)
            txtNomSousLot.Text = ""

            MessageBox.Show("Sous-lot et activités ajoutés avec succès ✔")

        Catch ex As Exception
            MessageBox.Show("Erreur inattendue : " & ex.Message)
        End Try
    End Sub
    ' ================= SELECTION LOT =================


    Private Sub dgvLots_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLots.CellClick
        idLotSelectionne = CInt(dgvLots.CurrentRow.Cells("id_lot").Value)
        txtNomLot.Text = dgvLots.CurrentRow.Cells("nom").Value.ToString()
        If e.RowIndex >= 0 Then
            idLotSelectionne = CInt(dgvLots.Rows(e.RowIndex).Cells("id_lot").Value)

            ActiverSousLot(True)
            ChargerSousLots(idLotSelectionne)

            ' 🔹 Afficher la liste des activités pour ce lot
            clbActivites.Visible = True

            ' 🔹 Réinitialiser les cases cochées
            For i As Integer = 0 To clbActivites.Items.Count - 1
                clbActivites.SetItemChecked(i, False)
            Next
        End If
    End Sub

    ' ================= MODIFIER LOT =================
    Private Sub btnModifierLot_Click(sender As Object, e As EventArgs) Handles btnModifierLot.Click
        If idLotSelectionne = -1 Then Exit Sub

        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()

                Dim sql = "UPDATE lot SET nom=@n WHERE id_lot=@id"

                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@n", txtNomLot.Text.Trim())
                    cmd.Parameters.AddWithValue("@id", idLotSelectionne)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ChargerLots()
            MessageBox.Show("Lot modifié avec succès")
            txtNomLot.Text = ""

        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub

    ' ================= MODIFIER SOUS-LOT =================
    Private Sub btnModifierSousLot_Click(sender As Object, e As EventArgs) Handles btnModifierSousLot.Click

        If idSousLotSelectionne = -1 Then Exit Sub

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql = "UPDATE souslot 
                   SET  nom=@n, 
                       date_livraison=@dateLiv, 
                       statut_livraison=@statut,
                       a_facturer=@facturer
                   WHERE id_sous_lot=@id"

            Using cmd As New NpgsqlCommand(sql, conn)

                cmd.Parameters.AddWithValue("@n", txtNomSousLot.Text.Trim())

                If dpDateLivraison.Checked Then
                    cmd.Parameters.AddWithValue("@dateLiv", dpDateLivraison.Value)
                Else
                    cmd.Parameters.AddWithValue("@dateLiv", DBNull.Value)
                End If

                cmd.Parameters.AddWithValue("@statut", txtStatutLivraison.Text.Trim())
                cmd.Parameters.AddWithValue("@facturer", chkFacturerSousLot.Checked)
                cmd.Parameters.AddWithValue("@id", idSousLotSelectionne)

                cmd.ExecuteNonQuery()

            End Using
        End Using

        ChargerSousLots(idLotSelectionne)

        txtNomSousLot.Clear()
        chkFacturerSousLot.Checked = False

        MessageBox.Show("Sous-lot modifié avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)

    End Sub
    ' ================= SUPPRIMER LOT =================
    Private Sub btnSupprimerLot_Click(sender As Object, e As EventArgs) Handles btnSupprimerLot.Click
        If idLotSelectionne = -1 Then Exit Sub
        If MessageBox.Show("Supprimer ce lot et ses sous-lots ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Exit Sub

        Using conn = DbConnection.GetConnection()
            conn.Open()
            ' Supprimer les sous-lots
            Dim sql1 = "DELETE FROM souslot WHERE id_lot=@id"
            Using cmd1 As New NpgsqlCommand(sql1, conn)
                cmd1.Parameters.AddWithValue("@id", idLotSelectionne)
                cmd1.ExecuteNonQuery()
            End Using
            ' Supprimer le lot
            Dim sql2 = "DELETE FROM lot WHERE id_lot=@id"
            Using cmd2 As New NpgsqlCommand(sql2, conn)
                cmd2.Parameters.AddWithValue("@id", idLotSelectionne)
                cmd2.ExecuteNonQuery()
            End Using
        End Using

        ChargerLots()
        dgvSousLots.DataSource = Nothing
        idLotSelectionne = -1
        MessageBox.Show("Lot supprimé avec succès")
        txtNomLot.Text = ""
        ActiverSousLot(False)
        ActiverGestionActivites(False)
    End Sub

    ' ================= SUPPRIMER SOUS-LOT =================
    Private Sub btnSupprimerSousLot_Click(sender As Object, e As EventArgs) Handles btnSupprimerSousLot.Click
        If idSousLotSelectionne = -1 Then Exit Sub

        If MessageBox.Show("Supprimer ce sous-lot et toutes ses activités ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
            Exit Sub
        End If

        Using conn = DbConnection.GetConnection()
            conn.Open()

            ' Utiliser une transaction pour garantir la cohérence
            Using trans = conn.BeginTransaction()
                Try
                    ' Supprimer les activités liées au sous-lot
                    Dim sqlActivites = "DELETE FROM activite WHERE id_sous_lot=@id"
                    Using cmdAct As New NpgsqlCommand(sqlActivites, conn, trans)
                        cmdAct.Parameters.AddWithValue("@id", idSousLotSelectionne)
                        cmdAct.ExecuteNonQuery()
                    End Using

                    ' Supprimer le sous-lot
                    Dim sqlSousLot = "DELETE FROM souslot WHERE id_sous_lot=@id"
                    Using cmdSL As New NpgsqlCommand(sqlSousLot, conn, trans)
                        cmdSL.Parameters.AddWithValue("@id", idSousLotSelectionne)
                        cmdSL.ExecuteNonQuery()
                    End Using

                    trans.Commit()
                Catch ex As Exception
                    trans.Rollback()
                    MessageBox.Show("Erreur lors de la suppression : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End Try
            End Using
        End Using

        ChargerSousLots(idLotSelectionne)
        idSousLotSelectionne = -1
        txtNomSousLot.Clear()
        MessageBox.Show("Sous-lot et activités supprimés avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' ================= GESTION ACTIVITÉS =================



    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click
        Me.Close()
    End Sub
    Private Sub ActiverSousLot(activer As Boolean)
        txtNomSousLot.Enabled = activer
        btnAjouterSousLot.Enabled = activer
        btnModifierSousLot.Enabled = activer
        btnSupprimerSousLot.Enabled = activer

        dpDateLivraison.Enabled = activer
        txtStatutLivraison.Enabled = activer
    End Sub

    Private Sub ChargerActivites(idSousLotSelectionne As Integer)
        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql = "SELECT 
            id_activite,
            nom,
            description,
            nombre_prevu,
            statut,
            unite_oeuvre,
            prix
        FROM activite
        WHERE id_sous_lot=@id
        ORDER BY id_activite"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idSousLotSelectionne)
                Dim da As New NpgsqlDataAdapter(cmd)
                Dim dt As New DataTable
                da.Fill(dt)
                dgvActivites.DataSource = dt
            End Using
        End Using

        If dgvActivites.Columns.Contains("id_activite") Then
            dgvActivites.Columns("id_activite").Visible = False
        End If
    End Sub
    Private Sub NettoyerActivites()
        cbNom.SelectedIndex = -1

        txtDescription.Clear()
        txtNombrePrevu.Clear()
        txtPrix.Clear()
        cbStatut.SelectedIndex = -1
        idActiviteSelectionnee = -1
    End Sub

    Private Sub ActiverGestionActivites(activer As Boolean)
        dgvActivites.Enabled = activer
        btnAjouter.Enabled = activer
        btnModifier.Enabled = activer
        btnSupprimer.Enabled = activer


        cbStatut.Enabled = activer
        txtNombrePrevu.Enabled = activer
        txtDescription.Enabled = activer
        cbNom.Enabled = activer
    End Sub
    Private Sub dgvSousLots_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSousLots.CellClick

        If dgvSousLots.CurrentRow Is Nothing Then
            idSousLotSelectionne = -1
            ActiverGestionActivites(False)
            Exit Sub
        End If

        idSousLotSelectionne = CInt(dgvSousLots.CurrentRow.Cells("id_sous_lot").Value)
        txtNomSousLot.Text = dgvSousLots.CurrentRow.Cells("nom").Value.ToString()

        ' 🔥 SYNCHRO CHECKBOX
        Dim val = dgvSousLots.CurrentRow.Cells("a_facturer").Value

        If val IsNot Nothing AndAlso Not IsDBNull(val) Then
            chkFacturerSousLot.Checked = CBool(val)
        Else
            chkFacturerSousLot.Checked = False
        End If

        ' Charger activités
        ChargerActivites(idSousLotSelectionne)
        Dim nbLignesActives = dgvActivites.Rows.Cast(Of DataGridViewRow)().Count(Function(r) Not r.IsNewRow)

        If nbLignesActives > 0 Then
            ActiverGestionActivites(True)
        Else
            ActiverGestionActivites(False)
        End If

    End Sub
    Private Sub txtPrix_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPrix.KeyPress
        ' Autorise les chiffres, le backspace (8), le point (46) et la virgule (44)
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso e.KeyChar <> "."c AndAlso e.KeyChar <> ","c Then
            e.Handled = True
        End If

        ' Si l'utilisateur tape une virgule, on la remplace par un point
        If e.KeyChar = ","c Then
            e.KeyChar = "."c
        End If

        ' Empêche de mettre deux points
        If e.KeyChar = "."c AndAlso txtPrix.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub
    Private Sub txtPrix_TextChanged(sender As Object, e As EventArgs) Handles txtPrix.TextChanged
        If txtPrix.Text.Contains(",") Then
            Dim curseur As Integer = txtPrix.SelectionStart
            txtPrix.Text = txtPrix.Text.Replace(","c, "."c)
            txtPrix.SelectionStart = curseur
        End If
    End Sub
End Class
