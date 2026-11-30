Imports Npgsql
Imports System.Drawing
Imports System.Windows.Forms
Imports System.IO ' Nécessaire pour l'export CSV
Imports System.Text

Public Class FrmStatEmployeGlobal
    Inherits BaseFormModern

    ' --- Design System ---
    Private ReadOnly ColorAccent As Color = Color.FromArgb(41, 128, 185)
    Private ReadOnly ColorExport As Color = Color.FromArgb(39, 174, 96) ' Vert pour l'export
    Private ReadOnly ColorBg As Color = Color.FromArgb(242, 245, 248)
    Private ReadOnly FontLabel As New Font("Segoe UI", 9, FontStyle.Bold)
    Private ReadOnly FontValue As New Font("Segoe UI Semibold", 14, FontStyle.Bold)

    ' --- Contrôles UI ---
    Private pnlFilters As Panel
    Private pnlBody As Panel
    Private tableKPI As TableLayoutPanel
    Private dgv As DataGridView

    Private cmbOperateur As ComboBox
    Private dtpFrom As DateTimePicker
    Private dtpTo As DateTimePicker
    Private btnLoad As Button
    Private btnExport As Button ' Nouveau bouton

    ' --- KPI Labels ---
    Private lblValHeures, lblValQuantite, lblValRendement, lblValJours, lblValAbsences As Label

    Public Sub New(idOp As Integer)
        Me.WindowState = FormWindowState.Maximized
        Me.BackColor = ColorBg
        Me.Padding = New Padding(0)
        Dim nomComplet As String = DBHelper.GetNomCompletOperateur(idOp)

        ' Appliquer header dynamiquement
        SetHeader("Gestion des congés", nomComplet)

        InitializeComponent()
        ThemeManager.ApplyFormTheme(Me)

        InitInterface()
        ChargerOperateurs()

        dtpFrom.Value = New DateTime(DateTime.Now.Year, DateTime.Now.Month, 1)
        dtpTo.Value = DateTime.Now

        pnlFilters.BringToFront()
        pnlBody.BringToFront()

        If idOp > 0 Then
            cmbOperateur.SelectedValue = idOp
            ChargerStatistiques(Nothing, Nothing)
        End If
    End Sub

    Private Sub InitInterface()
        ' --- 1. FILTRES ---
        pnlFilters = New Panel With {.Dock = DockStyle.Top, .Height = 60, .BackColor = Color.White, .Padding = New Padding(20, 10, 20, 10)}
        Dim flowFiltre As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .BackColor = Color.Transparent}

        Dim lblOp As New Label With {.Text = "Collaborateur :", .AutoSize = True, .Margin = New Padding(0, 10, 5, 0), .Font = FontLabel}
        cmbOperateur = New ComboBox With {.Width = 180, .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 10)}
        Dim lblDu As New Label With {.Text = "Du :", .AutoSize = True, .Margin = New Padding(15, 10, 5, 0), .Font = FontLabel}
        dtpFrom = New DateTimePicker With {.Width = 110, .Format = DateTimePickerFormat.Short}
        Dim lblAu As New Label With {.Text = "au :", .AutoSize = True, .Margin = New Padding(10, 10, 5, 0), .Font = FontLabel}
        dtpTo = New DateTimePicker With {.Width = 110, .Format = DateTimePickerFormat.Short}

        btnLoad = New Button With {.Text = "FILTRER", .Width = 110, .Height = 32, .BackColor = ColorAccent, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat, .Font = New Font("Segoe UI", 8, FontStyle.Bold), .Margin = New Padding(15, 5, 0, 0)}
        btnLoad.FlatAppearance.BorderSize = 0

        ' --- BOUTON EXPORT ---
        btnExport = New Button With {
            .Text = "EXPORTER CSV",
            .Width = 120,
            .Height = 32,
            .BackColor = ColorExport,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 8, FontStyle.Bold),
            .Margin = New Padding(10, 5, 0, 0)
        }
        btnExport.FlatAppearance.BorderSize = 0

        flowFiltre.Controls.AddRange({lblOp, cmbOperateur, lblDu, dtpFrom, lblAu, dtpTo, btnLoad, btnExport})
        pnlFilters.Controls.Add(flowFiltre)

        ' --- 2. CORPS (KPI + GRID) ---
        pnlBody = New Panel With {.Dock = DockStyle.Fill, .Padding = New Padding(15)}

        ' KPI
        tableKPI = New TableLayoutPanel With {.Dock = DockStyle.Top, .Height = 90, .ColumnCount = 5, .RowCount = 1}
        For i = 0 To 4 : tableKPI.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0!)) : Next
        lblValHeures = CreerCardKPI("HEURES PRODUITES", Color.FromArgb(52, 152, 219), 0)
        lblValQuantite = CreerCardKPI("QUANTITÉ TOTALE", Color.FromArgb(46, 204, 113), 1)
        lblValRendement = CreerCardKPI("RENDEMENT MOY.", Color.FromArgb(155, 89, 182), 2)
        lblValJours = CreerCardKPI("JOURS CAL.", Color.FromArgb(230, 126, 34), 3)
        lblValAbsences = CreerCardKPI("ABSENCES EST.", Color.FromArgb(231, 76, 60), 4)

        ' GRID
        dgv = New DataGridView With {
            .Dock = DockStyle.Fill, .BackgroundColor = Color.White, .BorderStyle = BorderStyle.None,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect, .ReadOnly = True,
            .RowHeadersVisible = False, .AllowUserToAddRows = False, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        }
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80)
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.EnableHeadersVisualStyles = False
        dgv.RowTemplate.Height = 32

        Dim pnlGridWrapper As New Panel With {.Dock = DockStyle.Fill, .Padding = New Padding(0, 15, 0, 0)}
        pnlGridWrapper.Controls.Add(dgv)

        pnlBody.Controls.Add(pnlGridWrapper)
        pnlBody.Controls.Add(tableKPI)

        Me.Controls.Add(pnlBody)
        Me.Controls.Add(pnlFilters)

        ' Events
        AddHandler btnLoad.Click, AddressOf ChargerStatistiques
        AddHandler btnExport.Click, AddressOf ExporterCSV
    End Sub

    Private Function CreerCardKPI(titre As String, coul As Color, col As Integer) As Label
        Dim pnlCard As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Margin = New Padding(5)}
        Dim pnlLine As New Panel With {.Dock = DockStyle.Left, .Width = 4, .BackColor = coul}
        Dim lblTitre As New Label With {.Text = titre, .Dock = DockStyle.Top, .Height = 25, .TextAlign = ContentAlignment.BottomLeft, .Font = New Font("Segoe UI", 7, FontStyle.Bold), .ForeColor = Color.Gray, .Padding = New Padding(10, 0, 0, 0)}
        Dim lblVal As New Label With {.Text = "0", .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleCenter, .Font = FontValue}
        pnlCard.Controls.Add(lblVal)
        pnlCard.Controls.Add(lblTitre)
        pnlCard.Controls.Add(pnlLine)
        tableKPI.Controls.Add(pnlCard, col, 0)
        Return lblVal
    End Function

    ' ================= LOGIQUE EXPORT =================

    Private Sub ExporterCSV(sender As Object, e As EventArgs)
        If dgv.Rows.Count = 0 Then
            MessageBox.Show("Aucune donnée à exporter.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim sfd As New SaveFileDialog()
        sfd.Filter = "Fichiers CSV (*.csv)|*.csv"
        sfd.FileName = "Statistiques_" & cmbOperateur.Text.Replace(" ", "_") & "_" & DateTime.Now.ToString("yyyyMMdd") & ".csv"

        If sfd.ShowDialog() = DialogResult.OK Then
            Try
                Dim sb As New StringBuilder()

                ' En-têtes
                Dim headers = dgv.Columns.Cast(Of DataGridViewColumn).Select(Function(column) column.HeaderText)
                sb.AppendLine(String.Join(";", headers)) ' Utilisation du point-virgule pour Excel FR

                ' Données
                For Each row As DataGridViewRow In dgv.Rows
                    If Not row.IsNewRow Then
                        Dim cells = row.Cells.Cast(Of DataGridViewCell).Select(Function(cell) cell.Value.ToString().Replace(";", ","))
                        sb.AppendLine(String.Join(";", cells))
                    End If
                Next

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8)
                MessageBox.Show("Exportation réussie !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Erreur lors de l'export : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' ================= LOGIQUE DONNÉES (CUMUL) =================

    Private Sub ChargerOperateurs()
        Try
            Using conn = DbConnection.GetConnection()
                Dim da As New NpgsqlDataAdapter("SELECT id_operateur, nom || ' ' || prenom AS full_name FROM operateur ORDER BY nom", conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                cmbOperateur.DisplayMember = "full_name"
                cmbOperateur.ValueMember = "id_operateur"
                cmbOperateur.DataSource = dt
            End Using
        Catch : End Try
    End Sub

    Private Sub ChargerStatistiques(sender As Object, e As EventArgs)
        If cmbOperateur.SelectedValue Is Nothing Then Exit Sub
        Try
            Using conn = DbConnection.GetConnection()
                Dim sql = "SELECT p.nom_projet AS ""Projet"", l.nom AS ""Lot"", sl.nom AS ""Sous-Lot"", 
                                 a.nom AS ""Activité"", SUM(ts.heures_travaillees) AS ""Total Heures"", 
                                 SUM(ts.quantite_realisee) AS ""Total Qté"",
                                 ROUND(CAST(SUM(ts.quantite_realisee) / NULLIF(SUM(ts.heures_travaillees), 0) AS numeric), 2) AS ""Rendement""
                          FROM temps_saisie ts
                          JOIN activite a ON a.id_activite = ts.id_activite
                          JOIN souslot sl ON sl.id_sous_lot = a.id_sous_lot
                          JOIN lot l ON l.id_lot = sl.id_lot
                          JOIN projet p ON p.id_projet = l.id_projet
                          WHERE ts.valide = true AND ts.id_operateur = @op AND ts.date_saisie BETWEEN @d1 AND @d2
                          GROUP BY p.nom_projet, l.nom, sl.nom, a.nom
                          ORDER BY p.nom_projet, l.nom"

                Dim cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@op", cmbOperateur.SelectedValue)
                cmd.Parameters.AddWithValue("@d1", dtpFrom.Value.Date)
                cmd.Parameters.AddWithValue("@d2", dtpTo.Value.Date)

                Dim dt As New DataTable()
                Dim da As New NpgsqlDataAdapter(cmd)
                da.Fill(dt)
                dgv.DataSource = dt

                dgv.Columns("Total Heures").DefaultCellStyle.Format = "N2"
                dgv.Columns("Total Qté").DefaultCellStyle.Format = "N0"

                CalculerKPI(dt)
            End Using
        Catch ex As Exception : MessageBox.Show(ex.Message) : End Try
    End Sub

    Private Sub CalculerKPI(dt As DataTable)
        Dim h As Double = 0, q As Double = 0
        For Each r As DataRow In dt.Rows
            h += Convert.ToDouble(r("Total Heures"))
            q += Convert.ToDouble(r("Total Qté"))
        Next
        Dim totalJ = (dtpTo.Value.Date - dtpFrom.Value.Date).Days + 1
        lblValHeures.Text = h.ToString("N2") & " h"
        lblValQuantite.Text = q.ToString("N0")
        lblValRendement.Text = If(h > 0, (q / h).ToString("N2"), "0,00")
        lblValJours.Text = totalJ.ToString()
        lblValAbsences.Text = Math.Max(0, totalJ - (h / 8)).ToString("N1") & " j"
    End Sub
End Class