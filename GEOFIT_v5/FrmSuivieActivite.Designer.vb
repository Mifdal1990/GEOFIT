<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSuivieActivite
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
        dgvTemps = New DataGridView()
        btnSupprimer = New Button()
        cbProjet = New ComboBox()
        cbLot = New ComboBox()
        cbSousLot = New ComboBox()
        cbActivite = New ComboBox()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        NpgsqlDataAdapter1 = New Npgsql.NpgsqlDataAdapter()
        dtpFin = New DateTimePicker()
        dtpDebut = New DateTimePicker()
        btnFiltrer = New Button()
        btnActualiser = New Button()
        Label6 = New Label()
        Label7 = New Label()
        lblTotalHeures = New Label()
        panelFooter.SuspendLayout()
        CType(dgvTemps, ComponentModel.ISupportInitialize).BeginInit()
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
        lblTime.Text = "08:30:42"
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
        panelFooter.Location = New Point(0, 1003)
        panelFooter.Size = New Size(1523, 70)
        ' 
        ' lblFooter
        ' 
        lblFooter.Size = New Size(1523, 70)
        ' 
        ' dgvTemps
        ' 
        dgvTemps.AllowUserToAddRows = False
        dgvTemps.AllowUserToDeleteRows = False
        dgvTemps.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTemps.Location = New Point(335, 289)
        dgvTemps.Name = "dgvTemps"
        dgvTemps.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTemps.Size = New Size(900, 621)
        dgvTemps.TabIndex = 0
        ' 
        ' btnSupprimer
        ' 
        btnSupprimer.BackColor = Color.Red
        btnSupprimer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSupprimer.ForeColor = SystemColors.ButtonHighlight
        btnSupprimer.Location = New Point(742, 916)
        btnSupprimer.Name = "btnSupprimer"
        btnSupprimer.Size = New Size(98, 33)
        btnSupprimer.TabIndex = 18
        btnSupprimer.Text = "Supprimer"
        btnSupprimer.UseVisualStyleBackColor = False
        ' 
        ' cbProjet
        ' 
        cbProjet.FormattingEnabled = True
        cbProjet.Location = New Point(400, 242)
        cbProjet.Name = "cbProjet"
        cbProjet.Size = New Size(252, 23)
        cbProjet.TabIndex = 21
        ' 
        ' cbLot
        ' 
        cbLot.FormattingEnabled = True
        cbLot.Location = New Point(658, 241)
        cbLot.Name = "cbLot"
        cbLot.Size = New Size(184, 23)
        cbLot.TabIndex = 22
        ' 
        ' cbSousLot
        ' 
        cbSousLot.FormattingEnabled = True
        cbSousLot.Location = New Point(848, 241)
        cbSousLot.Name = "cbSousLot"
        cbSousLot.Size = New Size(161, 23)
        cbSousLot.TabIndex = 23
        ' 
        ' cbActivite
        ' 
        cbActivite.FormattingEnabled = True
        cbActivite.Location = New Point(1015, 242)
        cbActivite.Name = "cbActivite"
        cbActivite.Size = New Size(152, 23)
        cbActivite.TabIndex = 24
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(737, 218)
        Label2.Name = "Label2"
        Label2.Size = New Size(34, 21)
        Label2.TabIndex = 26
        Label2.Text = "Lot"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(895, 217)
        Label3.Name = "Label3"
        Label3.Size = New Size(77, 21)
        Label3.TabIndex = 27
        Label3.Text = "Sous_Lot"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(1062, 219)
        Label4.Name = "Label4"
        Label4.Size = New Size(69, 21)
        Label4.TabIndex = 28
        Label4.Text = "Activité"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(495, 218)
        Label5.Name = "Label5"
        Label5.Size = New Size(56, 21)
        Label5.TabIndex = 29
        Label5.Text = "Projet"
        ' 
        ' NpgsqlDataAdapter1
        ' 
        NpgsqlDataAdapter1.DeleteCommand = Nothing
        NpgsqlDataAdapter1.InsertCommand = Nothing
        NpgsqlDataAdapter1.SelectCommand = Nothing
        NpgsqlDataAdapter1.UpdateCommand = Nothing
        ' 
        ' dtpFin
        ' 
        dtpFin.Format = DateTimePickerFormat.Short
        dtpFin.Location = New Point(792, 169)
        dtpFin.Name = "dtpFin"
        dtpFin.Size = New Size(107, 23)
        dtpFin.TabIndex = 41
        ' 
        ' dtpDebut
        ' 
        dtpDebut.Format = DateTimePickerFormat.Short
        dtpDebut.Location = New Point(526, 169)
        dtpDebut.Name = "dtpDebut"
        dtpDebut.Size = New Size(116, 23)
        dtpDebut.TabIndex = 42
        ' 
        ' btnFiltrer
        ' 
        btnFiltrer.BackColor = Color.DarkOrange
        btnFiltrer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnFiltrer.ForeColor = SystemColors.ButtonHighlight
        btnFiltrer.Location = New Point(954, 162)
        btnFiltrer.Name = "btnFiltrer"
        btnFiltrer.Size = New Size(84, 34)
        btnFiltrer.TabIndex = 43
        btnFiltrer.Text = "Filtrer"
        btnFiltrer.UseVisualStyleBackColor = False
        ' 
        ' btnActualiser
        ' 
        btnActualiser.BackColor = Color.Gold
        btnActualiser.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnActualiser.ForeColor = SystemColors.ButtonHighlight
        btnActualiser.Location = New Point(1067, 163)
        btnActualiser.Name = "btnActualiser"
        btnActualiser.Size = New Size(100, 33)
        btnActualiser.TabIndex = 44
        btnActualiser.Text = "Actualiser"
        btnActualiser.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(682, 169)
        Label6.Name = "Label6"
        Label6.Size = New Size(73, 21)
        Label6.TabIndex = 45
        Label6.Text = "Date Fin"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = SystemColors.ButtonHighlight
        Label7.Location = New Point(400, 169)
        Label7.Name = "Label7"
        Label7.Size = New Size(101, 21)
        Label7.TabIndex = 46
        Label7.Text = "Date Début "
        ' 
        ' lblTotalHeures
        ' 
        lblTotalHeures.AutoSize = True
        lblTotalHeures.BackColor = Color.Transparent
        lblTotalHeures.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotalHeures.ForeColor = Color.Red
        lblTotalHeures.Location = New Point(584, 98)
        lblTotalHeures.Name = "lblTotalHeures"
        lblTotalHeures.Size = New Size(292, 45)
        lblTotalHeures.TabIndex = 47
        lblTotalHeures.Text = "Total heures : 0,00"
        ' 
        ' FrmSuivieActivite
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(1523, 1073)
        Controls.Add(lblTotalHeures)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(btnActualiser)
        Controls.Add(btnFiltrer)
        Controls.Add(dtpDebut)
        Controls.Add(dtpFin)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(cbActivite)
        Controls.Add(cbSousLot)
        Controls.Add(cbLot)
        Controls.Add(cbProjet)
        Controls.Add(btnSupprimer)
        Controls.Add(dgvTemps)
        Name = "FrmSuivieActivite"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmSuiviActivite"
        Controls.SetChildIndex(dgvTemps, 0)
        Controls.SetChildIndex(btnSupprimer, 0)
        Controls.SetChildIndex(cbProjet, 0)
        Controls.SetChildIndex(cbLot, 0)
        Controls.SetChildIndex(cbSousLot, 0)
        Controls.SetChildIndex(cbActivite, 0)
        Controls.SetChildIndex(Label2, 0)
        Controls.SetChildIndex(Label3, 0)
        Controls.SetChildIndex(Label4, 0)
        Controls.SetChildIndex(Label5, 0)
        Controls.SetChildIndex(dtpFin, 0)
        Controls.SetChildIndex(dtpDebut, 0)
        Controls.SetChildIndex(btnFiltrer, 0)
        Controls.SetChildIndex(btnActualiser, 0)
        Controls.SetChildIndex(Label6, 0)
        Controls.SetChildIndex(Label7, 0)
        Controls.SetChildIndex(panelFooter, 0)
        Controls.SetChildIndex(panelHeader, 0)
        Controls.SetChildIndex(lblTotalHeures, 0)
        panelFooter.ResumeLayout(False)
        CType(dgvTemps, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvTemps As DataGridView
    Friend WithEvents btnSupprimer As Button
    Friend WithEvents cbProjet As ComboBox
    Friend WithEvents cbLot As ComboBox
    Friend WithEvents cbSousLot As ComboBox
    Friend WithEvents cbActivite As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents btnClose1 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents NpgsqlDataAdapter1 As Npgsql.NpgsqlDataAdapter
    Friend WithEvents dtpFin As DateTimePicker
    Friend WithEvents dtpDebut As DateTimePicker
    Friend WithEvents btnFiltrer As Button
    Friend WithEvents btnActualiser As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents lblTotalHeures As Label
End Class
