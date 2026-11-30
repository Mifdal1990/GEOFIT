Imports System.Data
Imports System.Drawing
Imports Npgsql
Imports System.Text.RegularExpressions

Public Class FrmSaisieTemps
    Inherits BaseFormModern

    Private idOperateur As Integer
    Private idTempsSelectionne As Integer = -1
    Private isLoading As Boolean = False

    ' CONTROLES
    Private cbProjet As ComboBox
    Private cbLot As ComboBox
    Private cbSousLot As ComboBox
    Private cbActivite As ComboBox
    Private dtpDate As DateTimePicker
    Private txtHeures As TextBox
    Private txtMinutes As TextBox
    Private btnEnregistrer As Button
    Private btnActualiser As Button
    Private btnFiltrer As Button
    Private dgvTemps As DataGridView
    Private lblProjet As Label
    Private lblLot As Label
    Private lblSousLot As Label
    Private lblActivite As Label
    Private lblDate As Label
    Private lblHeures As Label
    Private lblMinutes As Label

    Private lblOperateur As Label

    Private txtUnite As TextBox
    Private lblUnite As Label

    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button

    Private cbOperateur As ComboBox
    ' ================= CONSTRUCTEUR =================
    Public Sub New(idOperateur As Integer)
        MyBase.New()

        Me.idOperateur = idOperateur

        Dim nom = DBHelper.GetNomCompletOperateur(idOperateur)
        SetHeader("Saisie Temps Activité", nom)

        BuildUI()
        CenterFormControls()

        ThemeManager.ApplyFormTheme(Me)

        ChargerProjets()
        ChargerDgvTemps()

        CreerOverlayAide()  ' Toujours créer l'overlay avant le bouton
        CreerBoutonAide()   ' Ensuite créer le bouton Aide
        AddHandler Me.Resize, AddressOf FrmResize
        ChargerComboOperateurs()
        cbOperateur.SelectedValue = idOperateur
        cbOperateur.DropDownStyle = ComboBoxStyle.DropDownList
        cbOperateur.Enabled = True
        ChargerComboOperateurs()
        cbOperateur.SelectedValue = idOperateur
        If GetRoleOperateur().ToUpper() = "EMPLOYE" Then
            cbOperateur.SelectedValue = idOperateur
            cbOperateur.DropDownStyle = ComboBoxStyle.DropDownList
            cbOperateur.Enabled = False
        End If
        txtUnite.Text = 0
    End Sub
    Private Sub ChargerComboOperateurs()
        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String = "
            SELECT id_operateur, 
                   nom || ' ' || prenom AS nom_complet
            FROM operateur
            WHERE role <> 'ADMIN'
            ORDER BY nom, prenom"

            Dim da As New NpgsqlDataAdapter(sql, conn)
            Dim dt As New DataTable
            da.Fill(dt)

            cbOperateur.DataSource = Nothing
            cbOperateur.DataSource = dt
            cbOperateur.DisplayMember = "nom_complet"
            cbOperateur.ValueMember = "id_operateur"
            cbOperateur.SelectedIndex = -1
        End Using
    End Sub


    ' ================= BUILD =================
    Private Sub BuildUI()

        isLoading = True

        ' ================= CONTROLES =================
        cbProjet = CreateCombo()
        cbLot = CreateCombo()
        cbSousLot = CreateCombo()
        cbActivite = CreateCombo()
        cbOperateur = CreateCombo()

        Me.Controls.Add(cbOperateur)

        dtpDate = New DateTimePicker With {.Width = 200, .Format = DateTimePickerFormat.Short}

        ' ===== DEUX CHAMPS HEURES / MINUTES =====
        txtHeures = New TextBox With {.Width = 60, .MaxLength = 2}
        txtMinutes = New TextBox With {.Width = 60, .MaxLength = 2}

        ' ===== NOUVEAU CHAMP QUANTITE REALISEE =====
        txtUnite = New TextBox With {.Width = 100, .MaxLength = 10}
        lblUnite = New Label With {.Text = "Quantité réalisée", .AutoSize = True, .Font = New Font("Segoe UI", 12, FontStyle.Bold), .ForeColor = Color.White}

        btnEnregistrer = New Button With {.Text = "Enregistrer", .Width = 130, .Height = 35}
        btnActualiser = New Button With {.Text = "Actualiser", .Width = 130, .Height = 35}
        btnFiltrer = New Button With {.Text = "Filtrer", .Width = 130, .Height = 35}

        dgvTemps = New DataGridView With {
        .ReadOnly = True,
        .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    }

        ' ================= LABELS =================

        lblProjet = New Label With {.Text = "Projets", .AutoSize = True, .Font = New Font("Segoe UI", 12, FontStyle.Bold), .ForeColor = Color.White}
        lblLot = New Label With {.Text = "Lots", .AutoSize = True, .Font = New Font("Segoe UI", 12, FontStyle.Bold), .ForeColor = Color.White}
        lblSousLot = New Label With {.Text = "Sous-lots", .AutoSize = True, .Font = New Font("Segoe UI", 12, FontStyle.Bold), .ForeColor = Color.White}
        lblActivite = New Label With {.Text = "Activités", .AutoSize = True, .Font = New Font("Segoe UI", 12, FontStyle.Bold), .ForeColor = Color.White}
        lblDate = New Label With {.Text = "Date", .AutoSize = True, .Font = New Font("Segoe UI", 12, FontStyle.Bold), .ForeColor = Color.White}
        lblHeures = New Label With {.Text = "Heures", .AutoSize = True, .Font = New Font("Segoe UI", 12, FontStyle.Bold), .ForeColor = Color.White}
        lblMinutes = New Label With {.Text = "Minutes", .AutoSize = True, .Font = New Font("Segoe UI", 12, FontStyle.Bold), .ForeColor = Color.White}
        cbOperateur = CreateCombo()

        lblOperateur = New Label With {
    .Text = "Opérateur",
    .AutoSize = True,
    .Font = New Font("Segoe UI", 12, FontStyle.Bold),
    .ForeColor = Color.White
}

        Me.Controls.Add(cbOperateur)
        Me.Controls.Add(lblOperateur)
        ' ================= ADD CONTROLS =================
        Me.Controls.AddRange({
        lblProjet, lblLot, lblSousLot, lblActivite,
        lblDate, lblHeures, lblMinutes, lblUnite,
        cbProjet, cbLot, cbSousLot, cbActivite,
        dtpDate, txtHeures, txtMinutes, txtUnite,
        btnEnregistrer, btnActualiser, btnFiltrer,
        dgvTemps
    })

        ' ================= EVENTS =================
        AddHandler txtHeures.Enter, AddressOf txtHeures_Enter
        AddHandler txtMinutes.Enter, AddressOf txtHeures_Enter

        AddHandler txtHeures.Leave, AddressOf txtHeures_Leave
        AddHandler txtMinutes.Leave, AddressOf txtHeures_Leave

        AddHandler cbProjet.SelectedIndexChanged, AddressOf cbProjet_SelectedIndexChanged
        AddHandler cbLot.SelectedIndexChanged, AddressOf cbLot_SelectedIndexChanged
        AddHandler cbSousLot.SelectedIndexChanged, AddressOf cbSousLot_SelectedIndexChanged

        AddHandler btnEnregistrer.Click, AddressOf btnEnregistrer_Click
        AddHandler btnActualiser.Click, AddressOf btnActualiser_Click
        AddHandler btnFiltrer.Click, AddressOf btnFiltrer_Click
        AddHandler dgvTemps.CellClick, AddressOf dgvTemps_CellClick

        AddHandler txtHeures.KeyPress, AddressOf txtNumber_KeyPress
        AddHandler txtMinutes.KeyPress, AddressOf txtNumber_KeyPress
        AddHandler txtHeures.TextChanged, AddressOf txtNumber_TextChanged
        AddHandler txtMinutes.TextChanged, AddressOf txtNumber_TextChanged
        AddHandler txtUnite.KeyPress, AddressOf txtUnite_KeyPress
        AddHandler txtUnite.TextChanged, AddressOf txtUnite_TextChanged

        isLoading = False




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
        "GUIDE D’UTILISATION DU SAISIE TEMPS" & vbCrLf & vbCrLf &
        "1. Sélectionnez le projet, lot, sous-lot et activité." & vbCrLf &
        "2. Choisissez la date de saisie ou de modification." & vbCrLf &
        "3. Saisissez le nombre d'heures et les minutes travaillées." & vbCrLf &
        "4. Cliquez sur 'Enregistrer' pour créer une nouvelle entrée." & vbCrLf &
        "5. Pour modifier un enregistrement existant :" & vbCrLf &
        "   - Double-cliquez sur la ligne du DataGridView." & vbCrLf &
        "   - Les valeurs apparaissent dans les champs de saisie." & vbCrLf &
        "   - Cliquez sur 'Modifier' pour enregistrer la modification." & vbCrLf &
        "6. Vous pouvez filtrer les pointages par date avec le bouton 'Filtrer'." & vbCrLf &
        "7. Les colonnes 'Heures', 'Minutes' et 'Total' sont calculées automatiquement." & vbCrLf &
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
    Private Sub CenterFormControls()

        Dim topMargin As Integer = 120
        Dim startX As Integer = 40
        Dim spacing As Integer = 220

        ' ================== COMBOBOX ==================
        cbProjet.Location = New Point(startX, topMargin)
        cbLot.Location = New Point(startX + spacing, topMargin)
        cbSousLot.Location = New Point(startX + spacing * 2, topMargin)
        cbActivite.Location = New Point(startX + spacing * 3, topMargin)
        cbOperateur.Location = New Point(startX + spacing * 4, topMargin)

        ' ================== LABELS COMBO ==================
        lblProjet.Location = New Point(cbProjet.Left, cbProjet.Top - 23)
        lblLot.Location = New Point(cbLot.Left, cbLot.Top - 23)
        lblSousLot.Location = New Point(cbSousLot.Left, cbSousLot.Top - 23)
        lblActivite.Location = New Point(cbActivite.Left, cbActivite.Top - 23)
        lblOperateur.Location = New Point(cbOperateur.Left, cbOperateur.Top - 23)


        ' ================== DATE ==================
        dtpDate.Location = New Point(startX, topMargin + 60)
        lblDate.Location = New Point(dtpDate.Left, dtpDate.Top - 23)

        ' ================== INPUTS ==================
        txtHeures.Location = New Point(startX + 220, topMargin + 60)
        txtMinutes.Location = New Point(startX + 290, topMargin + 60)
        txtUnite.Location = New Point(startX + 360, topMargin + 60)

        ' ================== LABELS INPUT ==================
        lblHeures.Location = New Point(txtHeures.Left, txtHeures.Top - 23)
        lblMinutes.Location = New Point(txtMinutes.Left, txtMinutes.Top - 23)
        lblUnite.Location = New Point(txtUnite.Left, txtUnite.Top - 23)

        ' ================== BOUTONS ==================
        btnEnregistrer.Location = New Point(startX + 500, topMargin + 55)
        btnFiltrer.Location = New Point(startX + 640, topMargin + 55)
        btnActualiser.Location = New Point(startX + 780, topMargin + 55)

        ' ================== DATAGRID ==================
        dgvTemps.Location = New Point(startX, topMargin + 120)

        dgvTemps.Size = New Size(Me.ClientSize.Width - 80, Me.ClientSize.Height - (topMargin + 150))



        Me.Controls.Add(lblOperateur)
        lblOperateur.Location = New Point(cbOperateur.Left, cbOperateur.Top - 23)
    End Sub
    ' ================= VALIDATION NUMERIQUE =================
    Private Sub txtNumber_KeyPress(sender As Object, e As KeyPressEventArgs)
        ' Autoriser uniquement chiffres et Backspace
        If Char.IsDigit(e.KeyChar) OrElse e.KeyChar = ChrW(Keys.Back) Then Exit Sub
        e.Handled = True
    End Sub

    Private Sub txtNumber_TextChanged(sender As Object, e As EventArgs)
        Dim tb = CType(sender, TextBox)
        If tb.Text.Contains(" ") Then
            Dim pos = tb.SelectionStart
            tb.Text = tb.Text.Replace(" ", "")
            tb.SelectionStart = Math.Max(0, pos - 1)
        End If
    End Sub


    ' Vider le TextBox au focus
    Private Sub txtHeures_Enter(sender As Object, e As EventArgs)
        Dim tb As TextBox = CType(sender, TextBox)
        tb.Clear()
    End Sub

    ' (Optionnel) Restaurer un placeholder si vide au focus perdu
    Private Sub txtHeures_Leave(sender As Object, e As EventArgs)
        Dim tb As TextBox = CType(sender, TextBox)
        If String.IsNullOrWhiteSpace(tb.Text) Then
            tb.Text = "" ' ou mettre un texte par défaut comme "0,00"
        End If
    End Sub

    ' =================== GESTION DE LA SAISIE ===================
    Private Sub txtHeures_KeyPress(sender As Object, e As KeyPressEventArgs)
        ' Autoriser uniquement les chiffres
        If Char.IsDigit(e.KeyChar) Then Exit Sub

        ' Autoriser Backspace
        If e.KeyChar = ChrW(Keys.Back) Then Exit Sub

        ' Autoriser uniquement la virgule, une seule fois
        If e.KeyChar = ","c Then
            If txtHeures.Text.Contains(",") Then
                e.Handled = True ' Bloquer si une virgule existe déjà
            End If
            Exit Sub
        End If

        ' Bloquer tout le reste (y compris le point)
        e.Handled = True
    End Sub

    ' =================== SUPPRESSION DES ESPACES ===================
    Private Sub txtHeures_TextChanged(sender As Object, e As EventArgs)
        If txtHeures.Text.Contains(" ") Then
            Dim pos = txtHeures.SelectionStart
            txtHeures.Text = txtHeures.Text.Replace(" ", "")
            txtHeures.SelectionStart = Math.Max(0, pos - 1)
        End If
    End Sub

    ' =================== BLOQUER COLLAGE TEXTE INVALIDE ===================
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If txtHeures IsNot Nothing AndAlso txtHeures.Focused AndAlso keyData = (Keys.Control Or Keys.V) Then
            Dim clipText = Clipboard.GetText()

            ' Autoriser uniquement chiffres et virgule
            If Not Regex.IsMatch(clipText, "^[0-9,]+$") Then
                Return True ' Bloquer collage
            End If
        End If

        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    ' =================== GESTION DE LA SAISIE POUR txtUnite ===================
    ' =================== GESTION DE LA SAISIE POUR txtUnite ===================
    Private Sub txtUnite_KeyPress(sender As Object, e As KeyPressEventArgs)
        Dim tb = CType(sender, TextBox)

        ' 1. Convertir le point en virgule automatiquement
        If e.KeyChar = "."c Then
            e.KeyChar = ","c
        End If

        ' 2. Autoriser uniquement les chiffres
        If Char.IsDigit(e.KeyChar) Then Exit Sub

        ' 3. Autoriser Backspace
        If e.KeyChar = ChrW(Keys.Back) Then Exit Sub

        ' 4. Autoriser une seule virgule
        If e.KeyChar = ","c Then
            If tb.Text.Contains(",") Then
                e.Handled = True ' Bloquer si une virgule existe déjà
            End If
            Exit Sub
        End If

        ' 5. Bloquer tout le reste
        e.Handled = True
    End Sub
    ' =================== SUPPRESSION DES CARACTERES INVALIDES ===================
    ' =================== SUPPRESSION DES CARACTERES INVALIDES ===================
    Private Sub txtUnite_TextChanged(sender As Object, e As EventArgs)
        Dim tb = CType(sender, TextBox)

        ' Remplacer les points par des virgules (cas du copier-coller)
        If tb.Text.Contains(".") Then
            Dim pos = tb.SelectionStart
            tb.Text = tb.Text.Replace(".", ",")
            tb.SelectionStart = pos
        End If

        ' Supprimer tout ce qui n'est pas chiffre ou virgule
        Dim regex As New System.Text.RegularExpressions.Regex("[^0-9,]")
        If regex.IsMatch(tb.Text) Then
            Dim pos = tb.SelectionStart
            tb.Text = regex.Replace(tb.Text, "")
            tb.SelectionStart = Math.Max(0, pos - 1)
        End If

        ' S'assurer qu'il n'y a qu'une seule virgule (sécurité renforcée)
        Dim parts = tb.Text.Split(","c)
        If parts.Length > 2 Then
            tb.Text = parts(0) & "," & String.Join("", parts.Skip(1))
            tb.SelectionStart = tb.Text.Length
        End If
    End Sub

    ' ================= POSITION =================
    Private Function CreateCombo() As ComboBox
        Return New ComboBox With {.Width = 200, .DropDownStyle = ComboBoxStyle.DropDownList}
    End Function

    Private Sub FrmResize(sender As Object, e As EventArgs)
        CenterFormControls()
    End Sub

    ' ================= CHARGER COMBO =================
    Private Sub ChargerProjets()

        Dim role As String = GetRoleOperateur().ToUpper()

        Dim sql As String

        If role = "ADMIN" Then

            ' ===== PROJETS OU IL EST RESPONSABLE =====
            sql =
        "SELECT id_projet, nom_projet
         FROM projet
         WHERE responsable_id = @id"

        Else

            ' ===== COMPORTEMENT NORMAL =====
            sql =
        "SELECT DISTINCT p.id_projet, p.nom_projet
         FROM projet p
         INNER JOIN projet_operateur_autorise poa
           ON p.id_projet = poa.id_projet
         WHERE poa.id_operateur = @id"

        End If

        ChargerCombo("projet", cbProjet, sql, "@id", idOperateur)

    End Sub


    Private Sub ChargerCombo(type As String, cb As ComboBox, sql As String, param As String, val As Object)

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue(param, val)

                Dim dt As New DataTable
                Using da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using

                cb.DataSource = dt
                cb.DisplayMember = If(type = "projet", "nom_projet", "nom")
                cb.ValueMember = If(type = "projet", "id_projet",
                                 If(type = "lot", "id_lot",
                                 If(type = "souslot", "id_sous_lot", "id_activite")))

                cb.SelectedIndex = -1
            End Using
        End Using

    End Sub

    ' ================= CASCADE =================
    Private Sub cbProjet_SelectedIndexChanged(sender As Object, e As EventArgs)
        If isLoading OrElse cbProjet.SelectedValue Is Nothing OrElse TypeOf cbProjet.SelectedValue Is DataRowView Then Exit Sub
        ChargerCombo("lot", cbLot, "SELECT id_lot, nom FROM lot WHERE id_projet=@id", "@id", cbProjet.SelectedValue)
    End Sub

    Private Sub cbLot_SelectedIndexChanged(sender As Object, e As EventArgs)
        If isLoading OrElse cbLot.SelectedValue Is Nothing OrElse TypeOf cbLot.SelectedValue Is DataRowView Then Exit Sub
        ChargerCombo("souslot", cbSousLot, "SELECT id_sous_lot, nom FROM souslot WHERE id_lot=@id", "@id", cbLot.SelectedValue)
    End Sub

    Private Sub cbSousLot_SelectedIndexChanged(sender As Object, e As EventArgs)
        If isLoading OrElse cbSousLot.SelectedValue Is Nothing OrElse TypeOf cbSousLot.SelectedValue Is DataRowView Then Exit Sub
        ChargerCombo("activite", cbActivite, "SELECT id_activite, nom FROM activite WHERE id_sous_lot=@id", "@id", cbSousLot.SelectedValue)
    End Sub


    ' ================= DATE SAFE =================
    Private Function ConvertToDateTime(v As Object) As DateTime

        If v Is Nothing OrElse v Is DBNull.Value Then Return Date.Today
        If TypeOf v Is DateOnly Then Return CType(v, DateOnly).ToDateTime(TimeOnly.MinValue)
        If TypeOf v Is DateTime Then Return CType(v, DateTime)

        Return Convert.ToDateTime(v)

    End Function

    ' ================= CLICK DGV =================
    Private Sub dgvTemps_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Exit Sub

        Try
            Dim row = dgvTemps.Rows(e.RowIndex)
            If row.Cells("id_temps").Value Is Nothing OrElse row.Cells("id_activite").Value Is DBNull.Value Then
                MessageBox.Show("Sélectionnez une ligne contenant des valeurs valides.")
                Exit Sub
            End If

            idTempsSelectionne = CInt(row.Cells("id_temps").Value)

            ' ===== Conversion heures décimales en heures + minutes =====
            Dim heuresDecimal As Decimal = If(row.Cells("heures").Value IsNot DBNull.Value, Convert.ToDecimal(row.Cells("heures").Value), 0D)
            Dim heuresEntiere As Integer = Math.Floor(heuresDecimal)
            Dim minutes As Integer = Math.Round((heuresDecimal - heuresEntiere) * 60)

            txtHeures.Text = heuresEntiere.ToString()
            txtMinutes.Text = minutes.ToString("00")

            txtUnite.Text = If(row.Cells("quantite_realisee").Value IsNot DBNull.Value, row.Cells("quantite_realisee").Value.ToString(), "")

            dtpDate.Value = ConvertToDateTime(row.Cells("date_saisie").Value)

            Dim idActivite As Integer = CInt(row.Cells("id_activite").Value)
            ChargerHierarchyFromActivite(idActivite)

            btnEnregistrer.Text = "Modifier"

        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub
    ' ================= HIERARCHIE =================
    Private Sub ChargerHierarchyFromActivite(idActivite As Integer)

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql =
            "SELECT a.id_sous_lot, s.id_lot, l.id_projet
             FROM activite a
             JOIN souslot s ON a.id_sous_lot=s.id_sous_lot
             JOIN lot l ON s.id_lot=l.id_lot
             WHERE a.id_activite=@id"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idActivite)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then

                        Dim idSousLot = rd("id_sous_lot")
                        Dim idLot = rd("id_lot")
                        Dim idProjet = rd("id_projet")

                        cbProjet.SelectedValue = idProjet
                        ChargerCombo("lot", cbLot, "SELECT id_lot, nom FROM lot WHERE id_projet=@id", "@id", idProjet)

                        cbLot.SelectedValue = idLot
                        ChargerCombo("souslot", cbSousLot, "SELECT id_sous_lot, nom FROM souslot WHERE id_lot=@id", "@id", idLot)

                        cbSousLot.SelectedValue = idSousLot
                        ChargerCombo("activite", cbActivite, "SELECT id_activite, nom FROM activite WHERE id_sous_lot=@id", "@id", idSousLot)

                        cbActivite.SelectedValue = idActivite

                    End If
                End Using
            End Using
        End Using

    End Sub

    ' ================= SAVE =================
    ' ================= VERIFICATION CONGE =================
    Private Function EstEnConge(dateSaisie As DateTime) As Boolean

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String =
        "SELECT EXISTS (
            SELECT 1
            FROM demande_conge dc
            INNER JOIN validation_conge vc 
                ON dc.id_demande = vc.id_demande
            WHERE dc.id_operateur = @op
              AND vc.statut = 'VALIDÉ'
              AND @date BETWEEN dc.date_debut AND dc.date_fin
        );"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@op", idOperateur)
                cmd.Parameters.AddWithValue("@date", dateSaisie.Date)

                Return Convert.ToBoolean(cmd.ExecuteScalar())
            End Using

        End Using

    End Function

    ' ================= SAUVEGARDE =================
    Private Sub btnEnregistrer_Click(sender As Object, e As EventArgs)

        ' ================= VALIDATION OPERATEUR =================
        If cbOperateur.SelectedValue Is Nothing Then
            MessageBox.Show("Sélectionnez un opérateur")
            Exit Sub
        End If

        Dim idOp As Integer = CInt(cbOperateur.SelectedValue)

        ' 🔴 BLOQUER SI CONGE
        If EstEnConge(dtpDate.Value) Then
            MessageBox.Show("Ce jour-là vous êtes en congé",
                        "Saisie interdite",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' ================= VALIDATIONS =================
        If txtHeures.Text.Trim = "" Then
            MessageBox.Show("Entrez les heures")
            Exit Sub
        End If

        If txtMinutes.Text.Trim = "" Then
            MessageBox.Show("Entrez les minutes")
            Exit Sub
        End If

        If cbActivite.SelectedValue Is Nothing Then
            MessageBox.Show("Sélectionnez une activité")
            Exit Sub
        End If

        Dim qRealisee As Decimal = 0
        If Not String.IsNullOrWhiteSpace(txtUnite.Text) Then
            If Not Decimal.TryParse(txtUnite.Text, qRealisee) Then
                MessageBox.Show("Quantité réalisée invalide")
                Exit Sub
            End If
        End If

        Dim h As Integer, m As Integer

        If Not Integer.TryParse(txtHeures.Text, h) Then
            MessageBox.Show("Heures invalides")
            Exit Sub
        End If

        If Not Integer.TryParse(txtMinutes.Text, m) OrElse m < 0 OrElse m > 59 Then
            MessageBox.Show("Minutes invalides")
            Exit Sub
        End If

        Dim heuresDecimal As Decimal = h + (m / 60D)

        Using conn = DbConnection.GetConnection()
            conn.Open()

            ' ================= UPDATE =================
            If idTempsSelectionne <> -1 Then

                Using cmd As New NpgsqlCommand(
                "UPDATE temps_saisie 
                 SET heures_travaillees=@h, 
                     date_saisie=@d, 
                     quantite_realisee=@q,
                     id_operateur=@op
                 WHERE id_temps=@id", conn)

                    cmd.Parameters.AddWithValue("@h", heuresDecimal)
                    cmd.Parameters.AddWithValue("@d", dtpDate.Value.Date)
                    cmd.Parameters.AddWithValue("@q", qRealisee)
                    cmd.Parameters.AddWithValue("@op", idOp)
                    cmd.Parameters.AddWithValue("@id", idTempsSelectionne)

                    cmd.ExecuteNonQuery()
                End Using

            Else

                ' ================= INSERT =================
                Using cmd As New NpgsqlCommand(
                "INSERT INTO temps_saisie
                (id_operateur, id_activite, heures_travaillees, date_saisie, quantite_realisee)
                VALUES (@op, @act, @h, @d, @q)", conn)

                    cmd.Parameters.AddWithValue("@op", idOp)
                    cmd.Parameters.AddWithValue("@act", cbActivite.SelectedValue)
                    cmd.Parameters.AddWithValue("@h", heuresDecimal)
                    cmd.Parameters.AddWithValue("@d", dtpDate.Value.Date)
                    cmd.Parameters.AddWithValue("@q", qRealisee)

                    cmd.ExecuteNonQuery()
                End Using

            End If
        End Using

        ' ================= RESET =================
        txtHeures.Clear()
        txtMinutes.Clear()
        txtUnite.Clear()

        ChargerDgvTemps()

    End Sub



    Private Sub ResetForm()
        txtHeures.Clear()
        txtMinutes.Clear()
        idTempsSelectionne = -1
        btnEnregistrer.Text = "Enregistrer"
        dtpDate.Value = Date.Today
        cbProjet.SelectedIndex = -1
        cbLot.SelectedIndex = -1
        cbSousLot.SelectedIndex = -1
        cbActivite.SelectedIndex = -1
    End Sub

    ' ================= DGV =================
    Private Sub ChargerDgvTemps()

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String = "
        SELECT t.id_temps, t.id_activite, t.heures_travaillees AS heures, t.date_saisie,
               t.quantite_realisee, -- nouvelle colonne
               a.nom AS activite, s.nom AS sous_lot, l.nom AS lot, p.nom_projet AS projet
        FROM temps_saisie t
        JOIN activite a ON t.id_activite=a.id_activite
        JOIN souslot s ON a.id_sous_lot=s.id_sous_lot
        JOIN lot l ON s.id_lot=l.id_lot
        JOIN projet p ON l.id_projet=p.id_projet
        WHERE t.id_operateur=@op AND t.valide=FALSE
        "

            Dim cmd As New NpgsqlCommand()
            cmd.Connection = conn
            cmd.Parameters.AddWithValue("@op", idOperateur)

            ' FILTRAGE DYNAMIQUE
            If cbProjet.SelectedValue IsNot Nothing AndAlso TypeOf cbProjet.SelectedValue Is Integer Then
                sql &= " AND p.id_projet=@idProjet"
                cmd.Parameters.AddWithValue("@idProjet", cbProjet.SelectedValue)
            End If

            If cbLot.SelectedValue IsNot Nothing AndAlso TypeOf cbLot.SelectedValue Is Integer Then
                sql &= " AND l.id_lot=@idLot"
                cmd.Parameters.AddWithValue("@idLot", cbLot.SelectedValue)
            End If

            If cbSousLot.SelectedValue IsNot Nothing AndAlso TypeOf cbSousLot.SelectedValue Is Integer Then
                sql &= " AND s.id_sous_lot=@idSousLot"
                cmd.Parameters.AddWithValue("@idSousLot", cbSousLot.SelectedValue)
            End If

            If cbActivite.SelectedValue IsNot Nothing AndAlso TypeOf cbActivite.SelectedValue Is Integer Then
                sql &= " AND a.id_activite=@idActivite"
                cmd.Parameters.AddWithValue("@idActivite", cbActivite.SelectedValue)
            End If

            sql &= " AND t.date_saisie=@date"
            cmd.Parameters.AddWithValue("@date", dtpDate.Value.Date)

            sql &= " ORDER BY t.date_saisie DESC"
            cmd.CommandText = sql

            Dim dt As New DataTable
            Using da As New NpgsqlDataAdapter(cmd)
                da.Fill(dt)
            End Using

            dgvTemps.DataSource = dt

            ' MASQUER COLONNES ID
            If dgvTemps.Columns.Contains("id_temps") Then dgvTemps.Columns("id_temps").Visible = False
            If dgvTemps.Columns.Contains("id_activite") Then dgvTemps.Columns("id_activite").Visible = False

        End Using

    End Sub
    Private Sub btnActualiser_Click(sender As Object, e As EventArgs)
        ResetForm()
        ChargerDgvTemps()
    End Sub

    Private Sub InitializeComponent()
        panelFooter.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTime
        ' 
        lblTime.Text = "17:01:04"
        ' 
        ' FrmSaisieTemps
        ' 
        ClientSize = New Size(900, 600)
        Name = "FrmSaisieTemps"
        panelFooter.ResumeLayout(False)
        ResumeLayout(False)

    End Sub

    Private Sub btnFiltrer_Click(sender As Object, e As EventArgs)
        ChargerDgvTemps()
    End Sub
    Private Function GetRoleOperateur() As String

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Using cmd As New NpgsqlCommand(
            "SELECT role FROM operateur WHERE id_operateur=@id", conn)

                cmd.Parameters.AddWithValue("@id", idOperateur)

                Dim result = cmd.ExecuteScalar()

                If result IsNot Nothing Then
                    Return result.ToString()
                End If

            End Using
        End Using

        Return ""

    End Function


End Class