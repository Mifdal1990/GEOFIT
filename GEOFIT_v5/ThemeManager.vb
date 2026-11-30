Imports System.Drawing
Imports System.Windows.Forms
Imports System.Drawing.Drawing2D

Public Class ThemeManager

    ' ================== PALETTE ==================
    Public Shared ReadOnly ColorBackground As Color = Color.FromArgb(28, 28, 32)
    Public Shared ReadOnly ColorPanel As Color = Color.FromArgb(37, 37, 40)
    Public Shared ReadOnly ColorAccent As Color = Color.FromArgb(0, 122, 204)
    Public Shared ReadOnly ColorText As Color = Color.White
    Public Shared ReadOnly ColorPlaceholder As Color = Color.FromArgb(150, 150, 150)
    Private Shared rnd As New Random()

    ' ================== FORM ==================
    Public Shared Sub ApplyFormTheme(frm As Form)
        If frm Is Nothing Then Return
        frm.BackColor = ColorBackground
        For Each ctrl As Control In frm.Controls
            ApplyControlTheme(ctrl)
        Next
    End Sub

    ' ================== CONTROL ==================
    Public Shared Sub ApplyControlTheme(ctrl As Control)
        If ctrl Is Nothing Then Return

        If TypeOf ctrl Is Panel Then
            ctrl.BackColor = ColorPanel
        ElseIf TypeOf ctrl Is Button Then
            ApplyGodButton(DirectCast(ctrl, Button))
        ElseIf TypeOf ctrl Is TextBox Then
            ApplyGodTextBox(DirectCast(ctrl, TextBox))
        ElseIf TypeOf ctrl Is ComboBox Then
            ApplyGodCombo(DirectCast(ctrl, ComboBox))
        ElseIf TypeOf ctrl Is DateTimePicker Then
            ApplyGodDatePicker(DirectCast(ctrl, DateTimePicker))
        ElseIf TypeOf ctrl Is DataGridView Then
            StyleDataGrid(DirectCast(ctrl, DataGridView))
        End If

        For Each c As Control In ctrl.Controls
            ApplyControlTheme(c)
        Next
    End Sub

    ' ================== BUTTON ==================
    Public Shared Sub ApplyGodButton(btn As Button)
        If btn Is Nothing Then Return
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 2
        btn.FlatAppearance.BorderColor = ColorAccent
        btn.BackColor = ColorAccent
        btn.ForeColor = ColorText
        btn.Font = New Font("Segoe UI", 10, FontStyle.Bold)

        RemoveHandler btn.MouseEnter, AddressOf BtnEnterRandom
        RemoveHandler btn.MouseLeave, AddressOf BtnLeaveReset
        AddHandler btn.MouseEnter, AddressOf BtnEnterRandom
        AddHandler btn.MouseLeave, AddressOf BtnLeaveReset
    End Sub

    Private Shared Sub BtnEnterRandom(sender As Object, e As EventArgs)
        Dim b = TryCast(sender, Button)
        If b Is Nothing Then Return
        b.BackColor = Color.FromArgb(rnd.Next(50, 200), rnd.Next(50, 200), rnd.Next(50, 200))
    End Sub

    Private Shared Sub BtnLeaveReset(sender As Object, e As EventArgs)
        Dim b = TryCast(sender, Button)
        If b Is Nothing Then Return
        b.BackColor = ColorAccent
    End Sub

    ' ================== TEXTBOX ==================
    Public Shared Sub ApplyGodTextBox(txt As TextBox)
        If txt Is Nothing Then Return
        txt.BorderStyle = BorderStyle.FixedSingle
        txt.BackColor = ColorPanel
        txt.ForeColor = ColorText
        txt.Font = New Font("Segoe UI", 11)
        txt.Tag = If(String.IsNullOrEmpty(txt.Tag?.ToString()), "Écrire ici...", txt.Tag)
        If String.IsNullOrEmpty(txt.Text) Then
            txt.Text = txt.Tag.ToString()
            txt.ForeColor = ColorPlaceholder
        End If

        RemoveHandler txt.Enter, AddressOf TxtEnter
        RemoveHandler txt.Leave, AddressOf TxtLeave
        AddHandler txt.Enter, AddressOf TxtEnter
        AddHandler txt.Leave, AddressOf TxtLeave
    End Sub

    Private Shared Sub TxtEnter(sender As Object, e As EventArgs)
        Dim tb = TryCast(sender, TextBox)
        If tb Is Nothing Then Return
        tb.BackColor = Color.FromArgb(45, 45, 50)
        If tb.Text = tb.Tag.ToString() Then
            tb.Text = ""
            tb.ForeColor = ColorText
        End If
    End Sub

    Private Shared Sub TxtLeave(sender As Object, e As EventArgs)
        Dim tb = TryCast(sender, TextBox)
        If tb Is Nothing Then Return
        tb.BackColor = ColorPanel
        If String.IsNullOrEmpty(tb.Text) Then
            tb.Text = tb.Tag.ToString()
            tb.ForeColor = ColorPlaceholder
        End If
    End Sub

    ' ================== COMBOBOX ==================
    Public Shared Sub ApplyGodCombo(cmb As ComboBox)
        If cmb Is Nothing Then Return
        cmb.FlatStyle = FlatStyle.Flat
        cmb.BackColor = ColorPanel
        cmb.ForeColor = ColorText
        cmb.Font = New Font("Segoe UI", 10)
        cmb.DrawMode = DrawMode.OwnerDrawFixed
        cmb.DropDownStyle = ComboBoxStyle.DropDownList

        RemoveHandler cmb.DrawItem, AddressOf ComboDraw
        AddHandler cmb.DrawItem, AddressOf ComboDraw
    End Sub

    Private Shared Sub ComboDraw(sender As Object, e As DrawItemEventArgs)
        Dim combo = TryCast(sender, ComboBox)
        If combo Is Nothing Then Return
        e.DrawBackground()
        If e.Index >= 0 Then
            Dim text As String = combo.GetItemText(combo.Items(e.Index))
            Using brush As New SolidBrush(combo.ForeColor)
                e.Graphics.DrawString(text, combo.Font, brush, e.Bounds.Location)
            End Using
        End If
    End Sub

    ' ================== DATETIME PICKER ==================
    Public Shared Sub ApplyGodDatePicker(dt As DateTimePicker)
        If dt Is Nothing Then Return
        dt.BackColor = ColorPanel
        dt.ForeColor = ColorText
        dt.Font = New Font("Segoe UI", 10)
        dt.Format = DateTimePickerFormat.Custom
        dt.CustomFormat = "dd MMM yyyy"
        dt.CalendarMonthBackground = ColorPanel
        dt.CalendarForeColor = ColorText
        dt.CalendarTitleBackColor = ColorAccent
        dt.CalendarTitleForeColor = Color.White
        dt.CalendarTrailingForeColor = Color.Gray
    End Sub

    ' ================== DATAGRID ==================
    Private Shared Sub StyleDataGrid(dgv As DataGridView)
        If dgv Is Nothing Then Return
        dgv.BackgroundColor = ColorPanel
        dgv.BorderStyle = BorderStyle.None
        dgv.EnableHeadersVisualStyles = False
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48)
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = ColorText
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgv.DefaultCellStyle.BackColor = ColorBackground
        dgv.DefaultCellStyle.ForeColor = ColorText
        dgv.DefaultCellStyle.SelectionBackColor = ColorAccent
        dgv.DefaultCellStyle.SelectionForeColor = Color.White
        dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorPanel
        dgv.RowHeadersVisible = False
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.MultiSelect = False
    End Sub

    ' ================== MENU FLOTTANT ==================
    Private Shared selectedPanel As Panel = Nothing

    Public Shared Sub ApplyFloatingMenuPanel(pnl As Panel, Optional labelsOptionnels As List(Of Label) = Nothing)
        If pnl Is Nothing Then Return

        pnl.BackColor = ColorPanel
        pnl.Cursor = Cursors.Hand
        pnl.Padding = New Padding(0)
        pnl.Margin = New Padding(5)

        ' Hover
        AddHandler pnl.MouseEnter, Sub(s, e)
                                       If pnl IsNot selectedPanel Then
                                           pnl.BackColor = ColorAccent
                                           ApplyBackColorToChildren(pnl, pnl.BackColor, labelsOptionnels)
                                       End If
                                   End Sub
        AddHandler pnl.MouseLeave, Sub(s, e)
                                       If pnl IsNot selectedPanel Then
                                           pnl.BackColor = ColorPanel
                                           ApplyBackColorToChildren(pnl, pnl.BackColor, labelsOptionnels)
                                       End If
                                   End Sub

        ' Click
        AddHandler pnl.Click, Sub(s, e)
                                  ' Reset ancien sélectionné
                                  If selectedPanel IsNot Nothing Then
                                      ApplyBackColorToChildren(selectedPanel, ColorPanel, Nothing)
                                      selectedPanel.BackColor = ColorPanel
                                  End If
                                  ' Nouveau sélectionné
                                  selectedPanel = pnl
                                  pnl.BackColor = ColorAccent
                                  ApplyBackColorToChildren(pnl, pnl.BackColor, labelsOptionnels)
                              End Sub

        ' Coins arrondis
        Dim radius As Integer = 10
        AddHandler pnl.Paint, Sub(s, e)
                                  Dim r As New Drawing2D.GraphicsPath()
                                  r.AddArc(0, 0, radius, radius, 180, 90)                                      ' Top-left
                                  r.AddArc(pnl.Width - radius - 1, 0, radius, radius, 270, 90)                 ' Top-right
                                  r.AddArc(pnl.Width - radius - 1, pnl.Height - radius - 1, radius, radius, 0, 90) ' Bottom-right
                                  r.AddArc(0, pnl.Height - radius - 1, radius, radius, 90, 90)                  ' Bottom-left
                                  r.CloseFigure()
                                  pnl.Region = New Region(r)
                              End Sub

    End Sub

    Private Shared Sub ApplyBackColorToChildren(pnl As Panel, clr As Color, Optional labelsOptionnels As List(Of Label) = Nothing)
        For Each c As Control In pnl.Controls
            If labelsOptionnels IsNot Nothing AndAlso TypeOf c Is Label AndAlso labelsOptionnels.Contains(CType(c, Label)) Then
                CType(c, Label).ForeColor = ColorText
            Else
                c.BackColor = clr
                If TypeOf c Is Label Then CType(c, Label).ForeColor = ColorText
            End If
        Next
    End Sub

End Class
