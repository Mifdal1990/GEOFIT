<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDemandeConge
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
        txtCommentaire = New TextBox()
        cbTypeConge = New ComboBox()
        dtDebut = New DateTimePicker()
        dtFin = New DateTimePicker()
        rbJournee = New RadioButton()
        rbDemiJournee = New RadioButton()
        Label6 = New Label()
        btnEnvoyer = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        cbResponsable = New ComboBox()
        Label5 = New Label()
        panelFooter.SuspendLayout()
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
        lblTime.Text = "09:16:02"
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
        ' txtCommentaire
        ' 
        txtCommentaire.Location = New Point(503, 477)
        txtCommentaire.Multiline = True
        txtCommentaire.Name = "txtCommentaire"
        txtCommentaire.Size = New Size(739, 305)
        txtCommentaire.TabIndex = 37
        ' 
        ' cbTypeConge
        ' 
        cbTypeConge.FormattingEnabled = True
        cbTypeConge.Location = New Point(1101, 192)
        cbTypeConge.Name = "cbTypeConge"
        cbTypeConge.Size = New Size(141, 23)
        cbTypeConge.TabIndex = 31
        ' 
        ' dtDebut
        ' 
        dtDebut.Format = DateTimePickerFormat.Short
        dtDebut.Location = New Point(598, 189)
        dtDebut.Name = "dtDebut"
        dtDebut.Size = New Size(87, 23)
        dtDebut.TabIndex = 32
        ' 
        ' dtFin
        ' 
        dtFin.Format = DateTimePickerFormat.Short
        dtFin.Location = New Point(854, 189)
        dtFin.Name = "dtFin"
        dtFin.Size = New Size(82, 23)
        dtFin.TabIndex = 33
        ' 
        ' rbJournee
        ' 
        rbJournee.AutoSize = True
        rbJournee.BackColor = Color.LightGray
        rbJournee.FlatStyle = FlatStyle.Flat
        rbJournee.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        rbJournee.ForeColor = SystemColors.ActiveCaptionText
        rbJournee.Location = New Point(598, 299)
        rbJournee.Name = "rbJournee"
        rbJournee.Size = New Size(88, 25)
        rbJournee.TabIndex = 34
        rbJournee.TabStop = True
        rbJournee.Text = "Journee"
        rbJournee.UseVisualStyleBackColor = False
        ' 
        ' rbDemiJournee
        ' 
        rbDemiJournee.AutoSize = True
        rbDemiJournee.BackColor = Color.LightGray
        rbDemiJournee.FlatStyle = FlatStyle.Flat
        rbDemiJournee.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        rbDemiJournee.ForeColor = SystemColors.ActiveCaptionText
        rbDemiJournee.Location = New Point(713, 299)
        rbDemiJournee.Name = "rbDemiJournee"
        rbDemiJournee.Size = New Size(133, 25)
        rbDemiJournee.TabIndex = 35
        rbDemiJournee.TabStop = True
        rbDemiJournee.Text = "Demi Journee"
        rbDemiJournee.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(503, 299)
        Label6.Name = "Label6"
        Label6.Size = New Size(63, 21)
        Label6.TabIndex = 47
        Label6.Text = "Option"
        ' 
        ' btnEnvoyer
        ' 
        btnEnvoyer.BackColor = Color.LimeGreen
        btnEnvoyer.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnEnvoyer.ForeColor = SystemColors.ButtonHighlight
        btnEnvoyer.Location = New Point(858, 831)
        btnEnvoyer.Name = "btnEnvoyer"
        btnEnvoyer.Size = New Size(86, 37)
        btnEnvoyer.TabIndex = 38
        btnEnvoyer.Text = "Envoyer"
        btnEnvoyer.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(495, 189)
        Label1.Name = "Label1"
        Label1.Size = New Size(97, 21)
        Label1.TabIndex = 39
        Label1.Text = "Date Début"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(731, 189)
        Label2.Name = "Label2"
        Label2.Size = New Size(73, 21)
        Label2.TabIndex = 40
        Label2.Text = "Date Fin"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(972, 194)
        Label3.Name = "Label3"
        Label3.Size = New Size(99, 21)
        Label3.TabIndex = 41
        Label3.Text = "Type Congé"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(503, 427)
        Label4.Name = "Label4"
        Label4.Size = New Size(114, 21)
        Label4.TabIndex = 42
        Label4.Text = "Commentaire"
        ' 
        ' cbResponsable
        ' 
        cbResponsable.FormattingEnabled = True
        cbResponsable.Location = New Point(1101, 303)
        cbResponsable.Name = "cbResponsable"
        cbResponsable.Size = New Size(141, 23)
        cbResponsable.TabIndex = 45
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(926, 303)
        Label5.Name = "Label5"
        Label5.Size = New Size(106, 21)
        Label5.TabIndex = 46
        Label5.Text = "Résponsable"
        ' 
        ' FrmDemandeConge
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(1523, 994)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(cbResponsable)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnEnvoyer)
        Controls.Add(txtCommentaire)
        Controls.Add(rbDemiJournee)
        Controls.Add(rbJournee)
        Controls.Add(dtFin)
        Controls.Add(dtDebut)
        Controls.Add(cbTypeConge)
        Name = "FrmDemandeConge"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmDemandeConge"
        Controls.SetChildIndex(cbTypeConge, 0)
        Controls.SetChildIndex(dtDebut, 0)
        Controls.SetChildIndex(dtFin, 0)
        Controls.SetChildIndex(rbJournee, 0)
        Controls.SetChildIndex(rbDemiJournee, 0)
        Controls.SetChildIndex(txtCommentaire, 0)
        Controls.SetChildIndex(btnEnvoyer, 0)
        Controls.SetChildIndex(Label1, 0)
        Controls.SetChildIndex(Label2, 0)
        Controls.SetChildIndex(Label3, 0)
        Controls.SetChildIndex(Label4, 0)
        Controls.SetChildIndex(cbResponsable, 0)
        Controls.SetChildIndex(Label5, 0)
        Controls.SetChildIndex(Label6, 0)
        Controls.SetChildIndex(panelFooter, 0)
        Controls.SetChildIndex(panelHeader, 0)
        panelFooter.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtCommentaire As TextBox
    Friend WithEvents cbTypeConge As ComboBox
    Friend WithEvents dtDebut As DateTimePicker
    Friend WithEvents dtFin As DateTimePicker
    Friend WithEvents rbJournee As RadioButton
    Friend WithEvents rbDemiJournee As RadioButton
    Friend WithEvents Label6 As Label
    Friend WithEvents btnEnvoyer As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents cbResponsable As ComboBox
    Friend WithEvents Label5 As Label
End Class
