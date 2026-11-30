Imports System.Drawing
Imports System.Windows.Forms

Public Class FrmOverlay
    Inherits Form

    Private idOperateur As Integer

    Public Sub New(idOperateur As Integer)
        Me.idOperateur = idOperateur
    End Sub

    Private Sub FrmOverlay_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Plein écran
        Me.FormBorderStyle = FormBorderStyle.None
        Me.WindowState = FormWindowState.Maximized

        ' Couleur gris sombre
        Me.BackColor = Color.Black

        ' Opacité 50%
        Me.Opacity = 0.7

        ' Toujours derrière popup
        Me.TopMost = False

        ' Pas visible dans ALT+TAB
        Me.ShowInTaskbar = False

    End Sub

End Class
