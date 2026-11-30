Imports System.Drawing
Imports System.Windows.Forms
Imports Npgsql

Public Class FrmOverlayActivites
    Inherits Form

    ' ================= VARIABLES =================
    Private clbActivites As CheckedListBox
    Private btnValider As Button
    Private btnAnnuler As Button

    Private txtDescription As TextBox
    Private txtNb As TextBox
    Private cbStatut As ComboBox
    Private cbUnite As ComboBox
    Private txtPrix As TextBox

    Private dataActivites As New Dictionary(Of String, ActiviteModel)
    Private currentActivite As String = ""

    ' ================= CONSTRUCTEUR =================
    Public Sub New()
        Me.FormBorderStyle = FormBorderStyle.None
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Size = New Size(420, 500)
        Me.BackColor = Color.Gray
        Me.Opacity = 0.95
        Me.TopMost = True

        InitializeControls()
        ChargerUnitesOeuvre() ' Charger le ComboBox Unité œuvre au démarrage
        InitialiserStatut()    ' Charger le ComboBox Statut
    End Sub

    ' ================= INITIALISATION CONTROLS =================
    Private Sub InitializeControls()
        ' CheckedListBox
        clbActivites = New CheckedListBox()
        clbActivites.Location = New Point(50, 30)
        clbActivites.Size = New Size(300, 150)
        AddHandler clbActivites.SelectedIndexChanged, AddressOf ActiviteSelectionnee

        ' Champs d'activité
        txtDescription = New TextBox() With {.Location = New Point(50, 200), .Width = 300, .PlaceholderText = "Description"}
        txtNb = New TextBox() With {.Location = New Point(50, 240), .Width = 140, .PlaceholderText = "Nombre prévu"}

        ' ComboBox Statut
        cbStatut = New ComboBox() With {
            .Location = New Point(210, 240),
            .Width = 140,
            .DropDownStyle = ComboBoxStyle.DropDownList
        }

        ' ComboBox Unité œuvre
        cbUnite = New ComboBox() With {
            .Location = New Point(50, 280),
            .Width = 140,
            .DropDownStyle = ComboBoxStyle.DropDownList
        }

        ' Dans InitializeControls
        txtPrix = New TextBox() With {.Location = New Point(210, 280), .Width = 140, .PlaceholderText = "Prix"}
        AddHandler txtPrix.KeyPress, AddressOf TxtPrix_KeyPress ' <--- Ajoutez cette ligne
        ' Boutons
        btnValider = New Button() With {.Text = "Valider", .Location = New Point(80, 350)}
        AddHandler btnValider.Click, AddressOf BtnValider_Click

        btnAnnuler = New Button() With {.Text = "Annuler", .Location = New Point(220, 350)}
        AddHandler btnAnnuler.Click, AddressOf BtnAnnuler_Click

        ' Ajouter tous les contrôles
        Me.Controls.AddRange({clbActivites, txtDescription, txtNb, cbStatut, cbUnite, txtPrix, btnValider, btnAnnuler})
    End Sub

    ' ================= INITIALISATION STATUT =================
    Private Sub InitialiserStatut()
        cbStatut.Items.Clear()
        cbStatut.Items.AddRange(New String() {"En cours", "Terminée", "À facturer"})
        cbStatut.SelectedIndex = 0
    End Sub
    Private Sub TxtPrix_KeyPress(sender As Object, e As KeyPressEventArgs)
        ' 1. Convertir le point en virgule automatiquement
        If e.KeyChar = "."c Then
            e.KeyChar = ","c
        End If

        ' 2. Autoriser : Chiffres, Touche Retour (Backspace), et UNE SEULE virgule
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso e.KeyChar <> ","c Then
            e.Handled = True ' Bloque le caractère
        End If

        ' 3. Empêcher d'avoir deux virgules dans le même champ
        If e.KeyChar = ","c AndAlso DirectCast(sender, TextBox).Text.Contains(",") Then
            e.Handled = True ' Bloque si une virgule existe déjà
        End If
    End Sub

    ' ================= CLASSE ACTIVITEMODEL =================
    Public Class ActiviteModel
        Public Property Nom As String
        Public Property Description As String
        Public Property NombrePrevu As Integer
        Public Property Statut As String
        Public Property UniteOeuvre As String
        Public Property Prix As Decimal
    End Class

    ' ================= CHANGEMENT ACTIVITE =================
    Private Sub ActiviteSelectionnee(sender As Object, e As EventArgs)
        SauvegarderActivite()

        If clbActivites.SelectedItem Is Nothing Then Exit Sub
        currentActivite = clbActivites.SelectedItem.ToString()

        If dataActivites.ContainsKey(currentActivite) Then
            Dim act = dataActivites(currentActivite)
            txtDescription.Text = act.Description
            txtNb.Text = act.NombrePrevu.ToString()
            cbStatut.SelectedItem = act.Statut
            cbUnite.SelectedItem = act.UniteOeuvre
            txtPrix.Text = act.Prix.ToString()
        Else
            txtDescription.Clear()
            txtNb.Text = "0"
            cbStatut.SelectedIndex = 0
            If cbUnite.Items.Count > 0 Then cbUnite.SelectedIndex = 0
            txtPrix.Text = "0"
        End If
    End Sub

    ' ================= SAUVEGARDE ACTIVITE =================
    Private Sub SauvegarderActivite()
        If String.IsNullOrEmpty(currentActivite) Then Exit Sub

        Dim act As New ActiviteModel With {
            .Nom = currentActivite,
            .Description = If(txtDescription.Text, ""),
            .NombrePrevu = If(IsNumeric(txtNb.Text), CInt(txtNb.Text), 0),
            .Statut = If(cbStatut.SelectedItem?.ToString(), "En cours"),
            .UniteOeuvre = If(cbUnite.SelectedItem?.ToString(), ""),
            .Prix = If(IsNumeric(txtPrix.Text), CDec(txtPrix.Text), 0)
        }

        dataActivites(currentActivite) = act
    End Sub

    ' ================= VALIDER =================
    Private Sub BtnValider_Click(sender As Object, e As EventArgs)
        SauvegarderActivite()

        If clbActivites.CheckedItems.Count = 0 Then
            MessageBox.Show("Sélectionnez au moins une activité")
            Return
        End If

        Dim result As New Dictionary(Of String, ActiviteModel)
        For Each item In clbActivites.CheckedItems
            Dim nom As String = item.ToString()
            If dataActivites.ContainsKey(nom) Then
                result(nom) = dataActivites(nom)
            Else
                result(nom) = New ActiviteModel With {
                    .Nom = nom,
                    .Description = "",
                    .NombrePrevu = 0,
                    .Statut = If(cbStatut.Items.Count > 0, cbStatut.Items(0).ToString(), "En cours"),
                    .UniteOeuvre = If(cbUnite.Items.Count > 0, cbUnite.Items(0).ToString(), ""),
                    .Prix = 0
                }
            End If
        Next

        dataActivites = result
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    ' ================= ANNULER =================
    Private Sub BtnAnnuler_Click(sender As Object, e As EventArgs)
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    ' ================= RESULTAT =================
    Public ReadOnly Property ActivitesSelectionnees As List(Of ActiviteModel)
        Get
            Return dataActivites.Values.ToList()
        End Get
    End Property

    ' ================= AJOUT ACTIVITES =================
    Public Sub AjouterActivites(items As List(Of String))
        clbActivites.Items.Clear()
        For Each s As String In items
            clbActivites.Items.Add(s)
        Next
    End Sub

    ' ================= CHARGEMENT UNITE OEUVRE =================
    Private Sub ChargerUnitesOeuvre()
        Try
            Using conn As NpgsqlConnection = DbConnection.GetConnection()
                conn.Open()
                Dim sql As String = "SELECT nom_unite FROM unite_oeuvre ORDER BY nom_unite"
                Using cmd As New NpgsqlCommand(sql, conn)
                    Using reader As NpgsqlDataReader = cmd.ExecuteReader()
                        cbUnite.Items.Clear()
                        While reader.Read()
                            cbUnite.Items.Add(reader("nom_unite").ToString())
                        End While
                    End Using
                End Using
            End Using

            If cbUnite.Items.Count > 0 Then cbUnite.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement des unités d'oeuvre : " & ex.Message)
        End Try
    End Sub

    ' ================= CREATION ACTIVITES DANS LA BASE =================
    Public Sub CreerActivites(idSousLotCree As Integer, conn As NpgsqlConnection, Optional creerToutes As Boolean = False)
        Dim itemsToCreate As IEnumerable(Of Object)

        If creerToutes Then
            itemsToCreate = clbActivites.Items.Cast(Of Object)()
        Else
            itemsToCreate = clbActivites.CheckedItems.Cast(Of Object)()
        End If

        For Each item In itemsToCreate
            Dim nomAct As String = item.ToString()
            Dim act As ActiviteModel
            If dataActivites.ContainsKey(nomAct) Then
                act = dataActivites(nomAct)
            Else
                act = New ActiviteModel With {
                    .Nom = nomAct,
                    .Description = "",
                    .NombrePrevu = 0,
                    .Statut = "En cours",
                    .UniteOeuvre = If(cbUnite.Items.Count > 0, cbUnite.Items(0).ToString(), ""),
                    .Prix = 0
                }
            End If

            Dim sqlAct As String = "INSERT INTO activite
                (id_sous_lot, nom, description, nombre_prevu, statut, unite_oeuvre, prix)
                VALUES(@souslot, @nom, @desc, @nb, @statut, @uo, @prix)"

            Using cmdAct As New NpgsqlCommand(sqlAct, conn)
                cmdAct.Parameters.AddWithValue("@souslot", idSousLotCree)
                cmdAct.Parameters.AddWithValue("@nom", act.Nom)
                cmdAct.Parameters.AddWithValue("@desc", act.Description)
                cmdAct.Parameters.AddWithValue("@nb", act.NombrePrevu)
                cmdAct.Parameters.AddWithValue("@statut", act.Statut)
                cmdAct.Parameters.AddWithValue("@uo", act.UniteOeuvre)
                cmdAct.Parameters.AddWithValue("@prix", act.Prix)
                cmdAct.ExecuteNonQuery()
            End Using
        Next
    End Sub

End Class