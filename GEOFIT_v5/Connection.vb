Option Strict On
Option Infer Off

Imports System.Drawing
Imports System.Windows.Forms
Imports System.Text
Imports System.Security.Cryptography
Imports System.Net
Imports System.Net.Sockets
Imports Npgsql

Public Class Connection
    Inherits Form

    ' ================= CONTROLES =================
    Private pnlLogin As Panel
    Private tbuser As TextBox
    Private tbPassword As TextBox
    Private BtnLogin As Button
    Private picLogo As PictureBox

    ' ================= ANIMATION =================
    Private animTimer As Timer
    Private targetTop As Integer
    Private fadeStep As Double = 0.03
    Private slideStep As Integer = 3

    ' ================= DRAG =================
    Private isDragging As Boolean = False
    Private dragStart As Point

    ' ================= CONSTRUCTEUR =================
    Public Sub New()
        InitForm()
    End Sub

    ' ================= INITIALISATION =================
    Private Sub InitForm()
        ' -------- FORM --------
        Me.FormBorderStyle = FormBorderStyle.None
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(234, 247, 246)
        Me.Size = New Size(380, 500)
        Me.Opacity = 0
        Me.KeyPreview = True
        AddHandler Me.KeyDown, AddressOf Form_KeyDown

        ' -------- PANEL LOGIN --------
        pnlLogin = New Panel()
        pnlLogin.Size = New Size(380, 500)
        pnlLogin.BackColor = Color.White
        pnlLogin.Left = (Me.Width - pnlLogin.Width) \ 2
        targetTop = (Me.Height - pnlLogin.Height) \ 2
        pnlLogin.Top = targetTop + 80
        Me.Controls.Add(pnlLogin)

        ' -------- DRAG --------
        AddHandler pnlLogin.MouseDown, AddressOf StartDrag
        AddHandler pnlLogin.MouseMove, AddressOf DragForm
        AddHandler pnlLogin.MouseUp, AddressOf EndDrag

        ' -------- LOGO --------
        Dim padding As Integer = 15
        picLogo = New PictureBox()
        picLogo.Size = New Size(240 - 2 * padding, 160 - 2 * padding)
        picLogo.Left = (pnlLogin.Width - picLogo.Width) \ 2
        picLogo.Top = 20 + padding
        picLogo.SizeMode = PictureBoxSizeMode.Zoom
        picLogo.Image = Image.FromFile(Application.StartupPath & "\Images\GF2.png")
        pnlLogin.Controls.Add(picLogo)

        ' -------- TITRE --------
        Dim lblTitre As New Label()
        lblTitre.Text = "Se connecter"
        lblTitre.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitre.ForeColor = Color.FromArgb(10, 46, 92)
        lblTitre.AutoSize = True
        lblTitre.Left = (pnlLogin.Width - lblTitre.Width - 40) \ 2
        lblTitre.Top = picLogo.Bottom + 10
        pnlLogin.Controls.Add(lblTitre)

        ' -------- USER --------
        Dim pnlUser As New Panel()
        pnlUser.Size = New Size(280, 40)
        pnlUser.Location = New Point(50, lblTitre.Bottom + 20)
        pnlUser.BackColor = Color.FromArgb(244, 246, 248)
        pnlLogin.Controls.Add(pnlUser)

        Dim picUser As New PictureBox()
        picUser.Size = New Size(24, 24)
        picUser.Location = New Point(8, 8)
        picUser.SizeMode = PictureBoxSizeMode.Zoom
        picUser.Image = Image.FromFile(Application.StartupPath & "\Images\user.ico")
        pnlUser.Controls.Add(picUser)

        tbuser = New TextBox()
        tbuser.BorderStyle = BorderStyle.None
        tbuser.Font = New Font("Segoe UI", 11)
        tbuser.Location = New Point(45, 10)
        tbuser.Width = 220
        pnlUser.Controls.Add(tbuser)
        SetPlaceholder(tbuser, "Matricule")

        ' -------- PASSWORD --------
        Dim pnlPass As New Panel()
        pnlPass.Size = New Size(280, 40)
        pnlPass.Location = New Point(50, pnlUser.Bottom + 15)
        pnlPass.BackColor = Color.FromArgb(244, 246, 248)
        pnlLogin.Controls.Add(pnlPass)

        Dim picLock As New PictureBox()
        picLock.Size = New Size(24, 24)
        picLock.Location = New Point(8, 8)
        picLock.SizeMode = PictureBoxSizeMode.Zoom
        picLock.Image = Image.FromFile(Application.StartupPath & "\Images\motdepasse.ico")
        pnlPass.Controls.Add(picLock)

        tbPassword = New TextBox()
        tbPassword.BorderStyle = BorderStyle.None
        tbPassword.Font = New Font("Segoe UI", 11)
        tbPassword.Location = New Point(45, 10)
        tbPassword.Width = 220
        tbPassword.UseSystemPasswordChar = True
        pnlPass.Controls.Add(tbPassword)
        SetPlaceholder(tbPassword, "Mot de passe", True)

        ' -------- BUTTON LOGIN --------
        BtnLogin = New Button()
        BtnLogin.Text = "Se connecter"
        BtnLogin.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        BtnLogin.Size = New Size(280, 45)
        BtnLogin.Location = New Point(50, pnlPass.Bottom + 25)
        BtnLogin.BackColor = Color.FromArgb(30, 144, 255)
        BtnLogin.ForeColor = Color.White
        BtnLogin.FlatStyle = FlatStyle.Flat
        BtnLogin.FlatAppearance.BorderSize = 0
        BtnLogin.Cursor = Cursors.Hand
        pnlLogin.Controls.Add(BtnLogin)

        AddHandler BtnLogin.Click, AddressOf BtnLogin_Click
        AddHandler BtnLogin.MouseEnter, Sub() BtnLogin.BackColor = Color.FromArgb(0, 120, 215)
        AddHandler BtnLogin.MouseLeave, Sub() BtnLogin.BackColor = Color.FromArgb(30, 144, 255)

        ' -------- BOUTON FERMER MODERN --------
        Dim btnClose As New Button()
        btnClose.Size = New Size(30, 30)
        btnClose.FlatStyle = FlatStyle.Flat
        btnClose.FlatAppearance.BorderSize = 0
        btnClose.BackColor = Color.WhiteSmoke
        btnClose.ForeColor = Color.DarkRed
        btnClose.Text = "✖"
        btnClose.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        btnClose.Cursor = Cursors.Hand
        btnClose.Left = pnlLogin.Width - btnClose.Width - 5
        btnClose.Top = 5
        pnlLogin.Controls.Add(btnClose)
        AddHandler btnClose.Click, Sub() Me.Close()
        AddHandler btnClose.MouseEnter, Sub() btnClose.BackColor = Color.FromArgb(240, 240, 240)
        AddHandler btnClose.MouseLeave, Sub() btnClose.BackColor = Color.White

        ' -------- FOOTER --------
        Dim lblFooter As New Label()
        lblFooter.Text = "© 2026 GeoFIT Maroc - Réalisé par MIFDAL Haytam, ESTEM"
        lblFooter.Font = New Font("Segoe UI", 8)
        lblFooter.ForeColor = Color.Gray
        lblFooter.AutoSize = True
        lblFooter.Top = pnlLogin.Height - 30
        pnlLogin.Controls.Add(lblFooter)
        AddHandler lblFooter.Parent.Resize, Sub() lblFooter.Left = (lblFooter.Parent.Width - lblFooter.Width) \ 2
        lblFooter.Left = (lblFooter.Parent.Width - lblFooter.Width) \ 2

        ' -------- TIMER ANIMATION --------
        animTimer = New Timer()
        animTimer.Interval = 15
        AddHandler animTimer.Tick, AddressOf AnimateForm
        animTimer.Start()

        tbuser.Focus()
    End Sub

    ' ================= ANIMATION =================
    Private Sub AnimateForm(sender As Object, e As EventArgs)
        If Me.Opacity < 1 Then Me.Opacity += fadeStep
        If pnlLogin.Top > targetTop Then pnlLogin.Top -= slideStep
        If Me.Opacity >= 1 AndAlso pnlLogin.Top <= targetTop Then animTimer.Stop()
    End Sub

    ' ================= DRAG =================
    Private Sub StartDrag(sender As Object, e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            isDragging = True
            dragStart = e.Location
        End If
    End Sub

    Private Sub DragForm(sender As Object, e As MouseEventArgs)
        If isDragging Then
            Me.Location = New Point(Me.Left + e.X - dragStart.X, Me.Top + e.Y - dragStart.Y)
        End If
    End Sub

    Private Sub EndDrag(sender As Object, e As MouseEventArgs)
        isDragging = False
    End Sub

    ' ================= ESC TO CLOSE =================
    Private Sub Form_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Escape Then Me.Close()
    End Sub

    ' ================= PLACEHOLDER =================
    Private Sub SetPlaceholder(tb As TextBox, text As String, Optional isPassword As Boolean = False)
        tb.Text = text
        tb.ForeColor = Color.Gray

        AddHandler tb.GotFocus, Sub()
                                    If tb.Text = text Then
                                        tb.Text = ""
                                        tb.ForeColor = Color.Black
                                        If isPassword Then tb.UseSystemPasswordChar = True
                                    End If
                                End Sub

        AddHandler tb.LostFocus, Sub()
                                     If tb.Text = "" Then
                                         tb.Text = text
                                         tb.ForeColor = Color.Gray
                                         If isPassword Then tb.UseSystemPasswordChar = False
                                     End If
                                 End Sub
    End Sub

    ' ================= BOUTON LOGIN =================
    Private Sub BtnLogin_Click(sender As Object, e As EventArgs)
        Dim user As String = tbuser.Text.Trim()
        Dim pw As String = tbPassword.Text.Trim()

        If user = "" OrElse user = "Matricule" OrElse pw = "" OrElse pw = "Mot de passe" Then
            MessageBox.Show("Veuillez saisir le matricule et le mot de passe.", "Information")
            Return
        End If

        AuthentifierUtilisateur(user, pw)
    End Sub

    ' ================= AUTHENTIFICATION =================
    Private Sub AuthentifierUtilisateur(matricule As String, motDePasse As String)
        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                Dim sqlUser As String =
                    "SELECT id_operateur, mot_de_passe, role, tentatives
                     FROM operateur
                     WHERE matricule=@mat AND statut='ACTIF'"

                Dim idOperateur As Integer = -1
                Dim hashedPwdDB As String = ""
                Dim role As String = ""
                Dim tentatives As Integer = 0

                Using cmd As New NpgsqlCommand(sqlUser, conn)
                    cmd.Parameters.AddWithValue("@mat", matricule)
                    Using reader As NpgsqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            idOperateur = Convert.ToInt32(reader("id_operateur"))
                            hashedPwdDB = reader("mot_de_passe").ToString()
                            role = reader("role").ToString()
                            tentatives = Convert.ToInt32(reader("tentatives"))
                        Else
                            MessageBox.Show("Utilisateur inexistant ou compte inactif.", "Erreur")
                            LogConnexion(matricule, "INCONNU", "ÉCHEC")
                            Return
                        End If
                    End Using
                End Using

                If tentatives >= 3 Then
                    MessageBox.Show("Compte bloqué après 3 tentatives échouées.", "Erreur")
                    LogConnexion(matricule, role, "BLOQUÉ")
                    Return
                End If

                ' Vérification mot de passe
                If HashPassword(motDePasse) = hashedPwdDB Then
                    ' Connexion réussie
                    ResetTentatives(matricule)
                    LogConnexion(matricule, role, "SUCCÈS")

                    ' Ouvrir formulaire correspondant
                    Dim frmToOpen As Form = Nothing
                    Select Case role.ToUpper()
                        Case "ADMIN"
                            frmToOpen = New FrmMenuAdminModern(idOperateur)
                        Case "EMPLOYE_N1"
                            frmToOpen = New FrmMenuEmployeNModern(idOperateur)
                        Case "EMPLOYE"
                            frmToOpen = New FrmMenuEmployeModern(idOperateur)
                        Case "EMPLOYE_N2"
                            frmToOpen = New FrmMenuEmployeNNModern(idOperateur)
                        Case Else
                            MessageBox.Show("Rôle inconnu.", "Erreur")
                            Return
                    End Select

                    If frmToOpen IsNot Nothing Then
                        frmToOpen.Show()
                        Me.Hide()
                    End If
                Else
                    ' Mot de passe incorrect
                    IncrementTentatives(matricule)
                    LogConnexion(matricule, role, "ÉCHEC")
                    MessageBox.Show("Mot de passe incorrect.", "Erreur")
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur de connexion : " & ex.Message)
        End Try
    End Sub

    ' ================= HASH SHA256 =================
    Private Function HashPassword(password As String) As String
        Using sha As SHA256 = SHA256.Create()
            Dim bytes() As Byte = Encoding.UTF8.GetBytes(password)
            Dim hash() As Byte = sha.ComputeHash(bytes)
            Return BitConverter.ToString(hash).Replace("-", "").ToLower()
        End Using
    End Function

    ' ================= ADRESSE IP =================
    Private Function GetAdresseIP() As String
        Try
            Dim hostName As String = Dns.GetHostName()
            Dim ips() As IPAddress = Dns.GetHostAddresses(hostName)

            For Each ip As IPAddress In ips
                If ip.AddressFamily = AddressFamily.InterNetwork Then
                    Return ip.ToString()
                End If
            Next
        Catch
        End Try
        Return "0.0.0.0"
    End Function

    ' ================= JOURNALISATION =================
    Private Sub LogConnexion(matricule As String, role As String, statut As String)
        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()
                Dim sql As String =
                    "INSERT INTO log_connexion (matricule, role, date_connexion, statut, adresse_ip)
                     VALUES (@m, @r, NOW(), @s, @ip)"
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@m", matricule)
                    cmd.Parameters.AddWithValue("@r", role)
                    cmd.Parameters.AddWithValue("@s", statut)
                    cmd.Parameters.AddWithValue("@ip", GetAdresseIP())
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch
        End Try
    End Sub

    ' ================= TENTATIVES =================
    Private Sub IncrementTentatives(matricule As String)
        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()
            Dim sql As String = "UPDATE operateur SET tentatives = tentatives + 1 WHERE matricule=@m"
            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@m", matricule)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Sub ResetTentatives(matricule As String)
        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()
            Dim sql As String = "UPDATE operateur SET tentatives = 0 WHERE matricule=@m"
            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@m", matricule)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

End Class
