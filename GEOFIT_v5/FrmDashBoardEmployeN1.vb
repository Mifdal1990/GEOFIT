Imports System.Drawing
Imports System.Windows.Forms
Imports Npgsql
Imports System.Data

Public Class FrmDashBoardEmployeN1
    Inherits BaseFormModern

    Private idOperateur As Integer

    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button



    ' === Panels principaux accessibles par toute la classe ===
    Private panelKPI As Panel
    Private panelDGV As Panel
    Private panelFiltres As Panel

    ' ==== Labels existants ====
    Private lblProjetsActifs As Label
    Private lblProjetsRetard As Label
    Private lblEquipe As Label
    Private lblHeuresTotales As Label
    Private lblHeuresAujourdhui As Label
    Private lblHeuresNonValidees As Label
    Private lblMoyenneHeures As Label
    Private lblTotalHeures As Label
    ' ==== Nouveaux KPI ====
    Private lblTauxValidation As Label
    Private lblProjetsLivresParSousLot As Label
    Private lblHeuresParProjetActivite As Label
    Private lblHeuresParOperateurProjet As Label
    Private lblGrandTableau As Label
    Private lblDGVHeader As Label
    Private dgvGrandTableau As DataGridView

    ' Filtres
    Private dtpDebut As DateTimePicker
    Private dtpFin As DateTimePicker
    Private cmbOperateur As ComboBox
    Private cmbProjet As ComboBox
    Private cmbLot As ComboBox
    Private cmbSousLot As ComboBox
    Private cmbActivite As ComboBox
    Private btnFiltrer As Button
    Private btnActualiser As Button
    Private btnExporter As Button
    Private isLoading As Boolean = False

    Private lblDebut As Label
    Private lblFin As Label
    Private lblOperateur As Label
    Private lblProjet As Label
    Private lblLot As Label
    Private lblSousLot As Label
    Private lblActivite As Label
    Private lblCongeEnAttente As Label

    ' ================= CONSTRUCTEUR =================
    Public Sub New(idOperateur As Integer)
        MyBase.New()
        Me.idOperateur = idOperateur

        InitializeUI()

        SetHeader("Tableau de bord N+",
                  DBHelper.GetNomCompletOperateur(idOperateur))

        ThemeManager.ApplyFormTheme(Me)

        ' === EVENTS CLICK ===
        AddHandler lblProjetsActifs.Click, AddressOf AfficherProjetsActifs
        AddHandler lblProjetsRetard.Click, AddressOf AfficherProjetsRetard
        AddHandler lblEquipe.Click, AddressOf AfficherEquipe
        AddHandler lblHeuresTotales.Click, AddressOf AfficherHeuresTotales
        AddHandler lblHeuresAujourdhui.Click, AddressOf AfficherHeuresAujourdhui
        AddHandler lblHeuresNonValidees.Click, AddressOf AfficherHeuresNonValidees
        AddHandler lblMoyenneHeures.Click, AddressOf AfficherMoyenneHeures
        AddHandler lblHeuresParProjetActivite.Click, AddressOf AfficherHeuresParProjetActivite
        AddHandler lblHeuresParOperateurProjet.Click, AddressOf AfficherHeuresParOperateurProjet
        AddHandler lblGrandTableau.Click, AddressOf AfficherGrandTableau
        AddHandler lblTauxValidation.Click, AddressOf AfficherTauxValidation
        AddHandler lblCongeEnAttente.Click, AddressOf AfficherCongeEnAttente

        ' === Après avoir créé les ComboBox dans InitializeUI ===
        AddHandler cmbProjet.SelectedIndexChanged, AddressOf cmbProjet_SelectedIndexChanged
        AddHandler cmbLot.SelectedIndexChanged, AddressOf cmbLot_SelectedIndexChanged
        AddHandler cmbSousLot.SelectedIndexChanged, AddressOf cmbSousLot_SelectedIndexChanged
        AddHandler btnFiltrer.Click, AddressOf btnFiltrer_Click
        AddHandler btnActualiser.Click, AddressOf btnActualiser_Click

        AddHandler btnExporter.Click, AddressOf btnExporterCSV_Click

        ChargerDashboard()
        RemplirFiltres()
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
    "GUIDE D’UTILISATION – TABLEAU DE BORD RESPONSABLE N+" & vbCrLf & vbCrLf &
    "1. À l’ouverture, le tableau de bord affiche les indicateurs clés (KPI)." & vbCrLf &
    "2. Les cartes à gauche représentent les indicateurs suivants :" & vbCrLf &
    "   - Projets actifs" & vbCrLf &
    "   - Projets en retard" & vbCrLf &
    "   - Projets livrés par sous-lot" & vbCrLf &
    "   - Effectif équipe" & vbCrLf &
    "   - Heures totales" & vbCrLf &
    "   - Heures aujourd’hui" & vbCrLf &
    "   - Heures non validées" & vbCrLf &
    "   - Moyenne heures / jour" & vbCrLf &
    "   - Congés en attente" & vbCrLf &
    "   - Taux de validation" & vbCrLf &
    "3. Cliquez sur une carte pour afficher le détail dans le tableau à droite." & vbCrLf &
    "4. Le tableau principal affiche les données détaillées selon le KPI sélectionné." & vbCrLf &
    "5. Utilisez les filtres en haut pour affiner les résultats :" & vbCrLf &
    "   - Date début / Date fin" & vbCrLf &
    "   - Opérateur" & vbCrLf &
    "   - Projet / Lot / Sous-lot / Activité" & vbCrLf &
    "6. Cliquez sur 'Filtrer' pour appliquer les critères." & vbCrLf &
    "7. Cliquez sur 'Actualiser' pour réinitialiser les filtres." & vbCrLf &
    "8. Le total des heures s’affiche automatiquement en haut du tableau." & vbCrLf &
    "9. Cliquez sur 'Exporter CSV' pour exporter les données affichées." & vbCrLf &
    "⚠️ Sélectionnez un KPI avant d’appliquer les filtres pour un résultat pertinent."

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
    Private Sub InitializeUI()
        Me.Size = New Size(1800, 1010)
        Me.Text = "Dashboard Responsable N+"

        ' === Hauteur du header global ===
        Dim headerHeight As Integer = 93

        ' === Panel KPI gauche ===
        panelKPI = New Panel With {
        .Location = New Point(0, headerHeight),
        .Size = New Size(450, Me.ClientSize.Height - headerHeight),
        .AutoScroll = True,
        .BackColor = Color.FromArgb(30, 30, 30)
    }
        Me.Controls.Add(panelKPI)

        ' === Panel DGV droit ===
        panelDGV = New Panel With {
        .Location = New Point(450, headerHeight),
        .Size = New Size(Me.ClientSize.Width - 600, Me.ClientSize.Height - headerHeight),
        .BackColor = Color.FromArgb(20, 20, 20)
    }
        Me.Controls.Add(panelDGV)

        ' === Header DGV ===
        Dim panelDGVHeader As New Panel With {
        .Dock = DockStyle.Top,
        .Height = 40,
        .BackColor = Color.MediumPurple
    }

        lblDGVHeader = New Label With {
        .Text = "📊 Grand Tableau Global",
        .ForeColor = Color.White,
        .Font = New Font("Segoe UI", 14, FontStyle.Bold),
        .Dock = DockStyle.Fill,
        .TextAlign = ContentAlignment.MiddleLeft,
        .Padding = New Padding(10, 0, 0, 0)
    }
        panelDGVHeader.Controls.Add(lblDGVHeader)
        panelDGV.Controls.Add(panelDGVHeader)

        ' === DataGridView ===
        dgvGrandTableau = New DataGridView With {
        .Dock = DockStyle.Fill,
        .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        .ReadOnly = True,
        .AllowUserToAddRows = False,
        .BackgroundColor = Color.FromArgb(30, 30, 30),
        .EnableHeadersVisualStyles = False,
        .ColumnHeadersDefaultCellStyle = New DataGridViewCellStyle With {
            .BackColor = Color.MediumPurple,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 9, FontStyle.Bold)
        },
        .DefaultCellStyle = New DataGridViewCellStyle With {
            .BackColor = Color.FromArgb(30, 30, 30),
            .ForeColor = Color.White,
            .SelectionBackColor = Color.DarkSlateBlue,
            .SelectionForeColor = Color.White
        }
    }

        ' === Panel Filtres ===
        panelFiltres = New Panel With {
        .Dock = DockStyle.Top,
        .Height = 82,
        .BackColor = Color.FromArgb(40, 40, 40)
    }
        panelDGV.Controls.Add(panelFiltres)
        ' === Zone total heures ===
        lblTotalHeures = New Label With {
    .Text = "Total heures : 0 h",
    .ForeColor = Color.Red,
    .Font = New Font("Segoe UI", 14, FontStyle.Bold),
    .Dock = DockStyle.Top,
    .Height = 30,
    .Width = 600,
    .TextAlign = ContentAlignment.MiddleRight,
    .Padding = New Padding(0, 0, 100, 0),
    .BackColor = Color.FromArgb(35, 35, 35)
}

        panelDGV.Controls.Add(lblTotalHeures)
        lblTotalHeures.BringToFront()
        panelFiltres.BringToFront()
        ' === Création des filtres ===
        dtpDebut = New DateTimePicker With {.Format = DateTimePickerFormat.Short, .Location = New Point(10, 15), .Width = 100}
        dtpFin = New DateTimePicker With {.Format = DateTimePickerFormat.Short, .Location = New Point(120, 15), .Width = 100}
        cmbOperateur = New ComboBox With {.Location = New Point(230, 15), .Width = 150, .DropDownStyle = ComboBoxStyle.DropDownList}
        cmbProjet = New ComboBox With {.Location = New Point(390, 15), .Width = 150, .DropDownStyle = ComboBoxStyle.DropDownList}
        cmbLot = New ComboBox With {.Location = New Point(550, 15), .Width = 150, .DropDownStyle = ComboBoxStyle.DropDownList}
        cmbSousLot = New ComboBox With {.Location = New Point(710, 15), .Width = 150, .DropDownStyle = ComboBoxStyle.DropDownList}
        cmbActivite = New ComboBox With {.Location = New Point(870, 15), .Width = 150, .DropDownStyle = ComboBoxStyle.DropDownList}

        btnFiltrer = New Button With {
        .Text = "Filtrer",
        .Location = New Point(1030, 15),
        .Width = 80,
        .Height = 30,
        .BackColor = Color.MediumPurple,
        .ForeColor = Color.White,
        .FlatStyle = FlatStyle.Flat
    }

        btnActualiser = New Button With {
        .Text = "Actualiser",
        .Location = New Point(1115, 15),
        .Width = 88,
        .Height = 30,
        .BackColor = Color.Gray,
        .ForeColor = Color.White,
        .FlatStyle = FlatStyle.Flat
    }
        btnExporter = New Button With {
    .Text = "Exporter CSV",
    .Location = New Point(1030, 50),
    .Width = 180,
    .Height = 30,
    .BackColor = Color.ForestGreen,
    .ForeColor = Color.White,
    .FlatStyle = FlatStyle.Flat
    }
        ' ===== LABELS FILTRES =====
        lblDebut = New Label With {
    .Text = "Date début",
    .ForeColor = Color.White,
    .Font = New Font("Segoe UI", 9, FontStyle.Bold),
    .Location = New Point(10, 0),
    .AutoSize = True
}

        lblFin = New Label With {
    .Text = "Date fin",
    .ForeColor = Color.White,
    .Font = New Font("Segoe UI", 9, FontStyle.Bold),
    .Location = New Point(120, 0),
    .AutoSize = True
}

        lblOperateur = New Label With {
    .Text = "Opérateur",
    .ForeColor = Color.White,
    .Font = New Font("Segoe UI", 9, FontStyle.Bold),
    .Location = New Point(230, 0),
    .AutoSize = True
}

        lblProjet = New Label With {
    .Text = "Projet",
    .ForeColor = Color.White,
    .Font = New Font("Segoe UI", 9, FontStyle.Bold),
    .Location = New Point(390, 0),
    .AutoSize = True
}

        lblLot = New Label With {
    .Text = "Lot",
    .ForeColor = Color.White,
    .Font = New Font("Segoe UI", 9, FontStyle.Bold),
    .Location = New Point(550, 0),
    .AutoSize = True
}

        lblSousLot = New Label With {
    .Text = "Sous-lot",
    .ForeColor = Color.White,
    .Font = New Font("Segoe UI", 9, FontStyle.Bold),
    .Location = New Point(710, 0),
    .AutoSize = True
}

        lblActivite = New Label With {
    .Text = "Activité",
    .ForeColor = Color.White,
    .Font = New Font("Segoe UI", 9, FontStyle.Bold),
    .Location = New Point(870, 0),
    .AutoSize = True
}
        ' === Ajouter tous les filtres au panelFiltres ===
        panelFiltres.Controls.AddRange({
    lblDebut, lblFin, lblOperateur, lblProjet, lblLot, lblSousLot, lblActivite,
    dtpDebut, dtpFin, cmbOperateur, cmbProjet, cmbLot, cmbSousLot, cmbActivite,
    btnFiltrer, btnActualiser, btnExporter
})


        ' === Ajouter DataGridView au panel DGV ===
        panelDGV.Controls.Add(dgvGrandTableau)
        dgvGrandTableau.BringToFront()

        ' === Handler pour Actualiser ===
        AddHandler btnActualiser.Click, AddressOf btnActualiser_Click
        AddHandler panelDGV.Resize, Sub(s, e)
                                        dgvGrandTableau.Size = New Size(panelDGV.Width, panelDGV.Height - panelDGVHeader.Height)
                                    End Sub

        ' === Création des cartes KPI ===
        Dim topPosition As Integer = 10
        Dim kpiSpacing As Integer = 65

        lblProjetsActifs = CreateCard("📂 Projets actifs", topPosition, panelKPI, Color.DodgerBlue)
        topPosition += kpiSpacing
        lblProjetsRetard = CreateCard("⏰ Projets en retard", topPosition, panelKPI, Color.CornflowerBlue)
        topPosition += kpiSpacing
        lblProjetsLivresParSousLot = CreateCard("✅ Projets livrés / Sous-lot", topPosition, panelKPI, Color.MediumSeaGreen)
        topPosition += kpiSpacing
        lblEquipe = CreateCard("👥 Effectif équipe par projet", topPosition, panelKPI, Color.LightSkyBlue)
        topPosition += kpiSpacing
        lblHeuresNonValidees = CreateCard("❌ Heures non validées", topPosition, panelKPI, Color.OrangeRed)
        topPosition += kpiSpacing
        lblHeuresTotales = CreateCard("🕒 Heures totales", topPosition, panelKPI, Color.MediumTurquoise)
        topPosition += kpiSpacing
        lblHeuresAujourdhui = CreateCard("📅 Heures aujourd'hui", topPosition, panelKPI, Color.LightSeaGreen)
        topPosition += kpiSpacing
        lblCongeEnAttente = CreateCard("📝 Congés en attente", topPosition, panelKPI, Color.MediumVioletRed)
        topPosition += kpiSpacing
        lblMoyenneHeures = CreateCard("⚖️ Moyenne heures / jour", topPosition, panelKPI, Color.Gold)
        topPosition += kpiSpacing
        lblHeuresParProjetActivite = CreateCard("🗂 Heures par projet/lots/sous_lots/activités", topPosition, panelKPI, Color.Gold)
        topPosition += kpiSpacing
        lblHeuresParOperateurProjet = CreateCard("👤 Heures par opérateur-projet", topPosition, panelKPI, Color.Tomato)
        topPosition += kpiSpacing
        lblTauxValidation = CreateCard("✅ Taux de validation heures", topPosition, panelKPI, Color.MediumSeaGreen)
        topPosition += kpiSpacing
        lblGrandTableau = CreateCard("📊 Grand Tableau Global", topPosition, panelKPI, Color.MediumPurple)
    End Sub

    Private Sub InitializeComponent()
        panelFooter.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTime
        ' 
        lblTime.Text = "14:29:33"
        ' 
        ' FrmDashBoardEmployeN1
        ' 
        ClientSize = New Size(900, 600)
        Name = "FrmDashBoardEmployeN1"
        panelFooter.ResumeLayout(False)
        ResumeLayout(False)

    End Sub



    ' === Créer une carte KPI ===
    Private Function CreateCard(titre As String, top As Integer, parentPanel As Panel,
                            Optional color As Color = Nothing) As Label
        If color = Nothing Then color = Color.DodgerBlue

        Dim cardPanel As New Panel With {
        .Size = New Size(parentPanel.Width - 40, 50),
        .Location = New Point(20, top),
        .BackColor = Color.FromArgb(40, 40, 40),
        .BorderStyle = BorderStyle.FixedSingle,
        .Cursor = Cursors.Hand
    }

        Dim lblTitle As New Label With {
        .Text = titre,
        .Location = New Point(10, 15),
        .Font = New Font("Segoe UI", 11, FontStyle.Bold),
        .ForeColor = Color.White,
        .AutoSize = True
    }

        Dim lblValue As New Label With {
        .Text = "",
        .Location = New Point(cardPanel.Width - 80, 10),
        .Font = New Font("Segoe UI", 16, FontStyle.Bold),
        .ForeColor = color,
        .AutoSize = True
    }

        cardPanel.Controls.Add(lblTitle)
        cardPanel.Controls.Add(lblValue)
        parentPanel.Controls.Add(cardPanel)

        ' Gestionnaire Click sur toute la carte (panel)
        AddHandler cardPanel.Click, Sub(sender, e)
                                        lblDGVHeader.Text = titre ' <- met à jour le header
                                        Select Case titre
                                            Case "📂 Projets actifs"
                                                AfficherProjetsActifs(Nothing, Nothing)
                                            Case "⏰ Projets en retard"
                                                AfficherProjetsRetard(Nothing, Nothing)
                                            Case "✅ Projets livrés / Sous-lot"
                                                AfficherProjetsLivresParSousLot(Nothing, Nothing)
                                            Case "👥 Effectif équipe par projet"
                                                AfficherEquipe(Nothing, Nothing)
                                            Case "📝 Congés en attente"
                                                AfficherCongeEnAttente(Nothing, Nothing)
                                            Case "🕒 Heures totales"
                                                AfficherHeuresTotales(Nothing, Nothing)
                                            Case "📅 Heures aujourd'hui"
                                                AfficherHeuresAujourdhui(Nothing, Nothing)
                                            Case "❌ Heures non validées"
                                                AfficherHeuresNonValidees(Nothing, Nothing)
                                            Case "⚖️ Moyenne heures / jour"
                                                AfficherMoyenneHeures(Nothing, Nothing)
                                            Case "🗂 Heures par projet/lots/sous_lots/activités"
                                                AfficherHeuresParProjetActivite(Nothing, Nothing)
                                            Case "👤 Heures par opérateur-projet"
                                                AfficherHeuresParOperateurProjet(Nothing, Nothing)
                                            Case "✅ Taux de validation heures"
                                                AfficherTauxValidation(Nothing, Nothing)
                                            Case "📊 Grand Tableau Global"
                                                AfficherGrandTableau(Nothing, Nothing)
                                        End Select
                                    End Sub

        ' Gestionnaire Click sur le titre, pour déclencher la même action que le panel
        AddHandler lblTitle.Click, Sub(sender, e)
                                       lblDGVHeader.Text = titre ' <- met à jour le header
                                       Select Case titre
                                           Case "📂 Projets actifs"
                                               AfficherProjetsActifs(Nothing, Nothing)
                                           Case "⏰ Projets en retard"
                                               AfficherProjetsRetard(Nothing, Nothing)
                                           Case "✅ Projets livrés / Sous-lot"
                                               AfficherProjetsLivresParSousLot(Nothing, Nothing)
                                           Case "👥 Effectif équipe par projet"
                                               AfficherEquipe(Nothing, Nothing)
                                           Case "📝 Congés en attente"
                                               AfficherCongeEnAttente(Nothing, Nothing)
                                           Case "🕒 Heures totales"
                                               AfficherHeuresTotales(Nothing, Nothing)
                                           Case "📅 Heures aujourd'hui"
                                               AfficherHeuresAujourdhui(Nothing, Nothing)
                                           Case "❌ Heures non validées"
                                               AfficherHeuresNonValidees(Nothing, Nothing)
                                           Case "⚖️ Moyenne heures / jour"
                                               AfficherMoyenneHeures(Nothing, Nothing)
                                           Case "🗂 Heures par projet/lots/sous_lots/activités"
                                               AfficherHeuresParProjetActivite(Nothing, Nothing)
                                           Case "👤 Heures par opérateur-projet"
                                               AfficherHeuresParOperateurProjet(Nothing, Nothing)
                                           Case "✅ Taux de validation heures"
                                               AfficherTauxValidation(Nothing, Nothing)
                                           Case "📊 Grand Tableau Global"
                                               AfficherGrandTableau(Nothing, Nothing)
                                       End Select
                                   End Sub

        ' Gestionnaire Click sur la valeur, même chose que pour le titre et panel
        AddHandler lblValue.Click, Sub(sender, e)
                                       lblDGVHeader.Text = titre ' <- met à jour le header
                                       Select Case titre
                                           Case "📂 Projets actifs"
                                               AfficherProjetsActifs(Nothing, Nothing)
                                           Case "⏰ Projets en retard"
                                               AfficherProjetsRetard(Nothing, Nothing)
                                           Case "✅ Projets livrés / Sous-lot"
                                               AfficherProjetsLivresParSousLot(Nothing, Nothing)
                                           Case "👥 Effectif équipe par projet"
                                               AfficherEquipe(Nothing, Nothing)
                                           Case "📝 Congés en attente"
                                               AfficherCongeEnAttente(Nothing, Nothing)
                                           Case "🕒 Heures totales"
                                               AfficherHeuresTotales(Nothing, Nothing)
                                           Case "📅 Heures aujourd'hui"
                                               AfficherHeuresAujourdhui(Nothing, Nothing)
                                           Case "❌ Heures non validées"
                                               AfficherHeuresNonValidees(Nothing, Nothing)
                                           Case "⚖️ Moyenne heures / jour"
                                               AfficherMoyenneHeures(Nothing, Nothing)
                                           Case "🗂 Heures par projet/lots/sous_lots/activités"
                                               AfficherHeuresParProjetActivite(Nothing, Nothing)
                                           Case "👤 Heures par opérateur-projet"
                                               AfficherHeuresParOperateurProjet(Nothing, Nothing)
                                           Case "✅ Taux de validation heures"
                                               AfficherTauxValidation(Nothing, Nothing)
                                           Case "📊 Grand Tableau Global"
                                               AfficherGrandTableau(Nothing, Nothing)
                                       End Select
                                   End Sub

        Return lblValue
    End Function


    ' ==================== FILTRES ====================
    ' === Dictionnaires pour stocker les ID correspondants aux noms ===
    Private projetDict As New Dictionary(Of String, Integer)
    Private lotDict As New Dictionary(Of String, Integer)
    Private sousLotDict As New Dictionary(Of String, Integer)
    Private activiteDict As New Dictionary(Of String, Integer)
    Private operateurDict As New Dictionary(Of String, Integer)

    ' ================= FILTRES ====================
    Private Sub RemplirFiltres()

        isLoading = True

        Using conn = DbConnection.GetConnection()
            conn.Open()

            ' ===== OPERATEURS =====
            Dim dtOperateurs As New DataTable()
            Using cmd As New NpgsqlCommand("SELECT id_operateur, nom || ' ' || prenom AS nom_complet FROM operateur ORDER BY nom", conn)
                Using da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dtOperateurs)
                End Using
            End Using

            cmbOperateur.DataSource = dtOperateurs
            cmbOperateur.DisplayMember = "nom_complet"
            cmbOperateur.ValueMember = "id_operateur"
            cmbOperateur.SelectedIndex = -1

            ' ===== PROJETS =====
            Dim dtProjets As New DataTable()
            Using cmd As New NpgsqlCommand("SELECT id_projet, nom_projet FROM projet ORDER BY nom_projet", conn)
                Using da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dtProjets)
                End Using
            End Using

            cmbProjet.DataSource = dtProjets
            cmbProjet.DisplayMember = "nom_projet"
            cmbProjet.ValueMember = "id_projet"
            cmbProjet.SelectedIndex = -1

            cmbLot.DataSource = Nothing
            cmbSousLot.DataSource = Nothing
            cmbActivite.DataSource = Nothing
        End Using

        isLoading = False

    End Sub

    ' ================= FILTRE BTN ====================
    Private Sub btnExporterCSV_Click(sender As Object, e As EventArgs)

        If dgvGrandTableau.DataSource Is Nothing OrElse dgvGrandTableau.Rows.Count = 0 Then
            MessageBox.Show("Aucune donnée à exporter.", "Export CSV",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim saveDialog As New SaveFileDialog()
        saveDialog.Filter = "Fichier CSV (*.csv)|*.csv"
        saveDialog.FileName = "Export_Dashboard_" & DateTime.Now.ToString("yyyyMMdd_HHmmss")

        If saveDialog.ShowDialog() <> DialogResult.OK Then Exit Sub

        Try
            Using writer As New IO.StreamWriter(saveDialog.FileName, False, System.Text.Encoding.UTF8)

                ' ===== ENTÊTES =====
                Dim headers As New List(Of String)
                For Each col As DataGridViewColumn In dgvGrandTableau.Columns
                    headers.Add("""" & col.HeaderText.Replace("""", """""") & """")
                Next
                writer.WriteLine(String.Join(";", headers))

                ' ===== DONNÉES =====
                For Each row As DataGridViewRow In dgvGrandTableau.Rows
                    If Not row.IsNewRow Then

                        Dim cells As New List(Of String)

                        For Each cell As DataGridViewCell In row.Cells
                            Dim value As String = ""
                            If cell.Value IsNot Nothing Then
                                value = cell.Value.ToString()
                            End If

                            ' Protection contre ; et "
                            value = value.Replace("""", """""")

                            cells.Add("""" & value & """")
                        Next

                        writer.WriteLine(String.Join(";", cells))
                    End If
                Next

            End Using

            MessageBox.Show("Export CSV réussi ✅",
                        "Succès",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Erreur lors de l'export : " & ex.Message)
        End Try

    End Sub
    Private Sub btnFiltrer_Click(sender As Object, e As EventArgs)

        Cursor = Cursors.WaitCursor

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String = "
        SELECT p.nom_projet, l.nom AS lot, sl.nom AS sous_lot, a.nom AS activite,
               o.nom || ' ' || o.prenom AS operateur,
               t.date_saisie,
               t.heures_travaillees,
               t.quantite_realisee,
               t.valide
        FROM temps_saisie t
        JOIN operateur o ON o.id_operateur = t.id_operateur
        JOIN activite a ON a.id_activite = t.id_activite
        JOIN souslot sl ON sl.id_sous_lot = a.id_sous_lot
        JOIN lot l ON l.id_lot = sl.id_lot
        JOIN projet p ON p.id_projet = l.id_projet
        WHERE 1=1
        "

            ' ===== FILTRES =====
            If dtpDebut.Checked Then sql &= " AND t.date_saisie >= @dateDebut"
            If dtpFin.Checked Then sql &= " AND t.date_saisie <= @dateFin"

            If IsValidSelection(cmbOperateur) Then sql &= " AND o.id_operateur = @idOperateur"
            If IsValidSelection(cmbProjet) Then sql &= " AND p.id_projet = @idProjet"
            If IsValidSelection(cmbLot) Then sql &= " AND l.id_lot = @idLot"
            If IsValidSelection(cmbSousLot) Then sql &= " AND sl.id_sous_lot = @idSousLot"
            If IsValidSelection(cmbActivite) Then sql &= " AND a.id_activite = @idActivite"

            sql &= " ORDER BY p.nom_projet, operateur, t.date_saisie"

            Using cmd As New NpgsqlCommand(sql, conn)

                cmd.Parameters.AddWithValue("@id", idOperateur)

                If dtpDebut.Checked Then cmd.Parameters.AddWithValue("@dateDebut", dtpDebut.Value.Date)
                If dtpFin.Checked Then cmd.Parameters.AddWithValue("@dateFin", dtpFin.Value.Date)

                If IsValidSelection(cmbOperateur) Then cmd.Parameters.AddWithValue("@idOperateur", CInt(cmbOperateur.SelectedValue))
                If IsValidSelection(cmbProjet) Then cmd.Parameters.AddWithValue("@idProjet", CInt(cmbProjet.SelectedValue))
                If IsValidSelection(cmbLot) Then cmd.Parameters.AddWithValue("@idLot", CInt(cmbLot.SelectedValue))
                If IsValidSelection(cmbSousLot) Then cmd.Parameters.AddWithValue("@idSousLot", CInt(cmbSousLot.SelectedValue))
                If IsValidSelection(cmbActivite) Then cmd.Parameters.AddWithValue("@idActivite", CInt(cmbActivite.SelectedValue))

                Using da As New NpgsqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)

                    dgvGrandTableau.DataSource = dt

                    ' 👉 Calcul KPI
                    MettreAJourStats(dt)
                End Using

            End Using
        End Using

        Cursor = Cursors.Default

    End Sub
    Private Sub MettreAJourStats(dt As DataTable)

        If dt Is Nothing OrElse dt.Rows.Count = 0 Then
            lblTotalHeures.Text = "Aucune donnée"
            Exit Sub
        End If

        Dim totalHeures As Double = 0
        Dim totalQte As Double = 0

        For Each row As DataRow In dt.Rows

            If Not IsDBNull(row("heures_travaillees")) Then
                totalHeures += Convert.ToDouble(row("heures_travaillees"))
            End If

            If dt.Columns.Contains("quantite_realisee") AndAlso Not IsDBNull(row("quantite_realisee")) Then
                totalQte += Convert.ToDouble(row("quantite_realisee"))
            End If

        Next

        Dim ratio As Double = If(totalHeures > 0, totalQte / totalHeures, 0)

        ' 👉 appel absence
        Dim totalAbsence As Integer = GetTotalAbsence()

        lblTotalHeures.Text =
        $"📊 KPI | ⏱ {totalHeures:0.00} h | 📦 {totalQte:0.00} | ⚡ {ratio:0.00} Q/H | ❌ Absence : {totalAbsence} j"

    End Sub
    Private Function GetTotalAbsence() As Integer

        Dim idOperateur As Integer = GetComboBoxValue(cmbOperateur)

        If idOperateur = -1 Then Return 0
        If dtpDebut Is Nothing OrElse dtpFin Is Nothing Then Return 0

        Dim total As Integer = 0

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String =
"SELECT COUNT(*)
 FROM generate_series(@debut, @fin, interval '1 day') d(date_jour)
 WHERE NOT EXISTS (
     SELECT 1
     FROM pointage p
     WHERE p.id_operateur = @operateur
       AND DATE(p.date_pointage) = d.date_jour
 )"

            Using cmd As New NpgsqlCommand(sql, conn)

                cmd.Parameters.AddWithValue("@debut", dtpDebut.Value.Date)
                cmd.Parameters.AddWithValue("@fin", dtpFin.Value.Date)
                cmd.Parameters.AddWithValue("@operateur", idOperateur)

                Dim result = cmd.ExecuteScalar()

                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    total = Convert.ToInt32(result)
                End If

            End Using
        End Using

        Return total

    End Function

    Private Sub MettreAJourTotalHeures(dt As DataTable)

        If dt Is Nothing OrElse dt.Rows.Count = 0 Then
            lblTotalHeures.Text = "Total heures : 0 h"
            Exit Sub
        End If

        Dim total As Double = 0

        For Each row As DataRow In dt.Rows
            If Not IsDBNull(row("heures_travaillees")) Then
                total += Convert.ToDouble(row("heures_travaillees"))
            End If
        Next

        lblTotalHeures.Text = "Total heures : " & total.ToString("0.00") & " h"

    End Sub

    Private Function GetComboBoxValue(cmb As ComboBox, Optional defaultValue As Integer = -1) As Integer

        If cmb Is Nothing Then Return defaultValue
        If cmb.SelectedIndex = -1 Then Return defaultValue
        If cmb.SelectedValue Is Nothing Then Return defaultValue
        If TypeOf cmb.SelectedValue Is DataRowView Then Return defaultValue

        Try
            Return Convert.ToInt32(cmb.SelectedValue)
        Catch
            Return defaultValue
        End Try

    End Function
    Private Function IsValidSelection(cmb As ComboBox) As Boolean
        Return cmb IsNot Nothing AndAlso cmb.SelectedValue IsNot Nothing AndAlso cmb.SelectedIndex <> -1
    End Function

    Private Function IsNumericValue(value As Object) As Boolean
        If value Is Nothing Then Return False
        If TypeOf value Is DataRowView Then Return False
        Return IsNumeric(value)
    End Function

    ' ==================== Événement projet sélectionné ====================
    ' --- Événement projet sélectionné ---
    Private Sub ChargerOperateurs()

        isLoading = True

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim dtOperateurs As New DataTable()

            Using cmd As New NpgsqlCommand("SELECT id_operateur, nom || ' ' || prenom AS nom_complet FROM operateur ORDER BY nom", conn)
                Using da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dtOperateurs)
                End Using
            End Using

            cmbOperateur.DataSource = dtOperateurs
            cmbOperateur.DisplayMember = "nom_complet"
            cmbOperateur.ValueMember = "id_operateur"
            cmbOperateur.SelectedIndex = -1   ' Rien sélectionné par défaut
        End Using

        isLoading = False

    End Sub

    Private Sub cmbProjet_SelectedIndexChanged(sender As Object, e As EventArgs)

        If isLoading Then Exit Sub
        If cmbProjet.SelectedIndex = -1 Then Exit Sub
        If cmbProjet.SelectedValue Is Nothing Then Exit Sub
        If TypeOf cmbProjet.SelectedValue Is DataRowView Then Exit Sub

        Dim projetId As Integer = Convert.ToInt32(cmbProjet.SelectedValue)

        ChargerLots(projetId)

    End Sub


    Private Sub ChargerLots(projetId As Integer)

        isLoading = True

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim dtLots As New DataTable()

            Using cmd As New NpgsqlCommand("SELECT id_lot, nom FROM lot WHERE id_projet=@idProjet ORDER BY nom", conn)
                cmd.Parameters.AddWithValue("@idProjet", projetId)

                Using da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dtLots)
                End Using
            End Using

            cmbLot.DataSource = dtLots
            cmbLot.DisplayMember = "nom"
            cmbLot.ValueMember = "id_lot"
            cmbLot.SelectedIndex = -1

            cmbSousLot.DataSource = Nothing
            cmbActivite.DataSource = Nothing
        End Using

        isLoading = False

    End Sub

    ' --- Événement lot sélectionné ---
    Private Sub cmbLot_SelectedIndexChanged(sender As Object, e As EventArgs)

        If isLoading Then Exit Sub
        If cmbLot.SelectedIndex = -1 Then Exit Sub
        If cmbLot.SelectedValue Is Nothing Then Exit Sub
        If TypeOf cmbLot.SelectedValue Is DataRowView Then Exit Sub

        Dim lotId As Integer = Convert.ToInt32(cmbLot.SelectedValue)

        ChargerSousLots(lotId)

    End Sub


    Private Sub ChargerSousLots(lotId As Integer)

        isLoading = True

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim dtSousLots As New DataTable()

            Using cmd As New NpgsqlCommand("SELECT id_sous_lot, nom FROM souslot WHERE id_lot=@idLot ORDER BY nom", conn)
                cmd.Parameters.AddWithValue("@idLot", lotId)

                Using da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dtSousLots)
                End Using
            End Using

            cmbSousLot.DataSource = dtSousLots
            cmbSousLot.DisplayMember = "nom"
            cmbSousLot.ValueMember = "id_sous_lot"
            cmbSousLot.SelectedIndex = -1

            cmbActivite.DataSource = Nothing
        End Using

        isLoading = False

    End Sub


    ' --- Événement sous-lot sélectionné ---
    Private Sub cmbSousLot_SelectedIndexChanged(sender As Object, e As EventArgs)

        If isLoading Then Exit Sub
        If cmbSousLot.SelectedIndex = -1 Then Exit Sub
        If cmbSousLot.SelectedValue Is Nothing Then Exit Sub
        If TypeOf cmbSousLot.SelectedValue Is DataRowView Then Exit Sub

        Dim sousLotId As Integer = Convert.ToInt32(cmbSousLot.SelectedValue)

        ChargerActivites(sousLotId)

    End Sub


    Private Sub ChargerActivites(sousLotId As Integer)

        isLoading = True

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim dtActivites As New DataTable()

            Using cmd As New NpgsqlCommand("SELECT id_activite, nom FROM activite WHERE id_sous_lot=@idSousLot ORDER BY nom", conn)
                cmd.Parameters.AddWithValue("@idSousLot", sousLotId)

                Using da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dtActivites)
                End Using
            End Using

            cmbActivite.DataSource = dtActivites
            cmbActivite.DisplayMember = "nom"
            cmbActivite.ValueMember = "id_activite"
            cmbActivite.SelectedIndex = -1
        End Using

        isLoading = False

    End Sub



    Private Sub btnActualiser_Click(sender As Object, e As EventArgs)
        ' Vider la sélection des ComboBox
        cmbOperateur.SelectedIndex = -1
        cmbProjet.SelectedIndex = -1
        cmbLot.SelectedIndex = -1
        cmbSousLot.SelectedIndex = -1
        cmbActivite.SelectedIndex = -1

        ' Réinitialiser les DateTimePicker
        dtpDebut.Value = DateTime.Today
        dtpDebut.Checked = False

        dtpFin.Value = DateTime.Today
        dtpFin.Checked = False

        ' Optionnel : vider la DataGridView (si tu veux)
        dgvGrandTableau.DataSource = Nothing
    End Sub

    ' ================= CHARGEMENT KPI =================
    Private Sub ChargerDashboard()
        Using conn = DbConnection.GetConnection()
            conn.Open()

            lblProjetsActifs.Text = ExecScalar(conn, "SELECT COUNT(*) FROM public.projet WHERE responsable_id=@id AND statut='En cours'")
            lblProjetsRetard.Text = ExecScalar(conn, "SELECT COUNT(*) FROM public.projet WHERE responsable_id = @id AND CURRENT_DATE > date_creation + (nombre_jours_prevu || ' days')::interval AND statut='En cours'")
            lblProjetsLivresParSousLot.Text = ExecScalar(conn, "SELECT COUNT(*) FROM projet p JOIN lot l ON l.id_projet = p.id_projet JOIN souslot sl ON sl.id_lot = l.id_lot WHERE sl.statut_livraison='Livré'AND responsable_id = @id AND sl.a_facturer=false")
            lblEquipe.Text = ExecScalar(conn, "SELECT COUNT(DISTINCT po.id_operateur) FROM public.projet_operateur_autorise po JOIN public.projet p ON p.id_projet=po.id_projet WHERE p.responsable_id=@id")
            lblHeuresTotales.Text = ExecScalar(conn, "SELECT COALESCE(SUM(t.heures_travaillees),0) FROM public.temps_saisie t JOIN public.activite a ON a.id_activite=t.id_activite JOIN public.souslot sl ON sl.id_sous_lot=a.id_sous_lot JOIN public.lot l ON l.id_lot=sl.id_lot JOIN public.projet p ON p.id_projet=l.id_projet WHERE p.responsable_id=@id")
            lblHeuresAujourdhui.Text = ExecScalar(conn, "SELECT COALESCE(SUM(t.heures_travaillees),0) FROM public.temps_saisie t JOIN public.activite a ON a.id_activite=t.id_activite JOIN public.souslot sl ON sl.id_sous_lot=a.id_sous_lot JOIN public.lot l ON l.id_lot=sl.id_lot JOIN public.projet p ON p.id_projet=l.id_projet WHERE p.responsable_id=@id AND t.date_saisie=CURRENT_DATE")
            lblHeuresNonValidees.Text = ExecScalar(conn, "SELECT COALESCE(SUM(t.heures_travaillees),0) FROM public.temps_saisie t JOIN public.activite a ON a.id_activite=t.id_activite JOIN public.souslot sl ON sl.id_sous_lot=a.id_sous_lot JOIN public.lot l ON l.id_lot=sl.id_lot JOIN public.projet p ON p.id_projet=l.id_projet WHERE p.responsable_id=@id AND t.valide=FALSE")
            lblMoyenneHeures.Text = ExecScalar(conn, "SELECT ROUND(COALESCE(SUM(t.heures_travaillees),0)/NULLIF(COUNT(DISTINCT t.date_saisie),0),2) FROM public.temps_saisie t JOIN public.activite a ON a.id_activite=t.id_activite JOIN public.souslot sl ON sl.id_sous_lot=a.id_sous_lot JOIN public.lot l ON l.id_lot=sl.id_lot JOIN public.projet p ON p.id_projet=l.id_projet WHERE p.responsable_id=@id")
            lblCongeEnAttente.Text = ExecScalar(conn, "SELECT COUNT(*) FROM demande_conge dc JOIN operateur o ON dc.id_operateur = o.id_operateur WHERE dc.statut = 'EN_ATTENTE' AND dc.id_responsable = @id")
        End Using
    End Sub



    Private Function ExecScalar(conn As NpgsqlConnection, sql As String) As String
        Using cmd As New NpgsqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@id", idOperateur)
            Dim result = cmd.ExecuteScalar()
            If result Is Nothing OrElse IsDBNull(result) Then Return ""
            Return result.ToString()
        End Using
    End Function

    ' ================= CLICS =================
    Private Sub AfficherProjetsLivresParSousLot(sender As Object, e As EventArgs)

        Dim sql As String = "
        SELECT 
            p.nom_projet AS projet,
            p.code_analytique,
            o.nom || ' ' || o.prenom AS responsable,
            p.nombre_jours_prevu,
            p.statut AS statut_projet,
            l.nom AS lot,
            sl.nom AS sous_lot,
            sl.date_livraison
        FROM projet p
        JOIN lot l ON l.id_projet = p.id_projet
        JOIN souslot sl ON sl.id_lot = l.id_lot
        JOIN operateur o ON o.id_operateur = p.responsable_id
        WHERE sl.statut_livraison = 'Livré' AND sl.a_facturer=false
        AND p.responsable_id = @id
        ORDER BY p.nom_projet, l.nom, sl.nom;"

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Using cmd As New NpgsqlCommand(sql, conn)

                ' AJOUT DU PARAMETRE
                cmd.Parameters.AddWithValue("@id", idOperateur)

                Using da As New NpgsqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    dgvGrandTableau.DataSource = dt
                End Using

            End Using
        End Using

        lblDGVHeader.Text = "📦 Projets livrés par sous-lot"

    End Sub
    Private Sub AfficherCongeEnAttente(sender As Object, e As EventArgs)

        OuvrirDetail("Congés en attente", "SELECT o.nom || ' ' || o.prenom AS nom_operateur, dc.type_conge, dc.date_debut, dc.date_fin, dc.option_conge, dc.commentaire, dc.statut, dc.date_demande FROM demande_conge dc JOIN operateur o ON dc.id_operateur = o.id_operateur WHERE dc.statut = 'EN_ATTENTE' AND dc.id_responsable = @id ORDER BY dc.date_demande DESC")

    End Sub
    Private Sub AfficherProjetsActifs(sender As Object, e As EventArgs)
        OuvrirDetail("Projets actifs", "SELECT  nom_projet,code_analytique FROM public.projet WHERE responsable_id=@id AND statut='En cours'")
    End Sub

    Private Sub AfficherProjetsRetard(sender As Object, e As EventArgs)
        OuvrirDetail("Projets en retard", "SELECT nom_projet, code_analytique, nombre_jours_prevu, date_creation, date_fin_prevue, CURRENT_DATE - (date_creation + (nombre_jours_prevu || ' days')::interval) AS jours_retard FROM public.projet WHERE  responsable_id=@id AND CURRENT_DATE > date_creation + (nombre_jours_prevu || ' days')::interval AND statut='En cours' ORDER BY jours_retard ASC")
    End Sub

    Private Sub AfficherEquipe(sender As Object, e As EventArgs)
        OuvrirDetail("Équipe par projet", "SELECT p.nom_projet, STRING_AGG(o.nom || ' ' || o.prenom, ', ') AS equipe FROM public.projet p JOIN public.projet_operateur_autorise po ON po.id_projet=p.id_projet JOIN public.operateur o ON o.id_operateur=po.id_operateur WHERE p.responsable_id=@id GROUP BY p.nom_projet")
    End Sub

    Private Sub AfficherHeuresTotales(sender As Object, e As EventArgs)
        OuvrirDetail("Heures totales", "SELECT o.nom || ' ' || o.prenom AS employe, SUM(t.heures_travaillees) AS heures FROM public.temps_saisie t JOIN public.operateur o ON o.id_operateur=t.id_operateur JOIN public.activite a ON a.id_activite=t.id_activite JOIN public.souslot sl ON sl.id_sous_lot=a.id_sous_lot JOIN public.lot l ON l.id_lot=sl.id_lot JOIN public.projet p ON p.id_projet=l.id_projet WHERE p.responsable_id=@id GROUP BY employe ORDER BY heures DESC")
    End Sub

    Private Sub AfficherHeuresAujourdhui(sender As Object, e As EventArgs)
        OuvrirDetail("Heures aujourd'hui", "SELECT o.nom || ' ' || o.prenom AS employe, t.heures_travaillees, p.nom_projet, l.nom AS lot, sl.nom AS sous_lot, a.nom AS activite FROM public.temps_saisie t JOIN public.operateur o ON o.id_operateur=t.id_operateur JOIN public.activite a ON a.id_activite=t.id_activite JOIN public.souslot sl ON sl.id_sous_lot=a.id_sous_lot JOIN public.lot l ON l.id_lot=sl.id_lot JOIN public.projet p ON p.id_projet=l.id_projet WHERE p.responsable_id=@id AND t.date_saisie=CURRENT_DATE ORDER BY employe")
    End Sub

    Private Sub AfficherHeuresNonValidees(sender As Object, e As EventArgs)
        OuvrirDetail("Heures non validées", "SELECT o.nom || ' ' || o.prenom AS employe, t.date_saisie, t.heures_travaillees, p.nom_projet, l.nom AS lot, sl.nom AS sous_lot, a.nom AS activite FROM public.temps_saisie t JOIN public.operateur o ON o.id_operateur=t.id_operateur JOIN public.activite a ON a.id_activite=t.id_activite JOIN public.souslot sl ON sl.id_sous_lot=a.id_sous_lot JOIN public.lot l ON l.id_lot=sl.id_lot JOIN public.projet p ON p.id_projet=l.id_projet WHERE p.responsable_id=@id AND t.valide=FALSE ORDER BY t.date_saisie, employe")
    End Sub

    Private Sub AfficherMoyenneHeures(sender As Object, e As EventArgs)
        OuvrirDetail("Moyenne heures / jour", "SELECT o.nom || ' ' || o.prenom AS employe, ROUND(SUM(t.heures_travaillees)/NULLIF(COUNT(DISTINCT t.date_saisie),0),2) AS moyenne_jour FROM public.temps_saisie t JOIN public.operateur o ON o.id_operateur=t.id_operateur JOIN public.activite a ON a.id_activite=t.id_activite JOIN public.souslot sl ON sl.id_sous_lot=a.id_sous_lot JOIN public.lot l ON l.id_lot=sl.id_lot JOIN public.projet p ON p.id_projet=l.id_projet WHERE p.responsable_id=@id GROUP BY employe ORDER BY moyenne_jour DESC")
    End Sub

    Private Sub AfficherHeuresParProjetActivite(sender As Object, e As EventArgs)
        OuvrirDetail("Heures par projet / lots / sous-lots / activité", "SELECT p.nom_projet, l.nom AS lot, sl.nom AS sous_lot, a.nom AS activite, SUM(t.heures_travaillees) AS total_heures FROM public.temps_saisie t JOIN public.activite a ON a.id_activite=t.id_activite JOIN public.souslot sl ON sl.id_sous_lot=a.id_sous_lot JOIN public.lot l ON l.id_lot=sl.id_lot JOIN public.projet p ON p.id_projet=l.id_projet WHERE p.responsable_id=@id GROUP BY p.nom_projet, l.nom, sl.nom, a.nom ORDER BY p.nom_projet, l.nom, sl.nom, a.nom")
    End Sub

    Private Sub AfficherHeuresParOperateurProjet(sender As Object, e As EventArgs)
        OuvrirDetail("Heures par opérateur / projet", "SELECT o.nom || ' ' || o.prenom AS employe, p.nom_projet, SUM(t.heures_travaillees) AS total_heures FROM public.temps_saisie t JOIN public.operateur o ON o.id_operateur=t.id_operateur JOIN public.activite a ON a.id_activite=t.id_activite JOIN public.souslot sl ON sl.id_sous_lot=a.id_sous_lot JOIN public.lot l ON l.id_lot=sl.id_lot JOIN public.projet p ON p.id_projet=l.id_projet WHERE p.responsable_id=@id GROUP BY employe, p.nom_projet ORDER BY p.nom_projet, employe")
    End Sub

    Private Sub AfficherTopActivites(sender As Object, e As EventArgs)
        OuvrirDetail("Top 3 activités", "SELECT a.nom, SUM(t.heures_travaillees) AS total_heures FROM public.temps_saisie t JOIN public.activite a ON a.id_activite=t.id_activite JOIN public.souslot sl ON sl.id_sous_lot=a.id_sous_lot JOIN public.lot l ON l.id_lot=sl.id_lot JOIN public.projet p ON p.id_projet=l.id_projet WHERE p.responsable_id=@id GROUP BY a.nom ORDER BY total_heures DESC LIMIT 3")
    End Sub

    Private Sub AfficherTauxValidation(sender As Object, e As EventArgs)
        OuvrirDetail("Taux de validation heures", "SELECT ROUND(100.0 * SUM(CASE WHEN t.valide THEN t.heures_travaillees ELSE 0 END)/NULLIF(SUM(t.heures_travaillees),0),2) AS taux_validation FROM public.temps_saisie t JOIN public.activite a ON a.id_activite=t.id_activite JOIN public.souslot sl ON sl.id_sous_lot=a.id_sous_lot JOIN public.lot l ON l.id_lot=sl.id_lot JOIN public.projet p ON p.id_projet=l.id_projet WHERE p.responsable_id=@id")
    End Sub

    Private Sub AfficherGrandTableau(sender As Object, e As EventArgs)

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String = "
SELECT 
    o.nom || ' ' || o.prenom AS employe,
    p.nom_projet,
    l.nom AS lot,
    sl.nom AS sous_lot,
    a.nom AS activite,
    t.date_saisie,
    t.heures_travaillees,
    t.quantite_realisee,
    t.valide
FROM public.temps_saisie t
JOIN public.operateur o ON o.id_operateur=t.id_operateur
JOIN public.activite a ON a.id_activite=t.id_activite
JOIN public.souslot sl ON sl.id_sous_lot=a.id_sous_lot
JOIN public.lot l ON l.id_lot=sl.id_lot
JOIN public.projet p ON p.id_projet=l.id_projet
ORDER BY t.date_saisie, employe
"

            Using da As New NpgsqlDataAdapter(sql, conn)

                Dim dt As New DataTable()
                da.Fill(dt)

                dgvGrandTableau.DataSource = dt

                ' =======================
                ' CALCUL TOTAL HEURES / QTE
                ' =======================
                Dim totalHeures As Double = 0
                Dim totalQte As Double = 0

                For Each row As DataRow In dt.Rows

                    If Not IsDBNull(row("heures_travaillees")) Then
                        totalHeures += CDbl(row("heures_travaillees"))
                    End If

                    If Not IsDBNull(row("quantite_realisee")) Then
                        totalQte += CDbl(row("quantite_realisee"))
                    End If

                Next

                Dim ratio As Double = 0
                If totalHeures > 0 Then
                    ratio = totalQte / totalHeures
                End If

                ' =======================
                ' AFFICHAGE LABEL
                ' =======================
                lblTotalHeures.Text =
                "Total heures : " & totalHeures.ToString("0.00") & " h" & vbCrLf &
                "Total quantité : " & totalQte.ToString("0.00") & vbCrLf &
                "Ratio QTE/H : " & ratio.ToString("0.00")

            End Using

        End Using

    End Sub
    ' === Fonction générique pour ouvrir détail dans un DataGridView (ou un formulaire) ===
    Private Sub OuvrirDetail(titre As String, sql As String)
        Using conn = DbConnection.GetConnection()
            conn.Open()
            Using da As New NpgsqlDataAdapter(sql, conn)
                da.SelectCommand.Parameters.AddWithValue("@id", idOperateur)
                Dim dt As New DataTable()
                da.Fill(dt)
                dgvGrandTableau.DataSource = dt
            End Using
        End Using
    End Sub

    Private Sub Frm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmbOperateur.SelectedIndex = -1
        cmbProjet.SelectedIndex = -1
        cmbLot.SelectedIndex = -1
        cmbSousLot.SelectedIndex = -1
        cmbActivite.SelectedIndex = -1

    End Sub
End Class
