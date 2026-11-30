Imports System.Drawing
Imports System.Windows.Forms
Imports Npgsql

' ===================== CLASSES METIER =====================
Public Class Operateur
    Public Property Id As Integer
    Public Property Nom As String
    Public Property Prenom As String
End Class

Public Class DemandeConge
    Public Property IdDemande As Integer
    Public Property IdOperateur As Integer
    Public Property TypeConge As String
    Public Property DateDebut As Date
    Public Property DateFin As Date
    Public Property Statut As String
End Class

' ===================== FORMULAIRE =====================
Public Class FrmPlanningMensuelRH
    Inherits BaseFormModern

    ' ===================== VARIABLES =====================
    Private idOperateur As Integer
    Private operateurs As New List(Of Operateur)
    Private demandes As New List(Of DemandeConge)
    Private joursFeries As New List(Of Date)
    Private joursFeriesDict As New Dictionary(Of Date, String)
    Private projets As New List(Of Tuple(Of Integer, String)) ' id_projet, nom_projet
    Private blocsVisuels As New Dictionary(Of RectangleF, DemandeConge)
    Private tooltip As ToolTip

    ' Panels & Controls
    Private panelHeaderJours As Panel
    Private panelContent As Panel
    Private comboMois As ComboBox
    Private comboProjet As ComboBox
    Private comboAnnee As ComboBox
    Private panelLegend As FlowLayoutPanel

    ' Constantes
    Private ReadOnly FontRegular As New Font("Segoe UI", 9)
    Private ReadOnly FontBold As New Font("Segoe UI", 9, FontStyle.Bold)
    Private Const largeurNom As Integer = 220
    Private Const hauteurLigne As Integer = 26
    Private Const hauteurHeaderJours As Integer = 32
    Private headerOffset As Integer = 80
    Private Const marginTopListe As Integer = 5
    Private Const paddingHautListe As Integer = 10
    Private Const marginLeft As Integer = 5 ' MARGE GAUCHE

    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button


    ' ===================== CONSTRUCTEUR =====================
    Public Sub New(idOperateur As Integer)
        MyBase.New()
        Me.idOperateur = idOperateur

        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(idOperateur)
        SetHeader("Planning Mensuel RH", nomComplet)

        InitializeComponent()
        ThemeManager.ApplyFormTheme(Me)

        ' Charger les données
        ChargerProjets()
        ChargerOperateurs()
        ChargerDemandes(CInt(comboAnnee.SelectedItem))
        ChargerJoursFeries()
        CreerLegende()

        ' Dessiner l'interface
        DessinerHeader()
        DessinerContent()

        CreerOverlayAide()  ' Toujours créer l'overlay avant le bouton
        CreerBoutonAide()   ' Ensuite créer le bouton Aide

    End Sub

    ' ===================== INITIALISATION =====================
    Private Sub InitializeComponent()
        Me.SuspendLayout()

        ' --- ComboBox mois
        comboMois = New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Width = 160,
            .Left = 70,
            .Top = headerOffset + 10
        }
        For m = 1 To 12
            comboMois.Items.Add(MonthName(m))
        Next
        comboMois.SelectedIndex = Date.Now.Month - 1
        AddHandler comboMois.SelectedIndexChanged, Sub()
                                                       DessinerHeader()
                                                       DessinerContent()
                                                   End Sub
        Me.Controls.Add(comboMois)

        ' --- ComboBox projet
        comboProjet = New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Width = 200,
            .Left = comboMois.Right + 20,
            .Top = headerOffset + 10
        }
        AddHandler comboProjet.SelectedIndexChanged, Sub()
                                                         ChargerOperateurs()
                                                         DessinerHeader()
                                                         DessinerContent()
                                                     End Sub
        Me.Controls.Add(comboProjet)

        ' --- ComboBox année
        comboAnnee = New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Width = 100,
            .Left = comboProjet.Right + 20,
            .Top = headerOffset + 10
        }
        For y = Date.Now.Year - 1 To Date.Now.Year + 15
            comboAnnee.Items.Add(y)
        Next
        comboAnnee.SelectedItem = Date.Now.Year
        AddHandler comboAnnee.SelectedIndexChanged, Sub()
                                                        ChargerDemandes(CInt(comboAnnee.SelectedItem))
                                                        DessinerHeader()
                                                        DessinerContent()
                                                    End Sub
        Me.Controls.Add(comboAnnee)

        ' --- Panel header jours
        panelHeaderJours = New Panel With {
            .Top = comboMois.Bottom + 10,
            .Left = largeurNom + marginLeft,
            .Width = (Me.ClientSize.Width + 280) - (largeurNom + marginLeft),
            .Height = hauteurHeaderJours,
            .BackColor = Color.Gray,
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        }
        Me.Controls.Add(panelHeaderJours)

        ' --- Panel scrollable content
        panelContent = New Panel With {
            .Top = comboMois.Bottom + 10 + hauteurHeaderJours,
            .Left = 0,
            .Width = Me.ClientSize.Width + 280,
            .Height = Me.ClientSize.Height - (comboMois.Bottom + 10 + hauteurHeaderJours),
            .BackColor = Color.FromArgb(40, 44, 52),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .AutoScroll = True
        }
        Me.Controls.Add(panelContent)

        AddHandler panelContent.Paint, AddressOf panelContent_Paint
        AddHandler panelContent.MouseMove, AddressOf panelContent_MouseMove

        ' --- ToolTip
        tooltip = New ToolTip With {
            .BackColor = Color.FromArgb(255, 255, 225),
            .ForeColor = Color.Black,
            .IsBalloon = True,
            .ShowAlways = True
        }

        Me.ClientSize = New Size(1200, 600)
        Me.Name = "FrmPlanningMensuelRH"
        Me.Text = "Planning Mensuel RH"

        Me.ResumeLayout(False)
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
"GUIDE D’UTILISATION - PLANNING MENSUEL RH" & vbCrLf & vbCrLf &
"1. Sélection des critères :" & vbCrLf &
"   - Choisissez le mois à afficher." & vbCrLf &
"   - Sélectionnez l’année correspondante." & vbCrLf &
"   - Sélectionnez un projet ou 'Tous les projets'." & vbCrLf & vbCrLf &
"2. Visualisation du planning :" & vbCrLf &
"   - Chaque ligne correspond à un opérateur." & vbCrLf &
"   - Les colonnes représentent les jours du mois." & vbCrLf &
"   - Les congés sont affichés sous forme de blocs colorés." & vbCrLf & vbCrLf &
"3. Signification des couleurs :" & vbCrLf &
"   - Vert : Congé validé." & vbCrLf &
"   - Rouge : Congé refusé." & vbCrLf &
"   - Orange : Congé en attente." & vbCrLf &
"   - Gris foncé : Week-end." & vbCrLf &
"   - Rose clair : Jour férié." & vbCrLf & vbCrLf &
"4. Détails des congés :" & vbCrLf &
"   - Survolez un bloc pour afficher :" & vbCrLf &
"     • Type de congé" & vbCrLf &
"     • Date début et date fin" & vbCrLf &
"     • Statut de la demande" & vbCrLf & vbCrLf &
"5. Informations complémentaires :" & vbCrLf &
"   - Survolez un jour pour voir s’il s’agit :" & vbCrLf &
"     • d’un week-end" & vbCrLf &
"     • ou d’un jour férié (avec description)" & vbCrLf & vbCrLf &
"6. Navigation :" & vbCrLf &
"   - Utilisez la barre de défilement pour voir tous les opérateurs." & vbCrLf &
"   - Le planning se met à jour automatiquement lors du changement des filtres." & vbCrLf & vbCrLf &
"⚠️ Assurez-vous de sélectionner les bons critères pour afficher les données souhaitées." & vbCrLf &
"✔️ Utilisez le survol de la souris pour obtenir plus de détails."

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

    ' ===================== CREATION LEGENDE =====================
    Private Function CreateLegendItem(couleur As Color, texte As String) As Panel
        Dim panelItem As New Panel With {.Width = 140, .Height = 24, .Margin = New Padding(8, 2, 8, 2), .BackColor = Color.Transparent}
        Dim colorBox As New Panel With {.Width = 16, .Height = 16, .BackColor = couleur, .Left = 2, .Top = 4, .BorderStyle = BorderStyle.FixedSingle}
        Dim lbl As New Label With {.Text = texte, .ForeColor = Color.White, .Font = FontRegular, .AutoSize = True, .Left = 24, .Top = 3}
        panelItem.Controls.Add(colorBox)
        panelItem.Controls.Add(lbl)
        Return panelItem
    End Function

    Private Sub CreerLegende()
        panelLegend = New FlowLayoutPanel With {
            .Left = comboAnnee.Right + 30,
            .Top = comboMois.Top,
            .Height = 30,
            .Width = 800,
            .BackColor = Color.Transparent,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = False
        }
        panelLegend.Controls.Add(CreateLegendItem(Color.MediumSeaGreen, "Validé"))
        panelLegend.Controls.Add(CreateLegendItem(Color.IndianRed, "Refusé"))
        panelLegend.Controls.Add(CreateLegendItem(Color.Orange, "En attente"))
        panelLegend.Controls.Add(CreateLegendItem(Color.FromArgb(70, 70, 90), "Week-end"))
        panelLegend.Controls.Add(CreateLegendItem(Color.FromArgb(255, 160, 160), "Jour férié"))
        Me.Controls.Add(panelLegend)
    End Sub

    ' ===================== CHARGEMENT DES PROJETS =====================
    Private Sub ChargerProjets()
        projets.Clear()
        comboProjet.Items.Clear()
        comboProjet.Items.Add("Tous les projets")

        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()
            Dim roleOperateur As String = ""
            Using cmdRole As New NpgsqlCommand("SELECT role FROM operateur WHERE id_operateur=@id", conn)
                cmdRole.Parameters.AddWithValue("@id", idOperateur)
                Dim result = cmdRole.ExecuteScalar()
                If result IsNot Nothing Then roleOperateur = result.ToString().ToUpper()
            End Using

            Dim sql As String = ""
            If roleOperateur = "EMPLOYE" Then
                sql = "SELECT p.id_projet, p.nom_projet 
                       FROM projet p
                       INNER JOIN projet_operateur_autorise po ON p.id_projet = po.id_projet
                       WHERE po.id_operateur = @id_operateur
                       ORDER BY p.nom_projet"
            ElseIf roleOperateur = "ADMIN" Then
                sql = "SELECT id_projet, nom_projet FROM public.projet ORDER BY nom_projet"
            Else
                sql = "SELECT id_projet, nom_projet FROM public.projet WHERE responsable_id=@id_operateur ORDER BY nom_projet"
            End If

            If Not String.IsNullOrEmpty(sql) Then
                Using cmd As New NpgsqlCommand(sql, conn)
                    If roleOperateur <> "ADMIN" Then cmd.Parameters.AddWithValue("@id_operateur", idOperateur)
                    Using r = cmd.ExecuteReader()
                        While r.Read()
                            Dim idProjet As Integer = CInt(r("id_projet"))
                            Dim nomProjet As String = r("nom_projet").ToString()
                            projets.Add(Tuple.Create(idProjet, nomProjet))
                            comboProjet.Items.Add(nomProjet)
                        End While
                    End Using
                End Using
            End If
        End Using
        comboProjet.SelectedIndex = 0
    End Sub

    ' ===================== CHARGEMENT DES OPERATEURS =====================
    Private Sub ChargerOperateurs()
        operateurs.Clear()
        Dim idProjetSelectionne As Integer = -1
        If comboProjet.SelectedIndex > 0 Then
            idProjetSelectionne = projets(comboProjet.SelectedIndex - 1).Item1
        End If

        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()
            Dim sql As String
            If idProjetSelectionne = -1 Then
                sql = "SELECT id_operateur, nom, prenom FROM operateur WHERE statut='ACTIF' ORDER BY nom, prenom"
            Else
                sql = "SELECT o.id_operateur, o.nom, o.prenom
                       FROM operateur o
                       INNER JOIN projet_operateur_autorise po ON o.id_operateur = po.id_operateur
                       WHERE po.id_projet = @idProjet AND o.statut='ACTIF'
                       ORDER BY o.nom, o.prenom"
            End If
            Using cmd As New NpgsqlCommand(sql, conn)
                If idProjetSelectionne <> -1 Then cmd.Parameters.AddWithValue("@idProjet", idProjetSelectionne)
                Using r = cmd.ExecuteReader()
                    While r.Read()
                        operateurs.Add(New Operateur With {
                            .Id = CInt(r("id_operateur")),
                            .Nom = r("nom").ToString(),
                            .Prenom = r("prenom").ToString()
                        })
                    End While
                End Using
            End Using
        End Using
    End Sub

    ' ===================== CHARGEMENT DES DEMANDES =====================
    Private Sub ChargerDemandes(Optional annee As Integer = 0)
        demandes.Clear()
        If annee = 0 Then annee = Date.Now.Year

        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()
            Dim sql =
                "SELECT d.id_demande, d.id_operateur, d.type_conge, d.date_debut, d.date_fin,
                        COALESCE(v.statut, 'EN_ATTENTE') AS statut
                 FROM demande_conge d
                 LEFT JOIN (
                     SELECT id_demande, statut
                     FROM validation_conge
                     WHERE date_validation = (
                         SELECT MAX(date_validation)
                         FROM validation_conge v2
                         WHERE v2.id_demande = validation_conge.id_demande
                     )
                 ) v ON d.id_demande = v.id_demande
                 WHERE EXTRACT(YEAR FROM d.date_debut) = @annee OR EXTRACT(YEAR FROM d.date_fin) = @annee"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@annee", annee)
                Using r = cmd.ExecuteReader()
                    While r.Read()
                        demandes.Add(New DemandeConge With {
                            .IdDemande = CInt(r("id_demande")),
                            .IdOperateur = CInt(r("id_operateur")),
                            .TypeConge = r("type_conge").ToString(),
                            .DateDebut = CType(r("date_debut"), DateOnly).ToDateTime(TimeOnly.MinValue),
                            .DateFin = CType(r("date_fin"), DateOnly).ToDateTime(TimeOnly.MinValue),
                            .Statut = r("statut").ToString()
                        })
                    End While
                End Using
            End Using
        End Using
    End Sub

    ' ===================== CHARGEMENT DES JOURS FÉRIÉS =====================
    Private Sub ChargerJoursFeries()
        joursFeries.Clear()
        joursFeriesDict.Clear()
        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()
            Dim sql As String = "SELECT date_ferie, description FROM public.jours_feries"
            Using cmd As New NpgsqlCommand(sql, conn)
                Using r = cmd.ExecuteReader()
                    While r.Read()
                        Dim dateFerie As Date = CType(r("date_ferie"), DateOnly).ToDateTime(TimeOnly.MinValue)
                        Dim description As String = r("description").ToString()
                        joursFeries.Add(dateFerie)
                        joursFeriesDict(dateFerie) = description
                    End While
                End Using
            End Using
        End Using
    End Sub

    ' ===================== DESSIN HEADER =====================
    Private Sub DessinerHeader()
        Dim g As Graphics = panelHeaderJours.CreateGraphics()
        g.Clear(panelHeaderJours.BackColor)

        Dim annee As Integer = CInt(comboAnnee.SelectedItem)
        Dim mois As Integer = comboMois.SelectedIndex + 1
        Dim nbJours As Integer = Date.DaysInMonth(annee, mois)
        Dim largeurJour As Single = (panelHeaderJours.Width) / nbJours
        Dim jours() As String = {"D", "L", "M", "M", "J", "V", "S"}

        For j = 1 To nbJours
            Dim d As New Date(annee, mois, j)
            Dim x As Single = marginLeft + (j - 1) * largeurJour
            g.FillRectangle(Brushes.Gray, x, 0, largeurJour, panelHeaderJours.Height)
            g.DrawRectangle(Pens.DarkGray, x, 0, largeurJour, panelHeaderJours.Height)
            g.DrawString($"{jours(d.DayOfWeek)} {j}", FontBold, Brushes.White, x + 4, 8)
        Next
    End Sub

    ' ===================== DESSIN CONTENT =====================


    Private Sub panelContent_Paint(sender As Object, e As PaintEventArgs)
        Dim g = e.Graphics
        g.Clear(panelContent.BackColor)
        blocsVisuels.Clear()

        Dim annee As Integer = CInt(comboAnnee.SelectedItem)
        Dim mois As Integer = comboMois.SelectedIndex + 1
        Dim nbJours As Integer = Date.DaysInMonth(annee, mois)
        Dim largeurJour As Single = (panelContent.Width - largeurNom - marginLeft) / nbJours
        Dim scrollY As Integer = panelContent.AutoScrollPosition.Y
        g.TranslateTransform(0, scrollY)

        For i = 0 To operateurs.Count - 1
            Dim op = operateurs(i)
            Dim ligneY As Integer = i * hauteurLigne + paddingHautListe
            Dim couleurFond As Color = If(i Mod 2 = 0, Color.FromArgb(50, 50, 60), Color.FromArgb(45, 45, 55))
            g.FillRectangle(New SolidBrush(couleurFond), 0, ligneY, panelContent.Width, hauteurLigne)

            ' Nom opérateur
            g.FillRectangle(New SolidBrush(Color.DimGray), marginLeft, ligneY, largeurNom, hauteurLigne)
            g.DrawString($"{op.Nom} {op.Prenom}", FontRegular, Brushes.White, marginLeft + 10, ligneY + 5)
            g.DrawRectangle(Pens.DarkGray, marginLeft, ligneY, largeurNom, hauteurLigne)

            ' Dessiner les congés
            Dim debutMois As New Date(annee, mois, 1)
            Dim finMois As New Date(annee, mois, nbJours)
            For Each d In demandes.Where(Function(x) x.IdOperateur = op.Id)
                If d.DateDebut <= finMois AndAlso d.DateFin >= debutMois Then
                    Dim debutJour As Integer = If(d.DateDebut < debutMois, 1, d.DateDebut.Day)
                    Dim finJour As Integer = If(d.DateFin > finMois, nbJours, d.DateFin.Day)
                    Dim rect As New RectangleF(marginLeft + largeurNom + (debutJour - 1) * largeurJour, ligneY + 2, (finJour - debutJour + 1) * largeurJour, hauteurLigne - 4)
                    blocsVisuels(rect) = d
                    Using brush As New SolidBrush(GetCouleurStatut(d.Statut))
                        g.FillRectangle(brush, rect)
                    End Using
                    g.DrawRectangle(Pens.Black, Rectangle.Round(rect))
                End If
            Next

            ' Week-end et jours fériés (DESSINER PAR DESSUS LES CONGÉS)
            For j = 1 To nbJours
                Dim dDate As New Date(annee, mois, j)
                Dim x As Single = marginLeft + largeurNom + (j - 1) * largeurJour
                ' Week-end
                If dDate.DayOfWeek = DayOfWeek.Saturday OrElse dDate.DayOfWeek = DayOfWeek.Sunday Then
                    g.FillRectangle(New SolidBrush(Color.FromArgb(70, 70, 90)), x, ligneY, largeurJour, hauteurLigne)
                End If
                ' Jour férié
                If joursFeries.Contains(dDate) Then
                    g.FillRectangle(New SolidBrush(Color.FromArgb(255, 160, 160)), x, ligneY, largeurJour, hauteurLigne)
                End If
            Next
        Next
    End Sub

    Private Function GetCouleurStatut(statut As String) As Color
        Select Case statut.ToUpper()
            Case "VALIDÉ" : Return Color.MediumSeaGreen
            Case "REFUSÉ" : Return Color.IndianRed
            Case Else : Return Color.Orange
        End Select
    End Function

    ' ===================== TOOLTIP =====================

    Private Sub panelContent_MouseMove(sender As Object, e As MouseEventArgs)
        Dim pt As Point = New Point(e.X, e.Y - panelContent.AutoScrollPosition.Y)
        ' Vérifier si on est sur un bloc de congé
        For Each kv In blocsVisuels
            If kv.Key.Contains(pt) Then
                Dim d = kv.Value
                tooltip.SetToolTip(panelContent, $"{d.TypeConge} {d.DateDebut:dd/MM/yyyy} → {d.DateFin:dd/MM/yyyy} ({d.Statut})")
                Return
            End If
        Next

        ' Sinon, vérifier les jours fériés et week-end
        Dim annee As Integer = CInt(comboAnnee.SelectedItem)
        Dim mois As Integer = comboMois.SelectedIndex + 1
        Dim nbJours As Integer = Date.DaysInMonth(annee, mois)
        Dim largeurJour As Single = (panelContent.Width - largeurNom - marginLeft) / nbJours

        For j = 1 To nbJours
            Dim x As Single = marginLeft + largeurNom + (j - 1) * largeurJour
            Dim jourRect As New RectangleF(x, 0, largeurJour, panelContent.Height)
            If jourRect.Contains(pt) Then
                Dim dateHover As New Date(annee, mois, j)
                If joursFeries.Contains(dateHover) Then
                    tooltip.SetToolTip(panelContent, $"Jour férié : {joursFeriesDict(dateHover)} ({dateHover:dd/MM/yyyy})")
                ElseIf dateHover.DayOfWeek = DayOfWeek.Saturday OrElse dateHover.DayOfWeek = DayOfWeek.Sunday Then
                    tooltip.SetToolTip(panelContent, $"Week-end ({dateHover:dd/MM/yyyy})")
                Else
                    tooltip.SetToolTip(panelContent, "")
                End If
                Return
            End If
        Next

        ' Si rien n’est trouvé
        tooltip.SetToolTip(panelContent, "")
    End Sub
    Private Sub DessinerContent()
        ' 🔥 Calcul de la hauteur totale du contenu
        Dim hauteurTotale As Integer = operateurs.Count * hauteurLigne + paddingHautListe

        ' 🔥 IMPORTANT : activer le scroll vertical
        panelContent.AutoScrollMinSize = New Size(0, hauteurTotale)

        panelContent.Invalidate()
    End Sub
End Class