Imports System.Data
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms
Imports Npgsql
Imports Org.BouncyCastle.Crypto

Public Class FrmMessage
    Inherits BaseFormModern

    Private idOperateur As Integer
    Private roleOperateur As String
    Private idMessage As Integer

    ' Panels
    Private panelMain As Panel
    Private panelPrive As Panel
    Private panelGeneral As Panel

    ' TextBoxes
    Private txtMessageGeneral As TextBox
    Private txtMessagePrive As TextBox
    Private txtFiltre As TextBox

    ' Buttons
    Private btnEnvoyerGeneral As Button
    Private btnEnvoyerPrive As Button
    Private btnRefresh As Button
    Private btnJoindreFichier As Button

    ' ComboBox et Label destinataire privé
    Private cboDestinatairePrive As ComboBox
    Private lblDestPrive As Label

    ' Données complètes destinataires privés
    Private dtDestinatairesPrive As DataTable

    ' Fichier attaché
    Private fichierGeneral As String = ""

    ' NotifyIcon
    Private notify As NotifyIcon

    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button


    ' ===================== CONSTRUCTEUR =====================
    Public Sub New(idOperateur As Integer, Optional idMessage As Integer = 0, Optional idExpediteur As Integer = 0)
        MyBase.New()
        Me.idOperateur = idOperateur
        Me.idMessage = idMessage
        roleOperateur = DBHelper.GetRoleOperateur(idOperateur)

        InitializeCustomUI()
        SetHeader("Messagerie", DBHelper.GetNomCompletOperateur(idOperateur))
        ThemeManager.ApplyFormTheme(Me)

        ' Charger les destinataires AVANT de sélectionner un opérateur
        ChargerDestinatairesPrive()

        ' Sélectionner automatiquement l'opérateur cliqué dans le menu
        If idExpediteur > 0 Then
            Dim index = cboDestinatairePrive.FindStringExact(DBHelper.GetNomCompletOperateur(idExpediteur))
            If index >= 0 Then
                cboDestinatairePrive.SelectedIndex = index
            End If
        ElseIf cboDestinatairePrive.Items.Count > 0 Then
            cboDestinatairePrive.SelectedIndex = 0
        End If

        ' Charger messages généraux et privés
        ChargerMessagesGeneraux()
        ChargerMessagesPrives()
        CreerOverlayAide()  ' Toujours créer l'overlay avant le bouton
        CreerBoutonAide()

        ' Charger le message spécifique si demandé
        If idMessage > 0 Then
            LoadMessage(idMessage, idExpediteur)
        End If
    End Sub

    ' ===================== INITIALISATION UI =====================
    Private Sub InitializeCustomUI()
        Me.Size = New Size(1000, 700)
        Me.MinimumSize = New Size(1000, 700)

        ' NotifyIcon
        notify = New NotifyIcon()
        notify.Icon = SystemIcons.Information
        notify.Visible = True
        notify.BalloonTipTitle = "Nouvelle notification"

        ' Panel principal
        panelMain = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.FromArgb(30, 30, 30),
            .AutoScroll = True
        }
        Me.Controls.Add(panelMain)

        ' Marges
        Dim marginLeft As Integer = CInt(Me.ClientSize.Width * 0.32)
        Dim marginTop As Integer = CInt(Me.ClientSize.Height * 0.15)

        ' ================== TITRE PANEL PRIVÉ ==================
        lblDestPrive = New Label With {
            .Text = "Messagrie Privée",
            .Font = New Font("Segoe UI", 12, FontStyle.Bold),
            .ForeColor = Color.White,
            .Location = New Point(marginLeft, marginTop),
            .AutoSize = True
        }
        panelMain.Controls.Add(lblDestPrive)

        ' Filtre destinataires
        txtFiltre = New TextBox With {
            .Location = New Point(marginLeft + 310, marginTop + 30),
            .Width = 150,
            .Font = New Font("Segoe UI", 9),
            .PlaceholderText = "Filtrer..."
        }
        AddHandler txtFiltre.TextChanged, AddressOf TxtFiltre_TextChanged
        panelMain.Controls.Add(txtFiltre)

        ' ComboBox destinataire privé
        cboDestinatairePrive = New ComboBox With {
            .Location = New Point(marginLeft, marginTop + 30),
            .Width = 300,
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9)
        }
        AddHandler cboDestinatairePrive.SelectedIndexChanged, AddressOf CboDestinatairePrive_SelectedIndexChanged
        AddHandler cboDestinatairePrive.DropDown, AddressOf CboDestinatairePrive_DropDown
        panelMain.Controls.Add(cboDestinatairePrive)

        ' Panel messages privés
        panelPrive = New Panel With {
            .Location = New Point(marginLeft, marginTop + 60),
            .Size = New Size(550, 500),
            .BackColor = Color.WhiteSmoke,
            .BorderStyle = BorderStyle.FixedSingle,
            .AutoScroll = True
        }
        panelMain.Controls.Add(panelPrive)

        ' Zone texte message privé
        txtMessagePrive = New TextBox With {
            .Location = New Point(marginLeft, marginTop + 570),
            .Size = New Size(360, 60),
            .Multiline = True,
            .Font = New Font("Segoe UI", 9)
        }
        panelMain.Controls.Add(txtMessagePrive)

        ' Bouton envoyer privé
        btnEnvoyerPrive = New Button With {
            .Text = "Envoyer",
            .Location = New Point(marginLeft + 370, marginTop + 570),
            .Size = New Size(130, 60),
            .BackColor = Color.FromArgb(45, 45, 48),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat
        }
        btnEnvoyerPrive.FlatAppearance.BorderSize = 0
        AddHandler btnEnvoyerPrive.Click, AddressOf BtnEnvoyerPrive_Click
        panelMain.Controls.Add(btnEnvoyerPrive)

        ' ================== TITRE PANEL GÉNÉRAL ==================
        Dim generalX As Integer = marginLeft + panelPrive.Width + 20
        Dim lblGeneralTitle As New Label With {
            .Text = "Messagrie Générale",
            .Font = New Font("Segoe UI", 12, FontStyle.Bold),
            .ForeColor = Color.White,
            .Location = New Point(generalX, marginTop),
            .AutoSize = True
        }
        panelMain.Controls.Add(lblGeneralTitle)

        ' Panel messages généraux
        panelGeneral = New Panel With {
            .Location = New Point(generalX, marginTop + 30),
            .Size = New Size(500, 500),
            .BackColor = Color.WhiteSmoke,
            .BorderStyle = BorderStyle.FixedSingle,
            .AutoScroll = True
        }
        panelMain.Controls.Add(panelGeneral)

        ' Zone texte message général
        txtMessageGeneral = New TextBox With {
            .Location = New Point(generalX, marginTop + 540),
            .Size = New Size(360, 60),
            .Multiline = True,
            .Font = New Font("Segoe UI", 9)
        }
        panelMain.Controls.Add(txtMessageGeneral)

        ' Bouton envoyer général
        btnEnvoyerGeneral = New Button With {
            .Text = "Envoyer",
            .Location = New Point(generalX + 370, marginTop + 540),
            .Size = New Size(130, 60),
            .BackColor = Color.FromArgb(45, 45, 48),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat
        }
        btnEnvoyerGeneral.FlatAppearance.BorderSize = 0
        AddHandler btnEnvoyerGeneral.Click, AddressOf BtnEnvoyerGeneral_Click
        panelMain.Controls.Add(btnEnvoyerGeneral)

        ' Bouton joindre fichier
        btnJoindreFichier = New Button With {
            .Text = "Joindre un fichier",
            .Location = New Point(generalX, marginTop + 610),
            .Size = New Size(360, 30),
            .BackColor = Color.FromArgb(70, 70, 70),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat
        }
        btnJoindreFichier.FlatAppearance.BorderSize = 0
        AddHandler btnJoindreFichier.Click, AddressOf BtnJoindreFichier_Click
        panelMain.Controls.Add(btnJoindreFichier)

        ' Bouton rafraîchir
        btnRefresh = New Button With {
            .Text = "Rafraîchir",
            .Location = New Point(generalX + 280, marginTop + 650),
            .Size = New Size(200, 40),
            .BackColor = Color.FromArgb(45, 45, 48),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat
        }
        btnRefresh.FlatAppearance.BorderSize = 0
        AddHandler btnRefresh.Click, AddressOf BtnRefresh_Click
        panelMain.Controls.Add(btnRefresh)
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
"GUIDE D’UTILISATION - MESSAGERIE" & vbCrLf & vbCrLf &
"1. Messagerie privée :" & vbCrLf &
"   - Sélectionnez un destinataire dans la liste déroulante." & vbCrLf &
"   - Utilisez la zone 'Filtrer' pour rechercher rapidement un opérateur." & vbCrLf &
"   - Les messages échangés s'affichent dans le panneau de discussion." & vbCrLf &
"   - Saisissez votre message puis cliquez sur 'Envoyer'." & vbCrLf & vbCrLf &
"2. Messagerie générale :" & vbCrLf &
"   - Tous les utilisateurs peuvent voir les messages généraux." & vbCrLf &
"   - Saisissez votre message dans la zone dédiée." & vbCrLf &
"   - Cliquez sur 'Envoyer' pour publier le message." & vbCrLf & vbCrLf &
"3. Envoi de fichiers :" & vbCrLf &
"   - Cliquez sur 'Joindre un fichier'." & vbCrLf &
"   - Sélectionnez un fichier depuis votre ordinateur." & vbCrLf &
"   - Le fichier sera envoyé avec votre message général." & vbCrLf &
"   - Les fichiers reçus peuvent être téléchargés en cliquant sur le lien." & vbCrLf & vbCrLf &
"4. Notifications :" & vbCrLf &
"   - Une notification s'affiche lors de la réception d’un nouveau message." & vbCrLf &
"   - Les messages non lus apparaissent en gras." & vbCrLf & vbCrLf &
"5. Mise à jour :" & vbCrLf &
"   - Cliquez sur 'Rafraîchir' pour actualiser les messages." & vbCrLf &
"   - Les conversations se mettent automatiquement à jour après envoi." & vbCrLf & vbCrLf &
"6. Lecture des messages :" & vbCrLf &
"   - Les messages privés sont différenciés par couleur :" & vbCrLf &
"     • Bleu : messages envoyés" & vbCrLf &
"     • Vert : messages reçus" & vbCrLf &
"   - Les messages généraux affichent le nom de l’expéditeur." & vbCrLf & vbCrLf &
"⚠️ Vérifiez le destinataire avant d’envoyer un message privé." & vbCrLf &
"✔️ Utilisez le filtre pour gagner du temps dans la recherche des contacts."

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


    ' ===================== FILTRER DESTINATAIRES =====================
    Private Sub TxtFiltre_TextChanged(sender As Object, e As EventArgs)
        If dtDestinatairesPrive Is Nothing Then Exit Sub
        Dim dv As New DataView(dtDestinatairesPrive)
        Dim filter As String = txtFiltre.Text.Replace("'", "''")
        dv.RowFilter = $"nom_complet LIKE '%{filter}%'"
        cboDestinatairePrive.DataSource = dv
        cboDestinatairePrive.DisplayMember = "nom_complet"
        cboDestinatairePrive.ValueMember = "id_operateur"
        If cboDestinatairePrive.Items.Count > 0 Then cboDestinatairePrive.SelectedIndex = 0
    End Sub

    ' ===================== ACTUALISER COMBOBOX À L'OUVERTURE =====================
    Private Sub CboDestinatairePrive_DropDown(sender As Object, e As EventArgs)
        ChargerDestinatairesPrive()
        If Not String.IsNullOrWhiteSpace(txtFiltre.Text) Then
            TxtFiltre_TextChanged(txtFiltre, EventArgs.Empty)
        End If
    End Sub

    ' ===================== CHARGER DESTINATAIRES PRIVÉS =====================
    Private Sub ChargerDestinatairesPrive()
        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql As String = ""
            Select Case roleOperateur
                Case "ADMIN", "EMPLOYE_N1", "EMPLOYE_N2"
                    sql = "SELECT id_operateur, nom || ' ' || prenom AS nom_complet FROM operateur  ORDER BY nom"
                Case "EMPLOYE"
                    sql = "SELECT id_operateur, nom || ' ' || prenom AS nom_complet FROM operateur WHERE role<>'EMPLOYE' ORDER BY nom"
            End Select

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idOperateur)
                dtDestinatairesPrive = New DataTable
                dtDestinatairesPrive.Load(cmd.ExecuteReader())
                cboDestinatairePrive.DataSource = dtDestinatairesPrive
                cboDestinatairePrive.DisplayMember = "nom_complet"
                cboDestinatairePrive.ValueMember = "id_operateur"
            End Using
        End Using
    End Sub

    ' ===================== ENVOYER MESSAGE PRIVÉ =====================
    Private Sub BtnEnvoyerPrive_Click(sender As Object, e As EventArgs)
        Dim destId As Integer = 0

        ' Si aucun opérateur sélectionné, prendre l'ID du premier item
        If cboDestinatairePrive.SelectedItem IsNot Nothing Then
            Dim drv As DataRowView = TryCast(cboDestinatairePrive.SelectedItem, DataRowView)
            destId = Convert.ToInt32(drv("id_operateur"))
        ElseIf cboDestinatairePrive.Items.Count > 0 Then
            Dim drv As DataRowView = TryCast(cboDestinatairePrive.Items(0), DataRowView)
            destId = Convert.ToInt32(drv("id_operateur"))
        Else
            MessageBox.Show("Aucun destinataire disponible.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If txtMessagePrive.Text.Trim = "" Then Exit Sub

        Using conn = DbConnection.GetConnection()
            conn.Open()
            Using cmd As New NpgsqlCommand("
                INSERT INTO message(type_message, contenu, id_expediteur, id_destinataire, date_message, statut)
                VALUES('PRIVE', @msg, @exp, @dest, NOW(), 'NON_LU')", conn)
                cmd.Parameters.AddWithValue("@msg", txtMessagePrive.Text.Trim)
                cmd.Parameters.AddWithValue("@exp", idOperateur)
                cmd.Parameters.AddWithValue("@dest", destId)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        txtMessagePrive.Clear()
        ChargerMessagesPrives()
    End Sub

    ' ===================== ENVOYER MESSAGE GÉNÉRAL =====================
    Private Sub BtnEnvoyerGeneral_Click(sender As Object, e As EventArgs)
        If txtMessageGeneral.Text.Trim = "" AndAlso fichierGeneral = "" Then Exit Sub

        Using conn = DbConnection.GetConnection()
            conn.Open()
            Using cmd As New NpgsqlCommand("
                INSERT INTO message(type_message, contenu, fichier, nom_fichier, id_expediteur, id_destinataire, date_message, statut)
                VALUES('GENERAL', @msg, @fichier, @nomFichier, @exp, NULL, NOW(), 'NON_LU')", conn)
                cmd.Parameters.AddWithValue("@msg", txtMessageGeneral.Text.Trim)
                If fichierGeneral <> "" Then
                    cmd.Parameters.AddWithValue("@fichier", File.ReadAllBytes(fichierGeneral))
                    cmd.Parameters.AddWithValue("@nomFichier", Path.GetFileName(fichierGeneral))
                Else
                    cmd.Parameters.AddWithValue("@fichier", DBNull.Value)
                    cmd.Parameters.AddWithValue("@nomFichier", DBNull.Value)
                End If
                cmd.Parameters.AddWithValue("@exp", idOperateur)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        txtMessageGeneral.Clear()
        fichierGeneral = ""
        ChargerMessagesGeneraux()
    End Sub

    ' ===================== JOINDRE FICHIER =====================
    Private Sub BtnJoindreFichier_Click(sender As Object, e As EventArgs)
        Using ofd As New OpenFileDialog()
            ofd.Title = "Sélectionner un fichier"
            ofd.Filter = "Tous les fichiers (*.*)|*.*"
            If ofd.ShowDialog() = DialogResult.OK Then
                fichierGeneral = ofd.FileName
                MessageBox.Show("Fichier sélectionné : " & Path.GetFileName(fichierGeneral))
            End If
        End Using
    End Sub

    ' ===================== RAFRAÎCHIR =====================
    Private Sub BtnRefresh_Click(sender As Object, e As EventArgs)
        ChargerDestinatairesPrive()
        ChargerMessagesGeneraux()
        ChargerMessagesPrives()
    End Sub

    ' ===================== COMBOBOX SELECTION =====================
    Private Sub CboDestinatairePrive_SelectedIndexChanged(sender As Object, e As EventArgs)
        ChargerMessagesPrives()
    End Sub

    ' ===================== CHARGER MESSAGES GÉNÉRAUX =====================
    ' ===================== CHARGER MESSAGES GÉNÉRAUX =====================
    Private Sub ChargerMessagesGeneraux()
        panelGeneral.SuspendLayout() ' Optimise l'affichage
        panelGeneral.Controls.Clear()

        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql = "SELECT m.id_message, m.contenu, m.nom_fichier, m.id_expediteur, " &
                      "o.nom || ' ' || o.prenom AS expediteur, m.statut, m.date_message " &
                      "FROM message m JOIN operateur o ON o.id_operateur=m.id_expediteur " &
                      "WHERE m.type_message='GENERAL' ORDER BY m.date_message ASC"

            Using cmd As New NpgsqlCommand(sql, conn)
                Dim dt As New DataTable
                dt.Load(cmd.ExecuteReader())

                Dim y As Integer = 10

                For Each r As DataRow In dt.Rows
                    Dim dateMsg As DateTime = Convert.ToDateTime(r("date_message"))
                    Dim dateFormat As String = dateMsg.ToString("dd/MM/yyyy HH:mm")

                    Dim lbl As New Label With {
                        .AutoSize = True,
                        .MaximumSize = New Size(panelGeneral.Width - 45, 0),
                        .Padding = New Padding(10),
                        .BackColor = Color.LightGoldenrodYellow,
                        .Text = "📢 " & r("expediteur") & vbCrLf & r("contenu") & vbCrLf & "🕒 " & dateFormat,
                        .Location = New Point(10, y)
                    }

                    ' Gestion du gras pour les nouveaux messages
                    If r("statut").ToString() = "NON_LU" Then
                        lbl.Font = New Font(lbl.Font, FontStyle.Bold)
                        MarquerMessageLu(Convert.ToInt32(r("id_message")))
                    End If

                    panelGeneral.Controls.Add(lbl)
                    y += lbl.Height + 5

                    ' Fichier attaché
                    If r("nom_fichier") IsNot DBNull.Value Then
                        Dim link As New LinkLabel With {
                            .Text = "📎 " & r("nom_fichier"),
                            .AutoSize = True,
                            .Location = New Point(20, y),
                            .Tag = r("id_message"),
                            .LinkColor = Color.Blue
                        }
                        AddHandler link.LinkClicked, AddressOf LinkFichier_Click
                        panelGeneral.Controls.Add(link)
                        y += link.Height + 10
                    End If
                Next
            End Using
        End Using

        panelGeneral.ResumeLayout()
        ' Force le scroll tout en bas
        panelGeneral.VerticalScroll.Value = panelGeneral.VerticalScroll.Maximum
        panelGeneral.PerformLayout()
    End Sub
    ' ===================== TELECHARGER FICHIER =====================
    Private Sub LinkFichier_Click(sender As Object, e As LinkLabelLinkClickedEventArgs)
        Dim link As LinkLabel = DirectCast(sender, LinkLabel)
        Dim idMsg As Integer = Convert.ToInt32(link.Tag)

        Using sfd As New SaveFileDialog()
            sfd.FileName = link.Text.Replace("📎 ", "")
            If sfd.ShowDialog() = DialogResult.OK Then
                Using conn = DbConnection.GetConnection()
                    conn.Open()
                    Using cmd As New NpgsqlCommand("SELECT fichier FROM message WHERE id_message=@id", conn)
                        cmd.Parameters.AddWithValue("@id", idMsg)
                        Dim data() As Byte = CType(cmd.ExecuteScalar(), Byte())
                        File.WriteAllBytes(sfd.FileName, data)
                        MessageBox.Show("Fichier téléchargé avec succès.")
                    End Using
                End Using
            End If
        End Using
    End Sub

    ' ===================== CHARGER MESSAGES PRIVÉS =====================
    ' ===================== CHARGER MESSAGES PRIVÉS =====================
    ' ===================== CHARGER MESSAGES PRIVÉS =====================
    Private Sub ChargerMessagesPrives()
        If cboDestinatairePrive.SelectedItem Is Nothing Then Exit Sub

        panelPrive.SuspendLayout()
        panelPrive.Controls.Clear()

        Dim drv As DataRowView = DirectCast(cboDestinatairePrive.SelectedItem, DataRowView)
        Dim destId As Integer = Convert.ToInt32(drv("id_operateur"))

        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql = "SELECT m.id_message, m.contenu, m.id_expediteur, m.id_destinataire, " &
                      "o.nom || ' ' || o.prenom AS expediteur, m.statut, m.date_message " &
                      "FROM message m JOIN operateur o ON o.id_operateur=m.id_expediteur " &
                      "WHERE (m.id_expediteur=@dest AND m.id_destinataire=@me) " &
                      "OR (m.id_expediteur=@me AND m.id_destinataire=@dest) ORDER BY m.date_message ASC"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@me", idOperateur)
                cmd.Parameters.AddWithValue("@dest", destId)

                Dim dt As New DataTable
                dt.Load(cmd.ExecuteReader())

                Dim y As Integer = 10

                For Each r As DataRow In dt.Rows
                    Dim dateMsg As DateTime = Convert.ToDateTime(r("date_message"))
                    Dim dateFormat As String = dateMsg.ToString("dd/MM/yyyy HH:mm")
                    Dim idExp As Integer = Convert.ToInt32(r("id_expediteur"))
                    Dim estMoi As Boolean = (idExp = idOperateur)

                    Dim lbl As New Label With {
                        .AutoSize = True,
                        .MaximumSize = New Size(panelPrive.Width - 70, 0),
                        .Padding = New Padding(10),
                        .BackColor = If(estMoi, Color.LightBlue, Color.LightGreen),
                        .Text = r("contenu").ToString() & vbCrLf & "🕒 " & dateFormat
                    }

                    ' Positionnement intelligent
                    If estMoi Then
                        lbl.Location = New Point(panelPrive.Width - lbl.PreferredWidth - 30, y)
                    Else
                        lbl.Location = New Point(10, y)
                    End If

                    ' LOGIQUE DE LECTURE :
                    ' On marque comme lu si : 1. Statut est NON_LU 
                    ' ET (2. Ce n'est pas moi l'expéditeur OU 3. Je suis l'expéditeur ET le destinataire)
                    If r("statut").ToString() = "NON_LU" Then
                        If Not estMoi OrElse (Convert.ToInt32(r("id_destinataire")) = idOperateur) Then
                            lbl.Font = New Font(lbl.Font, FontStyle.Bold)
                            MarquerMessageLu(Convert.ToInt32(r("id_message")))
                        End If
                    End If

                    panelPrive.Controls.Add(lbl)
                    y += lbl.Height + 8
                Next
            End Using
        End Using

        panelPrive.ResumeLayout()
        panelPrive.VerticalScroll.Value = panelPrive.VerticalScroll.Maximum
        panelPrive.PerformLayout()
    End Sub
    ' ===================== MARQUER MESSAGE LU =====================
    ' ===================== MARQUER MESSAGE LU =====================
    Private Sub MarquerMessageLu(idMsg As Integer)
        Using conn = DbConnection.GetConnection()
            conn.Open()
            Using cmd As New NpgsqlCommand("UPDATE message SET statut='LU' WHERE id_message=@id AND statut='NON_LU'", conn)
                cmd.Parameters.AddWithValue("@id", idMsg)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        ' CRITIQUE : Appeler la mise à jour du compteur sur le menu principal
        ' On parcourt les formulaires ouverts pour trouver le menu et rafraîchir son affichage
        For Each frm As Form In Application.OpenForms
            ' Remplacez "FrmMenu" par le nom exact de votre formulaire de menu
            If frm.Name = "FrmMenu" OrElse frm.Name = "FrmMain" Then
                ' Si vous avez une méthode publique pour rafraîchir les badges :
                ' frm.ActualiserNotifications() 
                Exit For
            End If
        Next
    End Sub

    ' ===================== LOAD MESSAGE =====================
    ' ===================== LOAD MESSAGE =====================
    Private Sub LoadMessage(idMsg As Integer, idExpediteur As Integer)
        ' 1. Marquer ce message spécifique comme LU en base de données
        MarquerMessageLu(idMsg)

        ' 2. Sélectionner automatiquement l'expéditeur dans la liste pour voir la discussion
        Dim index = -1
        For i As Integer = 0 To cboDestinatairePrive.Items.Count - 1
            Dim row As DataRowView = DirectCast(cboDestinatairePrive.Items(i), DataRowView)
            If Convert.ToInt32(row("id_operateur")) = idExpediteur Then
                index = i
                Exit For
            End If
        Next

        If index >= 0 Then
            cboDestinatairePrive.SelectedIndex = index
        End If

        ' 3. Recharger la vue (cela appellera ChargerMessagesPrives qui est déjà à jour)
        ChargerMessagesPrives()
    End Sub

    Private Sub InitializeComponent()
        panelFooter.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTime
        ' 
        lblTime.Text = "13:27:34"
        ' 
        ' FrmMessage
        ' 
        ClientSize = New Size(900, 600)
        Name = "FrmMessage"
        panelFooter.ResumeLayout(False)
        ResumeLayout(False)

    End Sub

    ' ===================== SHOW NOTIFICATION =====================
    Private Sub ShowNotification(msg As String)
        notify.BalloonTipText = msg
        notify.ShowBalloonTip(2000)
    End Sub


End Class