Imports Npgsql
Imports System.Windows.Forms
Imports System.Drawing
Imports System.ComponentModel

Public Class FrmParametreApplication
    Inherits BaseFormModern

    Private id_Operateur As Integer

    ' ================= CONTROLES =================
    Private panelEmail As Panel
    Private lblTitreEmail As Label
    Private lblEmail As Label
    Private lblMotDePasse As Label
    Private txtEmail As TextBox
    Private txtMotDePasse As TextBox
    Private btnEnregistrer As Button

    Private panelRamadan As Panel
    Private lblTitreRamadan As Label
    Private btnModeRamadan As Button

    Private panelHoraire As Panel
    Private lblTitreHoraire As Label
    Private dgvHoraire As DataGridView
    Private btnEnregistrerHoraire As Button

    Private panelJoursFeries As Panel
    Private lblTitreJoursFeries As Label
    Private dgvJoursFeriesFixes As DataGridView
    Private dgvJoursFeriesReligieux As DataGridView
    Private btnEnregistrerJoursFeries As Button

    Private panelTravailEtFeries As Panel

    ' État du mode Ramadan
    Private modeRamadanActif As Boolean = False

    ' Liste horaire
    Private horaires As BindingList(Of HoraireTravail)

    ' Liste jours fériés religieux
    Private joursFeriesReligieux As BindingList(Of JourFerie)

    ' Liste jours fériés fixes
    Private joursFeriesFixes As BindingList(Of JourFerie)

    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button



    ' =================== CLASSE HORAIRE ===================
    Public Class HoraireTravail
        Public Property Id As Integer
        Public Property Jour As String
        Public Property Mode As String
        Public Property HeureEntree As TimeSpan
        Public Property HeureSortie As TimeSpan
    End Class

    ' =================== CLASSE JOUR FERIE ===================
    Public Class JourFerie
        Public Property Id As Integer
        Public Property DateFerie As Date
        Public Property Description As String
    End Class

    ' =================== CONSTRUCTEUR ===================
    Public Sub New(id_Operateur As Integer)
        MyBase.New()
        Me.id_Operateur = id_Operateur

        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(id_Operateur)
        SetHeader("Paramètres", nomComplet)

        InitializeComponent()
        ThemeManager.ApplyFormTheme(Me)

        CreerControles()
        ChargerParametres()
        ChargerHoraire()
        ChargerJoursFeries()
        CenterPanels()

        CreerOverlayAide()  ' Toujours créer l'overlay avant le bouton
        CreerBoutonAide()   ' Ensuite créer le bouton Aide


        AddHandler Me.Resize, AddressOf FrmParametreApplication_Resize
    End Sub

    ' =================== CREATION DES CONTROLES ===================
    Private panelMain As Panel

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
    "GUIDE D’UTILISATION DES PARAMÈTRES DE L’APPLICATION" & vbCrLf & vbCrLf &
    "1. Paramètres Email :" & vbCrLf &
    "   - Saisissez l'email du service congés dans le champ 'Email'." & vbCrLf &
    "   - Saisissez le mot de passe de l'application dans le champ 'Mot de passe'." & vbCrLf &
    "   - Cliquez sur 'Enregistrer' pour sauvegarder ces paramètres." & vbCrLf & vbCrLf &
    "2. Mode Ramadan :" & vbCrLf &
    "   - Activez ou désactivez le mode Ramadan en cliquant sur le bouton correspondant." & vbCrLf &
    "   - Le mode Ramadan ajuste automatiquement les horaires de travail." & vbCrLf & vbCrLf &
    "3. Horaires de travail :" & vbCrLf &
    "   - Visualisez et modifiez les horaires d’entrée et de sortie pour chaque jour." & vbCrLf &
    "   - Les modifications sont sauvegardées en cliquant sur 'Enregistrer Horaires'." & vbCrLf & vbCrLf &
    "4. Jours fériés :" & vbCrLf &
    "   - Jours fériés fixes : modifiez les dates et descriptions directement dans le tableau." & vbCrLf &
    "   - Jours fériés religieux : modifiez également dans le tableau correspondant." & vbCrLf &
    "   - Cliquez sur 'Enregistrer Jours Fériés' pour sauvegarder toutes les modifications." & vbCrLf & vbCrLf &
    "⚠️ Astuce : Suivez toujours l’ordre des étapes pour éviter toute incohérence des paramètres."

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


    Private Sub CreerControles()

        ' ====================== PANEL PRINCIPAL ======================
        panelMain = New Panel With {   ' ✅ CORRIGÉ (PAS DE Dim)
        .Dock = DockStyle.Fill,
        .BackColor = Color.Transparent,
        .AutoScroll = True,
        .Padding = New Padding(0, 20, 0, 40) ' ✅ CORRIGÉ (plus de 200)
    }
        Me.Controls.Add(panelMain)

        Dim centerX As Integer = Me.ClientSize.Width \ 2
        Dim headerHeight As Integer = 80 ' ✅ IMPORTANT

        ' ====================== PANEL EMAIL ======================
        panelEmail = New Panel With {
        .Width = 500,
        .Height = 180,
        .BackColor = Color.Gray,
        .BorderStyle = BorderStyle.FixedSingle
    }
        panelMain.Controls.Add(panelEmail)
        AddHandler panelEmail.Paint, AddressOf Panel_Paint3D

        panelEmail.Top = headerHeight + 20 ' ✅ CORRIGÉ
        panelEmail.Left = centerX - panelEmail.Width \ 2

        lblTitreEmail = New Label With {
        .Text = "Email service congés",
        .Font = New Font("Segoe UI", 14, FontStyle.Bold),
        .ForeColor = Color.WhiteSmoke,
        .AutoSize = True,
        .Top = 10,
        .Left = 20
    }
        panelEmail.Controls.Add(lblTitreEmail)

        lblEmail = New Label With {
        .Text = "Email :",
        .Top = 50,
        .Left = 20,
        .Width = 100
    }
        panelEmail.Controls.Add(lblEmail)

        txtEmail = New TextBox With {
        .Top = 50,
        .Left = 130,
        .Width = 300
    }
        panelEmail.Controls.Add(txtEmail)

        Try
            ThemeManager.ApplyGodTextBox(txtEmail)
        Catch
        End Try

        lblMotDePasse = New Label With {
        .Text = "Mot de passe :",
        .Top = 90,
        .Left = 20,
        .Width = 100
    }
        panelEmail.Controls.Add(lblMotDePasse)

        txtMotDePasse = New TextBox With {
        .Top = 90,
        .Left = 130,
        .Width = 300,
        .PasswordChar = "*"c
    }
        panelEmail.Controls.Add(txtMotDePasse)

        Try
            ThemeManager.ApplyGodTextBox(txtMotDePasse)
        Catch
        End Try

        btnEnregistrer = New Button With {
        .Text = "Enregistrer",
        .Width = 120,
        .Height = 35,
        .Top = 130,
        .Left = 190,
        .BackColor = Color.FromArgb(0, 122, 204),
        .ForeColor = Color.White,
        .Font = New Font("Segoe UI", 14, FontStyle.Bold)
    }
        panelEmail.Controls.Add(btnEnregistrer)
        AddHandler btnEnregistrer.Click, AddressOf btnEnregistrer_Click

        ' ====================== PANEL RAMADAN ======================
        panelRamadan = New Panel With {
        .Width = 500,
        .Height = 120,
        .BackColor = Color.Gray,
        .BorderStyle = BorderStyle.FixedSingle
    }
        panelMain.Controls.Add(panelRamadan)
        AddHandler panelRamadan.Paint, AddressOf Panel_Paint3D

        panelRamadan.Top = panelEmail.Bottom + 20
        panelRamadan.Left = centerX - panelRamadan.Width \ 2

        lblTitreRamadan = New Label With {
        .Text = "Mode Ramadan",
        .Font = New Font("Segoe UI", 14, FontStyle.Bold),
        .ForeColor = Color.WhiteSmoke,
        .AutoSize = True,
        .Top = 10,
        .Left = 20
    }
        panelRamadan.Controls.Add(lblTitreRamadan)

        btnModeRamadan = New Button With {
        .Width = 300,
        .Height = 50,
        .Top = 50,
        .Left = 100,
        .Font = New Font("Segoe UI", 14, FontStyle.Bold)
    }
        panelRamadan.Controls.Add(btnModeRamadan)
        AddHandler btnModeRamadan.Click, AddressOf btnModeRamadan_Click

        ' ====================== FLOW CONTAINER ======================
        Dim flowContainer As New FlowLayoutPanel With {
        .Width = 2000,
        .Height = 500,
        .Top = panelRamadan.Bottom + 20,
        .Left = centerX - 500,
        .BackColor = Color.Transparent,
        .FlowDirection = FlowDirection.LeftToRight,
        .WrapContents = False
    }
        panelMain.Controls.Add(flowContainer)

        ' ====================== PANEL TRAVAIL + JOURS FÉRIÉS ======================
        panelTravailEtFeries = New Panel With {
        .Width = 2000,
        .Height = 450,
        .BackColor = Color.Transparent,
        .Margin = New Padding(240, 0, 0, 0)
    }
        flowContainer.Controls.Add(panelTravailEtFeries)

        ' ====================== PANEL HORAIRES ======================
        panelHoraire = New Panel With {
        .Width = 490,
        .Height = 450,
        .BackColor = Color.Gray,
        .BorderStyle = BorderStyle.FixedSingle,
        .Top = 0,
        .Left = 0
    }
        panelTravailEtFeries.Controls.Add(panelHoraire)
        AddHandler panelHoraire.Paint, AddressOf Panel_Paint3D

        lblTitreHoraire = New Label With {
        .Text = "Horaires de travail",
        .Font = New Font("Segoe UI", 14, FontStyle.Bold),
        .ForeColor = Color.WhiteSmoke,
        .AutoSize = True,
        .Top = 10,
        .Left = 20
    }
        panelHoraire.Controls.Add(lblTitreHoraire)

        dgvHoraire = New DataGridView With {
    .Width = panelHoraire.Width - 40,
    .Height = 300,
    .Top = 50,
    .Left = 20,
    .BackgroundColor = Color.FromArgb(30, 30, 30),
    .BorderStyle = BorderStyle.None,
    .AllowUserToAddRows = False,
    .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
    .EnableHeadersVisualStyles = False,
    .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
}

        ' ===== HEADER STYLE =====
        dgvHoraire.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45)
        dgvHoraire.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvHoraire.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvHoraire.ColumnHeadersHeight = 35

        ' ===== ROW STYLE =====
        dgvHoraire.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30)
        dgvHoraire.DefaultCellStyle.ForeColor = Color.WhiteSmoke
        dgvHoraire.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215) ' bleu moderne
        dgvHoraire.DefaultCellStyle.SelectionForeColor = Color.White

        ' ===== ALTERNATING ROWS =====
        dgvHoraire.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40)

        ' ===== GRID STYLE =====
        dgvHoraire.GridColor = Color.FromArgb(50, 50, 50)

        ' ===== ROW HEADER (optionnel) =====
        dgvHoraire.RowHeadersVisible = False

        panelHoraire.Controls.Add(dgvHoraire)

        AddHandler dgvHoraire.EditingControlShowing, AddressOf dgvHoraire_EditingControlShowing
        AddHandler dgvHoraire.CellFormatting, AddressOf dgvHoraire_CellFormatting

        btnEnregistrerHoraire = New Button With {
        .Text = "Enregistrer Horaires",
        .Width = 200,
        .Height = 35,
        .Top = 380,
        .Left = 145,
        .BackColor = Color.FromArgb(0, 122, 204),
        .ForeColor = Color.White,
        .Font = New Font("Segoe UI", 14, FontStyle.Bold)
    }
        panelHoraire.Controls.Add(btnEnregistrerHoraire)
        AddHandler btnEnregistrerHoraire.Click, AddressOf btnEnregistrerHoraire_Click

        ' ====================== PANEL JOURS FÉRIÉS ======================
        panelJoursFeries = New Panel With {
        .Width = 900,
        .Height = 450,
        .BackColor = Color.Gray,
        .BorderStyle = BorderStyle.FixedSingle,
        .Top = 0,
        .Left = 510
    }
        panelTravailEtFeries.Controls.Add(panelJoursFeries)
        AddHandler panelJoursFeries.Paint, AddressOf Panel_Paint3D

        lblTitreJoursFeries = New Label With {
        .Text = "Jours fériés",
        .Font = New Font("Segoe UI", 14, FontStyle.Bold),
        .ForeColor = Color.WhiteSmoke,
        .AutoSize = True,
        .Top = 10,
        .Left = 20
    }
        panelJoursFeries.Controls.Add(lblTitreJoursFeries)

        dgvJoursFeriesFixes = New DataGridView With {
    .Width = (panelJoursFeries.Width - 60) \ 2,
    .Height = 300,
    .Top = 50,
    .Left = 20,
    .BackgroundColor = Color.FromArgb(30, 30, 30),
    .BorderStyle = BorderStyle.None,
    .AllowUserToAddRows = True,
    .ReadOnly = False,
    .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
    .EnableHeadersVisualStyles = False,
    .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
}

        ' ===== HEADER STYLE =====
        dgvJoursFeriesFixes.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45)
        dgvJoursFeriesFixes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvJoursFeriesFixes.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvJoursFeriesFixes.ColumnHeadersHeight = 35

        ' ===== ROW STYLE =====
        dgvJoursFeriesFixes.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30)
        dgvJoursFeriesFixes.DefaultCellStyle.ForeColor = Color.WhiteSmoke
        dgvJoursFeriesFixes.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215)
        dgvJoursFeriesFixes.DefaultCellStyle.SelectionForeColor = Color.White

        ' ===== ALTERNATING ROWS =====
        dgvJoursFeriesFixes.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40)

        ' ===== GRID STYLE =====
        dgvJoursFeriesFixes.GridColor = Color.FromArgb(50, 50, 50)

        ' ===== ROW HEADER =====
        dgvJoursFeriesFixes.RowHeadersVisible = False

        panelJoursFeries.Controls.Add(dgvJoursFeriesFixes)

        dgvJoursFeriesReligieux = New DataGridView With {
    .Width = (panelJoursFeries.Width - 60) \ 2,
    .Height = 300,
    .Top = 50,
    .Left = dgvJoursFeriesFixes.Right + 20,
    .BackgroundColor = Color.FromArgb(30, 30, 30),
    .BorderStyle = BorderStyle.None,
    .AllowUserToAddRows = True,
    .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
    .EnableHeadersVisualStyles = False,
    .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
}

        ' ===== HEADER STYLE =====
        dgvJoursFeriesReligieux.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45)
        dgvJoursFeriesReligieux.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvJoursFeriesReligieux.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvJoursFeriesReligieux.ColumnHeadersHeight = 35

        ' ===== ROW STYLE =====
        dgvJoursFeriesReligieux.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30)
        dgvJoursFeriesReligieux.DefaultCellStyle.ForeColor = Color.WhiteSmoke
        dgvJoursFeriesReligieux.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215)
        dgvJoursFeriesReligieux.DefaultCellStyle.SelectionForeColor = Color.White

        ' ===== ALTERNATING ROWS =====
        dgvJoursFeriesReligieux.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40)

        ' ===== GRID STYLE =====
        dgvJoursFeriesReligieux.GridColor = Color.FromArgb(50, 50, 50)

        ' ===== ROW HEADER =====
        dgvJoursFeriesReligieux.RowHeadersVisible = False

        panelJoursFeries.Controls.Add(dgvJoursFeriesReligieux)

        btnEnregistrerJoursFeries = New Button With {
        .Text = "Enregistrer Jours Fériés ",
        .Width = 350,
        .Height = 35,
        .Top = 360,
        .BackColor = Color.FromArgb(0, 122, 204),
        .ForeColor = Color.White,
        .Font = New Font("Segoe UI", 14, FontStyle.Bold)
    }
        btnEnregistrerJoursFeries.Left = (panelJoursFeries.Width - btnEnregistrerJoursFeries.Width) \ 2
        panelJoursFeries.Controls.Add(btnEnregistrerJoursFeries)
        AddHandler btnEnregistrerJoursFeries.Click, AddressOf btnEnregistrerJoursFeries_Click

        ' ====================== FORM ======================
        Me.Width = 1100
        Me.Height = 900
        Me.StartPosition = FormStartPosition.CenterParent

    End Sub

    ' =================== CENTRAGE DES PANELS ===================
    Private Sub CenterPanels()
        Dim centerX As Integer = Me.ClientSize.Width \ 2
        panelEmail.Left = centerX - panelEmail.Width \ 2
        panelRamadan.Left = centerX - panelRamadan.Width \ 2
        panelTravailEtFeries.Left = centerX - panelTravailEtFeries.Width \ 2
    End Sub

    Private Sub FrmParametreApplication_Resize(sender As Object, e As EventArgs)
        CenterPanels()
    End Sub

    ' =================== PEINTURE 3D ===================
    Private Sub Panel_Paint3D(sender As Object, e As PaintEventArgs)
        Dim p As Panel = CType(sender, Panel)
        Dim g As Graphics = e.Graphics
        Dim rectShadow As New Rectangle(5, 5, p.Width - 1, p.Height - 1)
        g.FillRectangle(New SolidBrush(Color.FromArgb(50, Color.Black)), rectShadow)
        g.DrawRectangle(New Pen(Color.Gray, 1), 0, 0, p.Width - 1, p.Height - 1)
    End Sub

    ' =================== CHARGER PARAMÈTRES ===================
    Private Sub ChargerParametres()
        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql As String = "SELECT Email, CodeApplication FROM ParametreDeLApplication LIMIT 1"
            Using cmd As New NpgsqlCommand(sql, conn)
                Using dr = cmd.ExecuteReader()
                    If dr.Read() Then
                        txtEmail.Text = dr("Email").ToString()
                        txtMotDePasse.Text = dr("CodeApplication").ToString()
                    End If
                End Using
            End Using

            Dim sqlRamadan As String = "SELECT ramadan_actif FROM parametre_global LIMIT 1"
            Using cmdRam As New NpgsqlCommand(sqlRamadan, conn)
                Dim result = cmdRam.ExecuteScalar()
                If result IsNot Nothing Then
                    modeRamadanActif = Convert.ToBoolean(result)
                Else
                    Dim insertSql As String = "INSERT INTO parametre_global (ramadan_actif) VALUES (FALSE)"
                    Using cmdInsert As New NpgsqlCommand(insertSql, conn)
                        cmdInsert.ExecuteNonQuery()
                    End Using
                    modeRamadanActif = False
                End If
            End Using
        End Using

        MettreAJourBoutonRamadan()
    End Sub

    ' =================== CHARGER HORAIRES ===================
    Private Sub ChargerHoraire()
        horaires = New BindingList(Of HoraireTravail)()
        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()
            Dim sql = "SELECT id, jour, mode, heure_entree, heure_sortie FROM parametrehorairetravail ORDER BY id"
            Using cmd As New NpgsqlCommand(sql, conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim he As TimeSpan = TimeSpan.Zero
                        Dim hs As TimeSpan = TimeSpan.Zero

                        ' --- Conversion heure_entree ---
                        Dim objHe = rd("heure_entree")
                        If objHe IsNot Nothing AndAlso Not Convert.IsDBNull(objHe) Then
                            If TypeOf objHe Is TimeSpan Then
                                he = CType(objHe, TimeSpan)
                            ElseIf TypeOf objHe Is TimeOnly Then
                                he = CType(objHe, TimeOnly).ToTimeSpan()
                            Else
                                he = TimeSpan.Parse(objHe.ToString())
                            End If
                        End If

                        ' --- Conversion heure_sortie ---
                        Dim objHs = rd("heure_sortie")
                        If objHs IsNot Nothing AndAlso Not Convert.IsDBNull(objHs) Then
                            If TypeOf objHs Is TimeSpan Then
                                hs = CType(objHs, TimeSpan)
                            ElseIf TypeOf objHs Is TimeOnly Then
                                hs = CType(objHs, TimeOnly).ToTimeSpan()
                            Else
                                hs = TimeSpan.Parse(objHs.ToString())
                            End If
                        End If

                        horaires.Add(New HoraireTravail With {
                                 .Id = Convert.ToInt32(rd("id")),
                                 .Jour = rd("jour").ToString(),
                                 .Mode = rd("mode").ToString(),
                                 .HeureEntree = he,
                                 .HeureSortie = hs
                    })
                    End While
                End Using
            End Using
        End Using

        dgvHoraire.DataSource = horaires

        ' Formatage DataGridView
        dgvHoraire.Columns("HeureEntree").DefaultCellStyle.Format = "hh\:mm"
        dgvHoraire.Columns("HeureSortie").DefaultCellStyle.Format = "hh\:mm"
    End Sub

    ' =================== CHARGER JOURS FÉRIÉS ===================
    Private Sub ChargerJoursFeries()
        ' Initialisation des listes
        joursFeriesReligieux = New BindingList(Of JourFerie)()
        joursFeriesFixes = New BindingList(Of JourFerie)()

        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()

            ' ================== JOURS FIXES ==================
            Dim sqlFixes = "SELECT id, date_ferie, description FROM public.jours_feries WHERE est_religieux=FALSE ORDER BY date_ferie"
            Using cmd As New NpgsqlCommand(sqlFixes, conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim dateF As Date
                        If TypeOf rd("date_ferie") Is DateOnly Then
                            dateF = CType(rd("date_ferie"), DateOnly).ToDateTime(TimeOnly.MinValue)
                        Else
                            dateF = Convert.ToDateTime(rd("date_ferie"))
                        End If

                        joursFeriesFixes.Add(New JourFerie With {
                        .Id = Convert.ToInt32(rd("id")),
                        .DateFerie = dateF,
                        .Description = rd("description").ToString()
                    })
                    End While
                End Using
            End Using
            dgvJoursFeriesFixes.DataSource = joursFeriesFixes
            dgvJoursFeriesFixes.Columns("Id").Visible = False

            ' ================== JOURS RELIGIEUX ==================
            Dim sqlReligieux = "SELECT id, date_ferie, description FROM public.jours_feries WHERE est_religieux=TRUE ORDER BY date_ferie"
            Using cmd As New NpgsqlCommand(sqlReligieux, conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim dateF As Date
                        If TypeOf rd("date_ferie") Is DateOnly Then
                            dateF = CType(rd("date_ferie"), DateOnly).ToDateTime(TimeOnly.MinValue)
                        Else
                            dateF = Convert.ToDateTime(rd("date_ferie"))
                        End If

                        joursFeriesReligieux.Add(New JourFerie With {
                        .Id = Convert.ToInt32(rd("id")),
                        .DateFerie = dateF,
                        .Description = rd("description").ToString()
                    })
                    End While
                End Using
            End Using
            dgvJoursFeriesReligieux.DataSource = joursFeriesReligieux
            dgvJoursFeriesReligieux.Columns("Id").Visible = False
        End Using
    End Sub

    ' =================== FORMATTAGE HEURE ===================
    Private Sub dgvHoraire_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If dgvHoraire.Columns(e.ColumnIndex).Name = "HeureEntree" OrElse dgvHoraire.Columns(e.ColumnIndex).Name = "HeureSortie" Then
            If e.Value IsNot Nothing AndAlso TypeOf e.Value Is TimeSpan Then
                Dim ts As TimeSpan = CType(e.Value, TimeSpan)
                e.Value = ts.ToString("hh\:mm")
                e.FormattingApplied = True
            End If
        End If
    End Sub

    Private Sub dgvHoraire_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs)
        If dgvHoraire.CurrentCell.OwningColumn.Name = "HeureEntree" OrElse dgvHoraire.CurrentCell.OwningColumn.Name = "HeureSortie" Then
            Dim tb As TextBox = TryCast(e.Control, TextBox)
            If tb IsNot Nothing Then
                RemoveHandler tb.KeyPress, AddressOf TimeTextBox_KeyPress
                AddHandler tb.KeyPress, AddressOf TimeTextBox_KeyPress
            End If
        End If
    End Sub

    Private Sub TimeTextBox_KeyPress(sender As Object, e As KeyPressEventArgs)
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ":"c AndAlso e.KeyChar <> ChrW(Keys.Back) Then
            e.Handled = True
        End If
    End Sub

    ' =================== ENREGISTRER EMAIL ===================
    Private Sub btnEnregistrer_Click(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(txtEmail.Text) OrElse String.IsNullOrWhiteSpace(txtMotDePasse.Text) Then
            MessageBox.Show("Veuillez remplir tous les champs", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql As String = "UPDATE ParametreDeLApplication SET Email=@Email, CodeApplication=@Code WHERE Id=1"
            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text)
                cmd.Parameters.AddWithValue("@Code", txtMotDePasse.Text)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Paramètres enregistrés avec succès ✔", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' =================== MODE RAMADAN ===================
    Private Sub btnModeRamadan_Click(sender As Object, e As EventArgs)

        modeRamadanActif = Not modeRamadanActif

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String = "UPDATE parametre_global 
                                 SET ramadan_actif=@etat,
                                 date_modification=NOW()"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@etat", modeRamadanActif)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MettreAJourBoutonRamadan()

        MessageBox.Show("Mode Ramadan mis à jour ✔",
                        "Succès",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)

    End Sub

    Private Sub MettreAJourBoutonRamadan()

        If modeRamadanActif Then

            btnModeRamadan.Text = "🌙 MODE RAMADAN ACTIVÉ"
            btnModeRamadan.BackColor = Color.SeaGreen
            btnModeRamadan.ForeColor = Color.White

        Else

            btnModeRamadan.Text = "☀ MODE RAMADAN DÉSACTIVÉ"
            btnModeRamadan.BackColor = Color.DarkRed
            btnModeRamadan.ForeColor = Color.White

        End If

    End Sub


    ' =================== ENREGISTRER HORAIRES ===================
    Private Sub btnEnregistrerHoraire_Click(sender As Object, e As EventArgs)

        Using conn As NpgsqlConnection = DbConnection.GetConnection()

            conn.Open()

            For Each h As HoraireTravail In horaires

                If h.HeureEntree < TimeSpan.Zero OrElse h.HeureEntree >= TimeSpan.FromHours(24) Then
                    MessageBox.Show($"Erreur : Heure d'entrée incorrecte pour {h.Jour}. Utilisez le format HH:mm.",
                                    "Erreur",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error)
                    Return
                End If

                If h.HeureSortie < TimeSpan.Zero OrElse h.HeureSortie >= TimeSpan.FromHours(24) Then
                    MessageBox.Show($"Erreur : Heure de sortie incorrecte pour {h.Jour}. Utilisez le format HH:mm.",
                                    "Erreur",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error)
                    Return
                End If

                Dim sql = "UPDATE parametrehorairetravail
                           SET heure_entree=@he,
                               heure_sortie=@hs,
                               mode=@mode
                           WHERE id=@id"

                Using cmd As New NpgsqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@he", TimeOnly.FromTimeSpan(h.HeureEntree))
                    cmd.Parameters.AddWithValue("@hs", TimeOnly.FromTimeSpan(h.HeureSortie))
                    cmd.Parameters.AddWithValue("@mode", If(String.IsNullOrWhiteSpace(h.Mode), "Normal", h.Mode))
                    cmd.Parameters.AddWithValue("@id", h.Id)

                    cmd.ExecuteNonQuery()

                End Using

            Next

        End Using

        MessageBox.Show("Horaires mis à jour ✔",
                        "Succès",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)

    End Sub


    ' =================== ENREGISTRER JOURS FÉRIÉS ===================
    Private Sub btnEnregistrerJoursFeries_Click(sender As Object, e As EventArgs)

        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()

            ' ================== ENREGISTRER JOURS FÉRIÉS FIXES ==================
            For Each jf As JourFerie In joursFeriesFixes
                If jf.DateFerie = Nothing OrElse String.IsNullOrWhiteSpace(jf.Description) Then
                    MessageBox.Show("Toutes les lignes des jours fixes doivent avoir une date et une description.",
                                "Erreur",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)
                    Return
                End If

                Dim sqlFix As String = "UPDATE public.jours_feries
                                    SET date_ferie=@dateF,
                                        description=@desc
                                    WHERE id=@id
                                      AND est_religieux=FALSE"

                Using cmd As New NpgsqlCommand(sqlFix, conn)
                    cmd.Parameters.AddWithValue("@dateF", jf.DateFerie)
                    cmd.Parameters.AddWithValue("@desc", jf.Description)
                    cmd.Parameters.AddWithValue("@id", jf.Id)
                    cmd.ExecuteNonQuery()
                End Using
            Next

            ' ================== ENREGISTRER JOURS FÉRIÉS RELIGIEUX ==================
            For Each jf As JourFerie In joursFeriesReligieux
                If jf.DateFerie = Nothing OrElse String.IsNullOrWhiteSpace(jf.Description) Then
                    MessageBox.Show("Toutes les lignes des jours religieux doivent avoir une date et une description.",
                                "Erreur",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)
                    Return
                End If

                Dim sqlRel As String = "UPDATE public.jours_feries
                                    SET date_ferie=@dateF,
                                        description=@desc
                                    WHERE id=@id
                                      AND est_religieux=TRUE"

                Using cmd As New NpgsqlCommand(sqlRel, conn)
                    cmd.Parameters.AddWithValue("@dateF", jf.DateFerie)
                    cmd.Parameters.AddWithValue("@desc", jf.Description)
                    cmd.Parameters.AddWithValue("@id", jf.Id)
                    cmd.ExecuteNonQuery()
                End Using
            Next

        End Using

        MessageBox.Show("Tous les jours fériés mis à jour ✔",
                    "Succès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)

    End Sub



End Class
