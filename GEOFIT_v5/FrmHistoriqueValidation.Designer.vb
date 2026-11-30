<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmHistoriqueValidation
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
        dtpDateFin = New DateTimePicker()
        btnFiltrer = New Button()
        Label1 = New Label()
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
        lblTime.Text = "08:48:00"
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
        dgvHistorique.Location = New Point(471, 207)
        dgvHistorique.Name = "dgvHistorique"
        dgvHistorique.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvHistorique.Size = New Size(794, 686)
        dgvHistorique.TabIndex = 0
        ' 
        ' dtpDateDebut
        ' 
        dtpDateDebut.Format = DateTimePickerFormat.Short
        dtpDateDebut.Location = New Point(662, 151)
        dtpDateDebut.Name = "dtpDateDebut"
        dtpDateDebut.Size = New Size(86, 23)
        dtpDateDebut.TabIndex = 1
        ' 
        ' dtpDateFin
        ' 
        dtpDateFin.Format = DateTimePickerFormat.Short
        dtpDateFin.Location = New Point(992, 149)
        dtpDateFin.Name = "dtpDateFin"
        dtpDateFin.Size = New Size(102, 23)
        dtpDateFin.TabIndex = 4
        ' 
        ' btnFiltrer
        ' 
        btnFiltrer.BackColor = Color.DarkOrange
        btnFiltrer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnFiltrer.ForeColor = SystemColors.ButtonHighlight
        btnFiltrer.Location = New Point(1179, 146)
        btnFiltrer.Name = "btnFiltrer"
        btnFiltrer.Size = New Size(85, 27)
        btnFiltrer.TabIndex = 5
        btnFiltrer.Text = "Filtrer"
        btnFiltrer.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(471, 152)
        Label1.Name = "Label1"
        Label1.Size = New Size(97, 21)
        Label1.TabIndex = 7
        Label1.Text = "Date Debut"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(838, 151)
        Label3.Name = "Label3"
        Label3.Size = New Size(73, 21)
        Label3.TabIndex = 9
        Label3.Text = "Date Fin"
        ' 
        ' FrmHistoriqueValidation
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(1523, 994)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Controls.Add(btnFiltrer)
        Controls.Add(dtpDateFin)
        Controls.Add(dtpDateDebut)
        Controls.Add(dgvHistorique)
        Name = "FrmHistoriqueValidation"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmHistoriqueValidation"
        Controls.SetChildIndex(dgvHistorique, 0)
        Controls.SetChildIndex(dtpDateDebut, 0)
        Controls.SetChildIndex(dtpDateFin, 0)
        Controls.SetChildIndex(btnFiltrer, 0)
        Controls.SetChildIndex(Label1, 0)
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
    Friend WithEvents dtpDateFin As DateTimePicker
    Friend WithEvents btnFiltrer As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
End Class
