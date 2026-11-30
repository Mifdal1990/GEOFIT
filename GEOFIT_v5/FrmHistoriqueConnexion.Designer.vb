<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmHistoriqueConnexion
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
        btnFiltrerDate = New Button()
        btnRefresh = New Button()
        dtpDateDebut = New DateTimePicker()
        dtpDateFin = New DateTimePicker()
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
        lblTime.Text = "08:48:54"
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
        dgvHistorique.Location = New Point(362, 176)
        dgvHistorique.Name = "dgvHistorique"
        dgvHistorique.ReadOnly = True
        dgvHistorique.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvHistorique.Size = New Size(900, 666)
        dgvHistorique.TabIndex = 0
        ' 
        ' btnFiltrerDate
        ' 
        btnFiltrerDate.BackColor = Color.DarkOrange
        btnFiltrerDate.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnFiltrerDate.ForeColor = SystemColors.ButtonHighlight
        btnFiltrerDate.Location = New Point(1145, 118)
        btnFiltrerDate.Name = "btnFiltrerDate"
        btnFiltrerDate.Size = New Size(116, 30)
        btnFiltrerDate.TabIndex = 1
        btnFiltrerDate.Text = "Filtrer"
        btnFiltrerDate.UseVisualStyleBackColor = False
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.LimeGreen
        btnRefresh.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRefresh.ForeColor = SystemColors.ButtonHighlight
        btnRefresh.Location = New Point(789, 872)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(102, 35)
        btnRefresh.TabIndex = 39
        btnRefresh.Text = "Actualiser"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' dtpDateDebut
        ' 
        dtpDateDebut.Format = DateTimePickerFormat.Short
        dtpDateDebut.Location = New Point(528, 124)
        dtpDateDebut.Name = "dtpDateDebut"
        dtpDateDebut.Size = New Size(102, 23)
        dtpDateDebut.TabIndex = 35
        ' 
        ' dtpDateFin
        ' 
        dtpDateFin.Format = DateTimePickerFormat.Short
        dtpDateFin.Location = New Point(918, 122)
        dtpDateFin.Name = "dtpDateFin"
        dtpDateFin.Size = New Size(94, 23)
        dtpDateFin.TabIndex = 36
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(363, 124)
        Label2.Name = "Label2"
        Label2.Size = New Size(118, 21)
        Label2.TabIndex = 37
        Label2.Text = "Date de début"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(750, 124)
        Label3.Name = "Label3"
        Label3.Size = New Size(94, 21)
        Label3.TabIndex = 38
        Label3.Text = "Date de fin"
        ' 
        ' FrmHistoriqueConnexion
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(1523, 994)
        Controls.Add(btnRefresh)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(dtpDateFin)
        Controls.Add(dtpDateDebut)
        Controls.Add(btnFiltrerDate)
        Controls.Add(dgvHistorique)
        Name = "FrmHistoriqueConnexion"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmHistoriqueConnexion"
        Controls.SetChildIndex(dgvHistorique, 0)
        Controls.SetChildIndex(btnFiltrerDate, 0)
        Controls.SetChildIndex(dtpDateDebut, 0)
        Controls.SetChildIndex(dtpDateFin, 0)
        Controls.SetChildIndex(Label2, 0)
        Controls.SetChildIndex(Label3, 0)
        Controls.SetChildIndex(btnRefresh, 0)
        Controls.SetChildIndex(panelFooter, 0)
        Controls.SetChildIndex(panelHeader, 0)
        panelFooter.ResumeLayout(False)
        CType(dgvHistorique, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvHistorique As DataGridView
    Friend WithEvents btnFiltrerDate As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents dtpDateDebut As DateTimePicker
    Friend WithEvents dtpDateFin As DateTimePicker
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
End Class
