<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmValidationConges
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
        dgvConges = New DataGridView()
        txtCommentaire = New TextBox()
        btnValider = New Button()
        btnRefuser = New Button()
        lblCommentaire = New Label()
        btnInvalider = New Button()
        brnSupprimer = New Button()
        Label1 = New Label()
        Label3 = New Label()
        btnFiltrer = New Button()
        btnReset = New Button()
        btnExporterCSV = New Button()
        cbStatut = New ComboBox()
        Label2 = New Label()
        cbMois = New ComboBox()
        cbAnnee = New ComboBox()
        panelFooter.SuspendLayout()
        CType(dgvConges, ComponentModel.ISupportInitialize).BeginInit()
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
        lblTime.Text = "16:25:39"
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
        ' dgvConges
        ' 
        dgvConges.AllowUserToAddRows = False
        dgvConges.AllowUserToDeleteRows = False
        dgvConges.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvConges.Location = New Point(264, 172)
        dgvConges.Name = "dgvConges"
        dgvConges.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvConges.Size = New Size(1009, 510)
        dgvConges.TabIndex = 0
        ' 
        ' txtCommentaire
        ' 
        txtCommentaire.Location = New Point(264, 736)
        txtCommentaire.Multiline = True
        txtCommentaire.Name = "txtCommentaire"
        txtCommentaire.Size = New Size(1009, 98)
        txtCommentaire.TabIndex = 1
        ' 
        ' btnValider
        ' 
        btnValider.BackColor = Color.LimeGreen
        btnValider.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnValider.ForeColor = SystemColors.ButtonHighlight
        btnValider.Location = New Point(264, 864)
        btnValider.Name = "btnValider"
        btnValider.Size = New Size(133, 32)
        btnValider.TabIndex = 2
        btnValider.Text = "Valider"
        btnValider.UseVisualStyleBackColor = False
        ' 
        ' btnRefuser
        ' 
        btnRefuser.BackColor = Color.Red
        btnRefuser.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRefuser.ForeColor = SystemColors.ButtonHighlight
        btnRefuser.Location = New Point(703, 864)
        btnRefuser.Name = "btnRefuser"
        btnRefuser.Size = New Size(133, 32)
        btnRefuser.TabIndex = 3
        btnRefuser.Text = "Refuser"
        btnRefuser.UseVisualStyleBackColor = False
        ' 
        ' lblCommentaire
        ' 
        lblCommentaire.AutoSize = True
        lblCommentaire.BackColor = Color.Transparent
        lblCommentaire.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCommentaire.ForeColor = SystemColors.ButtonHighlight
        lblCommentaire.Location = New Point(269, 699)
        lblCommentaire.Name = "lblCommentaire"
        lblCommentaire.Size = New Size(0, 21)
        lblCommentaire.TabIndex = 61
        ' 
        ' btnInvalider
        ' 
        btnInvalider.BackColor = Color.LimeGreen
        btnInvalider.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnInvalider.ForeColor = SystemColors.ButtonHighlight
        btnInvalider.Location = New Point(467, 864)
        btnInvalider.Name = "btnInvalider"
        btnInvalider.Size = New Size(132, 32)
        btnInvalider.TabIndex = 63
        btnInvalider.Text = "Invalider"
        btnInvalider.UseVisualStyleBackColor = False
        ' 
        ' brnSupprimer
        ' 
        brnSupprimer.BackColor = Color.Red
        brnSupprimer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        brnSupprimer.ForeColor = SystemColors.ButtonHighlight
        brnSupprimer.Location = New Point(953, 862)
        brnSupprimer.Name = "brnSupprimer"
        brnSupprimer.Size = New Size(133, 32)
        brnSupprimer.TabIndex = 64
        brnSupprimer.Text = "Supprimer"
        brnSupprimer.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(267, 141)
        Label1.Name = "Label1"
        Label1.Size = New Size(59, 21)
        Label1.TabIndex = 67
        Label1.Text = "Année"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(500, 142)
        Label3.Name = "Label3"
        Label3.Size = New Size(47, 21)
        Label3.TabIndex = 68
        Label3.Text = "Mois"
        ' 
        ' btnFiltrer
        ' 
        btnFiltrer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnFiltrer.Location = New Point(1032, 135)
        btnFiltrer.Name = "btnFiltrer"
        btnFiltrer.Size = New Size(91, 29)
        btnFiltrer.TabIndex = 69
        btnFiltrer.Text = "Filtrer"
        btnFiltrer.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReset.Location = New Point(1185, 135)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(91, 29)
        btnReset.TabIndex = 70
        btnReset.Text = "Actualier"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' btnExporterCSV
        ' 
        btnExporterCSV.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExporterCSV.Location = New Point(1140, 862)
        btnExporterCSV.Name = "btnExporterCSV"
        btnExporterCSV.Size = New Size(133, 34)
        btnExporterCSV.TabIndex = 71
        btnExporterCSV.Text = "ExporterCSV"
        btnExporterCSV.UseVisualStyleBackColor = True
        ' 
        ' cbStatut
        ' 
        cbStatut.FormattingEnabled = True
        cbStatut.Location = New Point(849, 140)
        cbStatut.Name = "cbStatut"
        cbStatut.Size = New Size(121, 23)
        cbStatut.TabIndex = 72
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(730, 143)
        Label2.Name = "Label2"
        Label2.Size = New Size(56, 21)
        Label2.TabIndex = 73
        Label2.Text = "Statut"
        ' 
        ' cbMois
        ' 
        cbMois.FormattingEnabled = True
        cbMois.Location = New Point(562, 141)
        cbMois.Name = "cbMois"
        cbMois.Size = New Size(121, 23)
        cbMois.TabIndex = 74
        ' 
        ' cbAnnee
        ' 
        cbAnnee.FormattingEnabled = True
        cbAnnee.Location = New Point(341, 140)
        cbAnnee.Name = "cbAnnee"
        cbAnnee.Size = New Size(121, 23)
        cbAnnee.TabIndex = 75
        ' 
        ' FrmValidationConges
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(1523, 994)
        Controls.Add(cbAnnee)
        Controls.Add(cbMois)
        Controls.Add(Label2)
        Controls.Add(cbStatut)
        Controls.Add(btnExporterCSV)
        Controls.Add(btnReset)
        Controls.Add(btnFiltrer)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Controls.Add(brnSupprimer)
        Controls.Add(btnInvalider)
        Controls.Add(lblCommentaire)
        Controls.Add(btnRefuser)
        Controls.Add(btnValider)
        Controls.Add(txtCommentaire)
        Controls.Add(dgvConges)
        Name = "FrmValidationConges"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmValidationConges"
        Controls.SetChildIndex(dgvConges, 0)
        Controls.SetChildIndex(txtCommentaire, 0)
        Controls.SetChildIndex(btnValider, 0)
        Controls.SetChildIndex(btnRefuser, 0)
        Controls.SetChildIndex(lblCommentaire, 0)
        Controls.SetChildIndex(btnInvalider, 0)
        Controls.SetChildIndex(brnSupprimer, 0)
        Controls.SetChildIndex(Label1, 0)
        Controls.SetChildIndex(Label3, 0)
        Controls.SetChildIndex(btnFiltrer, 0)
        Controls.SetChildIndex(btnReset, 0)
        Controls.SetChildIndex(btnExporterCSV, 0)
        Controls.SetChildIndex(cbStatut, 0)
        Controls.SetChildIndex(Label2, 0)
        Controls.SetChildIndex(cbMois, 0)
        Controls.SetChildIndex(cbAnnee, 0)
        Controls.SetChildIndex(panelFooter, 0)
        Controls.SetChildIndex(panelHeader, 0)
        panelFooter.ResumeLayout(False)
        CType(dgvConges, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvConges As DataGridView
    Friend WithEvents txtCommentaire As TextBox
    Friend WithEvents btnValider As Button
    Friend WithEvents btnRefuser As Button
    Friend WithEvents lblCommentaire As Label
    Friend WithEvents btnInvalider As Button
    Friend WithEvents brnSupprimer As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btnFiltrer As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnExporterCSV As Button
    Friend WithEvents cbStatut As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cbMois As ComboBox
    Friend WithEvents cbAnnee As ComboBox
End Class
