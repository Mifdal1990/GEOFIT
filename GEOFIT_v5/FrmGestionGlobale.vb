Imports Npgsql
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FrmGestionGlobale
    Inherits BaseFormModern

    ' ================== VARIABLES ==================
    Private dgvNomActiviter As New DataGridView()
    Private dgvSite As New DataGridView()
    Private dgvEtablissement As New DataGridView()
    Private dgvUO As New DataGridView()
    Private dgvTypeConge As New DataGridView()

    Private txtNomActiviter As New TextBox()
    Private txtNomSite As New TextBox()
    Private txtNomEtablissement As New TextBox()
    Private txtUO As New TextBox()
    Private txtTypeConge As New TextBox()

    Private btnAjouterNom As New Button()
    Private btnModifierNom As New Button()
    Private btnSupprimerNom As New Button()

    Private btnAjouterSite As New Button()
    Private btnModifierSite As New Button()
    Private btnSupprimerSite As New Button()

    Private btnAjouterEtab As New Button()
    Private btnModifierEtab As New Button()
    Private btnSupprimerEtab As New Button()

    Private btnAjouterUO As New Button()
    Private btnModifierUO As New Button()
    Private btnSupprimerUO As New Button()

    Private btnAjouterConge As New Button()
    Private btnModifierConge As New Button()
    Private btnSupprimerConge As New Button()

    Private idNomActiviter As Integer = -1
    Private idSite As Integer = -1
    Private idEtablissement As Integer = -1
    Private idUO As Integer = -1
    Private idTypeConge As Integer = -1
    Private id_Operateur As Integer

    Private panelMain As New Panel()

    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button
    Private dgvService As New DataGridView()
    Private txtService As New TextBox()

    Private btnAjouterService As New Button()
    Private btnModifierService As New Button()
    Private btnSupprimerService As New Button()

    Private idService As Integer = -1
    Private onglets As TabControl

    ' ================== CONSTRUCTEUR ==================
    Public Sub New(id_Operateur As Integer)
        MyBase.New()
        Me.id_Operateur = id_Operateur
        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(id_Operateur)
        SetHeader("Gestion Globale", nomComplet)

        InitialiserUI()
        ChargerDonneesNomActiviter()
        ChargerDonneesSite()
        ChargerDonneesEtablissement()
        ChargerDonneesUO()
        ChargerDonneesTypeConge()
        ChargerDonneesService()
        ThemeManager.ApplyFormTheme(Me)
        AddHandler Me.Resize, AddressOf FrmGestionGlobale_Resize
        CreerOverlayAide()  ' Toujours créer l'overlay avant le bouton
        CreerBoutonAide()   ' Ensuite créer le bouton Aide



    End Sub
    Private Sub ChargerDonneesService()
        ChargerData("SELECT id_service, nom_service FROM public.service ORDER BY id_service", dgvService)
    End Sub
    Private Sub dgvService_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        GestionCellClick(e, dgvService, idService, txtService, "id_service", "nom_service")
    End Sub
    Private Sub AjouterService(sender As Object, e As EventArgs)
        AjouterElement("service", "nom_service", txtService, AddressOf ChargerDonneesService)
    End Sub

    Private Sub ModifierService(sender As Object, e As EventArgs)
        ModifierElement("service", idService, "nom_service", txtService, AddressOf ChargerDonneesService, "id_service")
    End Sub

    Private Sub SupprimerService(sender As Object, e As EventArgs)
        SupprimerElement("service", idService, txtService, AddressOf ChargerDonneesService, "id_service")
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
"GUIDE D’UTILISATION DU FORMULAIRE DE GESTION GLOBALE" & vbCrLf & vbCrLf &
"1. Le formulaire contient plusieurs onglets pour gérer différentes entités :" & vbCrLf &
"   - Onglet Activité" & vbCrLf &
"   - Onglet Site" & vbCrLf &
"   - Onglet Etablissement" & vbCrLf &
"   - Onglet Unité d’Œuvre (UO)" & vbCrLf &
"   - Onglet Type de Congé" & vbCrLf & vbCrLf &
"2. Pour chaque onglet :" & vbCrLf &
"   - Le tableau (DataGridView) affiche la liste des éléments existants." & vbCrLf &
"   - Le champ texte permet de saisir ou modifier le nom de l’élément." & vbCrLf &
"   - Trois boutons sont disponibles :" & vbCrLf &
"     • Ajouter : Crée un nouvel élément avec le nom saisi." & vbCrLf &
"     • Modifier : Applique les modifications à l’élément sélectionné." & vbCrLf &
"     • Supprimer : Supprime l’élément sélectionné." & vbCrLf & vbCrLf &
"3. Utilisation du tableau :" & vbCrLf &
"   - Cliquez sur une ligne pour charger ses valeurs dans le champ texte." & vbCrLf &
"   - Le bouton Modifier et Supprimer s’appliquent à l’élément sélectionné." & vbCrLf & vbCrLf &
"4. Ajouter un élément :" & vbCrLf &
"   - Saisissez le nom dans le champ texte." & vbCrLf &
"   - Cliquez sur 'Ajouter'." & vbCrLf &
"   - L’élément apparaît immédiatement dans le tableau." & vbCrLf & vbCrLf &
"5. Modifier un élément :" & vbCrLf &
"   - Sélectionnez la ligne dans le tableau." & vbCrLf &
"   - Les valeurs apparaissent automatiquement dans le champ texte." & vbCrLf &
"   - Modifiez le nom et cliquez sur 'Modifier'." & vbCrLf & vbCrLf &
"6. Supprimer un élément :" & vbCrLf &
"   - Sélectionnez la ligne à supprimer dans le tableau." & vbCrLf &
"   - Cliquez sur 'Supprimer'." & vbCrLf & vbCrLf &
"7. Redimensionnement :" & vbCrLf &
"   - Le formulaire reste centré à l’écran automatiquement." & vbCrLf &
"   - Les tableaux et boutons s’ajustent à la taille de la fenêtre." & vbCrLf & vbCrLf &
"8. Messages d’erreur :" & vbCrLf &
"   - Les erreurs liées à la base de données s’affichent via une MessageBox." & vbCrLf &
"   - Si un champ est vide lors de l’ajout, l’opération est ignorée." & vbCrLf & vbCrLf &
"⚠️ Suivez l’ordre des étapes pour un usage correct et pour éviter toute perte de données."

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


    ' ================== UI ==================
    Private Sub InitialiserUI()
        ' ========== Panel principal ==========
        panelMain.Size = New Size(900, 600)
        panelMain.BackColor = Color.WhiteSmoke
        panelMain.Anchor = AnchorStyles.None
        Me.Controls.Add(panelMain)
        CenterPanel()

        ' ========== TabControl ==========
        onglets = New TabControl With {.Dock = DockStyle.Fill}
        panelMain.Controls.Add(onglets)

        Dim tabService As New TabPage("Service MAROC")
        onglets.TabPages.Add(tabService)

        AjouterOnglet(tabService, dgvService, txtService,
              btnAjouterService, btnModifierService, btnSupprimerService,
              AddressOf dgvService_CellClick,
              AddressOf AjouterService,
              AddressOf ModifierService,
              AddressOf SupprimerService)

        ' ================= Onglet NomActiviter =================
        Dim tabNom As New TabPage("Activité")
        onglets.TabPages.Add(tabNom)
        AjouterOnglet(tabNom, dgvNomActiviter, txtNomActiviter, btnAjouterNom, btnModifierNom, btnSupprimerNom,
                      AddressOf dgvNomActiviter_CellClick, AddressOf AjouterNomActiviter, AddressOf ModifierNomActiviter, AddressOf SupprimerNomActiviter)

        ' ================= Onglet Site =================
        Dim tabSite As New TabPage("Site")
        onglets.TabPages.Add(tabSite)
        AjouterOnglet(tabSite, dgvSite, txtNomSite, btnAjouterSite, btnModifierSite, btnSupprimerSite,
                      AddressOf dgvSite_CellClick, AddressOf AjouterSite, AddressOf ModifierSite, AddressOf SupprimerSite)

        ' ================= Onglet Etablissement =================
        Dim tabEtab As New TabPage("SERVICE FRANCE")
        onglets.TabPages.Add(tabEtab)
        AjouterOnglet(tabEtab, dgvEtablissement, txtNomEtablissement, btnAjouterEtab, btnModifierEtab, btnSupprimerEtab,
                      AddressOf dgvEtablissement_CellClick, AddressOf AjouterEtablissement, AddressOf ModifierEtablissement, AddressOf SupprimerEtablissement)

        ' ================= Onglet UO =================
        Dim tabUO As New TabPage("Unité Oeuvre")
        onglets.TabPages.Add(tabUO)
        AjouterOnglet(tabUO, dgvUO, txtUO, btnAjouterUO, btnModifierUO, btnSupprimerUO,
                      AddressOf dgvUO_CellClick, AddressOf AjouterUO, AddressOf ModifierUO, AddressOf SupprimerUO)

        ' ================= Onglet TypeConge =================
        Dim tabConge As New TabPage("Type de Congé")
        onglets.TabPages.Add(tabConge)
        AjouterOnglet(tabConge, dgvTypeConge, txtTypeConge, btnAjouterConge, btnModifierConge, btnSupprimerConge,
                      AddressOf dgvTypeConge_CellClick, AddressOf AjouterTypeConge, AddressOf ModifierTypeConge, AddressOf SupprimerTypeConge)
    End Sub

    ' ================== Méthode générique pour ajouter un onglet ==================
    Private Sub AjouterOnglet(tab As TabPage, dgv As DataGridView, txt As TextBox,
                              btnAj As Button, btnMod As Button, btnSup As Button,
                              dgvClickHandler As DataGridViewCellEventHandler,
                              ajouterHandler As EventHandler, modifierHandler As EventHandler, supprimerHandler As EventHandler)

        Dim table As New TableLayoutPanel With {.Dock = DockStyle.Fill, .RowCount = 5, .ColumnCount = 1}
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 20))
        table.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        table.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        table.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 20))
        tab.Controls.Add(table)

        dgv.Height = 250
        dgv.Width = 800
        dgv.Anchor = AnchorStyles.None
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        StyleDataGrid(dgv)
        table.Controls.Add(dgv)

        txt.Width = 300
        txt.Anchor = AnchorStyles.None
        table.Controls.Add(txt)

        Dim flow As New FlowLayoutPanel With {.FlowDirection = FlowDirection.LeftToRight, .AutoSize = True, .Anchor = AnchorStyles.None}
        flow.Controls.Add(btnAj)
        flow.Controls.Add(btnMod)
        flow.Controls.Add(btnSup)
        table.Controls.Add(flow)

        StyleButton(btnAj, "Ajouter")
        StyleButton(btnMod, "Modifier")
        StyleButton(btnSup, "Supprimer")

        AddHandler dgv.CellClick, dgvClickHandler
        AddHandler btnAj.Click, ajouterHandler
        AddHandler btnMod.Click, modifierHandler
        AddHandler btnSup.Click, supprimerHandler
    End Sub

    ' ================== STYLING ==================
    Private Sub StyleButton(btn As Button, text As String)
        btn.Text = text
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = Color.FromArgb(52, 152, 219)
        btn.ForeColor = Color.White
        btn.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        btn.Height = 35
        btn.Width = 100
    End Sub

    Private Sub StyleDataGrid(dgv As DataGridView)
        dgv.EnableHeadersVisualStyles = False
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219)
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgv.RowTemplate.Height = 30
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.MultiSelect = False
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    ' ================== CENTER PANEL ==================
    Private Sub CenterPanel()
        panelMain.Location = New Point((Me.ClientSize.Width - panelMain.Width) \ 2,
                                       (Me.ClientSize.Height - panelMain.Height) \ 2)
    End Sub

    Private Sub FrmGestionGlobale_Resize(sender As Object, e As EventArgs)
        CenterPanel()
    End Sub

    ' ================== LOAD DATA ==================
    Private Sub ChargerDonneesNomActiviter()
        ChargerData("SELECT id_activite_ref, nomactiviter FROM public.nomactiviter ORDER BY id_activite_ref", dgvNomActiviter)
    End Sub

    Private Sub ChargerDonneesSite()
        ChargerData("SELECT id_site, nom_site FROM public.site ORDER BY id_site", dgvSite)
    End Sub

    Private Sub ChargerDonneesEtablissement()
        ChargerData("SELECT id_etablissement, nom_etablissement FROM public.etablissement ORDER BY id_etablissement", dgvEtablissement)
    End Sub

    Private Sub ChargerDonneesUO()
        ChargerData("SELECT id_unite, nom_unite FROM public.unite_oeuvre ORDER BY id_unite", dgvUO)
    End Sub

    Private Sub ChargerDonneesTypeConge()
        ChargerData("SELECT ID, Nom FROM public.TypeConge ORDER BY ID", dgvTypeConge)
    End Sub

    Private Sub ChargerData(query As String, dgv As DataGridView)
        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()
                Dim da As New NpgsqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                dgv.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    ' ================== CELLCLICK ==================
    Private Sub dgvNomActiviter_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        GestionCellClick(e, dgvNomActiviter, idNomActiviter, txtNomActiviter, "id_activite_ref", "nomactiviter")
    End Sub

    Private Sub dgvSite_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        GestionCellClick(e, dgvSite, idSite, txtNomSite, "id_site", "nom_site")
    End Sub

    Private Sub dgvEtablissement_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        GestionCellClick(e, dgvEtablissement, idEtablissement, txtNomEtablissement, "id_etablissement", "nom_etablissement")
    End Sub

    Private Sub dgvUO_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        GestionCellClick(e, dgvUO, idUO, txtUO, "id_unite", "nom_unite")
    End Sub

    Private Sub dgvTypeConge_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        GestionCellClick(e, dgvTypeConge, idTypeConge, txtTypeConge, "ID", "Nom")
    End Sub

    Private Sub GestionCellClick(e As DataGridViewCellEventArgs, dgv As DataGridView, ByRef id As Integer, txt As TextBox, idCol As String, nomCol As String)
        If e.RowIndex >= 0 Then
            Dim row = dgv.Rows(e.RowIndex)
            id = If(IsDBNull(row.Cells(idCol).Value), -1, Convert.ToInt32(row.Cells(idCol).Value))
            txt.Text = If(IsDBNull(row.Cells(nomCol).Value), "", row.Cells(nomCol).Value.ToString())
        End If
    End Sub

    ' ================== CRUD GÉNÉRIQUE ==================
    Private Sub AjouterElement(table As String, nomCol As String, txt As TextBox, recharger As Action)
        If txt.Text.Trim() = "" Then Exit Sub
        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()
            Dim query As String = $"INSERT INTO public.{table}({nomCol}) VALUES(@valeur)"
            Using cmd As New NpgsqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@valeur", txt.Text)
                cmd.ExecuteNonQuery()
            End Using
        End Using
        recharger()
        txt.Clear()
    End Sub

    Private Sub ModifierElement(table As String, id As Integer, nomCol As String, txt As TextBox, recharger As Action, idCol As String)
        If id = -1 Then Exit Sub
        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()
            Dim query As String = $"UPDATE public.{table} SET {nomCol}=@valeur WHERE {idCol}=@id"
            Using cmd As New NpgsqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@valeur", txt.Text)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using
        End Using
        recharger()
    End Sub

    Private Sub SupprimerElement(table As String, ByRef id As Integer, txt As TextBox, recharger As Action, idCol As String)
        If id = -1 Then Exit Sub
        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()
            Dim query As String = $"DELETE FROM public.{table} WHERE {idCol}=@id"
            Using cmd As New NpgsqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using
        End Using
        recharger()
        txt.Clear()
        id = -1
    End Sub

    ' ================== CRUD NomActiviter ==================
    Private Sub AjouterNomActiviter(sender As Object, e As EventArgs)
        AjouterElement("nomactiviter", "nomactiviter", txtNomActiviter, AddressOf ChargerDonneesNomActiviter)
    End Sub

    Private Sub ModifierNomActiviter(sender As Object, e As EventArgs)
        ModifierElement("nomactiviter", idNomActiviter, "nomactiviter", txtNomActiviter, AddressOf ChargerDonneesNomActiviter, "id_activite_ref")
    End Sub

    Private Sub SupprimerNomActiviter(sender As Object, e As EventArgs)
        SupprimerElement("nomactiviter", idNomActiviter, txtNomActiviter, AddressOf ChargerDonneesNomActiviter, "id_activite_ref")
    End Sub

    ' ================== CRUD Site ==================
    Private Sub AjouterSite(sender As Object, e As EventArgs)
        AjouterElement("site", "nom_site", txtNomSite, AddressOf ChargerDonneesSite)
    End Sub

    Private Sub ModifierSite(sender As Object, e As EventArgs)
        ModifierElement("site", idSite, "nom_site", txtNomSite, AddressOf ChargerDonneesSite, "id_site")
    End Sub

    Private Sub SupprimerSite(sender As Object, e As EventArgs)
        SupprimerElement("site", idSite, txtNomSite, AddressOf ChargerDonneesSite, "id_site")
    End Sub

    ' ================== CRUD Etablissement ==================
    Private Sub AjouterEtablissement(sender As Object, e As EventArgs)
        AjouterElement("etablissement", "nom_etablissement", txtNomEtablissement, AddressOf ChargerDonneesEtablissement)
    End Sub

    Private Sub ModifierEtablissement(sender As Object, e As EventArgs)
        ModifierElement("etablissement", idEtablissement, "nom_etablissement", txtNomEtablissement, AddressOf ChargerDonneesEtablissement, "id_etablissement")
    End Sub

    Private Sub SupprimerEtablissement(sender As Object, e As EventArgs)
        SupprimerElement("etablissement", idEtablissement, txtNomEtablissement, AddressOf ChargerDonneesEtablissement, "id_etablissement")
    End Sub

    ' ================== CRUD UO ==================
    Private Sub AjouterUO(sender As Object, e As EventArgs)
        AjouterElement("unite_oeuvre", "nom_unite", txtUO, AddressOf ChargerDonneesUO)
    End Sub

    Private Sub ModifierUO(sender As Object, e As EventArgs)
        ModifierElement("unite_oeuvre", idUO, "nom_unite", txtUO, AddressOf ChargerDonneesUO, "id_unite")
    End Sub

    Private Sub SupprimerUO(sender As Object, e As EventArgs)
        SupprimerElement("unite_oeuvre", idUO, txtUO, AddressOf ChargerDonneesUO, "id_unite")
    End Sub

    ' ================== CRUD TypeConge ==================
    Private Sub AjouterTypeConge(sender As Object, e As EventArgs)
        AjouterElement("TypeConge", "Nom", txtTypeConge, AddressOf ChargerDonneesTypeConge)
    End Sub

    Private Sub ModifierTypeConge(sender As Object, e As EventArgs)
        ModifierElement("TypeConge", idTypeConge, "Nom", txtTypeConge, AddressOf ChargerDonneesTypeConge, "ID")
    End Sub

    Private Sub SupprimerTypeConge(sender As Object, e As EventArgs)
        SupprimerElement("TypeConge", idTypeConge, txtTypeConge, AddressOf ChargerDonneesTypeConge, "ID")
    End Sub
End Class