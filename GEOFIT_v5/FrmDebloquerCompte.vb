Imports Npgsql
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FrmDebloquerCompte
    Inherits BaseFormModern

    Private pnlShadow As Panel
    Private pnlContainer As Panel
    Private dgvBloque As DataGridView
    Private btnDebloquer As Button
    Private lblTitre As Label
    Private id_Operateur As Integer

    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button


    Public Sub New(id_Operateur As Integer)
        MyBase.New()
        Me.id_Operateur = id_Operateur

        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(id_Operateur)
        SetHeader("Déblocage des comptes", nomComplet)

        ThemeManager.ApplyFormTheme(Me)

        InitUI()
        ChargerComptesBloques()
        CenterControlsFull()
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
"GUIDE D’UTILISATION - DÉBLOCAGE DES COMPTES" & vbCrLf & vbCrLf &
"📌 OBJECTIF :" & vbCrLf &
"Ce module permet de débloquer les comptes utilisateurs bloqués après plusieurs tentatives infructueuses." & vbCrLf & vbCrLf &
"🔎 SÉLECTION :" & vbCrLf &
"1. Sélectionnez un utilisateur dans la liste des comptes bloqués." & vbCrLf & vbCrLf &
"🔓 DÉBLOCAGE :" & vbCrLf &
"- Cliquez sur 'Débloquer le compte' pour réinitialiser le compteur de tentatives." & vbCrLf &
"- Un message confirmera le succès de l’opération." & vbCrLf & vbCrLf &
"⚠️ CONSEILS :" & vbCrLf &
"- Vérifiez l’utilisateur avant de débloquer." & vbCrLf &
"- Seuls les comptes avec 3 tentatives ou plus sont listés." & vbCrLf & vbCrLf &
"💡 ASTUCE :" & vbCrLf &
"Actualisez la liste pour voir les comptes bloqués après un déblocage."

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


    ' ================= UI =================
    Private Sub InitUI()

        Me.Text = "Déblocage des comptes"
        Me.Size = New Size(750, 500)
        Me.MinimumSize = New Size(750, 500)
        Me.BackColor = Color.FromArgb(45, 45, 48)
        Me.StartPosition = FormStartPosition.CenterScreen

        ' ---------- SHADOW PANEL ----------
        pnlShadow = New Panel()
        pnlShadow.Size = New Size(700, 400)
        pnlShadow.BackColor = Color.FromArgb(60, 0, 0, 0) ' ombre foncée
        Me.Controls.Add(pnlShadow)

        ' ---------- PANEL CONTAINER ----------
        pnlContainer = New Panel()
        pnlContainer.Size = New Size(700, 400)
        pnlContainer.BackColor = Color.Gray
        pnlContainer.BorderStyle = BorderStyle.None
        Me.Controls.Add(pnlContainer)
        pnlContainer.BringToFront()

        ' ---------- TITRE ----------
        lblTitre = New Label()
        lblTitre.Text = "Comptes Bloqués"
        lblTitre.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitre.AutoSize = True
        lblTitre.ForeColor = Color.WhiteSmoke
        pnlContainer.Controls.Add(lblTitre)
        ' ---------- GRID ----------
        dgvBloque = New DataGridView()
        dgvBloque.Size = New Size(640, 260)
        dgvBloque.ReadOnly = True
        dgvBloque.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvBloque.MultiSelect = False
        dgvBloque.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' ===== TEMA OSCURO =====
        dgvBloque.BackgroundColor = Color.FromArgb(30, 30, 30)
        dgvBloque.BorderStyle = BorderStyle.None
        dgvBloque.GridColor = Color.FromArgb(50, 50, 50)

        dgvBloque.EnableHeadersVisualStyles = False
        dgvBloque.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45)
        dgvBloque.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvBloque.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)

        dgvBloque.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30)
        dgvBloque.DefaultCellStyle.ForeColor = Color.White
        dgvBloque.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 130, 180)
        dgvBloque.DefaultCellStyle.SelectionForeColor = Color.White

        dgvBloque.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40)

        dgvBloque.RowHeadersVisible = False
        dgvBloque.AllowUserToAddRows = False
        dgvBloque.AllowUserToDeleteRows = False

        pnlContainer.Controls.Add(dgvBloque)
        ' ---------- BOUTON ----------
        btnDebloquer = New Button()
        btnDebloquer.Text = "Débloquer le compte"
        btnDebloquer.Size = New Size(300, 45)
        btnDebloquer.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        btnDebloquer.FlatStyle = FlatStyle.Flat
        btnDebloquer.BackColor = Color.FromArgb(0, 122, 204)
        btnDebloquer.ForeColor = Color.White
        btnDebloquer.FlatAppearance.BorderSize = 0
        AddHandler btnDebloquer.Click, AddressOf BtnDebloquer_Click
        pnlContainer.Controls.Add(btnDebloquer)

        AddHandler Me.Resize, AddressOf FrmDebloquerCompte_Resize

    End Sub

    ' ================= CHARGER BLOQUES =================
    Private Sub ChargerComptesBloques()

        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                Dim sql As String =
                    "SELECT matricule, nom, prenom, tentatives
                     FROM operateur
                     WHERE tentatives >= 3
                     ORDER BY matricule"

                Dim da As New NpgsqlDataAdapter(sql, conn)
                Dim dt As New DataTable()
                da.Fill(dt)

                dgvBloque.DataSource = dt
            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur chargement : " & ex.Message)
        End Try

    End Sub

    ' ================= DEBLOQUER =================
    Private Sub BtnDebloquer_Click(sender As Object, e As EventArgs)

        If dgvBloque.SelectedRows.Count = 0 Then
            MessageBox.Show("Sélectionner un utilisateur")
            Return
        End If

        Dim matricule As String =
            dgvBloque.SelectedRows(0).Cells("matricule").Value.ToString()

        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                Dim sql As String =
                    "UPDATE operateur
                     SET tentatives = 0
                     WHERE matricule = @m"

                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@m", matricule)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Compte débloqué avec succès.")

            ChargerComptesBloques()
            CenterControlsFull()

        Catch ex As Exception
            MessageBox.Show("Erreur déblocage : " & ex.Message)
        End Try

    End Sub

    ' ================= CENTRAGE =================
    Private Sub CenterControlsFull()

        ' Centrer l’ombre (décalée)
        pnlShadow.Left = (Me.ClientSize.Width - pnlShadow.Width) \ 2 + 8
        pnlShadow.Top = (Me.ClientSize.Height - pnlShadow.Height) \ 2 + 8

        ' Centrer le panel principal
        pnlContainer.Left = (Me.ClientSize.Width - pnlContainer.Width) \ 2
        pnlContainer.Top = (Me.ClientSize.Height - pnlContainer.Height) \ 2

        ' Calcul hauteur totale contenu
        Dim totalHeight As Integer =
            lblTitre.Height + 25 +
            dgvBloque.Height + 25 +
            btnDebloquer.Height

        Dim startY As Integer =
            (pnlContainer.Height - totalHeight) \ 2

        ' Centrer label
        lblTitre.Top = startY
        lblTitre.Left =
            (pnlContainer.Width - lblTitre.Width) \ 2

        ' Centrer grid
        dgvBloque.Top = lblTitre.Bottom + 25
        dgvBloque.Left =
            (pnlContainer.Width - dgvBloque.Width) \ 2

        ' Centrer bouton
        btnDebloquer.Top = dgvBloque.Bottom + 25
        btnDebloquer.Left =
            (pnlContainer.Width - btnDebloquer.Width) \ 2

    End Sub

    Private Sub FrmDebloquerCompte_Resize(
        sender As Object,
        e As EventArgs)

        CenterControlsFull()

    End Sub

    Private Sub InitializeComponent()
        panelFooter.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTime
        ' 
        lblTime.Text = "17:05:02"
        ' 
        ' FrmDebloquerCompte
        ' 
        ClientSize = New Size(900, 600)
        Name = "FrmDebloquerCompte"
        panelFooter.ResumeLayout(False)
        ResumeLayout(False)

    End Sub

    Private Sub FrmDebloquerCompte_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Aucun traitement spécifique
    End Sub

End Class
