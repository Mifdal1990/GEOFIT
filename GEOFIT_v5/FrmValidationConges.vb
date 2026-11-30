Imports System.Net
Imports System.Net.Mail
Imports System.Net.NetworkInformation
Imports System.Text
Imports Npgsql
Imports System.IO

Public Class FrmValidationConges
    Inherits BaseFormModern

    Private idResponsable As Integer
    Private roleResponsable As String

    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button


    Public Sub New(idResponsable As Integer)
        MyBase.New()
        Me.idResponsable = idResponsable
        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(idResponsable)

        ' Appliquer header dynamiquement
        SetHeader("Gestion des congés", nomComplet)

        InitializeComponent()
        ThemeManager.ApplyFormTheme(Me)

        roleResponsable = GetRoleUtilisateur(idResponsable)
        ' Dans FrmValidationConges_Load
        cbAnnee.Items.Clear()
        For i As Integer = DateTime.Now.Year - 2 To DateTime.Now.Year + 10
            cbAnnee.Items.Add(i.ToString())
        Next
        cbAnnee.SelectedItem = DateTime.Now.Year.ToString()

        cbMois.Items.Clear()
        cbMois.Items.Add("TOUS LES MOIS")
        cbMois.Items.AddRange({"Janvier", "Février", "Mars", "Avril", "Mai", "Juin", "Juillet", "Août", "Septembre", "Octobre", "Novembre", "Décembre"})
        cbMois.SelectedIndex = 0
    End Sub

    ' ================= LOAD =================
    Private Sub FrmValidationConges_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvConges.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvConges.MultiSelect = False
        dgvConges.ReadOnly = True
        dgvConges.AllowUserToAddRows = False

        ChargerConges()

        btnValider.Enabled = False
        btnRefuser.Enabled = False
        txtCommentaire.Enabled = False
        lblCommentaire.Text = "Commentaire (obligatoire uniquement si REFUS)"
        CreerOverlayAide()  ' Toujours créer l'overlay avant le bouton
        CreerBoutonAide()   ' Ensuite créer le bouton Aide
        AddHandler btnInvalider.Click, AddressOf btnInvalider_Click
        btnInvalider.Enabled = False
        cbStatut.Items.Clear()
        cbStatut.Items.Add("TOUS")
        cbStatut.Items.Add("EN_ATTENTE")
        cbStatut.Items.Add("VALIDÉ")
        cbStatut.Items.Add("REFUSÉ")
        cbStatut.SelectedIndex = 0
    End Sub

    ' ================= INVALIDATION =================
    Private Sub btnInvalider_Click(sender As Object, e As EventArgs)

        If dgvConges.CurrentRow Is Nothing Then Exit Sub

        Dim id As Integer = CInt(dgvConges.CurrentRow.Cells("id_demande").Value)

        If MessageBox.Show("Invalider cette demande ?", "Confirmation",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Exit Sub

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Using cmd As New NpgsqlCommand(
            "UPDATE demande_conge SET statut='EN_ATTENTE' WHERE id_demande=@id", conn)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using

        End Using

        ChargerConges()

    End Sub

    ' ================= TRAITEMENT CENTRAL =================
    Private Sub Traitement(statut As String)

        If dgvConges.CurrentRow Is Nothing Then Exit Sub

        Dim id As Integer = CInt(dgvConges.CurrentRow.Cells("id_demande").Value)
        Dim idOp As Integer = CInt(dgvConges.CurrentRow.Cells("id_operateur").Value)

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Using cmd As New NpgsqlCommand("UPDATE demande_conge SET statut=@s WHERE id_demande=@id", conn)
                cmd.Parameters.AddWithValue("@s", statut)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using

        End Using

        EnvoyerEmail(idOp, statut)
        ChargerConges()

        txtCommentaire.Clear()
        txtCommentaire.Enabled = False
    End Sub
    Private Sub EnvoyerEmail(idOperateur As Integer, statut As String)

        Dim email = GetEmailOperateur(idOperateur)

        Dim mail As New MailMessage()
        mail.To.Add(email)
        mail.Subject = "Congé mis à jour"
        mail.Body = "Statut : " & statut
        mail.IsBodyHtml = True

        Using smtp As New SmtpClient("smtp.gmail.com", 587)
            smtp.EnableSsl = True
            smtp.Credentials = New NetworkCredential("xxx", "xxx")
            smtp.Send(mail)
        End Using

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
    "GUIDE D’UTILISATION – GESTION DES CONGÉS" & vbCrLf & vbCrLf &
    "1. À l’ouverture, la liste des demandes de congés en attente s’affiche automatiquement." & vbCrLf &
    "2. Chaque ligne contient :" & vbCrLf &
    "   - Le nom de l’opérateur" & vbCrLf &
    "   - Le type de congé" & vbCrLf &
    "   - Les dates de début et de fin" & vbCrLf &
    "   - La période calculée en jours ouvrés" & vbCrLf &
    "3. Cliquez sur une ligne pour sélectionner une demande." & vbCrLf &
    "4. Cliquez sur 'Valider' pour accepter la demande." & vbCrLf &
    "5. Cliquez sur 'Refuser' pour rejeter la demande :" & vbCrLf &
    "   - Saisissez un commentaire (obligatoire)" & vbCrLf &
    "   - Cliquez sur le bouton 'Refuser' pour confirmer" & vbCrLf &
    "6. Après validation ou refus :" & vbCrLf &
    "   - Le statut de la demande est mis à jour" & vbCrLf &
    "   - L’action est enregistrée dans l’historique" & vbCrLf &
    "   - Un email est envoyé automatiquement à l’opérateur" & vbCrLf &
    "7. La liste est actualisée automatiquement après chaque opération." & vbCrLf &
    "⚠️ Le commentaire est obligatoire uniquement en cas de refus."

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

    ' ================= ROLE =================
    Private Function GetRoleUtilisateur(idOp As Integer) As String
        Using conn = DbConnection.GetConnection()
            conn.Open()
            Using cmd As New NpgsqlCommand(
                "SELECT role FROM operateur WHERE id_operateur=@id", conn)
                cmd.Parameters.AddWithValue("@id", idOp)
                Dim r = cmd.ExecuteScalar()
                Return If(r Is Nothing, "", r.ToString())
            End Using
        End Using
    End Function

    ' ================= CHARGER DEMANDES =================

    Private Sub ChargerConges(Optional annee As Integer? = Nothing,
                          Optional mois As Integer? = Nothing,
                          Optional statut As String = Nothing)

        Using conn = DbConnection.GetConnection()
            conn.Open()

            ' 1. Requête SQL incluant les IDs techniques et les infos nécessaires
            Dim sql As String = "
            SELECT  dc.id_demande, 
                    dc.id_operateur,
                    o.nom || ' ' || o.prenom AS nom_operateur,
                    dc.type_conge,
                    dc.date_debut,
                    dc.date_fin,
                    dc.option_conge,
                    dc.commentaire,
                    dc.statut,
                    dc.date_demande,
                    op.nom || ' ' || op.prenom AS nom_validateur
            FROM demande_conge dc
            JOIN operateur o ON dc.id_operateur = o.id_operateur
            LEFT JOIN validation_conge vc ON dc.id_demande = vc.id_demande
            LEFT JOIN operateur op ON vc.id_validateur = op.id_operateur
            WHERE 1=1"

            ' Filtres dynamiques
            If annee.HasValue Then
                sql &= " AND EXTRACT(YEAR FROM dc.date_debut) = @annee"
            End If

            If mois.HasValue AndAlso mois.Value > 0 Then
                sql &= " AND EXTRACT(MONTH FROM dc.date_debut) = @mois"
            End If

            If Not String.IsNullOrEmpty(statut) AndAlso statut <> "TOUS" Then
                sql &= " AND UPPER(dc.statut) = @statut"
            End If

            sql &= " ORDER BY dc.date_demande DESC"

            Using cmd As New NpgsqlCommand(sql, conn)
                If annee.HasValue Then cmd.Parameters.AddWithValue("@annee", annee.Value)
                If mois.HasValue AndAlso mois.Value > 0 Then cmd.Parameters.AddWithValue("@mois", mois.Value)
                If Not String.IsNullOrEmpty(statut) AndAlso statut <> "TOUS" Then
                    cmd.Parameters.AddWithValue("@statut", statut.ToUpper())
                End If

                Dim da As New NpgsqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                ' 2. Ajout de la colonne de calcul en type Double (pour les 1,1 et 0,55)
                If Not dt.Columns.Contains("jours_ouvres") Then
                    dt.Columns.Add("jours_ouvres", GetType(Double))
                End If

                Dim joursFeries = ChargerJoursFeries()

                ' 3. Boucle de calcul ligne par ligne
                For Each row As DataRow In dt.Rows
                    Dim dDebut As Date
                    Dim dFin As Date
                    Dim opt As String = row("option_conge").ToString().ToUpper()

                    ' Conversion sécurisée des dates (PostgreSQL DateOnly vers VB.NET Date)
                    If TypeOf row("date_debut") Is DateOnly Then
                        dDebut = DirectCast(row("date_debut"), DateOnly).ToDateTime(TimeOnly.MinValue)
                        dFin = DirectCast(row("date_fin"), DateOnly).ToDateTime(TimeOnly.MinValue)
                    Else
                        dDebut = CDate(row("date_debut"))
                        dFin = CDate(row("date_fin"))
                    End If

                    ' Appel de la fonction de calcul avec l'option de congé
                    row("jours_ouvres") = CalculerJoursOuvres(dDebut, dFin, joursFeries, opt)
                Next

                ' 4. Liaison au DataGridView et formatage visuel
                dgvConges.DataSource = dt

                ' Masquage des colonnes techniques
                If dgvConges.Columns.Contains("id_demande") Then dgvConges.Columns("id_demande").Visible = False
                If dgvConges.Columns.Contains("id_operateur") Then dgvConges.Columns("id_operateur").Visible = False

                ' Formatage à 2 chiffres après la virgule
                If dgvConges.Columns.Contains("jours_ouvres") Then
                    Dim colJours = dgvConges.Columns("jours_ouvres")
                    colJours.HeaderText = "Total (JOURS)"
                    colJours.DefaultCellStyle.Format = "N2" ' Affiche "2,20", "0,55", etc.
                    colJours.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                End If

            End Using
        End Using
    End Sub

    ''' <summary>
    ''' Calcule le cumul des points (1.1 ou 0.55) en excluant weekends et jours fériés.
    ''' </summary>
    Private Function CalculerJoursOuvres(debut As Date, fin As Date, joursFeries As List(Of Date), optionConge As String) As Double
        Dim totalPoints As Double = 0
        Dim current As Date = debut.Date

        ' Détermination du coefficient par jour
        ' On considère que si l'option contient  "DEMI_JOURNÉE", c'est une demi-journée
        Dim coefficient As Double = 1.1
        If optionConge.Contains("MATIN") OrElse optionConge.Contains("DEMI_JOURNÉE") Then
            coefficient = 0.55
        End If

        ' Parcours de la période
        While current <= fin.Date
            ' Exclusion Samedi (6), Dimanche (0) et Jours Fériés
            If current.DayOfWeek <> DayOfWeek.Saturday AndAlso
           current.DayOfWeek <> DayOfWeek.Sunday AndAlso
           Not joursFeries.Contains(current) Then

                totalPoints += coefficient
            End If
            current = current.AddDays(1)
        End While

        Return totalPoints
    End Function
    ' ===== Fonction pour calculer les jours ouvrés =====


    ' ================= SELECTION =================


    ' ================= VALIDER =================
    Private Sub btnValider_Click(sender As Object, e As EventArgs) Handles btnValider.Click
        ValiderOuRefuser("VALIDÉ")
    End Sub

    ' ================= REFUSER =================
    Private Sub btnRefuser_Click(sender As Object, e As EventArgs) Handles btnRefuser.Click
        txtCommentaire.Enabled = True
        If String.IsNullOrWhiteSpace(txtCommentaire.Text) Then
            MessageBox.Show("Commentaire obligatoire pour refus.",
                            "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        ValiderOuRefuser("REFUSÉ")
    End Sub

    ' ================= TRAITEMENT =================
    Private Sub ValiderOuRefuser(statut As String)

        If dgvConges.CurrentRow Is Nothing Then Exit Sub

        Dim idDemande As Integer = CInt(dgvConges.CurrentRow.Cells("id_demande").Value)
        Dim idOperateur As Integer = CInt(dgvConges.CurrentRow.Cells("id_operateur").Value)
        Dim nomOperateur As String = dgvConges.CurrentRow.Cells("nom_operateur").Value.ToString()

        ' ================= RECUPERER EMAIL + MOT DE PASSE APPLICATION =================
        Dim credentials = GetCredentialsApplication()
        If credentials.email = "" Or credentials.motPasseApp = "" Then
            MessageBox.Show("Impossible de récupérer les identifiants SMTP de l'application")
            Exit Sub
        End If

        ' ================= UPDATE DEMANDE =================
        Using conn = DbConnection.GetConnection()
            conn.Open()

            Using cmd As New NpgsqlCommand(
                "UPDATE demande_conge SET statut=@s WHERE id_demande=@id", conn)
                cmd.Parameters.AddWithValue("@s", statut)
                cmd.Parameters.AddWithValue("@id", idDemande)
                cmd.ExecuteNonQuery()
            End Using

            Using cmd As New NpgsqlCommand(
                "INSERT INTO validation_conge
                 (id_demande, id_validateur, statut, commentaire_validation)
                 VALUES (@id,@v,@s,@c)", conn)
                cmd.Parameters.AddWithValue("@id", idDemande)
                cmd.Parameters.AddWithValue("@v", idResponsable)
                cmd.Parameters.AddWithValue("@s", statut)
                cmd.Parameters.AddWithValue("@c", txtCommentaire.Text)
                cmd.ExecuteNonQuery()
            End Using

            Using cmd As New NpgsqlCommand(
                "INSERT INTO historique_conge
                 (id_demande, statut_final, date_demande, date_validation, id_validateur)
                 SELECT id_demande, statut, date_debut, NOW(), @v
                 FROM demande_conge WHERE id_demande=@id", conn)
                cmd.Parameters.AddWithValue("@id", idDemande)
                cmd.Parameters.AddWithValue("@v", idResponsable)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        ' ================= EMAIL =================
        Dim nomResponsable As String = DBHelper.GetNomCompletOperateur(idResponsable)
        Dim emailOperateur As String = GetEmailOperateur(idOperateur)
        If String.IsNullOrWhiteSpace(emailOperateur) Then
            MessageBox.Show("Impossible de récupérer l'email de l'opérateur.")
            Exit Sub
        End If

        Try
            Dim mail As New MailMessage()
            mail.From = New MailAddress(credentials.email, "Service Congés - " & nomResponsable)
            mail.To.Add(emailOperateur)
            mail.Subject = "Réponse à la demande de congé"
            mail.IsBodyHtml = True

            mail.Body = If(statut = "VALIDÉ",
                $"Bonjour {nomOperateur},<br><br>" &
                $"Votre demande de congé a été <b>VALIDÉE</b>.<br><br>" &
                $"Responsable : {nomResponsable}<br><br>" &
                $"Cordialement,<br>Service Congés",
                $"Bonjour {nomOperateur},<br><br>" &
                $"Votre demande de congé a été <b>REFUSÉE</b>.<br>" &
                $"Responsable : {nomResponsable}<br>" &
                $"<b>Motif :</b> {txtCommentaire.Text}<br><br>" &
                $"Cordialement,<br>Service Congés")

            Using smtp As New SmtpClient("smtp.gmail.com", 587)
                smtp.UseDefaultCredentials = False
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network
                smtp.Credentials = New NetworkCredential(credentials.email, credentials.motPasseApp)
                smtp.EnableSsl = True
                smtp.Send(mail)
            End Using

            MessageBox.Show("Email envoyé avec succès ✔",
                            "Succès",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Erreur envoi email : " & ex.Message,
                            "Erreur SMTP",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try

        ChargerConges()
        txtCommentaire.Clear()
        txtCommentaire.Enabled = False
    End Sub

    ' ================= RECUPERER EMAIL + MOT DE PASSE DE L'APPLICATION =================
    Private Function GetCredentialsApplication() As (email As String, motPasseApp As String)
        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String =
                "SELECT Email, CodeApplication " &
                "FROM ParametreDeLApplication " &
                "LIMIT 1"

            Using cmd As New NpgsqlCommand(sql, conn)
                Using dr = cmd.ExecuteReader()
                    If dr.Read() Then
                        Return (dr("Email").ToString(), dr("CodeApplication").ToString())
                    End If
                End Using
            End Using
        End Using

        Return ("", "")
    End Function

    ' ================= RECUPERER EMAIL OPERATEUR =================
    Private Function GetEmailOperateur(idOperateur As Integer) As String
        Using conn = DbConnection.GetConnection()
            conn.Open()
            Using cmd As New NpgsqlCommand("SELECT email FROM operateur WHERE id_operateur=@id", conn)
                cmd.Parameters.AddWithValue("@id", idOperateur)
                Dim r = cmd.ExecuteScalar()
                Return If(r IsNot Nothing, r.ToString(), "")
            End Using
        End Using
    End Function

    Private Sub dgvConges_SelectionChanged(sender As Object, e As EventArgs) Handles dgvConges.SelectionChanged

        Dim ok As Boolean = dgvConges.SelectedRows.Count > 0

        btnValider.Enabled = ok
        btnRefuser.Enabled = ok
        btnInvalider.Enabled = False

        If Not ok Then Exit Sub

        Dim statut As String = dgvConges.CurrentRow.Cells("statut").Value.ToString()

        ' NORMALISATION (TRÈS IMPORTANT)
        statut = statut.Trim().ToUpperInvariant()

        ' DEBUG (optionnel mais recommandé)
        Console.WriteLine("STATUT = [" & statut & "]")

        If statut = "VALIDE" OrElse statut = "VALIDÉ" Then
            btnInvalider.Enabled = True
            btnRefuser.Enabled = True
            btnValider.Enabled = False
        ElseIf statut = "EN_ATTENTE" Then
            btnInvalider.Enabled = False
            btnRefuser.Enabled = True
            btnValider.Enabled = True
        Else
            btnInvalider.Enabled = False
            btnValider.Enabled = True
            btnRefuser.Enabled = False
        End If

        txtCommentaire.Clear()
        txtCommentaire.Enabled = False

    End Sub

    Private Sub brnSupprimer_Click(sender As Object, e As EventArgs) Handles brnSupprimer.Click

        If dgvConges.CurrentRow Is Nothing Then Exit Sub

        Dim idDemande As Integer = CInt(dgvConges.CurrentRow.Cells("id_demande").Value)

        If MessageBox.Show("Supprimer définitivement cette demande ?",
                       "Confirmation",
                       MessageBoxButtons.YesNo,
                       MessageBoxIcon.Warning) <> DialogResult.Yes Then Exit Sub

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Using cmd As New NpgsqlCommand("DELETE FROM demande_conge WHERE id_demande=@id", conn)
                cmd.Parameters.AddWithValue("@id", idDemande)
                cmd.ExecuteNonQuery()
            End Using

        End Using

        MessageBox.Show("Demande supprimée ✔",
                    "Succès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)

        ChargerConges()

    End Sub

    Private Sub btnFiltrer_Click(sender As Object, e As EventArgs) Handles btnFiltrer.Click
        Dim anneeSelect As Integer? = Nothing
        Dim moisSelect As Integer? = Nothing

        ' Récupération de l'année (Assurez-vous que cbAnnee contient des String comme "2026")
        If cbAnnee.SelectedItem IsNot Nothing Then
            anneeSelect = Integer.Parse(cbAnnee.SelectedItem.ToString())
        End If

        ' Récupération du mois (Si vous avez "Janvier" à l'index 1, ou simplement des chiffres)
        ' Ici on suppose que l'index 0 = "TOUS" et index 1 = "Janvier" (donc index = mois)
        If cbMois.SelectedIndex > 0 Then
            moisSelect = cbMois.SelectedIndex
        End If

        ChargerConges(anneeSelect, moisSelect, cbStatut.SelectedItem.ToString())
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click

        cbStatut.SelectedIndex = 0
        ChargerConges()

    End Sub

    Private Sub btnExporterCSV_Click(sender As Object, e As EventArgs) Handles btnExporterCSV.Click

        If dgvConges.Rows.Count = 0 Then
            MessageBox.Show("Aucune donnée à exporter.")
            Exit Sub
        End If

        Dim saveFileDialog As New SaveFileDialog With {
        .Filter = "Fichier CSV (*.csv)|*.csv",
        .FileName = "conges_export.csv"
    }

        If saveFileDialog.ShowDialog() <> DialogResult.OK Then Exit Sub

        Try
            Dim sb As New StringBuilder()

            ' ===== EN-TÊTES =====
            Dim headers As New List(Of String)
            For Each col As DataGridViewColumn In dgvConges.Columns
                If col.Visible Then
                    headers.Add(col.HeaderText)
                End If
            Next
            sb.AppendLine(String.Join(";", headers))

            ' ===== LIGNES =====
            For Each row As DataGridViewRow In dgvConges.Rows
                If Not row.IsNewRow Then

                    Dim cells As New List(Of String)

                    For Each col As DataGridViewColumn In dgvConges.Columns
                        If col.Visible Then

                            Dim value = row.Cells(col.Index).Value?.ToString()

                            ' Nettoyage CSV (éviter casse format)
                            If value Is Nothing Then value = ""
                            value = value.Replace(";", ",").Replace(vbCrLf, " ").Replace(vbLf, " ")

                            cells.Add(value)
                        End If
                    Next

                    sb.AppendLine(String.Join(";", cells))
                End If
            Next

            File.WriteAllText(saveFileDialog.FileName, sb.ToString(), Encoding.UTF8)

            MessageBox.Show("Export CSV réussi ✔", "Succès",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Erreur export CSV : " & ex.Message,
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    ' Changement du type de retour en Double pour accepter les virgules

    Private Function ChargerJoursFeries() As List(Of DateTime)
        Dim joursFeries As New List(Of DateTime)

        Using con As NpgsqlConnection = DbConnection.GetConnection()
            con.Open()
            Using cmd As New NpgsqlCommand("SELECT date_ferie FROM public.jours_feries", con)
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim rDate = reader("date_ferie")
                        ' Conversion sécurisée ici aussi
                        If TypeOf rDate Is DateOnly Then
                            joursFeries.Add(DirectCast(rDate, DateOnly).ToDateTime(TimeOnly.MinValue))
                        Else
                            joursFeries.Add(CDate(rDate))
                        End If
                    End While
                End Using
            End Using
        End Using

        Return joursFeries
    End Function

    Private Sub cbAnnee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbAnnee.SelectedIndexChanged

    End Sub

    Private Sub cbMois_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbMois.SelectedIndexChanged

    End Sub
End Class