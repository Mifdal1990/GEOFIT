Imports System.Drawing
Imports System.Windows.Forms
Imports System.Drawing.Drawing2D

Public Class CircleColor
    Inherits Panel

    Public Sub New()
        Me.Size = New Size(16, 16)
        Me.Margin = New Padding(5)
        Me.BackColor = Color.Gray
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        MyBase.OnPaint(e)

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        Dim rect As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)

        Using brush As New SolidBrush(Me.BackColor)
            e.Graphics.FillEllipse(brush, rect)
        End Using

        Using pen As New Pen(Color.Gray)
            e.Graphics.DrawEllipse(pen, rect)
        End Using

    End Sub

End Class