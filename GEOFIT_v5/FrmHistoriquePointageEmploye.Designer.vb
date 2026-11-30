<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmHistoriquePointageEmploye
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
        btnFiltrer = New Button()
        lblFeedback = New Label()
        dtpDateFin = New DateTimePicker()
        btnActualiser = New Button()
        Label6 = New Label()
        Label7 = New Label()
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
        lblTime.Text = "08:29:21"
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
        dgvHistorique.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvHistorique.Location = New Point(379, 182)
        dgvHistorique.Name = "dgvHistorique"
        dgvHistorique.Size = New Size(860, 736)
        dgvHistorique.TabIndex = 18
        ' 
        ' dtpDateDebut
        ' 
        dtpDateDebut.Format = DateTimePickerFormat.Short
        dtpDateDebut.Location = New Point(542, 138)
        dtpDateDebut.Name = "dtpDateDebut"
        dtpDateDebut.Size = New Size(97, 23)
        dtpDateDebut.TabIndex = 19
        ' 
        ' btnFiltrer
        ' 
        btnFiltrer.BackColor = Color.Aquamarine
        btnFiltrer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnFiltrer.ForeColor = SystemColors.ButtonHighlight
        btnFiltrer.Location = New Point(983, 130)
        btnFiltrer.Name = "btnFiltrer"
        btnFiltrer.Size = New Size(99, 31)
        btnFiltrer.TabIndex = 20
        btnFiltrer.Text = "Filtrer"
        btnFiltrer.UseVisualStyleBackColor = False
        ' 
        ' lblFeedback
        ' 
        lblFeedback.AutoSize = True
        lblFeedback.Location = New Point(123, 62)
        lblFeedback.Name = "lblFeedback"
        lblFeedback.Size = New Size(0, 15)
        lblFeedback.TabIndex = 21
        ' 
        ' dtpDateFin
        ' 
        dtpDateFin.Format = DateTimePickerFormat.Short
        dtpDateFin.Location = New Point(825, 137)
        dtpDateFin.Name = "dtpDateFin"
        dtpDateFin.Size = New Size(97, 23)
        dtpDateFin.TabIndex = 31
        ' 
        ' btnActualiser
        ' 
        btnActualiser.BackColor = Color.Gold
        btnActualiser.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnActualiser.ForeColor = SystemColors.ButtonHighlight
        btnActualiser.Location = New Point(1139, 130)
        btnActualiser.Name = "btnActualiser"
        btnActualiser.Size = New Size(99, 31)
        btnActualiser.TabIndex = 32
        btnActualiser.Text = "Actualiser"
        btnActualiser.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(698, 138)
        Label6.Name = "Label6"
        Label6.Size = New Size(73, 21)
        Label6.TabIndex = 50
        Label6.Text = "Date Fin"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = SystemColors.ButtonHighlight
        Label7.Location = New Point(380, 139)
        Label7.Name = "Label7"
        Label7.Size = New Size(97, 21)
        Label7.TabIndex = 49
        Label7.Text = "Date Début"
        ' 
        ' FrmHistoriquePointageEmploye
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(1523, 994)
        Controls.Add(Label6)
        Controls.Add(Label7)
        Controls.Add(btnActualiser)
        Controls.Add(dtpDateFin)
        Controls.Add(lblFeedback)
        Controls.Add(btnFiltrer)
        Controls.Add(dtpDateDebut)
        Controls.Add(dgvHistorique)
        Name = "FrmHistoriquePointageEmploye"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmHistoriquePointage"
        Controls.SetChildIndex(dgvHistorique, 0)
        Controls.SetChildIndex(dtpDateDebut, 0)
        Controls.SetChildIndex(btnFiltrer, 0)
        Controls.SetChildIndex(lblFeedback, 0)
        Controls.SetChildIndex(dtpDateFin, 0)
        Controls.SetChildIndex(btnActualiser, 0)
        Controls.SetChildIndex(Label7, 0)
        Controls.SetChildIndex(Label6, 0)
        Controls.SetChildIndex(panelFooter, 0)
        Controls.SetChildIndex(panelHeader, 0)
        panelFooter.ResumeLayout(False)
        CType(dgvHistorique, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents dgvHistorique As DataGridView
    Friend WithEvents dtpDateDebut As DateTimePicker
    Friend WithEvents btnFiltrer As Button
    Friend WithEvents lblFeedback As Label
    Friend WithEvents dtpDateFin As DateTimePicker
    Friend WithEvents btnActualiser As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
End Class
