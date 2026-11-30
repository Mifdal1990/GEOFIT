Imports Npgsql
Imports System.Net
Imports System.Net.Mail

Public Class FrmDemandeConge
    Inherits BaseFormModern

    Private idOperateur As Integer   ' EMPLOYE connecté

    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button

    ' =================== CONSTRUCTEUR ===================
    Public Sub New(idOperateur As Integer)
        MyBase.New()
        Me.idOperateur = idOperateur
        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(idOperateur)

        ' Appliquer header dynamiquement
        SetHeader("Demande de Congé", nomComplet)

        InitializeComponent()

        ThemeManager.ApplyFormTheme(Me)


    End Sub

    ' =================== LOAD ===================
    Private Sub FrmDemandeConge_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ChargerResponsables()
        CreerOverlayAide()  ' Toujours créer l'overlay avant le bouton
        CreerBoutonAide()   ' Ensuite créer le bouton Aide
        ChargerTypeConge()
        dtDebut.Value = DateTime.Now

    End Sub
    Private Sub dtDebut_ValueChanged(sender As Object, e As EventArgs) Handles dtDebut.ValueChanged
        ' On définit le premier et le dernier jour du mois choisi dans dtDebut
        Dim premierJour As Date = New Date(dtDebut.Value.Year, dtDebut.Value.Month, 1)
        Dim dernierJour As Date = premierJour.AddMonths(1).AddDays(-1)

        ' On applique ces bornes à dtFin pour empêcher toute sélection hors mois
        dtFin.MinDate = premierJour
        dtFin.MaxDate = dernierJour

        ' On ajuste la valeur de dtFin si elle se retrouve hors limites
        If dtFin.Value < premierJour Then dtFin.Value = premierJour
        If dtFin.Value > dernierJour Then dtFin.Value = dernierJour
    End Sub
    Private Sub dtFin_ValueChanged(sender As Object, e As EventArgs) Handles dtFin.ValueChanged
        ' On extrait uniquement la partie Date (sans les heures/minutes) pour la comparaison
        Dim dateDebut As Date = dtDebut.Value.Date
        Dim dateFin As Date = dtFin.Value.Date

        If dateFin.Month <> dateDebut.Month OrElse dateFin.Year <> dateDebut.Year Then
            ' Calcul du dernier jour du mois
            Dim dernierJour As Date = New Date(dateDebut.Year, dateDebut.Month, 1).AddMonths(1).AddDays(-1)

            ' --- SÉCURITÉ ---
            ' On s'assure que la nouvelle valeur n'est pas inférieure au MinDate du contrôle
            If dernierJour < dtFin.MinDate Then
                dtFin.Value = dtFin.MinDate
            ElseIf dernierJour > dtFin.MaxDate Then
                dtFin.Value = dtFin.MaxDate
            Else
                dtFin.Value = dernierJour
            End If

            MessageBox.Show("La date de fin doit impérativement être dans le même mois que la date de début.",
                        "Restriction mensuelle",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub ChargerTypeConge()

        Using conn As NpgsqlConnection = DbConnection.GetConnection()

            Try
                conn.Open()

                Dim query As String = "SELECT id, nom FROM public.typeconge"
                Dim da As New NpgsqlDataAdapter(query, conn)
                Dim dt As New DataTable()

                da.Fill(dt)

                cbTypeConge.DataSource = dt
                cbTypeConge.DisplayMember = "nom"   ' ce que l'utilisateur voit
                cbTypeConge.ValueMember = "id"      ' valeur interne (ID)

                cbTypeConge.SelectedIndex = -1 ' rien sélectionné au départ

            Catch ex As Exception
                MessageBox.Show("Erreur chargement type congé : " & ex.Message)
            End Try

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
"GUIDE D’UTILISATION DU FORMULAIRE DE DEMANDE DE CONGÉ" & vbCrLf & vbCrLf &
"1. Choisissez une option de congé :" & vbCrLf &
"   - Sélectionnez 'Journée' ou 'Demi-journée'." & vbCrLf &
"2. Sélectionnez le type de congé :" & vbCrLf &
"   - Exemple : Congé annuel, maladie, exceptionnel..." & vbCrLf &
"3. Choisissez le responsable :" & vbCrLf &
"   - Sélectionnez la personne qui va valider votre demande." & vbCrLf &
"4. Définissez la période du congé :" & vbCrLf &
"   - 📅 Date début : choisissez le jour de début du congé." & vbCrLf &
"   - 📅 Date fin : choisissez le dernier jour du congé." & vbCrLf &
"   - ⚠️ La date de fin doit être supérieure ou égale à la date de début." & vbCrLf &
"5. Ajoutez un commentaire (optionnel) :" & vbCrLf &
"   - Précisez toute information utile concernant votre demande." & vbCrLf &
"6. Cliquez sur le bouton 'Envoyer' :" & vbCrLf &
"   - Une fenêtre de confirmation s’affichera." & vbCrLf &
"   - Vérifiez les informations puis confirmez l’envoi." & vbCrLf &
"7. Traitement automatique :" & vbCrLf &
"   - La demande est enregistrée dans la base de données." & vbCrLf &
"   - Un email est envoyé automatiquement." & vbCrLf &
"8. Réinitialisation du formulaire :" & vbCrLf &
"   - Après envoi, les champs sont automatiquement vidés." & vbCrLf & vbCrLf &
"⚠️ Assurez-vous que toutes les informations sont correctes avant l’envoi." & vbCrLf &
"✔️ Suivez les étapes dans l’ordre pour éviter les erreurs."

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

    ' =================== CHARGER RESPONSABLES ===================
    Private Sub ChargerResponsables()
        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String

            ' Récupérer le rôle de l'utilisateur connecté
            Dim roleUtilisateur As String = ""
            Using cmdRole As New NpgsqlCommand("SELECT role FROM operateur WHERE id_operateur = @idOp", conn)
                cmdRole.Parameters.AddWithValue("@idOp", idOperateur)
                Dim r = cmdRole.ExecuteScalar()
                roleUtilisateur = If(r Is Nothing, "", r.ToString())
            End Using

            ' Définir la requête selon le rôle
            If roleUtilisateur.ToUpper() = "EMPLOYE" Then
                ' Si l'utilisateur est EMPLOYE, ne montrer que les responsables (exclure EMPLOYE et ADMIN)
                sql = "SELECT id_operateur, nom || ' ' || prenom AS nom_complet " &
                  "FROM operateur " &
                  "WHERE role='EMPLOYE_N2' AND statut='ACTIF' " &
                  "ORDER BY nom"
            Else
                ' Pour les autres rôles, filtrer par rôle spécifique ou tout montrer
                sql = "SELECT id_operateur, nom || ' ' || prenom AS nom_complet " &
                  "FROM operateur " &
                  "WHERE role NOT IN ('EMPLOYE_N1','EMPLOYE') AND statut='ACTIF' " &
                  "ORDER BY nom"
            End If

            Using cmd As New NpgsqlCommand(sql, conn)
                Using dr = cmd.ExecuteReader()
                    Dim dt As New DataTable()
                    dt.Load(dr)
                    cbResponsable.DisplayMember = "nom_complet"  ' Affiche nom + prenom
                    cbResponsable.ValueMember = "id_operateur"   ' Id pour récupérer le nom
                    cbResponsable.DataSource = dt
                End Using
            End Using
        End Using
    End Sub
    ' =================== BOUTON ENVOYER ===================
    Private Sub btnEnvoyer_Click(sender As Object, e As EventArgs) Handles btnEnvoyer.Click

        Dim optionConge As String = ""

        If rbJournee.Checked Then
            optionConge = "JOURNÉE"
        ElseIf rbDemiJournee.Checked Then
            optionConge = "DEMI_JOURNÉE"
        End If

        ' =================== VALIDATION ===================
        If optionConge = "" Then
            MessageBox.Show("Veuillez choisir une option de congé")
            Exit Sub
        End If

        If cbTypeConge.SelectedIndex = -1 Then
            MessageBox.Show("Veuillez choisir un type de congé")
            Exit Sub
        End If

        If cbResponsable.SelectedIndex = -1 Then
            MessageBox.Show("Veuillez choisir un responsable")
            Exit Sub
        End If

        ' =================== VALIDATION DES DATES ===================
        Dim dateDebut As Date = dtDebut.Value.Date
        Dim dateFin As Date = dtFin.Value.Date

        If dateFin < dateDebut Then
            MessageBox.Show("Date de fin invalide")
            Exit Sub
        End If

        ' =================== RECUPERER NOM RESPONSABLE ===================
        Dim nomResponsable As String = cbResponsable.Text
        Dim idResponsable As Integer = CInt(cbResponsable.SelectedValue)

        ' =================== CALCUL DU NOMBRE DE JOURS ===================
        Dim nombreJoursConge As Integer = (dateFin - dateDebut).Days + 1  ' +1 pour inclure le jour de début

        ' =================== CONFIRMATION ===================
        Dim msgConfirmation As String = $"Vous êtes sur le point d'envoyer cette demande de congé au responsable : {nomResponsable}" & vbCrLf &
                                    $"Type : {cbTypeConge.Text}" & vbCrLf &
                                    $"Option : {optionConge}" & vbCrLf &
                                    $"Du : {dateDebut.ToShortDateString()}" & vbCrLf &
                                    $"Au : {dateFin.ToShortDateString()}" & vbCrLf &
                                    $"Nombre de jours : {nombreJoursConge}" & vbCrLf & vbCrLf &
                                    "Voulez-vous continuer ?"

        Dim result As DialogResult = MessageBox.Show(msgConfirmation, "Confirmation d'envoi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then
            Exit Sub
        End If

        ' =================== INSERT DEMANDE ===================
        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String =
        "INSERT INTO demande_conge " &
        "(id_operateur, id_responsable, type_conge, date_debut, date_fin, option_conge, commentaire) " &
        "VALUES (@idop, @idresp, @type, @deb, @fin, @opt, @com)"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@idop", idOperateur)
                cmd.Parameters.AddWithValue("@idresp", idResponsable)
                cmd.Parameters.AddWithValue("@type", cbTypeConge.Text)
                cmd.Parameters.AddWithValue("@deb", dateDebut)
                cmd.Parameters.AddWithValue("@fin", dateFin)
                cmd.Parameters.AddWithValue("@opt", optionConge)
                cmd.Parameters.AddWithValue("@com", txtCommentaire.Text)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        ' =================== EMAIL ===================
        EnvoyerEmail(optionConge, nomResponsable)

        MessageBox.Show("Demande envoyée avec succès ✔️")



        ' =================== À METTRE DANS btnEnvoyer_Click (PARTIE RESET) ===================
        ' =================== RESET ===================
        rbJournee.Checked = False
        rbDemiJournee.Checked = False
        cbTypeConge.SelectedIndex = -1
        cbResponsable.SelectedIndex = -1
        txtCommentaire.Clear()
        txtCommentaire.Clear()

        ' RÉINITIALISATION PROPRE DES CALENDRIERS
        dtFin.MinDate = New Date(1753, 1, 1) ' Reset aux valeurs par défaut de Windows
        dtFin.MaxDate = New Date(9998, 12, 31)
        dtDebut.Value = DateTime.Now ' Ceci déclenchera automatiquement dtDebut_ValueChanged
    End Sub

    ' =================== RECUPERER EMAIL + MOT DE PASSE DE L'APPLICATION ===================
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

    ' =================== GET NOM + PRENOM ===================
    Private Function GetNomPrenomOperateur(idOperateur As Integer) As (Nom As String, Prenom As String)
        Dim nom As String = ""
        Dim prenom As String = ""

        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()
                Dim sql As String = "SELECT nom, prenom FROM operateur WHERE id_operateur=@id"
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", idOperateur)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            nom = reader("nom").ToString()
                            prenom = reader("prenom").ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch
            ' Ignorer les erreurs
        End Try

        Return (nom, prenom)
    End Function

    ' =================== ENVOYER EMAIL ===================
    Private Sub EnvoyerEmail(optionConge As String, nomResponsable As String)

        ' ===== RECUPERER EMAIL ET MOT DE PASSE DE L'APPLICATION =====
        Dim credentials = GetCredentialsApplication()
        If credentials.email = "" Or credentials.motPasseApp = "" Then
            MessageBox.Show("Impossible de récupérer les identifiants SMTP de l'application")
            Exit Sub
        End If

        ' ===== RECUPERER NOM ET PRENOM DE L'EMPLOYE =====
        Dim nomPrenom = GetNomPrenomOperateur(idOperateur)
        Dim nomComplet As String = nomPrenom.Nom & " " & nomPrenom.Prenom

        Try
            Dim smtp As New SmtpClient("smtp.gmail.com", 587)
            smtp.Credentials = New NetworkCredential(credentials.email, credentials.motPasseApp)
            smtp.EnableSsl = True

            Dim mail As New MailMessage()
            mail.From = New MailAddress(credentials.email)
            mail.To.Add(credentials.email) ' tout part vers le même email central
            mail.Subject = "Nouvelle demande de congé"

            mail.Body =
            $"Bonjour,{vbCrLf}{vbCrLf}" &
            $"Une nouvelle demande de congé a été envoyée.{vbCrLf}" &
            $"Employé : {nomComplet}{vbCrLf}" &
            $"Responsable : {nomResponsable}{vbCrLf}" &
            $"Type : {cbTypeConge.Text}{vbCrLf}" &
            $"Option : {optionConge}{vbCrLf}" &
            $"Du : {dtDebut.Value.ToShortDateString()}{vbCrLf}" &
            $"Au : {dtFin.Value.ToShortDateString()}{vbCrLf}" &
            $"Commentaire : {txtCommentaire.Text}{vbCrLf}{vbCrLf}" &
            $"Cordialement."

            smtp.Send(mail)

        Catch ex As Exception
            MessageBox.Show("Erreur SMTP : " & ex.Message)
        End Try
    End Sub

End Class
