Module Program
    <STAThread>
    Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New Connection()) ' Change ici FrmMain par ton formulaire principal
    End Sub
End Module