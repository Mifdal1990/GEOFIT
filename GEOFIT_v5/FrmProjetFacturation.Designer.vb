<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProjetFacturation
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
        dgvProjets = New DataGridView()
        btnExporterCSV = New Button()
        Label1 = New Label()
        Label2 = New Label()
        cbProjet = New ComboBox()
        Label3 = New Label()
        cbStatut = New ComboBox()
        btnFiltrer = New Button()
        Label4 = New Label()
        cbActivite = New ComboBox()
        cbSousLot = New ComboBox()
        cbLot = New ComboBox()
        Label5 = New Label()
        cbCodeAnalytique = New ComboBox()
        Label6 = New Label()
        btnClose1 = New Button()
        Button1 = New Button()
        cbMois = New ComboBox()
        cbAnnee = New ComboBox()
        Label7 = New Label()
        Label8 = New Label()
        panelFooter.SuspendLayout()
        CType(dgvProjets, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' panelHeader
        ' 
        panelHeader.Size = New Size(1730, 70)
        ' 
        ' lblTitle
        ' 
        lblTitle.Location = New Point(695, 0)
        lblTitle.Size = New Size(340, 70)
        ' 
        ' lblUser
        ' 
        lblUser.Size = New Size(326, 70)
        ' 
        ' lblTime
        ' 
        lblTime.Location = New Point(1387, 0)
        lblTime.Size = New Size(340, 70)
        lblTime.Text = "17:31:03"
        ' 
        ' lblRamadan
        ' 
        lblRamadan.Location = New Point(1041, 0)
        lblRamadan.Size = New Size(340, 70)
        ' 
        ' lblRamadan2
        ' 
        lblRamadan2.Location = New Point(349, 0)
        lblRamadan2.Size = New Size(340, 70)
        ' 
        ' panelFooter
        ' 
        panelFooter.Location = New Point(0, 924)
        panelFooter.Size = New Size(1730, 70)
        ' 
        ' lblFooter
        ' 
        lblFooter.Size = New Size(1730, 70)
        ' 
        ' dgvProjets
        ' 
        dgvProjets.AllowUserToAddRows = False
        dgvProjets.AllowUserToDeleteRows = False
        dgvProjets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvProjets.Location = New Point(12, 195)
        dgvProjets.Name = "dgvProjets"
        dgvProjets.ReadOnly = True
        dgvProjets.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvProjets.Size = New Size(1655, 691)
        dgvProjets.TabIndex = 0
        ' 
        ' btnExporterCSV
        ' 
        btnExporterCSV.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExporterCSV.Location = New Point(807, 895)
        btnExporterCSV.Name = "btnExporterCSV"
        btnExporterCSV.Size = New Size(92, 32)
        btnExporterCSV.TabIndex = 2
        btnExporterCSV.Text = "Exporter"
        btnExporterCSV.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(644, 162)
        Label1.Name = "Label1"
        Label1.Size = New Size(34, 21)
        Label1.TabIndex = 20
        Label1.Text = "Lot"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(928, 162)
        Label2.Name = "Label2"
        Label2.Size = New Size(77, 21)
        Label2.TabIndex = 21
        Label2.Text = "Sous_Lot"
        ' 
        ' cbProjet
        ' 
        cbProjet.FormattingEnabled = True
        cbProjet.Location = New Point(399, 160)
        cbProjet.Name = "cbProjet"
        cbProjet.Size = New Size(239, 23)
        cbProjet.TabIndex = 22
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(332, 161)
        Label3.Name = "Label3"
        Label3.Size = New Size(63, 21)
        Label3.TabIndex = 23
        Label3.Text = "Projets"
        ' 
        ' cbStatut
        ' 
        cbStatut.FormattingEnabled = True
        cbStatut.Location = New Point(1389, 160)
        cbStatut.Name = "cbStatut"
        cbStatut.Size = New Size(76, 23)
        cbStatut.TabIndex = 25
        ' 
        ' btnFiltrer
        ' 
        btnFiltrer.BackColor = Color.DarkOrange
        btnFiltrer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnFiltrer.ForeColor = SystemColors.ButtonHighlight
        btnFiltrer.Location = New Point(1474, 157)
        btnFiltrer.Name = "btnFiltrer"
        btnFiltrer.Size = New Size(80, 29)
        btnFiltrer.TabIndex = 26
        btnFiltrer.Text = "Filtrer"
        btnFiltrer.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(1323, 162)
        Label4.Name = "Label4"
        Label4.Size = New Size(56, 21)
        Label4.TabIndex = 27
        Label4.Text = "Statut"
        ' 
        ' cbActivite
        ' 
        cbActivite.FormattingEnabled = True
        cbActivite.Location = New Point(1218, 160)
        cbActivite.Name = "cbActivite"
        cbActivite.Size = New Size(96, 23)
        cbActivite.TabIndex = 28
        ' 
        ' cbSousLot
        ' 
        cbSousLot.FormattingEnabled = True
        cbSousLot.Location = New Point(1012, 161)
        cbSousLot.Name = "cbSousLot"
        cbSousLot.Size = New Size(123, 23)
        cbSousLot.TabIndex = 29
        ' 
        ' cbLot
        ' 
        cbLot.FormattingEnabled = True
        cbLot.Location = New Point(684, 160)
        cbLot.Name = "cbLot"
        cbLot.Size = New Size(235, 23)
        cbLot.TabIndex = 30
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(1141, 162)
        Label5.Name = "Label5"
        Label5.Size = New Size(69, 21)
        Label5.TabIndex = 31
        Label5.Text = "Activite"
        ' 
        ' cbCodeAnalytique
        ' 
        cbCodeAnalytique.FormattingEnabled = True
        cbCodeAnalytique.Location = New Point(154, 160)
        cbCodeAnalytique.Name = "cbCodeAnalytique"
        cbCodeAnalytique.Size = New Size(174, 23)
        cbCodeAnalytique.TabIndex = 32
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(12, 162)
        Label6.Name = "Label6"
        Label6.Size = New Size(137, 21)
        Label6.TabIndex = 33
        Label6.Text = "Code Analytique"
        ' 
        ' btnClose1
        ' 
        btnClose1.BackColor = Color.Red
        btnClose1.Font = New Font("Yu Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClose1.ForeColor = SystemColors.ButtonHighlight
        btnClose1.Location = New Point(1883, 2)
        btnClose1.Name = "btnClose1"
        btnClose1.Size = New Size(35, 35)
        btnClose1.TabIndex = 34
        btnClose1.Text = "x"
        btnClose1.UseVisualStyleBackColor = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.DarkOrange
        Button1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = SystemColors.ButtonHighlight
        Button1.Location = New Point(1557, 157)
        Button1.Name = "Button1"
        Button1.Size = New Size(95, 29)
        Button1.TabIndex = 35
        Button1.Text = "Actualiser"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' cbMois
        ' 
        cbMois.FormattingEnabled = True
        cbMois.Location = New Point(401, 126)
        cbMois.Name = "cbMois"
        cbMois.Size = New Size(121, 23)
        cbMois.TabIndex = 36
        ' 
        ' cbAnnee
        ' 
        cbAnnee.FormattingEnabled = True
        cbAnnee.Location = New Point(184, 126)
        cbAnnee.Name = "cbAnnee"
        cbAnnee.Size = New Size(121, 23)
        cbAnnee.TabIndex = 37
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = SystemColors.ButtonHighlight
        Label7.Location = New Point(329, 128)
        Label7.Name = "Label7"
        Label7.Size = New Size(47, 21)
        Label7.TabIndex = 38
        Label7.Text = "Mois"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = SystemColors.ButtonHighlight
        Label8.Location = New Point(98, 128)
        Label8.Name = "Label8"
        Label8.Size = New Size(59, 21)
        Label8.TabIndex = 39
        Label8.Text = "Année"
        ' 
        ' FrmProjetFacturation
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(1730, 994)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(cbAnnee)
        Controls.Add(cbMois)
        Controls.Add(Button1)
        Controls.Add(btnClose1)
        Controls.Add(Label6)
        Controls.Add(cbCodeAnalytique)
        Controls.Add(Label5)
        Controls.Add(cbLot)
        Controls.Add(cbSousLot)
        Controls.Add(cbActivite)
        Controls.Add(Label4)
        Controls.Add(btnFiltrer)
        Controls.Add(cbStatut)
        Controls.Add(Label3)
        Controls.Add(cbProjet)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnExporterCSV)
        Controls.Add(dgvProjets)
        Name = "FrmProjetFacturation"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form2"
        Controls.SetChildIndex(dgvProjets, 0)
        Controls.SetChildIndex(btnExporterCSV, 0)
        Controls.SetChildIndex(Label1, 0)
        Controls.SetChildIndex(Label2, 0)
        Controls.SetChildIndex(cbProjet, 0)
        Controls.SetChildIndex(Label3, 0)
        Controls.SetChildIndex(cbStatut, 0)
        Controls.SetChildIndex(btnFiltrer, 0)
        Controls.SetChildIndex(Label4, 0)
        Controls.SetChildIndex(cbActivite, 0)
        Controls.SetChildIndex(cbSousLot, 0)
        Controls.SetChildIndex(cbLot, 0)
        Controls.SetChildIndex(Label5, 0)
        Controls.SetChildIndex(cbCodeAnalytique, 0)
        Controls.SetChildIndex(Label6, 0)
        Controls.SetChildIndex(btnClose1, 0)
        Controls.SetChildIndex(panelFooter, 0)
        Controls.SetChildIndex(panelHeader, 0)
        Controls.SetChildIndex(Button1, 0)
        Controls.SetChildIndex(cbMois, 0)
        Controls.SetChildIndex(cbAnnee, 0)
        Controls.SetChildIndex(Label7, 0)
        Controls.SetChildIndex(Label8, 0)
        panelFooter.ResumeLayout(False)
        CType(dgvProjets, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvProjets As DataGridView
    Friend WithEvents btnExporterCSV As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents cbProjet As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents cbStatut As ComboBox
    Friend WithEvents btnFiltrer As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents cbActivite As ComboBox
    Friend WithEvents cbSousLot As ComboBox
    Friend WithEvents cbLot As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents cbCodeAnalytique As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents btnClose1 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button1 As Button
    Friend WithEvents cbMois As ComboBox
    Friend WithEvents cbAnnee As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
End Class
