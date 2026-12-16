Option Strict On
Option Explicit On

Imports System.Globalization
Imports System.Threading

' Point de départ de l'application. Le projet utilise le .NET Framework 4.0.
Module Demarrage
    <STAThread()> _
    Public Sub Main()
        Thread.CurrentThread.CurrentCulture = New CultureInfo("fr-FR")
        Thread.CurrentThread.CurrentUICulture = New CultureInfo("fr-FR")
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Try
            Donnees.Demarrer()
            Application.Run(New FrmAccueil())
        Catch ex As Exception
            MessageBox.Show("Démarrage impossible. Fermez une autre instance éventuelle et vérifiez le dossier Donnees." & vbCrLf & ex.Message, "Pharmacie", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Donnees.Fermer()
        End Try
    End Sub
End Module
