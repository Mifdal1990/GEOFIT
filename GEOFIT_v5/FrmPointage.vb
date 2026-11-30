Imports Npgsql
Imports System.Data
Imports System.Drawing

Public Class FrmPointage
    Inherits BaseFormModern

    Private idOperateur As Integer

    ' ===== CONFIGURATION =====
    Private Boutons As New Dictionary(Of String, Button)
    Private CouleurActive As Color = Color.LightGreen
    Private CouleurInactive As Color = SystemColors.Control

    ' Horaire du jour actuel
    Private HeureEntree As TimeSpan
    Private HeureSortie As TimeSpan

    ' Mode actuel : "NORMAL" ou "RAMADAN"
    Private ModeJour As String = "NORMAL"

    Private panelOverlay As Panel
    Private rtbAide As RichTextBox
    Private btnFermerOverlay As Button
    Private btnAide As Button
    Private lblAide
    ' ===== CONSTRUCTEUR =====

    Public Sub New(idOp As Integer)
        InitializeComponent()

        idOperateur = idOp

        If Not DesignMode Then
            Dim nomComplet As String = DBHelper.GetNomCompletOperateur(idOperateur)
            SetHeader("Pointage", nomComplet)
            ThemeManager.ApplyFormTheme(Me)
        End If
    End Sub

    ' ================= LOAD =================
    Private Sub FrmPointage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblDate.Text = Date.Now.ToString("dd/MM/yyyy")

        InitialiserBoutons()
        ChargerHoraireDuJour()

        Timer1.Interval = 1000
        Timer1.Start()

        ChargerPointageJour()
        DesactiverTousBoutons()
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
        "GUIDE D’UTILISATION DU POINTAGE" & vbCrLf & vbCrLf &
"1. Cliquez sur 'Entrée Matin' pour commencer la journée." & vbCrLf &
"2. Cliquez sur 'Sortie Déjeuner' pour sortir en pause." & vbCrLf &
"3. Cliquez sur 'Entrée Déjeuner' pour reprendre." & vbCrLf &
"4. Cliquez sur 'Sortie Fin' pour terminer la journée." & vbCrLf & vbCrLf &
"⚠️ Les boutons s'activent automatiquement selon l'heure." & vbCrLf &
"✔️ Suivez l’ordre des étapes."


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


    ' ===== Méthode pour centrer dynamiquement le RichTextBox et le bouton =====


    ' ===== Bouton Aide pour afficher l’overlay =====
    Private Sub CreerBoutonAide()
        btnAide = New Button With {
        .Text = "?",
        .Width = 40,
        .Height = 30,
        .BackColor = Color.FromArgb(0, 122, 204),
        .ForeColor = Color.White,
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



    ' ================= INITIALISER BOUTONS =================
    Private Sub InitialiserBoutons()
        Boutons.Add("ENTREE_MATIN", btnEntréeMatin)
        Boutons.Add("SORTIE_DEJEUNER", btnSortieDéjeuner)
        Boutons.Add("ENTREE_DEJEUNER", btnEntreeDéjeuner)
        Boutons.Add("SORTIE_FIN", btnSortieFin)
    End Sub

    ' ================= CHARGER HORAIRES =================
    Private Sub ChargerHoraireDuJour()
        Using conn = DbConnection.GetConnection()
            conn.Open()

            Dim jour = CInt(DateTime.Now.DayOfWeek) ' 0=Dimanche ... 6=Samedi

            ' Vérifier si le mode Ramadan est actif globalement
            Dim sqlModeGlobal = "SELECT ramadan_actif FROM parametre_global LIMIT 1"
            Using cmd As New NpgsqlCommand(sqlModeGlobal, conn)
                Dim result = cmd.ExecuteScalar()
                ModeJour = If(result IsNot Nothing AndAlso Convert.ToBoolean(result), "RAMADAN", "NORMAL")
            End Using

            ' Charger l'heure entrée et sortie pour le jour et le mode courant
            Dim sqlHoraire = "SELECT heure_entree, heure_sortie
                              FROM parametrehorairetravail
                              WHERE mode=@mode AND jour=@jour
                              LIMIT 1"
            Using cmd As New NpgsqlCommand(sqlHoraire, conn)
                cmd.Parameters.AddWithValue("@mode", ModeJour)
                cmd.Parameters.AddWithValue("@jour", jour)

                Using dr = cmd.ExecuteReader()
                    If dr.Read() Then
                        ' Conversion TimeOnly ou TimeSpan
                        Dim entree = dr("heure_entree")
                        Dim sortie = dr("heure_sortie")

                        HeureEntree = If(TypeOf entree Is TimeOnly, CType(entree, TimeOnly).ToTimeSpan(), CType(entree, TimeSpan))
                        HeureSortie = If(TypeOf sortie Is TimeOnly, CType(sortie, TimeOnly).ToTimeSpan(), CType(sortie, TimeSpan))
                    Else
                        ' Aucun horaire trouvé → désactiver tous les boutons
                        DesactiverTousBoutons()
                        Exit Sub
                    End If
                End Using
            End Using
        End Using
    End Sub

    ' ================= TIMER =================
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Dim nowTime = DateTime.Now.TimeOfDay

        ' ================= ENTREE MATIN =================
        If Not PointageExiste("ENTREE_MATIN") Then
            Dim debut = HeureEntree.Subtract(TimeSpan.FromMinutes(30))
            Dim fin = HeureEntree.Add(TimeSpan.FromHours(4))
            btnEntréeMatin.Enabled = nowTime >= debut AndAlso nowTime <= fin
            btnEntréeMatin.BackColor = If(btnEntréeMatin.Enabled, CouleurActive, CouleurInactive)
        End If

        ' ================= SORTIE DEJEUNER =================
        If PointageExiste("ENTREE_MATIN") AndAlso Not PointageExiste("SORTIE_DEJEUNER") Then
            Dim debutDej As TimeSpan = New TimeSpan(12, 15, 0)
            Dim finDej As TimeSpan = New TimeSpan(13, 15, 0)

            btnSortieDéjeuner.Enabled = nowTime >= debutDej AndAlso nowTime <= finDej
            btnSortieDéjeuner.BackColor = If(btnSortieDéjeuner.Enabled, CouleurActive, CouleurInactive)
        End If

        ' ================= ENTREE DEJEUNER =================
        If PointageExiste("SORTIE_DEJEUNER") AndAlso Not PointageExiste("ENTREE_DEJEUNER") Then
            Dim debutRetour As TimeSpan = New TimeSpan(12, 15, 0)
            Dim finRetour As TimeSpan = New TimeSpan(13, 15, 0)

            btnEntreeDéjeuner.Enabled = nowTime >= debutRetour AndAlso nowTime <= finRetour
            btnEntreeDéjeuner.BackColor = If(btnEntreeDéjeuner.Enabled, CouleurActive, CouleurInactive)
        End If

        ' ================= SORTIE FIN =================
        If PointageExiste("ENTREE_MATIN") AndAlso Not PointageExiste("SORTIE_FIN") Then
            Dim debutSortie = HeureSortie.Subtract(TimeSpan.FromMinutes(30))
            Dim finSortie = HeureSortie.Add(TimeSpan.FromMinutes(60))

            btnSortieFin.Enabled = nowTime >= debutSortie AndAlso nowTime <= finSortie
            btnSortieFin.BackColor = If(btnSortieFin.Enabled, CouleurActive, CouleurInactive)
        End If
        ' ===== SECURITE : TOUJOURS AU MOINS UN BOUTON ACTIF =====
        If Not btnEntréeMatin.Enabled AndAlso
           Not btnSortieDéjeuner.Enabled AndAlso
           Not btnEntreeDéjeuner.Enabled AndAlso
           Not btnSortieFin.Enabled Then

            ' PRIORITE LOGIQUE
            If Not PointageExiste("ENTREE_MATIN") Then
                btnEntréeMatin.Enabled = True
                btnEntréeMatin.BackColor = CouleurActive

            ElseIf Not PointageExiste("SORTIE_DEJEUNER") Then
                btnSortieDéjeuner.Enabled = True
                btnSortieDéjeuner.BackColor = CouleurActive

            ElseIf Not PointageExiste("ENTREE_DEJEUNER") Then
                btnEntreeDéjeuner.Enabled = True
                btnEntreeDéjeuner.BackColor = CouleurActive

            ElseIf Not PointageExiste("SORTIE_FIN") Then
                btnSortieFin.Enabled = True
                btnSortieFin.BackColor = CouleurActive
            End If
        End If
    End Sub

    ' ================= CLICK BOUTONS =================
    Private Sub BtnPointage_Click(sender As Object, e As EventArgs) Handles _
        btnEntréeMatin.Click,
        btnSortieDéjeuner.Click,
        btnEntreeDéjeuner.Click,
        btnSortieFin.Click

        Dim btn = CType(sender, Button)
        Dim typePointage = Boutons.First(Function(x) x.Value Is btn).Key

        Try
            Using conn = DbConnection.GetConnection()
                conn.Open()
                Using cmd As New NpgsqlCommand("CALL inserer_pointage(@id,@type)", conn)
                    cmd.Parameters.AddWithValue("@id", idOperateur)
                    cmd.Parameters.AddWithValue("@type", typePointage)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ChargerPointageJour()
            btn.Enabled = False
            btn.BackColor = CouleurInactive
            MessageBox.Show("Pointage enregistré : " & typePointage)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    ' ================= CHECK EXIST =================
    Private Function PointageExiste(typePointage As String) As Boolean
        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql = "SELECT COUNT(*) FROM pointage
                       WHERE id_operateur=@id
                       AND date_pointage=CURRENT_DATE
                       AND type_pointage=@type"
            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idOperateur)
                cmd.Parameters.AddWithValue("@type", typePointage)
                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

    ' ================= GRID =================
    Private Sub ChargerPointageJour()
        Using conn = DbConnection.GetConnection()
            conn.Open()
            Dim sql = "SELECT heure::time AS ""Heure"",
                              type_pointage AS ""Type"",
                              statut AS ""Statut""
                       FROM pointage
                       WHERE id_operateur=@id
                       AND date_pointage=CURRENT_DATE
                       ORDER BY heure"
            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idOperateur)
                Using da As New NpgsqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    dgvPointage.DataSource = dt
                End Using
            End Using
        End Using
        dgvPointage.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    ' ================= UTIL =================
    Private Sub DesactiverTousBoutons()
        For Each btn In Boutons.Values
            btn.Enabled = False
            btn.BackColor = CouleurInactive
        Next
    End Sub

End Class
