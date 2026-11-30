<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPointage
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
        components = New ComponentModel.Container()
        Label1 = New Label()
        btnEntréeMatin = New Button()
        timerHeure = New Timer(components)
        NpgsqlDataAdapter1 = New Npgsql.NpgsqlDataAdapter()
        dgvPointage = New DataGridView()
        lblDate = New Label()
        Timer1 = New Timer(components)
        btnSortieDéjeuner = New Button()
        btnEntreeDéjeuner = New Button()
        btnSortieFin = New Button()
        panelFooter.SuspendLayout()
        CType(dgvPointage, ComponentModel.ISupportInitialize).BeginInit()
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
        lblTime.Text = "14:07:02"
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
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(840, 338)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 15)
        Label1.TabIndex = 10
        ' 
        ' btnEntréeMatin
        ' 
        btnEntréeMatin.BackColor = Color.DeepSkyBlue
        btnEntréeMatin.FlatAppearance.BorderSize = 0
        btnEntréeMatin.FlatStyle = FlatStyle.Flat
        btnEntréeMatin.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnEntréeMatin.ForeColor = SystemColors.ButtonHighlight
        btnEntréeMatin.Location = New Point(1052, 256)
        btnEntréeMatin.Name = "btnEntréeMatin"
        btnEntréeMatin.Size = New Size(176, 50)
        btnEntréeMatin.TabIndex = 13
        btnEntréeMatin.Text = "Entrée Matin"
        btnEntréeMatin.UseVisualStyleBackColor = False
        ' 
        ' timerHeure
        ' 
        timerHeure.Enabled = True
        timerHeure.Interval = 1000
        ' 
        ' NpgsqlDataAdapter1
        ' 
        NpgsqlDataAdapter1.DeleteCommand = Nothing
        NpgsqlDataAdapter1.InsertCommand = Nothing
        NpgsqlDataAdapter1.SelectCommand = Nothing
        NpgsqlDataAdapter1.UpdateCommand = Nothing
        ' 
        ' dgvPointage
        ' 
        dgvPointage.AllowUserToAddRows = False
        dgvPointage.AllowUserToDeleteRows = False
        dgvPointage.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPointage.Location = New Point(360, 315)
        dgvPointage.Name = "dgvPointage"
        dgvPointage.ReadOnly = True
        dgvPointage.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPointage.Size = New Size(525, 132)
        dgvPointage.TabIndex = 59
        ' 
        ' lblDate
        ' 
        lblDate.AutoSize = True
        lblDate.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(0), CByte(2))
        lblDate.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDate.ForeColor = SystemColors.ButtonHighlight
        lblDate.Location = New Point(360, 256)
        lblDate.Name = "lblDate"
        lblDate.Size = New Size(63, 25)
        lblDate.TabIndex = 60
        lblDate.Text = "Date: "
        ' 
        ' Timer1
        ' 
        ' 
        ' btnSortieDéjeuner
        ' 
        btnSortieDéjeuner.BackColor = Color.DeepSkyBlue
        btnSortieDéjeuner.FlatAppearance.BorderSize = 0
        btnSortieDéjeuner.FlatStyle = FlatStyle.Flat
        btnSortieDéjeuner.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSortieDéjeuner.ForeColor = SystemColors.ButtonHighlight
        btnSortieDéjeuner.Location = New Point(944, 338)
        btnSortieDéjeuner.Name = "btnSortieDéjeuner"
        btnSortieDéjeuner.Size = New Size(170, 50)
        btnSortieDéjeuner.TabIndex = 62
        btnSortieDéjeuner.Text = "Sortie Déjeuner"
        btnSortieDéjeuner.UseVisualStyleBackColor = False
        ' 
        ' btnEntreeDéjeuner
        ' 
        btnEntreeDéjeuner.BackColor = Color.DeepSkyBlue
        btnEntreeDéjeuner.FlatAppearance.BorderSize = 0
        btnEntreeDéjeuner.FlatStyle = FlatStyle.Flat
        btnEntreeDéjeuner.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnEntreeDéjeuner.ForeColor = SystemColors.ButtonHighlight
        btnEntreeDéjeuner.Location = New Point(1168, 338)
        btnEntreeDéjeuner.Name = "btnEntreeDéjeuner"
        btnEntreeDéjeuner.Size = New Size(179, 50)
        btnEntreeDéjeuner.TabIndex = 64
        btnEntreeDéjeuner.Text = "Entrée Déjeuner"
        btnEntreeDéjeuner.UseVisualStyleBackColor = False
        ' 
        ' btnSortieFin
        ' 
        btnSortieFin.BackColor = Color.DeepSkyBlue
        btnSortieFin.FlatAppearance.BorderSize = 0
        btnSortieFin.FlatStyle = FlatStyle.Flat
        btnSortieFin.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSortieFin.ForeColor = SystemColors.ButtonHighlight
        btnSortieFin.Location = New Point(1052, 406)
        btnSortieFin.Name = "btnSortieFin"
        btnSortieFin.Size = New Size(173, 50)
        btnSortieFin.TabIndex = 65
        btnSortieFin.Text = "Sortie Fin Journée"
        btnSortieFin.UseVisualStyleBackColor = False
        ' 
        ' FrmPointage
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(1523, 994)
        Controls.Add(btnSortieFin)
        Controls.Add(btnEntreeDéjeuner)
        Controls.Add(btnSortieDéjeuner)
        Controls.Add(lblDate)
        Controls.Add(dgvPointage)
        Controls.Add(btnEntréeMatin)
        Controls.Add(Label1)
        HelpButton = True
        Name = "FrmPointage"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmPointageEntree"
        Controls.SetChildIndex(panelFooter, 0)
        Controls.SetChildIndex(Label1, 0)
        Controls.SetChildIndex(btnEntréeMatin, 0)
        Controls.SetChildIndex(dgvPointage, 0)
        Controls.SetChildIndex(lblDate, 0)
        Controls.SetChildIndex(btnSortieDéjeuner, 0)
        Controls.SetChildIndex(btnEntreeDéjeuner, 0)
        Controls.SetChildIndex(btnSortieFin, 0)
        Controls.SetChildIndex(panelHeader, 0)
        panelFooter.ResumeLayout(False)
        CType(dgvPointage, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents picLogo As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnEntréeMatin As Button
    Friend WithEvents timerHeure As Timer
    Friend WithEvents NpgsqlDataAdapter1 As Npgsql.NpgsqlDataAdapter
    Friend WithEvents dgvPointage As DataGridView
    Friend WithEvents lblDate As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents btnSortieDéjeuner As Button
    Friend WithEvents btnEntreeDéjeuner As Button
    Friend WithEvents btnSortieFin As Button
End Class
