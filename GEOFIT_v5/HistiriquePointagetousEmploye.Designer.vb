<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HistiriquePointagetousEmploye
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
        cboOperateur = New ComboBox()
        dgvHistorique = New DataGridView()
        dtpDateDebut = New DateTimePicker()
        dtpDateFin = New DateTimePicker()
        btnFiltrer = New Button()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        btnActualiser = New Button()
        btnExporterCSV = New Button()
        cbFiltreStatut = New ComboBox()
        Statut = New Label()
        panelFooter.SuspendLayout()
        CType(dgvHistorique, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' panelHeader
        ' 
        panelHeader.Size = New Size(1791, 70)
        ' 
        ' lblTitle
        ' 
        lblTitle.Location = New Point(719, 0)
        lblTitle.Size = New Size(352, 70)
        ' 
        ' lblUser
        ' 
        lblUser.Size = New Size(338, 70)
        ' 
        ' lblTime
        ' 
        lblTime.Location = New Point(1435, 0)
        lblTime.Size = New Size(353, 70)
        lblTime.Text = "17:26:21"
        ' 
        ' lblRamadan
        ' 
        lblRamadan.Location = New Point(1077, 0)
        lblRamadan.Size = New Size(352, 70)
        ' 
        ' lblRamadan2
        ' 
        lblRamadan2.Location = New Point(361, 0)
        lblRamadan2.Size = New Size(352, 70)
        ' 
        ' panelFooter
        ' 
        panelFooter.Location = New Point(0, 1030)
        panelFooter.Size = New Size(1791, 70)
        ' 
        ' lblFooter
        ' 
        lblFooter.Size = New Size(1791, 70)
        ' 
        ' cboOperateur
        ' 
        cboOperateur.FormattingEnabled = True
        cboOperateur.Location = New Point(705, 143)
        cboOperateur.Name = "cboOperateur"
        cboOperateur.Size = New Size(152, 23)
        cboOperateur.TabIndex = 0
        ' 
        ' dgvHistorique
        ' 
        dgvHistorique.AllowUserToAddRows = False
        dgvHistorique.AllowUserToDeleteRows = False
        dgvHistorique.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvHistorique.Location = New Point(190, 187)
        dgvHistorique.Name = "dgvHistorique"
        dgvHistorique.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvHistorique.Size = New Size(1332, 615)
        dgvHistorique.TabIndex = 1
        ' 
        ' dtpDateDebut
        ' 
        dtpDateDebut.Format = DateTimePickerFormat.Short
        dtpDateDebut.Location = New Point(305, 140)
        dtpDateDebut.Name = "dtpDateDebut"
        dtpDateDebut.Size = New Size(97, 23)
        dtpDateDebut.TabIndex = 2
        ' 
        ' dtpDateFin
        ' 
        dtpDateFin.Format = DateTimePickerFormat.Short
        dtpDateFin.Location = New Point(495, 141)
        dtpDateFin.Name = "dtpDateFin"
        dtpDateFin.Size = New Size(99, 23)
        dtpDateFin.TabIndex = 3
        ' 
        ' btnFiltrer
        ' 
        btnFiltrer.BackColor = Color.Aquamarine
        btnFiltrer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnFiltrer.ForeColor = SystemColors.ButtonHighlight
        btnFiltrer.Location = New Point(1256, 135)
        btnFiltrer.Name = "btnFiltrer"
        btnFiltrer.Size = New Size(130, 30)
        btnFiltrer.TabIndex = 4
        btnFiltrer.Text = "Filtrer"
        btnFiltrer.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(199, 140)
        Label2.Name = "Label2"
        Label2.Size = New Size(97, 21)
        Label2.TabIndex = 13
        Label2.Text = "Date Début"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(412, 142)
        Label3.Name = "Label3"
        Label3.Size = New Size(73, 21)
        Label3.TabIndex = 14
        Label3.Text = "Date Fin"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(604, 140)
        Label4.Name = "Label4"
        Label4.Size = New Size(94, 21)
        Label4.TabIndex = 15
        Label4.Text = "Operateurs"
        ' 
        ' btnActualiser
        ' 
        btnActualiser.BackColor = Color.Gold
        btnActualiser.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnActualiser.ForeColor = SystemColors.ButtonHighlight
        btnActualiser.Location = New Point(1392, 135)
        btnActualiser.Name = "btnActualiser"
        btnActualiser.Size = New Size(130, 30)
        btnActualiser.TabIndex = 62
        btnActualiser.Text = "Actualiser"
        btnActualiser.UseVisualStyleBackColor = False
        ' 
        ' btnExporterCSV
        ' 
        btnExporterCSV.BackColor = Color.Aquamarine
        btnExporterCSV.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExporterCSV.ForeColor = SystemColors.ButtonHighlight
        btnExporterCSV.Location = New Point(1118, 135)
        btnExporterCSV.Name = "btnExporterCSV"
        btnExporterCSV.Size = New Size(130, 30)
        btnExporterCSV.TabIndex = 63
        btnExporterCSV.Text = "ExporterCSV"
        btnExporterCSV.UseVisualStyleBackColor = False
        ' 
        ' cbFiltreStatut
        ' 
        cbFiltreStatut.FormattingEnabled = True
        cbFiltreStatut.Location = New Point(953, 140)
        cbFiltreStatut.Name = "cbFiltreStatut"
        cbFiltreStatut.Size = New Size(152, 23)
        cbFiltreStatut.TabIndex = 64
        ' 
        ' Statut
        ' 
        Statut.AutoSize = True
        Statut.BackColor = Color.Transparent
        Statut.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Statut.ForeColor = SystemColors.ButtonHighlight
        Statut.Location = New Point(877, 142)
        Statut.Name = "Statut"
        Statut.Size = New Size(56, 21)
        Statut.TabIndex = 65
        Statut.Text = "Statut"
        ' 
        ' HistiriquePointagetousEmploye
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(1791, 1100)
        Controls.Add(Statut)
        Controls.Add(cbFiltreStatut)
        Controls.Add(btnExporterCSV)
        Controls.Add(btnActualiser)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(btnFiltrer)
        Controls.Add(dtpDateFin)
        Controls.Add(dtpDateDebut)
        Controls.Add(dgvHistorique)
        Controls.Add(cboOperateur)
        ForeColor = SystemColors.HotTrack
        Name = "HistiriquePointagetousEmploye"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form2"
        Controls.SetChildIndex(cboOperateur, 0)
        Controls.SetChildIndex(dgvHistorique, 0)
        Controls.SetChildIndex(dtpDateDebut, 0)
        Controls.SetChildIndex(dtpDateFin, 0)
        Controls.SetChildIndex(btnFiltrer, 0)
        Controls.SetChildIndex(Label2, 0)
        Controls.SetChildIndex(Label3, 0)
        Controls.SetChildIndex(Label4, 0)
        Controls.SetChildIndex(btnActualiser, 0)
        Controls.SetChildIndex(panelFooter, 0)
        Controls.SetChildIndex(panelHeader, 0)
        Controls.SetChildIndex(btnExporterCSV, 0)
        Controls.SetChildIndex(cbFiltreStatut, 0)
        Controls.SetChildIndex(Statut, 0)
        panelFooter.ResumeLayout(False)
        CType(dgvHistorique, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents cboOperateur As ComboBox
    Friend WithEvents dgvHistorique As DataGridView
    Friend WithEvents dtpDateDebut As DateTimePicker
    Friend WithEvents dtpDateFin As DateTimePicker
    Friend WithEvents btnFiltrer As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnActualiser As Button
    Private id_Operateur As Integer
    Friend WithEvents btnExporterCSV As Button
    Friend WithEvents cbFiltreStatut As ComboBox
    Friend WithEvents Statut As Label


End Class
