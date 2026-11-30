Imports System.Drawing
Imports System.IO
Imports Npgsql
Imports Org.BouncyCastle.Asn1.Cmp

Public Class FrmProjetFacturation
    Inherits BaseFormModern

    Private id_Operateur As Integer
    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button

    Private dgvDetailsOverlay As DataGridView
    Private lblTitreOverlay As Label
    Private btnExportCSV As Button

    ' ================= CONSTRUCTEUR =================
    Public Sub New(id_Operateur As Integer)
        MyBase.New()

        Me.id_Operateur = id_Operateur

        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(id_Operateur)

        SetHeader("Facturation des Projets", nomComplet)

        InitializeComponent()
        ThemeManager.ApplyFormTheme(Me)

        AddHandler dgvProjets.DataBindingComplete, AddressOf dgvProjets_DataBindingComplete

        CreerOverlayAide()
        CreerBoutonAide()
    End Sub
    Private Sub CreerOverlayAide()

        panelOverlay = New Panel With {
        .Dock = DockStyle.Fill,
        .BackColor = Color.FromArgb(180, 30, 30, 30),
        .Visible = False
    }

        Me.Controls.Add(panelOverlay)
        panelOverlay.BringToFront()

        ' ===== TITRE =====
        lblTitreOverlay = New Label With {
        .Font = New Font("Segoe UI", 16, FontStyle.Bold),
        .ForeColor = Color.Black,
        .AutoSize = True,
        .Location = New Point(300, 120),
        .Text = "Détails"
    }

        ' ===== GRID =====
        dgvDetailsOverlay = New DataGridView With {
        .Width = 900,
        .Height = 400,
        .Location = New Point(300, 180),
        .BackgroundColor = Color.FromArgb(45, 45, 48),
        .BorderStyle = BorderStyle.None,
        .EnableHeadersVisualStyles = False,
        .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    }

        ' ===== BOUTON FERMER =====
        btnFermerOverlay = New Button With {
        .Text = "Retour",
        .Width = 120,
        .Height = 35,
        .BackColor = Color.FromArgb(0, 122, 204),
        .ForeColor = Color.White,
        .Location = New Point(750, 600)
    }

        AddHandler btnFermerOverlay.Click,
        Sub()
            panelOverlay.Visible = False
        End Sub

        ' =======================
        ' ✅ BOUTON EXPORT CSV (ICI)
        ' =======================
        btnExportCSV = New Button With {
        .Text = "Exporter CSV",
        .Width = 140,
        .Height = 35,
        .BackColor = Color.FromArgb(0, 122, 204),
        .ForeColor = Color.White,
        .FlatStyle = FlatStyle.Flat,
        .Location = New Point(600, 600)
    }

        AddHandler btnExportCSV.Click, AddressOf ExporterDetailsOverlayCSV

        ' ADD CONTROLS
        panelOverlay.Controls.Add(lblTitreOverlay)
        panelOverlay.Controls.Add(dgvDetailsOverlay)
        panelOverlay.Controls.Add(btnFermerOverlay)
        panelOverlay.Controls.Add(btnExportCSV)

    End Sub


    Private Sub CreerBoutonAide()
        btnAide = New Button With {
     .Text = "Détails",
     .Width = 80,
     .Height = 30,
     .BackColor = Color.FromArgb(39, 174, 96),
     .ForeColor = Color.White,                ' texte blanc
     .FlatStyle = FlatStyle.Flat,
     .Location = New Point(5, 115) ' Position à gauche
 }
        btnAide.FlatAppearance.BorderColor = Color.Gray

        AddHandler btnAide.Click, AddressOf BtnAide_Click

        Me.Controls.Add(btnAide)
        btnAide.BringToFront()
    End Sub


    ' ================= SAFE STRING =================
    Private Function SafeString(val As Object) As String
        If val Is Nothing OrElse val Is DBNull.Value Then Return ""
        Return val.ToString()
    End Function

    ' ================= CHARGER PROJETS =================
    ' ================= CHARGER PROJETS (FILTRE SUR DATE_SAISIE) =================
    Private Sub ChargerProjets()
        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                Using cmd As New NpgsqlCommand()
                    cmd.Connection = conn

                    ' ===== PRÉPARATION DU FILTRE SUR TEMPS_SAISIE (date_saisie) =====
                    Dim filtreTempsSaisie As String = ""

                    If cbMois.SelectedIndex > 0 Then
                        filtreTempsSaisie &= " AND EXTRACT(MONTH FROM date_saisie) = @mois"
                        cmd.Parameters.AddWithValue("@mois", cbMois.SelectedIndex)
                    End If

                    If cbAnnee.SelectedItem IsNot Nothing AndAlso cbAnnee.SelectedItem.ToString() <> "Toutes" Then
                        filtreTempsSaisie &= " AND EXTRACT(YEAR FROM date_saisie) = @annee"
                        cmd.Parameters.AddWithValue("@annee", Convert.ToInt32(cbAnnee.SelectedItem))
                    End If

                    ' ===== REQUÊTE SQL GROUPÉE PAR SOUS-LOT =====
                    ' On regroupe les données par Sous-Lot pour n'avoir qu'une seule ligne par SL
                    Dim sql As String = "
WITH GroupedData AS (
    SELECT 
        p.id_projet, 
        p.code_analytique, 
        p.nom_projet, 
        p.etablissement, 
        p.site AS Site, 
        l.id_lot, 
        COALESCE(l.nom,'') AS lot, 
        sl.id_sous_lot, 
        COALESCE(sl.nom,'') AS Sous_lot, 
        
        -- Sommes au niveau du Sous-Lot
        SUM(COALESCE(ts.total_heures, 0)) AS heures_reelles_sous_lot,
        SUM(COALESCE(ts.total_quantite, 0)) AS quantite_reelle_sous_lot,

        -- Calcul de la facturation totale du Sous-Lot
        SUM(
            CASE 
                WHEN a.unite_oeuvre <> 'Heure' THEN COALESCE(ts.total_quantite,0) * COALESCE(a.prix,0)
                ELSE COALESCE(ts.total_heures,0) * COALESCE(a.prix,0)
            END
        ) AS facturation_sous_lot,

        p.nombre_jours_prevu,
        p.statut AS statut_projet,
        p.date_fin_prevue,
        p.nom_responsable_france,
        p.email_responsable_france

    FROM public.projet p
    INNER JOIN public.lot l ON l.id_projet = p.id_projet
    INNER JOIN public.souslot sl ON sl.id_lot = l.id_lot AND sl.a_facturer = TRUE
    LEFT JOIN public.activite a ON a.id_sous_lot = sl.id_sous_lot
    LEFT JOIN (
        SELECT id_activite, SUM(heures_travaillees) AS total_heures, SUM(quantite_realisee) AS total_quantite
        FROM public.temps_saisie WHERE valide = true " & filtreTempsSaisie & " 
        GROUP BY id_activite
    ) ts ON ts.id_activite = a.id_activite
    
    GROUP BY 
        p.id_projet, p.code_analytique, p.nom_projet, p.etablissement, p.site, 
        l.id_lot, l.nom, sl.id_sous_lot, sl.nom, p.nombre_jours_prevu, 
        p.statut, p.date_fin_prevue, p.nom_responsable_france, p.email_responsable_france
)
SELECT 
    *,
    -- Calcul Facturation Totale Projet (Somme des sous-lots du projet)
    SUM(facturation_sous_lot) OVER (PARTITION BY id_projet) AS facturation_projet,
    -- Valeur totale projet
    SUM(heures_reelles_sous_lot + quantite_reelle_sous_lot) OVER (PARTITION BY id_projet) AS total_valeur_projet
FROM GroupedData 
WHERE facturation_sous_lot > 0"

                    ' ===== FILTRES DYNAMIQUES (CONSERVÉS) =====
                    If cbCodeAnalytique.SelectedIndex <> -1 AndAlso cbCodeAnalytique.SelectedValue IsNot Nothing Then
                        sql &= " AND code_analytique = @codeAnalytique"
                        cmd.Parameters.AddWithValue("@codeAnalytique", cbCodeAnalytique.SelectedValue.ToString())
                    End If

                    If cbProjet.SelectedIndex <> -1 AndAlso cbProjet.SelectedValue IsNot Nothing Then
                        sql &= " AND id_projet = @idProjet"
                        cmd.Parameters.AddWithValue("@idProjet", Convert.ToInt32(cbProjet.SelectedValue))
                    End If

                    If cbStatut.SelectedIndex > 0 Then
                        sql &= " AND statut_projet = @statut"
                        cmd.Parameters.AddWithValue("@statut", cbStatut.SelectedItem.ToString())
                    End If

                    If cbLot.SelectedIndex <> -1 AndAlso cbLot.SelectedValue IsNot Nothing Then
                        sql &= " AND id_lot = @idLot"
                        cmd.Parameters.AddWithValue("@idLot", Convert.ToInt32(cbLot.SelectedValue))
                    End If

                    If cbSousLot.SelectedIndex <> -1 AndAlso cbSousLot.SelectedValue IsNot Nothing Then
                        sql &= " AND id_sous_lot = @idSousLot"
                        cmd.Parameters.AddWithValue("@idSousLot", Convert.ToInt32(cbSousLot.SelectedValue))
                    End If

                    ' Note: Le filtre Activité est retiré car on travaille par Sous-Lot uniquement

                    sql &= " ORDER BY id_projet, id_lot, id_sous_lot;"
                    cmd.CommandText = sql

                    Dim dt As New DataTable()
                    Using da As New NpgsqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using

                    dgvProjets.DataSource = dt
                    AppliquerStyleGrid()

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement des données : " & ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub AppliquerStyleGrid()
        ' Cacher les IDs
        Dim hideCols = {"id_projet", "id_lot", "id_sous_lot", "id_activite"}
        For Each c In hideCols
            If dgvProjets.Columns.Contains(c) Then dgvProjets.Columns(c).Visible = False
        Next

        ' Renommer les en-têtes
        Dim headersMap As New Dictionary(Of String, String) From {
        {"heures_prevues_activite", "H. Prévues (Act.)"},
        {"heures_reelles_activite", "H. Réelles (Mois)"},
        {"quantite_reelle_activite", "Qté Réelle (Mois)"},
        {"prix_unitaire", "P.U."},
        {"facturation_activite", "Factu. Activité"},
        {"facturation_sous_lot", "TOTAL SOUS-LOT (€)"}, ' <-- Ajouté
        {"facturation_projet", "TOTAL PROJET (€)"},
        {"total_valeur_projet", "Volume Total (Projet)"}
    }

        For Each kvp In headersMap
            If dgvProjets.Columns.Contains(kvp.Key) Then
                dgvProjets.Columns(kvp.Key).HeaderText = kvp.Value
            End If
        Next

        ' Format Monétaire
        If dgvProjets.Columns.Contains("facturation_activite") Then
            dgvProjets.Columns("facturation_activite").DefaultCellStyle.Format = "N2"
        End If
        If dgvProjets.Columns.Contains("facturation_projet") Then
            dgvProjets.Columns("facturation_projet").DefaultCellStyle.Format = "N2"
        End If

        dgvProjets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
    End Sub
    ' ================= FONCTION D'ESCAPE CSV =================
    Private Function EscapeCsvValue(value As String) As String
        If value.Contains(";") Or value.Contains("""") Or value.Contains(vbCr) Or value.Contains(vbLf) Then
            value = """" & value.Replace("""", """""") & """"
        End If
        Return value
    End Function

    ' ================= COLORATION DES LIGNES =================
    Private Sub ColorerDataGridView()
        Dim aujourdHui As Date = Date.Today

        For Each row As DataGridViewRow In dgvProjets.Rows
            If row.IsNewRow Then Continue For

            Try
                Dim colorBack As Color = Color.LightGreen
                Dim colorFore As Color = Color.Black

                If dgvProjets.Columns.Contains("date_fin_prevue") Then
                    Dim dateFinObj = row.Cells("date_fin_prevue").Value
                    Dim dateFin As Date
                    If dateFinObj IsNot Nothing AndAlso Date.TryParse(dateFinObj.ToString(), dateFin) Then
                        Dim joursRestants As Integer = (dateFin - aujourdHui).Days
                        If joursRestants < 0 Then
                            colorBack = Color.IndianRed
                            colorFore = Color.White
                        ElseIf joursRestants <= 7 Then
                            colorBack = Color.Orange
                            colorFore = Color.Black
                        End If
                    End If
                End If

                row.DefaultCellStyle.BackColor = colorBack
                row.DefaultCellStyle.ForeColor = colorFore
            Catch ex As Exception
                row.DefaultCellStyle.BackColor = Color.Yellow
                row.DefaultCellStyle.ForeColor = Color.Black
            End Try
        Next
    End Sub

    ' ================= DATA BINDING COMPLETE =================
    Private Sub dgvProjets_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs)
        ColorerDataGridView()
    End Sub

    ' ================= REMPLIR FILTRES =================
    Private Sub RemplirFiltres()
        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()
            ' Codes analytiques
            Dim dtCodes As New DataTable
            Using daCodes As New NpgsqlDataAdapter("SELECT DISTINCT code_analytique FROM public.projet ORDER BY code_analytique;", conn)
                daCodes.Fill(dtCodes)
            End Using
            cbCodeAnalytique.DataSource = dtCodes
            cbCodeAnalytique.DisplayMember = "code_analytique"
            cbCodeAnalytique.ValueMember = "code_analytique"
            cbCodeAnalytique.SelectedIndex = -1
        End Using

        ' Statuts fixes
        cbStatut.Items.Clear()
        cbStatut.Items.Add("Tous")
        cbStatut.Items.Add("En cours")
        cbStatut.Items.Add("Terminé")
        cbStatut.Items.Add("Suspendu")
        cbStatut.SelectedIndex = 0

        ' Combos cascade initial
        MajComboProjets()
        MajComboLots()
        MajComboSousLots()
        MajComboActivites()

        ' Filtre mois/année
        RemplirComboMoisEtAnnee()

        ' Evenements cascade
        AddHandler cbCodeAnalytique.SelectedIndexChanged, Sub(sender, e)
                                                              MajComboProjets()
                                                              MajComboLots()
                                                              MajComboSousLots()
                                                              MajComboActivites()
                                                          End Sub
        AddHandler cbProjet.SelectedIndexChanged, Sub(sender, e)
                                                      MajComboLots()
                                                      MajComboSousLots()
                                                      MajComboActivites()
                                                  End Sub
        AddHandler cbLot.SelectedIndexChanged, Sub(sender, e)
                                                   MajComboSousLots()
                                                   MajComboActivites()
                                               End Sub
        AddHandler cbSousLot.SelectedIndexChanged, Sub(sender, e)
                                                       MajComboActivites()
                                                   End Sub
    End Sub

    ' ================= COMBOS CASCADE =================
    Private Sub MajComboProjets()
        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()
            Dim sql As String = "SELECT id_projet, nom_projet FROM public.projet WHERE 1=1"
            If cbCodeAnalytique.SelectedIndex <> -1 Then sql &= " AND code_analytique = @codeAnalytique"
            sql &= " ORDER BY nom_projet"
            Using cmd As New NpgsqlCommand(sql, conn)
                If cbCodeAnalytique.SelectedIndex <> -1 Then cmd.Parameters.AddWithValue("@codeAnalytique", cbCodeAnalytique.SelectedValue)
                Dim dt As New DataTable()
                Using da As New NpgsqlDataAdapter(cmd) : da.Fill(dt) : End Using
                cbProjet.DataSource = dt
                cbProjet.DisplayMember = "nom_projet"
                cbProjet.ValueMember = "id_projet"
                cbProjet.SelectedIndex = -1
            End Using
        End Using
    End Sub

    Private Sub MajComboLots()
        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()
            Dim sql As String = "SELECT id_lot, nom FROM public.lot WHERE 1=1"
            If cbProjet.SelectedIndex <> -1 Then sql &= " AND id_projet = @idProjet"
            sql &= " ORDER BY nom"
            Using cmd As New NpgsqlCommand(sql, conn)
                If cbProjet.SelectedIndex <> -1 Then cmd.Parameters.AddWithValue("@idProjet", cbProjet.SelectedValue)
                Dim dt As New DataTable()
                Using da As New NpgsqlDataAdapter(cmd) : da.Fill(dt) : End Using
                cbLot.DataSource = dt
                cbLot.DisplayMember = "nom"
                cbLot.ValueMember = "id_lot"
                cbLot.SelectedIndex = -1
            End Using
        End Using
    End Sub

    Private Sub MajComboSousLots()
        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()
            Dim sql As String = "SELECT id_sous_lot, nom FROM public.souslot WHERE 1=1"
            If cbLot.SelectedIndex <> -1 Then sql &= " AND id_lot = @idLot"
            sql &= " ORDER BY nom"
            Using cmd As New NpgsqlCommand(sql, conn)
                If cbLot.SelectedIndex <> -1 Then cmd.Parameters.AddWithValue("@idLot", cbLot.SelectedValue)
                Dim dt As New DataTable()
                Using da As New NpgsqlDataAdapter(cmd) : da.Fill(dt) : End Using
                cbSousLot.DataSource = dt
                cbSousLot.DisplayMember = "nom"
                cbSousLot.ValueMember = "id_sous_lot"
                cbSousLot.SelectedIndex = -1
            End Using
        End Using
    End Sub

    Private Sub MajComboActivites()
        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()
            Dim sql As String = "SELECT id_activite, nom FROM public.activite WHERE 1=1"
            If cbSousLot.SelectedIndex <> -1 Then sql &= " AND id_sous_lot = @idSousLot"
            sql &= " ORDER BY nom"
            Using cmd As New NpgsqlCommand(sql, conn)
                If cbSousLot.SelectedIndex <> -1 Then cmd.Parameters.AddWithValue("@idSousLot", cbSousLot.SelectedValue)
                Dim dt As New DataTable()
                Using da As New NpgsqlDataAdapter(cmd) : da.Fill(dt) : End Using
                cbActivite.DataSource = dt
                cbActivite.DisplayMember = "nom"
                cbActivite.ValueMember = "id_activite"
                cbActivite.SelectedIndex = -1
            End Using
        End Using
    End Sub

    ' ================= BOUTONS =================
    Private Sub btnFiltrer_Click(sender As Object, e As EventArgs) Handles btnFiltrer.Click
        ChargerProjets()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles Button1.Click
        cbCodeAnalytique.SelectedIndex = -1
        cbProjet.SelectedIndex = -1
        cbLot.SelectedIndex = -1
        cbSousLot.SelectedIndex = -1
        cbActivite.SelectedIndex = -1
        cbStatut.SelectedIndex = 0
        cbMois.SelectedIndex = 0
        cbAnnee.SelectedIndex = 0

        RemplirFiltres()
        ChargerProjets()
    End Sub

    Private Sub btnExporterCSV_Click(sender As Object, e As EventArgs) Handles btnExporterCSV.Click
        If dgvProjets.Rows.Count = 0 Then
            MessageBox.Show("Aucune donnée à exporter !")
            Return
        End If

        Dim sfd As New SaveFileDialog()
        sfd.Filter = "CSV (*.csv)|*.csv"
        sfd.FileName = "Export_Facturation_SousLots.csv"

        If sfd.ShowDialog() = DialogResult.OK Then
            Try
                ' Dictionnaire mis à jour pour correspondre au GROUP BY par Sous-Lot
                Dim colonnesAExporter As New Dictionary(Of String, String) From {
                {"code_analytique", "Code Analytique"},
                {"nom_projet", "Nom Projet"},
                {"etablissement", "Etablissement"},
                {"site", "Site"},
                {"lot", "Lot"},
                {"sous_lot", "Sous-Lot"},
                {"heures_reelles_sous_lot", "Total Heures SL"},
                {"quantite_reelle_sous_lot", "Total Quantité SL"},
                {"facturation_sous_lot", "Total HT Sous-Lot"},
                {"facturation_projet", "Total Projet"},
                {"nom_responsable_france", "Nom Responsable"},
                {"email_responsable_france", "Email Responsable"}
            }

                ' Note : Le champ "prix_unitaire" est retiré car il n'est plus unique par Sous-Lot 
                ' (un sous-lot peut contenir plusieurs activités avec des prix différents).

                Using sw As New StreamWriter(sfd.FileName, False, System.Text.Encoding.UTF8)

                    ' 1. ÉCRIRE LES EN-TÊTES
                    Dim headers = colonnesAExporter.Values.Select(Function(h) EscapeCsvValue(h))
                    sw.WriteLine(String.Join(";", headers))

                    ' 2. ÉCRIRE LES LIGNES
                    For Each row As DataGridViewRow In dgvProjets.Rows
                        ' Ignorer la ligne de saisie vide du GridView
                        If row.IsNewRow Then Continue For

                        Dim lineValues As New List(Of String)

                        For Each colName In colonnesAExporter.Keys
                            If dgvProjets.Columns.Contains(colName) Then
                                Dim val = row.Cells(colName).Value

                                ' Conversion sécurisée en string (gère le null et les formats numériques)
                                Dim strVal As String = SafeString(val)

                                lineValues.Add(EscapeCsvValue(strVal))
                            Else
                                ' Si une colonne manque dans le DGV, on laisse un vide dans le CSV
                                lineValues.Add("")
                            End If
                        Next

                        sw.WriteLine(String.Join(";", lineValues))
                    Next
                End Using

                MessageBox.Show("Export CSV par Sous-Lot terminé avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Catch ex As Exception
                MessageBox.Show("Erreur lors de l'export CSV : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' ================= LOAD =================
    Private Sub FrmProjetFacturation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        RemplirFiltres()
        ChargerProjets()
        CreerLegendeStatut()
    End Sub

    ' ================= REMPLIR COMBO MOIS ET ANNEE =================
    Private Sub RemplirComboMoisEtAnnee()
        ' Mois
        cbMois.Items.Clear()
        cbMois.Items.Add("Tous")
        Dim moisNames As String() = {"Janvier", "Février", "Mars", "Avril", "Mai", "Juin", "Juillet", "Août", "Septembre", "Octobre", "Novembre", "Décembre"}
        For i As Integer = 0 To 11
            cbMois.Items.Add(moisNames(i))
        Next
        cbMois.SelectedIndex = 0

        ' Année
        cbAnnee.Items.Clear()
        cbAnnee.Items.Add("Toutes")
        Dim currentYear As Integer = Date.Now.Year
        For y As Integer = currentYear To currentYear + 20 Step +1
            cbAnnee.Items.Add(y.ToString())
        Next
        cbAnnee.SelectedIndex = 0
    End Sub

    Private Sub cbAnnee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbAnnee.SelectedIndexChanged

    End Sub
    Private Sub CreerLegendeStatut()
        ' Crée le FlowLayoutPanel pour la légende
        Dim panelLegend As New FlowLayoutPanel With {
        .Dock = DockStyle.Top,
        .Height = 40,
        .Padding = New Padding(10),
        .BackColor = Color.White,
        .FlowDirection = FlowDirection.LeftToRight,
        .WrapContents = False
    }

        ' Ajouter les items de légende correspondant aux couleurs utilisées dans ColorerDataGridView
        panelLegend.Controls.Add(CreateLegendItem(Color.LightGreen, "À L'HEURE"))   ' ligne normale
        panelLegend.Controls.Add(CreateLegendItem(Color.Orange, "Bientôt en retard")) ' <=7 jours
        panelLegend.Controls.Add(CreateLegendItem(Color.IndianRed, "En retard"))     ' date passée
        panelLegend.Controls.Add(CreateLegendItem(Color.Yellow, "Erreur / Inconnu")) ' catch ex

        ' Ajouter au formulaire
        Me.Controls.Add(panelLegend)

        ' Placer au-dessus du header (si tu as un SetHeader)
        Me.Controls.SetChildIndex(panelLegend, 0)
    End Sub

    ' ================= FONCTION D'AIDE =================
    Private Function CreateLegendItem(color As Color, text As String) As Panel
        Dim pnl As New Panel With {
        .Width = 120,
        .Height = 20,
        .Margin = New Padding(5)
    }

        Dim colorBox As New Panel With {
        .BackColor = color,
        .Width = 20,
        .Height = 20,
        .Dock = DockStyle.Left
    }

        Dim lbl As New Label With {
        .Text = " " & text,
        .AutoSize = True,
        .Dock = DockStyle.Fill,
        .TextAlign = ContentAlignment.MiddleLeft
    }

        pnl.Controls.Add(lbl)
        pnl.Controls.Add(colorBox)

        Return pnl
    End Function


    Private Function ChargerAbsences() As DataTable
        Dim dt As New DataTable()

        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String = "
        WITH jours AS (
            SELECT generate_series(
                DATE_TRUNC('month', MAKE_DATE(@annee, @mois, 1)),
                DATE_TRUNC('month', MAKE_DATE(@annee, @mois, 1)) + INTERVAL '1 month - 1 day',
                INTERVAL '1 day'
            )::date AS jour
        ),

        pointage AS (
            SELECT DISTINCT
                id_operateur,
                date_saisie::date AS jour
            FROM temps_saisie
        ),

        absences AS (
            SELECT
                o.id_operateur,
                o.nom,
                COUNT(*) AS nb_absences
            FROM operateur o
            CROSS JOIN jours j

            LEFT JOIN pointage p 
                ON p.id_operateur = o.id_operateur 
                AND p.jour = j.jour

            LEFT JOIN jours_feries jf 
                ON jf.date_ferie = j.jour

            WHERE 
                p.jour IS NULL
                AND jf.date_ferie IS NULL
                AND EXTRACT(DOW FROM j.jour) NOT IN (0,6)

            GROUP BY o.id_operateur, o.nom
        )

        SELECT * FROM absences
        ORDER BY nb_absences DESC;
        "

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@annee", Convert.ToInt32(cbAnnee.Text))
                cmd.Parameters.AddWithValue("@mois", cbMois.SelectedIndex + 1)

                Using da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using

        Return dt
    End Function

    Private Function ChargerDetailsSousLotAvecAbsences(idSousLot As Integer) As DataTable
        Dim dt As New DataTable()

        Using conn As NpgsqlConnection = DbConnection.GetConnection()
            conn.Open()

            Dim sql As String = "
        WITH jours AS (
            SELECT generate_series(
                MIN(ts.date_saisie)::date,
                MAX(ts.date_saisie)::date,
                INTERVAL '1 day'
            )::date AS jour
            FROM temps_saisie ts
        ),

        pointage AS (
            SELECT DISTINCT id_operateur, date_saisie::date AS jour
            FROM temps_saisie
        )

        SELECT 
            o.id_operateur,
            o.nom || ' ' || o.prenom AS operateur,

            COALESCE(SUM(ts.heures_travaillees),0) AS total_heures,
            COALESCE(SUM(ts.quantite_realisee),0) AS total_quantite,

            CASE 
                WHEN SUM(ts.heures_travaillees) > 0 
                THEN SUM(ts.quantite_realisee) / SUM(ts.heures_travaillees)
                ELSE 0 
            END AS rendement,

            (
                SELECT COUNT(*)
                FROM jours j
                LEFT JOIN pointage p 
                    ON p.id_operateur = o.id_operateur 
                    AND p.jour = j.jour
                LEFT JOIN jours_feries jf 
                    ON jf.date_ferie = j.jour
                WHERE 
                    p.jour IS NULL
                    AND jf.date_ferie IS NULL
                    AND EXTRACT(DOW FROM j.jour) NOT IN (0,6)
            ) AS total_absences

        FROM souslot sl
        INNER JOIN activite a ON a.id_sous_lot = sl.id_sous_lot
        LEFT JOIN temps_saisie ts 
            ON ts.id_activite = a.id_activite 
            AND ts.valide = true
        LEFT JOIN operateur o 
            ON o.id_operateur = ts.id_operateur

        WHERE sl.id_sous_lot = @id

        GROUP BY o.id_operateur, o.nom, o.prenom
        ORDER BY operateur;
        "

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idSousLot)

                Using da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using

        Return dt
    End Function
    Private Sub ChargerDetailsSousLot(idSousLot As Integer)

        Try
            dgvDetailsOverlay.DataSource = ChargerDetailsSousLotAvecAbsences(idSousLot)

            AppliquerStyleDetails()

        Catch ex As Exception
            MessageBox.Show("Erreur chargement détails : " & ex.Message)
        End Try

    End Sub
    Private Sub AppliquerStyleDetails()

        If dgvDetailsOverlay.Columns.Contains("total_heures") Then
            dgvDetailsOverlay.Columns("total_heures").HeaderText = "Heures"
        End If

        If dgvDetailsOverlay.Columns.Contains("total_quantite") Then
            dgvDetailsOverlay.Columns("total_quantite").HeaderText = "Quantité"
        End If

        If dgvDetailsOverlay.Columns.Contains("rendement") Then
            dgvDetailsOverlay.Columns("rendement").HeaderText = "Qté / Heure"
            dgvDetailsOverlay.Columns("rendement").DefaultCellStyle.Format = "N2"
        End If

        If dgvDetailsOverlay.Columns.Contains("total_absences") Then
            dgvDetailsOverlay.Columns("total_absences").HeaderText = "Absences"
        End If

        ' 🎨 Coloration simple
        For Each row As DataGridViewRow In dgvDetailsOverlay.Rows
            If Not row.IsNewRow Then

                Dim abs As Integer = Convert.ToInt32(row.Cells("total_absences").Value)

                If abs = 0 Then
                    row.DefaultCellStyle.BackColor = Color.DarkGreen
                ElseIf abs <= 2 Then
                    row.DefaultCellStyle.BackColor = Color.Orange
                Else
                    row.DefaultCellStyle.BackColor = Color.IndianRed
                End If

                row.DefaultCellStyle.ForeColor = Color.White
            End If
        Next

        dgvDetailsOverlay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

    End Sub

    Private Sub BtnAide_Click(sender As Object, e As EventArgs)

        If dgvProjets.CurrentRow Is Nothing OrElse dgvProjets.CurrentRow.IsNewRow Then
            MessageBox.Show("Veuillez sélectionner une ligne.")
            Return
        End If

        Dim idSousLot As Integer = Convert.ToInt32(dgvProjets.CurrentRow.Cells("id_sous_lot").Value)

        ChargerDetailsOverlay(idSousLot)

        panelOverlay.Visible = True
        panelOverlay.BringToFront()

    End Sub

    Private Sub dgvProjets_SelectionChanged(sender As Object, e As EventArgs) Handles dgvProjets.SelectionChanged



    End Sub

    Private Sub ChargerDetailTempsSousLot(idSousLot As Integer)

        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                Dim sql As String = "
SELECT 
    sl.nom AS sous_lot,
    ac.nom AS activite,
    o.nom || ' ' || o.prenom AS operateur,
    ts.date_saisie,
    COALESCE(ts.heures_travaillees,0) AS heures,
    COALESCE(ts.quantite_realisee,0) AS quantite,
    CASE 
        WHEN ts.heures_travaillees > 0 
        THEN ts.quantite_realisee / ts.heures_travaillees
        ELSE 0 
    END AS rendement
FROM souslot sl
JOIN activite ac ON ac.id_sous_lot = sl.id_sous_lot
LEFT JOIN temps_saisie ts ON ts.id_activite = ac.id_activite AND ts.valide = true
LEFT JOIN operateur o ON o.id_operateur = ts.id_operateur
WHERE sl.id_sous_lot = @id
ORDER BY ts.date_saisie DESC;
"

                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", idSousLot)

                    Dim dt As New DataTable()

                    Using da As New NpgsqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using

                    ' ==============================
                    ' 🔥 CALCUL DES TOTAUX
                    ' ==============================
                    Dim totalHeures As Double = 0
                    Dim totalQte As Double = 0

                    For Each r As DataRow In dt.Rows
                        totalHeures += Convert.ToDouble(r("heures"))
                        totalQte += Convert.ToDouble(r("quantite"))
                    Next

                    Dim qteParHeure As Double = 0
                    If totalHeures > 0 Then
                        qteParHeure = totalQte / totalHeures
                    End If

                    ' ==============================
                    ' 🔥 AJOUT LIGNE TOTAL (CORRECT)
                    ' ==============================
                    Dim rowTotal As DataRow = dt.NewRow()
                    rowTotal("sous_lot") = "TOTAL"
                    rowTotal("activite") = ""
                    rowTotal("operateur") = ""
                    rowTotal("date_saisie") = DBNull.Value
                    rowTotal("heures") = totalHeures
                    rowTotal("quantite") = totalQte
                    rowTotal("rendement") = qteParHeure

                    dt.Rows.Add(rowTotal)

                    ' ==============================
                    ' BIND GRID
                    ' ==============================
                    dgvDetailsOverlay.DataSource = dt

                    AppliquerStyleDetailsOverlay()

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur détail sous-lot : " & ex.Message)
        End Try

    End Sub
    Private Sub AppliquerStyleDetailTempsSousLot()

        If dgvDetailsOverlay.Columns.Contains("sous_lot") Then
            dgvDetailsOverlay.Columns("sous_lot").HeaderText = "Sous-Lot"
        End If

        If dgvDetailsOverlay.Columns.Contains("activite") Then
            dgvDetailsOverlay.Columns("activite").HeaderText = "Activité"
        End If

        If dgvDetailsOverlay.Columns.Contains("operateur") Then
            dgvDetailsOverlay.Columns("operateur").HeaderText = "Opérateur"
        End If

        If dgvDetailsOverlay.Columns.Contains("date_saisie") Then
            dgvDetailsOverlay.Columns("date_saisie").HeaderText = "Date"
        End If

        If dgvDetailsOverlay.Columns.Contains("heures") Then
            dgvDetailsOverlay.Columns("heures").HeaderText = "Heures"
        End If

        If dgvDetailsOverlay.Columns.Contains("quantite") Then
            dgvDetailsOverlay.Columns("quantite").HeaderText = "Quantité"
        End If

        If dgvDetailsOverlay.Columns.Contains("rendement") Then
            dgvDetailsOverlay.Columns("rendement").HeaderText = "Qté / Heure"
            dgvDetailsOverlay.Columns("rendement").DefaultCellStyle.Format = "N2"
        End If

        If dgvDetailsOverlay.Columns.Contains("absences") Then
            dgvDetailsOverlay.Columns("absences").HeaderText = "Absences"
        End If

        dgvDetailsOverlay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

    End Sub
    Private Sub AjouterLigneTotaux()

        Dim totalHeures As Double = 0
        Dim totalQte As Double = 0
        Dim totalAbs As Integer = 0

        ' ✔ Parcourir lignes
        For Each row As DataGridViewRow In dgvDetailsOverlay.Rows

            If row.IsNewRow Then Continue For
            If row.Cells("heures").Value Is Nothing Then Continue For

            totalHeures += Val(row.Cells("heures").Value)
            totalQte += Val(row.Cells("quantite").Value)
            totalAbs += Val(row.Cells("absences").Value)

        Next

        Dim ratio As Double = 0
        If totalHeures > 0 Then
            ratio = totalQte / totalHeures
        End If

        ' ✔ Ajouter ligne total
        Dim index As Integer = dgvDetailsOverlay.Rows.Add()

        Dim r As DataGridViewRow = dgvDetailsOverlay.Rows(index)

        r.DefaultCellStyle.BackColor = Color.Black
        r.DefaultCellStyle.ForeColor = Color.Yellow
        r.DefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)

        r.Cells("sous_lot").Value = "TOTAL"
        r.Cells("activite").Value = ""
        r.Cells("operateur").Value = ""

        r.Cells("heures").Value = totalHeures
        r.Cells("quantite").Value = totalQte
        r.Cells("rendement").Value = ratio
        r.Cells("absences").Value = totalAbs

    End Sub

    Private Sub ChargerDetailsOverlay(idSousLot As Integer)

        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()

                Dim cmd As New NpgsqlCommand()
                cmd.Connection = conn

                cmd.CommandText = "
SELECT 
    p.nom_projet,
    l.nom AS lot,
    sl.nom AS sous_lot,

    o.nom || ' ' || o.prenom AS operateur,

    a.nom AS activite,

    SUM(COALESCE(ts.heures_travaillees,0)) AS heures,
    SUM(COALESCE(ts.quantite_realisee,0)) AS quantite,

    CASE 
        WHEN SUM(COALESCE(ts.heures_travaillees,0)) > 0 
        THEN SUM(COALESCE(ts.quantite_realisee,0)) / SUM(COALESCE(ts.heures_travaillees,0))
        ELSE 0 
    END AS rendement

FROM souslot sl
INNER JOIN lot l ON l.id_lot = sl.id_lot
INNER JOIN projet p ON p.id_projet = l.id_projet
INNER JOIN activite a ON a.id_sous_lot = sl.id_sous_lot
LEFT JOIN temps_saisie ts ON ts.id_activite = a.id_activite AND ts.valide = true
LEFT JOIN operateur o ON o.id_operateur = ts.id_operateur

WHERE sl.id_sous_lot = @id

GROUP BY p.nom_projet, l.nom, sl.nom, o.nom, o.prenom, a.nom
ORDER BY a.nom;
"

                cmd.Parameters.AddWithValue("@id", idSousLot)

                Dim dt As New DataTable()
                Dim da As New NpgsqlDataAdapter(cmd)
                da.Fill(dt)

                dgvDetailsOverlay.DataSource = dt

                ' ===== Titre dynamique =====
                If dt.Rows.Count > 0 Then
                    lblTitreOverlay.Text =
                    "Projet : " & dt.Rows(0)("nom_projet").ToString() &
                    " | Lot : " & dt.Rows(0)("lot").ToString() &
                    " | Sous-Lot : " & dt.Rows(0)("sous_lot").ToString()
                End If

                ' ===== ajouter ligne TOTAL =====
                Dim totalHeures As Double = dt.AsEnumerable().Sum(Function(r) Convert.ToDouble(r("heures")))
                Dim totalQte As Double = dt.AsEnumerable().Sum(Function(r) Convert.ToDouble(r("quantite")))
                Dim rendementGlobal As Double = If(totalHeures > 0, totalQte / totalHeures, 0)

                dt.Rows.Add(DBNull.Value, DBNull.Value, DBNull.Value, "TOTAL", DBNull.Value, totalHeures, totalQte, rendementGlobal)

            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try

    End Sub
    Private Sub AppliquerStyleDetailsOverlay()

        If dgvDetailsOverlay.Columns.Contains("nom_projet") Then
            dgvDetailsOverlay.Columns("nom_projet").HeaderText = "Projet"
        End If

        If dgvDetailsOverlay.Columns.Contains("lot") Then
            dgvDetailsOverlay.Columns("lot").HeaderText = "Lot"
        End If

        If dgvDetailsOverlay.Columns.Contains("sous_lot") Then
            dgvDetailsOverlay.Columns("sous_lot").HeaderText = "Sous-Lot"
        End If

        If dgvDetailsOverlay.Columns.Contains("activite") Then
            dgvDetailsOverlay.Columns("activite").HeaderText = "Activité"
        End If

        If dgvDetailsOverlay.Columns.Contains("operateur") Then
            dgvDetailsOverlay.Columns("operateur").HeaderText = "Opérateur"
        End If

        If dgvDetailsOverlay.Columns.Contains("heures") Then
            dgvDetailsOverlay.Columns("heures").HeaderText = "Heures"
        End If

        If dgvDetailsOverlay.Columns.Contains("quantite") Then
            dgvDetailsOverlay.Columns("quantite").HeaderText = "Quantité"
        End If

        If dgvDetailsOverlay.Columns.Contains("rendement") Then
            dgvDetailsOverlay.Columns("rendement").HeaderText = "Qté / Heure"
            dgvDetailsOverlay.Columns("rendement").DefaultCellStyle.Format = "N2"
        End If

        dgvDetailsOverlay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

    End Sub
    Private Sub ExporterDetailsOverlayCSV()

        If dgvDetailsOverlay.Rows.Count = 0 Then
            MessageBox.Show("Aucune donnée à exporter.")
            Return
        End If

        Dim sfd As New SaveFileDialog()
        sfd.Filter = "CSV (*.csv)|*.csv"
        sfd.FileName = "Details_SousLot.csv"

        If sfd.ShowDialog() <> DialogResult.OK Then Return

        Try
            Using sw As New StreamWriter(sfd.FileName, False, System.Text.Encoding.UTF8)

                ' =========================
                ' HEADER
                ' =========================
                Dim headers As New List(Of String)

                For Each col As DataGridViewColumn In dgvDetailsOverlay.Columns
                    headers.Add(col.HeaderText)
                Next

                sw.WriteLine(String.Join(";", headers))

                ' =========================
                ' ROWS
                ' =========================
                For Each row As DataGridViewRow In dgvDetailsOverlay.Rows

                    If row.IsNewRow Then Continue For

                    Dim cells As New List(Of String)

                    For Each cell As DataGridViewCell In row.Cells

                        Dim value As String = ""

                        If cell.Value IsNot Nothing Then
                            value = cell.Value.ToString()
                        End If

                        ' protection CSV
                        value = value.Replace(";", ",")
                        value = value.Replace(vbCrLf, " ")
                        value = value.Replace(vbLf, " ")

                        cells.Add(value)

                    Next

                    sw.WriteLine(String.Join(";", cells))

                Next

            End Using

            MessageBox.Show("Export CSV réussi ✔")

        Catch ex As Exception
            MessageBox.Show("Erreur export CSV : " & ex.Message)
        End Try

    End Sub
End Class