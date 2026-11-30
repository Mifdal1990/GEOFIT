<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmHistoriqueModificationOperateurs
    Inherits BaseFormModern

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        dgvHistorique = New DataGridView()
        dtpDateDebut = New DateTimePicker()
        cbFiltreAction = New ComboBox()
        btnFiltrer = New Button()
        btnReset = New Button()
        dtpDateFin = New DateTimePicker()
        DateDebut = New Label()
        Label2 = New Label()
        Label3 = New Label()
        panelFooter.SuspendLayout()
        CType(dgvHistorique, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' panelHeader
        ' 
        panelHeader.Size = New Size(1523, 70)
        ' 
        ' lblTitle
        ' 
        lblTitle.Location = New Point(611, 0)
        lblTitle.Size = New Size(298, 70)
        ' 
        ' lblUser
        ' 
        lblUser.Size = New Size(284, 70)
        ' 
        ' lblTime
        ' 
        lblTime.Location = New Point(1219, 0)
        lblTime.Size = New Size(301, 70)
        lblTime.Text = "08:47:17"
        ' 
        ' lblRamadan
        ' 
        lblRamadan.Location = New Point(915, 0)
        lblRamadan.Size = New Size(298, 70)
        ' 
        ' lblRamadan2
        ' 
        lblRamadan2.Location = New Point(307, 0)
        lblRamadan2.Size = New Size(298, 70)
        ' 
        ' panelFooter
        ' 
        panelFooter.Location = New Point(0, 924)
        panelFooter.Size = New Size(1523, 70)
        ' 
        ' lblFooter
        ' 
        lblFooter.Size = New Size(1523, 70)
        ' 
        ' dgvHistorique
        ' 
        dgvHistorique.AllowUserToAddRows = False
        dgvHistorique.AllowUserToDeleteRows = False
        dgvHistorique.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvHistorique.Location = New Point(385, 173)
        dgvHistorique.Name = "dgvHistorique"
        dgvHistorique.ReadOnly = True
        dgvHistorique.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvHistorique.Size = New Size(879, 661)
        dgvHistorique.TabIndex = 0
        ' 
        ' dtpDateDebut
        ' 
        dtpDateDebut.Format = DateTimePickerFormat.Short
        dtpDateDebut.Location = New Point(495, 128)
        dtpDateDebut.Name = "dtpDateDebut"
        dtpDateDebut.Size = New Size(87, 23)
        dtpDateDebut.TabIndex = 31
        ' 
        ' cbFiltreAction
        ' 
        cbFiltreAction.FormattingEnabled = True
        cbFiltreAction.Location = New Point(1031, 126)
        cbFiltreAction.Name = "cbFiltreAction"
        cbFiltreAction.Size = New Size(121, 23)
        cbFiltreAction.TabIndex = 32
        ' 
        ' btnFiltrer
        ' 
        btnFiltrer.BackColor = Color.DarkOrange
        btnFiltrer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnFiltrer.ForeColor = SystemColors.ButtonHighlight
        btnFiltrer.Location = New Point(1190, 126)
        btnFiltrer.Name = "btnFiltrer"
        btnFiltrer.Size = New Size(74, 29)
        btnFiltrer.TabIndex = 33
        btnFiltrer.Text = "Filtrer"
        btnFiltrer.UseVisualStyleBackColor = False
        ' 
        ' btnReset
        ' 
        btnReset.BackColor = Color.LimeGreen
        btnReset.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReset.ForeColor = SystemColors.ButtonHighlight
        btnReset.Location = New Point(757, 875)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(100, 32)
        btnReset.TabIndex = 34
        btnReset.Text = "Actualiser"
        btnReset.UseVisualStyleBackColor = False
        ' 
        ' dtpDateFin
        ' 
        dtpDateFin.Format = DateTimePickerFormat.Short
        dtpDateFin.Location = New Point(722, 126)
        dtpDateFin.Name = "dtpDateFin"
        dtpDateFin.Size = New Size(87, 23)
        dtpDateFin.TabIndex = 35
        ' 
        ' DateDebut
        ' 
        DateDebut.AutoSize = True
        DateDebut.BackColor = Color.Transparent
        DateDebut.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DateDebut.ForeColor = SystemColors.ButtonHighlight
        DateDebut.Location = New Point(382, 128)
        DateDebut.Name = "DateDebut"
        DateDebut.Size = New Size(97, 21)
        DateDebut.TabIndex = 36
        DateDebut.Text = "Date Debut"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(614, 130)
        Label2.Name = "Label2"
        Label2.Size = New Size(73, 21)
        Label2.TabIndex = 37
        Label2.Text = "Date Fin"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(886, 129)
        Label3.Name = "Label3"
        Label3.Size = New Size(103, 21)
        Label3.TabIndex = 38
        Label3.Text = "Filtre Action"
        ' 
        ' FrmHistoriqueModificationOperateurs
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(1523, 994)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(DateDebut)
        Controls.Add(dtpDateFin)
        Controls.Add(btnReset)
        Controls.Add(btnFiltrer)
        Controls.Add(cbFiltreAction)
        Controls.Add(dtpDateDebut)
        Controls.Add(dgvHistorique)
        Name = "FrmHistoriqueModificationOperateurs"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form2"
        Controls.SetChildIndex(dgvHistorique, 0)
        Controls.SetChildIndex(dtpDateDebut, 0)
        Controls.SetChildIndex(cbFiltreAction, 0)
        Controls.SetChildIndex(btnFiltrer, 0)
        Controls.SetChildIndex(btnReset, 0)
        Controls.SetChildIndex(dtpDateFin, 0)
        Controls.SetChildIndex(DateDebut, 0)
        Controls.SetChildIndex(Label2, 0)
        Controls.SetChildIndex(Label3, 0)
        Controls.SetChildIndex(panelFooter, 0)
        Controls.SetChildIndex(panelHeader, 0)
        panelFooter.ResumeLayout(False)
        CType(dgvHistorique, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvHistorique As DataGridView
    Friend WithEvents dtpDateDebut As DateTimePicker
    Friend WithEvents cbFiltreAction As ComboBox
    Friend WithEvents btnFiltrer As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents dtpDateFin As DateTimePicker
    Friend WithEvents DateDebut As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
End Class
