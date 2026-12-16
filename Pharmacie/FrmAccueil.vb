Option Strict On
Option Explicit On

Public Class FrmAccueil
    Public Sub New()
        InitializeComponent()
        btnRetour.Visible = False
        lblEtat.Visible = False
    End Sub

    Private Sub FrmAccueil_Activated(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load, MyBase.Activated
        ' Activated actualise les indicateurs aussi après le retour d'une fenêtre.
        Dim disponibles As Integer = 0
        For Each m As Medicament In Medicaments
            If Disponible(m) Then disponibles += 1
        Next
        lblDate.Text = Date.Today.ToString("dddd dd MMMM yyyy", Francais)
        lblResume.Text = Medicaments.Length.ToString() & " médicaments enregistrés, dont " & disponibles.ToString() & " disponibles."
        lblDossier.Text = "Données enregistrées dans" & vbCrLf & Dossier
    End Sub

    ' Using ferme et libère chaque fenêtre après son utilisation.
    ' ShowDialog laisse une seule opération ouverte à la fois.
    Private Sub btnConsulter_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnConsulter.Click
        Using fenetre As New FrmConsultation()
            fenetre.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnGestion_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnGestion.Click
        Using fenetre As New FrmGestion()
            fenetre.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnRecherche_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRecherche.Click
        Using fenetre As New FrmRecherche()
            fenetre.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnFacturation_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnFacturation.Click
        Using fenetre As New FrmFacturation()
            fenetre.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnStatistiques_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnStatistiques.Click
        Using fenetre As New FrmStatistiques()
            fenetre.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnQuitter_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnQuitter.Click
        Close()
    End Sub

    Private Sub FrmAccueil_FormClosing(ByVal sender As Object, ByVal e As FormClosingEventArgs) Handles MyBase.FormClosing
        If MessageBox.Show("Voulez-vous quitter l'application ?", "Quitter", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then e.Cancel = True
    End Sub
End Class
