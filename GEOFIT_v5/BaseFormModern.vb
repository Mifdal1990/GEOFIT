Imports System.Drawing
Imports System.Windows.Forms
Imports Npgsql

Public Class BaseFormModern
    Inherits Form

    ' ===== CONTROLES =====
    Protected panelHeader As Panel
    Protected lblTitle As Label
    Protected lblUser As Label
    Protected lblTime As Label
    Protected lblRamadan As Label ' Nouveau label pour indiquer Ramadan
    Protected lblRamadan2 As Label ' Nouveau label pour indiquer Ramadan

    ' ===== FOOTER CONTROLES =====
    Protected panelFooter As Panel
    Protected lblFooter As Label

    Private timerClock As Timer

    ' ===== CONSTRUCTEURS =====
    Public Sub New()
        InitializeComponent()
        If Me.DesignMode Then Exit Sub
        InitializeBase()
        UpdateRamadanStatus()
    End Sub

    Public Sub New(title As String, Optional userName As String = "")
        InitializeComponent()
        If Me.DesignMode Then Exit Sub
        InitializeBase()
        SetHeader(title, userName)
        UpdateRamadanStatus()
    End Sub

    ' ===== INITIALISATION DESIGNER =====
    Private Sub InitializeComponent()
        SuspendLayout()
        ' 
        ' BaseFormModern
        ' 
        ClientSize = New Size(900, 600)
        Name = "BaseFormModern"
        ResumeLayout(False)
    End Sub

    ' ===== INITIALISATION HEADER + FOOTER =====
    Private Sub InitializeBase()
        Me.BackColor = Color.White
        Me.FormBorderStyle = FormBorderStyle.None

        ' ===== HEADER =====
        panelHeader = New Panel With {
            .Dock = DockStyle.Top,
            .Height = 70,
            .BackColor = Color.FromArgb(28, 28, 32)
        }
        Me.Controls.Add(panelHeader)

        Dim tl As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 5, ' colonne supplémentaire pour Ramadan
            .RowCount = 1
        }

        tl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
        tl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
        tl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
        tl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
        tl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
        panelHeader.Controls.Add(tl)

        lblUser = New Label With {
            .Text = "👤 Utilisateur",
            .Font = New Font("Segoe UI", 14, FontStyle.Bold),
            .ForeColor = Color.Gold,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Margin = New Padding(10, 0, 10, 0)
        }

        lblTitle = New Label With {
            .Text = "Module",
            .Font = New Font("Segoe UI", 20, FontStyle.Bold),
            .ForeColor = Color.Gold,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleCenter
        }

        lblTime = New Label With {
            .Text = DateTime.Now.ToString("HH:mm:ss"),
            .Font = New Font("Segoe UI", 14, FontStyle.Bold),
            .ForeColor = Color.Gold,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleRight
        }

        lblRamadan = New Label With {
            .Text = "", ' sera mis à jour dynamiquement
            .Font = New Font("Segoe UI", 12, FontStyle.Bold),
            .ForeColor = Color.Gold,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleCenter
        }
        lblRamadan2 = New Label With {
            .Text = "", ' sera mis à jour dynamiquement
            .Font = New Font("Segoe UI", 12, FontStyle.Bold),
            .ForeColor = Color.Gold,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleCenter
        }

        tl.Controls.Add(lblUser, 0, 0)
        tl.Controls.Add(lblRamadan2, 1, 0)
        tl.Controls.Add(lblTitle, 2, 0)
        tl.Controls.Add(lblRamadan, 3, 0)
        tl.Controls.Add(lblTime, 4, 0)


        ' ===== TIMER =====
        timerClock = New Timer With {.Interval = 1000}
        AddHandler timerClock.Tick, Sub()
                                        lblTime.Text = DateTime.Now.ToString("HH:mm:ss")
                                    End Sub
        timerClock.Start()

        ' ===== FOOTER =====
        panelFooter = New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 70,
            .BackColor = Color.FromArgb(28, 28, 32)
        }
        Me.Controls.Add(panelFooter)

        lblFooter = New Label With {
            .Text = "© 2026 GeoFIT Maroc - Créé par MIFDAL Haytam - ESTEM CasaBlanca",
            .Font = New Font("Segoe UI", 12, FontStyle.Bold),
            .ForeColor = Color.Gold,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleCenter
        }
        panelFooter.Controls.Add(lblFooter)
    End Sub

    ' ===== SET HEADER =====
    Public Sub SetHeader(title As String, user As String)
        lblTitle.Text = title
        lblUser.Text = "👤 " & user
    End Sub

    ' ===== MISE À JOUR DU STATUT RAMADAN =====
    Private Sub UpdateRamadanStatus()
        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()
                Dim sql As String = "SELECT ramadan_actif FROM parametre_global LIMIT 1"
                Using cmd As New NpgsqlCommand(sql, conn)
                    Dim res = cmd.ExecuteScalar()
                    If res IsNot Nothing AndAlso Convert.ToBoolean(res) Then
                        lblRamadan.Text = "🌙 تقبل الله منا ومنكم"
                        lblRamadan2.Text = "🌙 رمضان مبارك"
                        panelHeader.BackColor = Color.DarkBlue ' couleur différente pour signaler Ramadan
                        panelFooter.BackColor = Color.DarkBlue
                    Else
                        lblRamadan.Text = ""
                        panelHeader.BackColor = Color.FromArgb(28, 28, 32)
                        panelFooter.BackColor = Color.FromArgb(28, 28, 32)
                    End If
                End Using
            End Using
        Catch
            ' en cas d'erreur, ne rien faire
            lblRamadan.Text = ""
            lblRamadan2.Text = ""
        End Try
    End Sub

    Private Sub BaseFormModern_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
