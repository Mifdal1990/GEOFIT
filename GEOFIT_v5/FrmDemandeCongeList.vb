Imports Npgsql
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Collections

Public Class FrmDemandeCongeList
    Inherits BaseFormModern

    ' ================== VARIABLES ==================
    Private _idOperateur As Integer
    Private lvDemandes As ListView
    Private cmbStatut As ComboBox

    Private btnFiltrer As Button

    ' PANEL 3D
    Private pnl3D As Panel
    Private panelLegend As FlowLayoutPanel


    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button

    ' ================== CONSTRUCTEUR ==================
    Public Sub New(idOperateur As Integer)
        MyBase.New()
        _idOperateur = idOperateur

        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(idOperateur)
        SetHeader("Liste des Demandes de Congé", nomComplet)

        ThemeManager.ApplyFormTheme(Me)

        InitializeControls()
        ChargerDemandes()

        CreerOverlayAide()  ' Toujours créer l'overlay avant le bouton
        CreerBoutonAide()   ' Ensuite créer le bouton Aide

    End Sub

    ' ================== INITIALISATION CONTROLES ==================
    Private Sub InitializeControls()
        Me.Text = "Liste des Demandes de Congé"
        Me.Size = New Size(1000, 600)
        Me.StartPosition = FormStartPosition.CenterScreen

        ' ================== PANEL 3D ==================
        pnl3D = New Panel With {
            .Size = New Size(940, 520),
            .BackColor = Color.Gray,
            .BorderStyle = BorderStyle.None ' On dessine la bordure manuellement
        }
        ' Ajouter le panel avant Paint
        Me.Controls.Add(pnl3D)

        ' CENTRER PANEL
        pnl3D.Left = (Me.ClientSize.Width - pnl3D.Width) \ 2
        pnl3D.Top = (Me.ClientSize.Height - pnl3D.Height) \ 2

        ' GESTION REDIMENSIONNEMENT FORM
        AddHandler Me.Resize, Sub(sender As Object, e As EventArgs)
                                  pnl3D.Left = (Me.ClientSize.Width - pnl3D.Width) \ 2
                                  pnl3D.Top = (Me.ClientSize.Height - pnl3D.Height) \ 2
                              End Sub

        ' DESSIN BORDURE 3D ET OMBRE
        AddHandler pnl3D.Paint, Sub(sender As Object, e As PaintEventArgs)
                                    ' Bordure flottante 3D
                                    Dim rect As Rectangle = pnl3D.ClientRectangle
                                    rect.Inflate(-2, -2)
                                    ControlPaint.DrawBorder(e.Graphics, rect, Color.Gray, ButtonBorderStyle.Solid)

                                    ' Ombre 3D
                                    Using shadowBrush As New SolidBrush(Color.FromArgb(80, Color.Black))
                                        e.Graphics.FillRectangle(shadowBrush, pnl3D.Width - 10, 5, 10, pnl3D.Height - 5)
                                        e.Graphics.FillRectangle(shadowBrush, 5, pnl3D.Height - 10, pnl3D.Width - 5, 10)
                                    End Using
                                End Sub

        ' ================== MARGES INTERNES ==================
        Dim marginTop As Integer = 20
        Dim marginLeft As Integer = 20
        Dim spacingX As Integer = 10
        Dim spacingY As Integer = 10

        ' ===== COMBOBOX STATUT =====
        cmbStatut = New ComboBox With {
            .Size = New Size(150, 25),
            .DropDownStyle = ComboBoxStyle.DropDownList
        }
        cmbStatut.Items.AddRange(New String() {"TOUS", "VALIDÉ", "REFUSÉ", "EN_ATTENTE"})
        cmbStatut.SelectedIndex = 0
        cmbStatut.Location = New Point(marginLeft, marginTop)
        pnl3D.Controls.Add(cmbStatut)


        ' ===== BOUTON FILTRER =====
        btnFiltrer = New Button With {
            .Size = New Size(100, 30),
            .Text = "Filtrer",
            .BackColor = Color.Gold,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 14, FontStyle.Bold)
        }
        btnFiltrer.Location = New Point(marginLeft + cmbStatut.Width + spacingX * 3, marginTop - 4)
        AddHandler btnFiltrer.Click, Sub(sender As Object, e As EventArgs)
                                         Dim statut As String = If(cmbStatut.SelectedItem IsNot Nothing, cmbStatut.SelectedItem.ToString(), "TOUS")

                                         ' Charger uniquement selon le statut
                                         ChargerDemandes(statut)
                                     End Sub

        pnl3D.Controls.Add(btnFiltrer)
        CreerLegende()

        ' ===== LISTVIEW =====
        lvDemandes = New ListView With {
    .View = View.Details,
    .FullRowSelect = True,
    .BackColor = Color.DarkGray,
    .GridLines = True,
    .Sorting = SortOrder.None
}

        lvDemandes.Location = New Point(marginLeft, marginTop + cmbStatut.Height + spacingY)
        lvDemandes.Size = New Size(pnl3D.Width - marginLeft * 2, pnl3D.Height - (marginTop + cmbStatut.Height + spacingY) - marginTop)

        lvDemandes.Columns.Add("Type Congé", 120)
        lvDemandes.Columns.Add("Début", 100)
        lvDemandes.Columns.Add("Fin", 100)
        lvDemandes.Columns.Add("Option", 80)
        lvDemandes.Columns.Add("Statut", 100)
        lvDemandes.Columns.Add("Date Demande", 100)
        lvDemandes.Columns.Add("Date Validation", 120)
        lvDemandes.Columns.Add("Responsable", 150)
        lvDemandes.Columns.Add("Période (jours)", 80)

        AddHandler lvDemandes.ColumnClick, AddressOf lvDemandes_ColumnClick

        pnl3D.Controls.Add(lvDemandes)
    End Sub

    Private Sub InitializeComponent()
        panelFooter.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTime
        ' 
        lblTime.Text = "14:14:33"
        ' 
        ' FrmDemandeCongeList
        ' 
        ClientSize = New Size(900, 600)
        Name = "FrmDemandeCongeList"
        panelFooter.ResumeLayout(False)
        ResumeLayout(False)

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
"GUIDE D’UTILISATION - LISTE DES DEMANDES DE CONGÉ" & vbCrLf & vbCrLf &
"1. Consultation des demandes :" & vbCrLf &
"   - Le tableau affiche toutes vos demandes de congé." & vbCrLf &
"   - Chaque ligne correspond à une demande enregistrée." & vbCrLf &
"2. Informations affichées :" & vbCrLf &
"   - Type de congé" & vbCrLf &
"   - Date début et date fin" & vbCrLf &
"   - Option (journée / demi-journée)" & vbCrLf &
"   - Statut (Validé, Refusé, En attente)" & vbCrLf &
"   - Date de demande et date de validation" & vbCrLf &
"   - Responsable" & vbCrLf &
"   - Période (jours travaillés)" & vbCrLf &
"3. Filtrer les demandes :" & vbCrLf &
"   - Sélectionnez un statut dans la liste (TOUS, VALIDÉ, REFUSÉ, EN_ATTENTE)." & vbCrLf &
"   - Cliquez sur le bouton 'Filtrer' pour afficher les résultats." & vbCrLf &
"4. Comprendre les couleurs :" & vbCrLf &
"   - Vert : Demande validée" & vbCrLf &
"   - Rouge : Demande refusée" & vbCrLf &
"   - Jaune : Demande en attente" & vbCrLf &
"5. Trier les données :" & vbCrLf &
"   - Cliquez sur le titre d’une colonne pour trier les données." & vbCrLf &
"   - Cliquez une deuxième fois pour inverser le tri." & vbCrLf &
"6. Calcul automatique :" & vbCrLf &
"   - La colonne 'Période (jours)' est calculée automatiquement." & vbCrLf &
"   - Les week-ends et jours fériés sont exclus du calcul." & vbCrLf &
"⚠️ Utilisez le filtre pour faciliter la recherche des demandes." & vbCrLf &
"✔️ Cliquez sur les colonnes pour organiser les informations selon vos besoins."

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
    Private Function CreateLegendItem(couleur As Color, texte As String) As Panel

        Dim panelItem As New Panel
        panelItem.Width = 140
        panelItem.Height = 24
        panelItem.Margin = New Padding(8, 2, 8, 2)
        panelItem.BackColor = Color.Transparent

        ' carré couleur
        Dim colorBox As New Panel
        colorBox.Width = 16
        colorBox.Height = 16
        colorBox.BackColor = couleur
        colorBox.Left = 2
        colorBox.Top = 4
        colorBox.BorderStyle = BorderStyle.FixedSingle

        ' texte
        Dim lbl As New Label
        lbl.Text = texte
        lbl.ForeColor = Color.Black
        lbl.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lbl.AutoSize = True
        lbl.Left = 24
        lbl.Top = 3

        panelItem.Controls.Add(colorBox)
        panelItem.Controls.Add(lbl)

        Return panelItem

    End Function
    Private Sub CreerLegende()

        panelLegend = New FlowLayoutPanel

        panelLegend.Left = btnFiltrer.Right + 20
        panelLegend.Top = cmbStatut.Top
        panelLegend.Height = 30
        panelLegend.Width = 450
        panelLegend.BackColor = Color.Transparent
        panelLegend.FlowDirection = FlowDirection.LeftToRight
        panelLegend.WrapContents = False

        panelLegend.Controls.Add(CreateLegendItem(Color.LightGreen, "Validé"))
        panelLegend.Controls.Add(CreateLegendItem(Color.LightCoral, "Refusé"))
        panelLegend.Controls.Add(CreateLegendItem(Color.LightYellow, "En attente"))

        pnl3D.Controls.Add(panelLegend)

    End Sub
    ' ================== CHARGEMENT DES DONNÉES ==================
    Private Sub ChargerDemandes(Optional statut As String = "")

        lvDemandes.Items.Clear()

        Try
            Using con As NpgsqlConnection = DbConnection.GetConnection()
                con.Open()

                ' Requête SQL avec calcul des jours ouvrés via PostgreSQL
                Dim sql As String = "SELECT d.type_conge, d.date_debut, d.date_fin, d.option_conge, d.statut, d.date_demande, " &
                                "v.date_validation, r.nom || ' ' || r.prenom AS nom_responsable, " &
                                "(SELECT COUNT(*) FROM generate_series(d.date_debut, d.date_fin, interval '1 day') AS jour " &
                                " WHERE EXTRACT(ISODOW FROM jour) < 6 " &
                                " AND NOT EXISTS (SELECT 1 FROM public.jours_feries jf WHERE jf.date_ferie = jour::date)) AS periode_jours " &
                                "FROM public.demande_conge d " &
                                "LEFT JOIN public.validation_conge v ON d.id_demande = v.id_demande " &
                                "LEFT JOIN public.operateur r ON d.id_responsable = r.id_operateur " &
                                "WHERE d.id_operateur = @idOperateur"

                If Not String.IsNullOrEmpty(statut) AndAlso statut <> "TOUS" Then
                    sql &= " AND UPPER(d.statut) = UPPER(@statut)"
                End If

                Using cmd As New NpgsqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@idOperateur", _idOperateur)

                    If Not String.IsNullOrEmpty(statut) AndAlso statut <> "TOUS" Then
                        cmd.Parameters.AddWithValue("@statut", statut)
                    End If

                    Using reader As NpgsqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            ' Création de l'item principal (Type de congé)
                            Dim item As New ListViewItem(reader("type_conge").ToString())

                            ' Ajout des sous-items de base
                            item.SubItems.Add(FormatDate(reader("date_debut")))
                            item.SubItems.Add(FormatDate(reader("date_fin")))
                            item.SubItems.Add(reader("option_conge").ToString())
                            item.SubItems.Add(reader("statut").ToString())
                            item.SubItems.Add(FormatDate(reader("date_demande")))
                            item.SubItems.Add(If(IsDBNull(reader("date_validation")), "", FormatDate(reader("date_validation"))))
                            item.SubItems.Add(reader("nom_responsable").ToString())

                            ' --- CALCUL DE LA PÉRIODE (POINTS) ---
                            Dim nbJoursOuvres As Integer = 0
                            If Not IsDBNull(reader("periode_jours")) Then
                                nbJoursOuvres = CInt(reader("periode_jours"))
                            End If

                            Dim optionTxt As String = reader("option_conge").ToString().Trim().ToUpper()
                            Dim coefficient As Double

                            ' Structure IF/ELSE propre pour éviter l'erreur de compilation
                            If optionTxt.Contains("DEMI") Then
                                coefficient = 0.55
                            Else
                                coefficient = 1.1
                            End If

                            Dim totalPoints As Double = nbJoursOuvres * coefficient

                            ' Affichage forcé à 2 chiffres après la virgule
                            item.SubItems.Add(totalPoints.ToString("N2"))

                            ' --- GESTION DES COULEURS ---
                            Dim statutLigne As String = reader("statut").ToString().ToUpper()
                            Select Case statutLigne
                                Case "VALIDÉ", "VALIDE"
                                    item.BackColor = Color.LightGreen
                                Case "REFUSÉ", "REFUSE"
                                    item.BackColor = Color.LightCoral
                                Case "EN_ATTENTE"
                                    item.BackColor = Color.LightYellow
                                Case Else
                                    item.BackColor = Color.White
                            End Select

                            ' Ajout de la ligne au ListView
                            lvDemandes.Items.Add(item)
                        End While
                    End Using
                End Using
            End Using

            ' Ajustement automatique des colonnes
            For Each col As ColumnHeader In lvDemandes.Columns
                col.Width = -2
            Next

        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    ' ================== TRI ==================
    Private sortColumn As Integer = -1
    Private Sub lvDemandes_ColumnClick(sender As Object, e As ColumnClickEventArgs)
        If e.Column <> sortColumn Then
            sortColumn = e.Column
            lvDemandes.Sorting = SortOrder.Ascending
        Else
            lvDemandes.Sorting = If(lvDemandes.Sorting = SortOrder.Ascending, SortOrder.Descending, SortOrder.Ascending)
        End If
        lvDemandes.ListViewItemSorter = New ListViewItemComparer(e.Column, lvDemandes.Sorting)
        lvDemandes.Sort()
    End Sub

    ' ================== FORMAT DATE ==================
    Private Function FormatDate(value As Object) As String
        If value Is Nothing OrElse value Is DBNull.Value Then Return ""
        Dim dt As DateTime
        If DateTime.TryParse(value.ToString(), dt) Then Return dt.ToString("dd/MM/yyyy")
        Return ""
    End Function

    Private Sub FrmDemandeCongeList_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class

' ================== COMPARATEUR POUR TRI ==================
Public Class ListViewItemComparer
    Implements IComparer

    Private col As Integer
    Private order As SortOrder

    Public Sub New(column As Integer, sortOrder As SortOrder)
        col = column
        order = sortOrder
    End Sub

    Public Function Compare(x As Object, y As Object) As Integer Implements IComparer.Compare
        Dim itemX As ListViewItem = CType(x, ListViewItem)
        Dim itemY As ListViewItem = CType(y, ListViewItem)
        Dim result As Integer

        Dim dtX, dtY As Date
        If Date.TryParse(itemX.SubItems(col).Text, dtX) AndAlso Date.TryParse(itemY.SubItems(col).Text, dtY) Then
            result = Date.Compare(dtX, dtY)
        ElseIf IsNumeric(itemX.SubItems(col).Text) AndAlso IsNumeric(itemY.SubItems(col).Text) Then
            result = CDbl(itemX.SubItems(col).Text).CompareTo(CDbl(itemY.SubItems(col).Text))
        Else
            result = String.Compare(itemX.SubItems(col).Text, itemY.SubItems(col).Text)
        End If

        If order = SortOrder.Descending Then result = -result
        Return result
    End Function
End Class
