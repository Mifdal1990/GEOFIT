Imports Npgsql
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FrmDetailListe
    Inherits Form

    ' ================= CONTROLES =================
    Private dgv As DataGridView
    Private btnFiltrer As Button
    Private dtpDebut As DateTimePicker
    Private dtpFin As DateTimePicker
    Private panelLegend As FlowLayoutPanel

    Private sql As String
    Private idOperateur As Integer

    ' ================= CONSTRUCTEUR =================
    Public Sub New(titre As String, requete As String, idOp As Integer)

        Me.Text = titre
        Me.Size = New Size(1000, 600)
        Me.StartPosition = FormStartPosition.CenterScreen

        sql = requete
        idOperateur = idOp

        ' ================= DATAGRIDVIEW =================
        dgv = New DataGridView With {
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        }

        ' ================= BOUTON FILTRER =================
        btnFiltrer = New Button With {
            .Text = "Filtrer",
            .Width = 100,
            .Height = 30,
            .Top = 10,
            .Left = 10
        }

        AddHandler btnFiltrer.Click, AddressOf BtnFiltrer_Click

        ' ================= DATE PICKERS =================
        dtpDebut = New DateTimePicker With {
            .Format = DateTimePickerFormat.Short,
            .Top = 10,
            .Left = 120
        }

        dtpFin = New DateTimePicker With {
            .Format = DateTimePickerFormat.Short,
            .Top = 10,
            .Left = 250
        }

        ' ================= LEGEND =================
        panelLegend = New FlowLayoutPanel With {
            .Height = 40,
            .Dock = DockStyle.Top,
            .BackColor = Color.White,
            .Padding = New Padding(10),
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = False
        }

        ' Ajouter items légende
        panelLegend.Controls.Add(CreateLegendItem(Color.LightGreen, "Validé"))
        panelLegend.Controls.Add(CreateLegendItem(Color.Orange, "En attente"))
        panelLegend.Controls.Add(CreateLegendItem(Color.Red, "Refusé"))
        panelLegend.Controls.Add(CreateLegendItem(Color.LightGray, "Autre statut"))

        ' ================= AJOUT CONTROLES =================
        Me.Controls.Add(dgv)
        Me.Controls.Add(panelLegend)
        Me.Controls.Add(btnFiltrer)
        Me.Controls.Add(dtpDebut)
        Me.Controls.Add(dtpFin)

        ' Charger données
        ChargerDonnees()
    End Sub

    ' ================= CREATION ITEM LEGEND =================
    Private Function CreateLegendItem(color As Color, texte As String) As Panel
        Dim container As New Panel With {
            .Width = 120,
            .Height = 25
        }

        Dim circle As New Panel With {
            .BackColor = color,
            .Size = New Size(20, 20),
            .Location = New Point(0, 2)
        }

        ' Utiliser AddHandler pour dessiner un cercle
        AddHandler circle.Paint, Sub(s, e)
                                     e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                                     e.Graphics.FillEllipse(New SolidBrush(color), 0, 0, circle.Width - 1, circle.Height - 1)
                                 End Sub

        Dim lbl As New Label With {
            .Text = texte,
            .AutoSize = True,
            .Location = New Point(28, 2),
            .Font = New Font("Segoe UI", 9, FontStyle.Bold)
        }

        container.Controls.Add(circle)
        container.Controls.Add(lbl)

        Return container
    End Function

    ' ================= CHARGER DONNEES =================
    Private Sub ChargerDonnees()
        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", idOperateur)
                    Dim da As New NpgsqlDataAdapter(cmd)
                    Dim dt As New DataTable
                    da.Fill(dt)
                    dgv.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur chargement : " & ex.Message)
        End Try
    End Sub

    ' ================= BOUTON FILTRER =================
    Private Sub BtnFiltrer_Click(sender As Object, e As EventArgs)
        ChargerDonnees()
    End Sub

End Class