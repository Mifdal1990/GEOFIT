Imports System.Drawing
Imports System.Windows.Forms
Imports Npgsql

Public Class FrmMenuAdminModern
    Inherits Form

    Private id_Operateur As Integer
    Private currentChildForm As Form = Nothing

    Private panelMenu As Panel
    Private panelMain As Panel
    Private panelHeader As Panel
    Private panelIndicator As Panel

    ' Couleurs
    Private ReadOnly colorMenu As Color = Color.FromArgb(32, 32, 36)
    Private ReadOnly colorActive As Color = Color.FromArgb(0, 122, 204)
    Private ReadOnly colorText As Color = Color.White

    ' Messages
    Private WithEvents timerMessages As Timer
    Private lblBadgeMessages As Label
    Private lblBadgeGeneral As Label
    Private contextMessages As New ContextMenuStrip()
    Private contextGeneraux As New ContextMenuStrip()

    ' Clignotement et son
    Private blinkTimer As Timer
    Private blinkState As Boolean = False
    Private lastNbMessages As Integer = 0
    Private player As System.Media.SoundPlayer

    ' ================= CONSTRUCTEUR =================
    Public Sub New(Optional idOperateur As Integer = 1)
        Me.id_Operateur = idOperateur
        Me.Text = "Menu Administrateur"
        Me.WindowState = FormWindowState.Maximized
        Me.FormBorderStyle = FormBorderStyle.None
        Me.StartPosition = FormStartPosition.CenterScreen

        InitializeMenu()

        timerMessages = New Timer()
        timerMessages.Interval = 2000 ' 2 secondes
        AddHandler timerMessages.Tick, AddressOf TimerMessages_Tick
        timerMessages.Start()
    End Sub

    ' ================= INITIALISATION =================
    Private Sub InitializeMenu()
        panelMenu = New Panel With {
            .Dock = DockStyle.Left,
            .Width = 270,
            .BackColor = colorMenu
        }
        Me.Controls.Add(panelMenu)

        CreateLogo()

        panelHeader = New Panel With {
            .Dock = DockStyle.Top,
            .Height = 57,
            .BackColor = Color.FromArgb(32, 32, 38)
        }
        Me.Controls.Add(panelHeader)
        panelHeader.BringToFront()

        Dim lblTitle As New Label With {
            .Text = "Menu Administrateur",
            .Dock = DockStyle.Left,
            .Width = 1600,
            .Height = 55,
            .ForeColor = Color.Gold,
            .Font = New Font("Segoe UI", 20, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleCenter,
            .BackColor = Color.FromArgb(32, 32, 38)
        }
        panelHeader.Controls.Add(lblTitle)

        Dim btnMinimize As New Button With {
            .Size = New Size(45, 40),
            .Text = "_",
            .Font = New Font("Segoe UI", 16, FontStyle.Bold),
            .ForeColor = Color.Gold,
            .FlatStyle = FlatStyle.Flat,
            .BackColor = Color.FromArgb(32, 32, 38)
        }
        btnMinimize.FlatAppearance.BorderSize = 0
        btnMinimize.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        panelHeader.Controls.Add(btnMinimize)
        AddHandler btnMinimize.Click, Sub(s, e) Me.WindowState = FormWindowState.Minimized
        AddHandler panelHeader.Resize, Sub(s, e) btnMinimize.Location = New Point(panelHeader.Width - 50, 10)

        panelIndicator = New Panel With {
            .Width = 4,
            .Height = 55,
            .BackColor = colorActive,
            .Left = 0,
            .Top = 0
        }
        panelMenu.Controls.Add(panelIndicator)

        panelMain = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.Black
        }
        Me.Controls.Add(panelMain)
        panelMain.BringToFront()

        ' ================= MENU ITEMS =================
        AddMenuItem("Gestion des Employés", "FrmGestionEmployeAdmin", "Employe.ico")
        AddMenuItem("Gestion des Projets", "FrmGestionProjetAdmin", "projet.ico")
        AddMenuItem("Activités,Sites,Eta...", "FrmNomActiviter", "activite.ico")
        AddMenuItem("Facturation des Projets", "FrmProjetFacturation", "facture.ico")
        AddMenuItem("Tableau de suivi", "FrmDashBoardAdmin", "suivi.ico")
        AddMenuItem("Statistique Employé", "FrmStatEmployeGlobal", "statistiques.ico")
        AddMenuItem("Messages", "FrmMessage", "discussion.ico")
        AddMenuItem("Validation des temps", "FrmValidationTempSaisie", "validation.ico")
        AddMenuItem("Validation des congés", "FrmValidationConges", "conges.ico")
        AddMenuItem("Planning Congés", "FrmPlanningMensuelRH", "calandre.ico")
        AddMenuItem("Historique de Validation", "FrmHistoriqueValidation", "validation.ico")
        AddMenuItem("Histirique de Pointage", "HistiriquePointagetousEmploye", "temps.ico")
        AddMenuItem("Historique de Modification", "FrmHistoriqueModificationOperateurs", "modif.ico")
        AddMenuItem("Historique de Connexion", "FrmHistoriqueConnexion", "connexion.ico")
        AddMenuItem("Débloquer Compte", "FrmDebloquerCompte", "debloque.ico")
        AddMenuItem("Paramètres", "FrmParametreApplication", "parametres.ico")

        CreateLogout()
    End Sub

    ' ================= LOGO =================
    Private Sub CreateLogo()
        Dim pnlLogo As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 80,
            .BackColor = colorMenu,
            .Padding = New Padding(0)
        }

        Dim picEntreprise As New PictureBox With {
            .Dock = DockStyle.Fill,
            .SizeMode = PictureBoxSizeMode.StretchImage,
            .BackColor = Color.WhiteSmoke
        }

        Dim logoPath As String = IO.Path.Combine(Application.StartupPath, "Images", "GF2.png")
        If IO.File.Exists(logoPath) Then
            Dim img As Image = Image.FromFile(logoPath)
            picEntreprise.Image = img
        End If

        AddHandler pnlLogo.Resize, Sub() picEntreprise.Left = (pnlLogo.Width - picEntreprise.Width) \ 2

        pnlLogo.Controls.Add(picEntreprise)
        panelMenu.Controls.Add(pnlLogo)
        pnlLogo.BringToFront()
    End Sub

    ' ================= MENU ITEM =================
    Private Sub AddMenuItem(text As String, formName As String, iconName As String)
        Dim pnl As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 55,
            .Tag = formName
        }

        Dim pic As New PictureBox With {
            .Size = New Size(26, 26),
            .Location = New Point(18, 14),
            .SizeMode = PictureBoxSizeMode.Zoom,
            .Image = LoadIcon(iconName)
        }

        Dim lbl As New Label With {
            .Text = text,
            .ForeColor = colorText,
            .Font = New Font("Segoe UI", 12, FontStyle.Bold),
            .Location = New Point(60, 16),
            .AutoSize = True
        }

        pnl.Controls.Add(pic)
        pnl.Controls.Add(lbl)

        If text = "Messages" Then
            ' Badge rouge = messages privés
            lblBadgeMessages = New Label With {
                .Text = "0",
                .ForeColor = Color.White,
                .BackColor = Color.Red,
                .Font = New Font("Segoe UI", 9, FontStyle.Bold),
                .Size = New Size(24, 24),
                .TextAlign = ContentAlignment.MiddleCenter,
                .Location = New Point(pnl.Width - 40, 15),
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right
            }
            pnl.Controls.Add(lblBadgeMessages)
            lblBadgeMessages.BringToFront()

            ' Badge bleu = messages généraux
            lblBadgeGeneral = New Label With {
                .Text = "0",
                .ForeColor = Color.White,
                .BackColor = Color.Blue,
                .Font = New Font("Segoe UI", 8, FontStyle.Bold),
                .Size = New Size(22, 22),
                .TextAlign = ContentAlignment.MiddleCenter,
                .Location = New Point(pnl.Width - 70, 15),
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right
            }
            pnl.Controls.Add(lblBadgeGeneral)
            lblBadgeGeneral.BringToFront()

            AddHandler lblBadgeMessages.MouseHover, AddressOf lblBadgeMessages_MouseHover
            AddHandler lblBadgeGeneral.MouseHover, AddressOf lblBadgeGeneral_MouseHover

            ActualiserNbMessages()
        End If

        panelMenu.Controls.Add(pnl)
        pnl.BringToFront()

        ThemeManager.ApplyFloatingMenuPanel(pnl)

        AddHandler pnl.Click, Sub(s, e)
                                  ActivateMenuPanel(pnl)

                                  If text = "Messages" Then
                                      If lblBadgeMessages IsNot Nothing Then lblBadgeMessages.Text = "0"

                                      ' ✅ AJOUT
                                      MarquerMessagesGenerauxCommeLus()

                                      ' ✅ AJOUT
                                      ActualiserNbMessages()
                                  End If
                              End Sub
        AddHandler pic.Click, Sub(s, e) ActivateMenuPanel(pnl)
        AddHandler lbl.Click, Sub(s, e) ActivateMenuPanel(pnl)
    End Sub

    ' ================= LOGOUT =================
    Private Sub CreateLogout()
        Dim pnl As New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 70,
            .Tag = "LOGOUT"
        }

        Dim pic As New PictureBox With {
            .Size = New Size(26, 26),
            .Location = New Point(18, 14),
            .SizeMode = PictureBoxSizeMode.Zoom,
            .Image = LoadIcon("LOGOUT.ico")
        }

        Dim lbl As New Label With {
            .Text = "Se déconnecter",
            .ForeColor = Color.Gold,
            .Font = New Font("Segoe UI", 16, FontStyle.Bold),
            .Location = New Point(60, 16),
            .AutoSize = True
        }

        pnl.Controls.Add(pic)
        pnl.Controls.Add(lbl)
        panelMenu.Controls.Add(pnl)

        ThemeManager.ApplyFloatingMenuPanel(pnl)

        AddHandler pnl.Click, AddressOf Logout_Click
        AddHandler pic.Click, AddressOf Logout_Click
        AddHandler lbl.Click, AddressOf Logout_Click
    End Sub

    ' ================= ICON =================
    Private Function LoadIcon(name As String) As Image
        Try
            Dim path = IO.Path.Combine(Application.StartupPath, "Images", name)
            If IO.File.Exists(path) Then Return Image.FromFile(path)
        Catch
        End Try
        Return Nothing
    End Function

    ' ================= ACTIVER MENU =================
    Private Sub ActivateMenuPanel(pnl As Panel)
        If pnl.Tag Is Nothing OrElse pnl.Tag.ToString() = "LOGOUT" Then Return
        For Each c As Panel In panelMenu.Controls.OfType(Of Panel)()
            If c.Tag IsNot Nothing AndAlso c.Tag.ToString() <> "LOGOUT" Then
                c.BackColor = Color.FromArgb(37, 37, 40)
            End If
        Next
        pnl.BackColor = colorActive
        panelIndicator.Top = pnl.Top
        OpenChildForm(pnl.Tag.ToString())
    End Sub

    ' ================= OUVRIR FORM =================
    Private Sub OpenChildForm(formName As String)
        If currentChildForm IsNot Nothing Then currentChildForm.Close()
        Select Case formName
            Case "FrmGestionEmployeAdmin"
                currentChildForm = New FrmGestionEmployeAdmin(id_Operateur)
            Case "FrmGestionProjetAdmin"
                currentChildForm = New FrmGestionProjetAdmin(id_Operateur)
            Case "FrmNomActiviter"
                currentChildForm = New FrmGestionGlobale(id_Operateur)
            Case "FrmProjetFacturation"
                currentChildForm = New FrmProjetFacturation(id_Operateur)
            Case "FrmValidationTempSaisie"
                currentChildForm = New FrmValidationTempSaisie(id_Operateur)
            Case "FrmHistoriqueValidation"
                currentChildForm = New FrmHistoriqueValidation(id_Operateur)
            Case "FrmHistoriqueConnexion"
                currentChildForm = New FrmHistoriqueConnexion(id_Operateur)
            Case "HistiriquePointagetousEmploye"
                currentChildForm = New HistiriquePointagetousEmploye(id_Operateur)
            Case "FrmHistoriqueModificationOperateurs"
                currentChildForm = New FrmHistoriqueModificationOperateurs(id_Operateur)
            Case "FrmMessage"
                currentChildForm = New FrmMessage(id_Operateur)
            Case "FrmPlanningMensuelRH"
                currentChildForm = New FrmPlanningMensuelRH(id_Operateur)
            Case "FrmDebloquerCompte"
                currentChildForm = New FrmDebloquerCompte(id_Operateur)
            Case "FrmParametreApplication"
                currentChildForm = New FrmParametreApplication(id_Operateur)
            Case "FrmDashBoardAdmin"
                currentChildForm = New FrmDashBoardAdmin(id_Operateur)
            Case "FrmValidationConges"
                currentChildForm = New FrmValidationConges(id_Operateur)
            Case "FrmStatEmployeGlobal"
                currentChildForm = New FrmStatEmployeGlobal(id_Operateur)
            Case Else
                currentChildForm = New Form()
        End Select

        currentChildForm.TopLevel = False
        currentChildForm.FormBorderStyle = FormBorderStyle.None
        currentChildForm.Dock = DockStyle.Fill
        panelMain.Controls.Clear()
        panelMain.Controls.Add(currentChildForm)
        currentChildForm.Show()
    End Sub

    ' ================= LOGOUT =================
    Private Sub Logout_Click(sender As Object, e As EventArgs)
        If MessageBox.Show("Voulez-vous vous déconnecter ?", "Se déconnecter",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    ' ================= COMPTEUR MESSAGES =================
    Private Sub ActualiserNbMessages()
        If lblBadgeMessages Is Nothing Or lblBadgeGeneral Is Nothing Then Return

        Dim nbMessagesPrives As Integer = 0
        Dim nbMessagesGeneraux As Integer = 0

        Using conn = DbConnection.GetConnection()
            conn.Open()

            ' Messages privés non lus
            Dim sqlPrives As String = "
SELECT COUNT(*) 
FROM message 
WHERE statut='NON_LU'
AND id_destinataire = @id
"
            Using cmd As New NpgsqlCommand(sqlPrives, conn)
                cmd.Parameters.AddWithValue("@id", id_Operateur)
                nbMessagesPrives = Convert.ToInt32(cmd.ExecuteScalar())
            End Using

            ' Messages généraux non lus
            Dim sqlGeneraux As String = "
SELECT COUNT(*) 
FROM message m
JOIN operateur o ON o.id_operateur = m.id_expediteur
WHERE m.type_message = 'GENERAL'
AND NOT EXISTS (
    SELECT 1
    FROM message_lu lu
    WHERE lu.id_message = m.id_message
    AND lu.id_operateur = @id
)
"
            Using cmd As New NpgsqlCommand(sqlGeneraux, conn)
                cmd.Parameters.AddWithValue("@id", id_Operateur)
                nbMessagesGeneraux = Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using

        lblBadgeMessages.Text = nbMessagesPrives.ToString()
        lblBadgeGeneral.Text = nbMessagesGeneraux.ToString()

        Dim totalMessages As Integer = nbMessagesPrives + nbMessagesGeneraux
        If totalMessages > lastNbMessages Then JouerSon()
        lastNbMessages = totalMessages

        If totalMessages > 0 Then
            StartBlink()
        Else
            StopBlink()
        End If
    End Sub

    Private Sub JouerSon()
        Try
            If player Is Nothing Then
                Dim path As String = IO.Path.Combine(Application.StartupPath, "son.wav")
                If IO.File.Exists(path) Then player = New System.Media.SoundPlayer(path)
            End If
            If player IsNot Nothing Then player.Play()
        Catch
        End Try
    End Sub

    Private Sub StartBlink()
        If blinkTimer Is Nothing Then
            blinkTimer = New Timer()
            blinkTimer.Interval = 500
            AddHandler blinkTimer.Tick, AddressOf BlinkEffect
        End If
        blinkTimer.Start()
    End Sub

    Private Sub StopBlink()
        If blinkTimer IsNot Nothing Then
            blinkTimer.Stop()
            If lblBadgeMessages IsNot Nothing Then lblBadgeMessages.BackColor = Color.Red
            If lblBadgeGeneral IsNot Nothing Then lblBadgeGeneral.BackColor = Color.Blue
        End If
    End Sub

    Private Sub BlinkEffect(sender As Object, e As EventArgs)
        blinkState = Not blinkState
        If lblBadgeMessages IsNot Nothing Then lblBadgeMessages.BackColor = If(blinkState, Color.Red, Color.DarkRed)
        If lblBadgeGeneral IsNot Nothing Then lblBadgeGeneral.BackColor = If(blinkState, Color.Blue, Color.DarkBlue)
    End Sub

    ' ================= TIMER =================
    Private Sub TimerMessages_Tick(sender As Object, e As EventArgs)
        ActualiserNbMessages()
    End Sub

    ' ================= HOVER MESSAGES PRIVÉS =================
    Private Sub lblBadgeMessages_MouseHover(sender As Object, e As EventArgs)
        Try
            contextMessages.Items.Clear()
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()
                Dim sql As String = "
SELECT m.id_expediteur,
       o.nom || ' ' || o.prenom AS expediteur,
       COUNT(*) AS nb
FROM message m
JOIN operateur o ON o.id_operateur = m.id_expediteur
WHERE m.id_destinataire=@id AND m.statut='NON_LU'
GROUP BY m.id_expediteur, o.nom, o.prenom
ORDER BY expediteur
"
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", id_Operateur)
                    Using reader As NpgsqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim idSender As Integer = reader.GetInt32(0)
                            Dim nom As String = reader.GetString(1)
                            Dim nb As Integer = reader.GetInt32(2)
                            Dim item As New ToolStripMenuItem(nom & " (" & nb & ")")
                            item.Tag = idSender
                            AddHandler item.Click, AddressOf OpenMessageFromMenu
                            contextMessages.Items.Add(item)
                        End While
                    End Using
                End Using
            End Using

            If contextMessages.Items.Count > 0 Then
                contextMessages.Show(lblBadgeMessages, New Point(0, lblBadgeMessages.Height))
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    ' ================= HOVER MESSAGES GÉNÉRAUX =================
    Private Sub lblBadgeGeneral_MouseHover(sender As Object, e As EventArgs)
        Try
            contextGeneraux.Items.Clear()
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()
                Dim sql As String = "
SELECT DISTINCT o.id_operateur,
       o.nom || ' ' || o.prenom AS expediteur
FROM message m
JOIN operateur o ON o.id_operateur = m.id_expediteur
WHERE m.type_message='GENERAL'
AND NOT EXISTS (
    SELECT 1
    FROM message_lu lu
    WHERE lu.id_message = m.id_message
    AND lu.id_operateur = @id
)
"
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", id_Operateur)
                    Using reader As NpgsqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim idSender As Integer = reader.GetInt32(0)
                            Dim nom As String = reader.GetString(1)
                            Dim item As New ToolStripMenuItem(nom)
                            item.Tag = idSender
                            AddHandler item.Click, AddressOf OpenMessageFromMenu
                            contextGeneraux.Items.Add(item)
                        End While
                    End Using
                End Using
            End Using

            If contextGeneraux.Items.Count > 0 Then
                contextGeneraux.Show(lblBadgeGeneral, New Point(0, lblBadgeGeneral.Height))
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    ' ================= OUVRIR MESSAGE =================
    ' ================= OUVRIR MESSAGE =================
    Private Sub OpenMessageFromMenu(sender As Object, e As EventArgs)

        ' ✅ AJOUT (corrige compteur général)
        MarquerMessagesGenerauxCommeLus()
        ActualiserNbMessages()

        Dim item As ToolStripMenuItem = DirectCast(sender, ToolStripMenuItem)
        Dim idExpediteur As Integer = CInt(item.Tag)

        If currentChildForm IsNot Nothing Then currentChildForm.Close()

        currentChildForm = New FrmMessage(id_Operateur, 0, idExpediteur)
        currentChildForm.TopLevel = False
        currentChildForm.FormBorderStyle = FormBorderStyle.None
        currentChildForm.Dock = DockStyle.Fill
        panelMain.Controls.Clear()
        panelMain.Controls.Add(currentChildForm)
        currentChildForm.Show()
    End Sub
    Private Sub MarquerMessagesGenerauxCommeLus()
        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()

                Dim sql As String = "
INSERT INTO message_lu (id_message, id_operateur)
SELECT m.id_message, @id
FROM message m
WHERE m.type_message = 'GENERAL'
AND NOT EXISTS (
    SELECT 1 FROM message_lu lu
    WHERE lu.id_message = m.id_message
    AND lu.id_operateur = @id
)
"
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", id_Operateur)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
End Class