
Partial Class FrmAjouterEmploye
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.


    'Requise par le Concepteur Windows Form


    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code

    Friend WithEvents cbRole As ComboBox
    Friend WithEvents cbStatut As ComboBox
    Friend WithEvents dtpDateEmbauche As DateTimePicker
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtMotDePasse As TextBox
    Friend WithEvents txtTelephone As TextBox
    Friend WithEvents txtAdresse As TextBox
    Friend WithEvents txtPrenom As TextBox
    Friend WithEvents txtMatricule As TextBox
    Friend WithEvents txtNom As TextBox
    Friend WithEvents btnAnnuler As Button
    Friend WithEvents btnEnregistrer As Button

    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents GestionEmployes As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
End Class
