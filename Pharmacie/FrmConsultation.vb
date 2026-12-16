Option Strict On
Option Explicit On

Public Class FrmConsultation
    Public Sub New()
        InitializeComponent()
        AcceptButton = btnChercher
    End Sub

    Private Sub btnChercher_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnChercher.Click
        ' Effacer l'ancien résultat pour ne pas le confondre avec une recherche vide.
        For Each controle As Control In Controls
            If TypeOf controle Is TextBox AndAlso controle.Name <> "txtCode" Then controle.Text = ""
        Next
        Dim i As Integer = TrouverMedicament(txtCode.Text)
        If i < 0 Then
            Echec(lblEtat, "Aucun médicament ne correspond à ce code.")
            Return
        End If
        Dim m As Medicament = Medicaments(i)
        txtCodeMed.Text = m.Code
        txtNom.Text = m.Nom
        txtClasse.Text = m.Classe
        txtForme.Text = m.Forme
        txtDci.Text = m.Dci
        txtLabo.Text = m.Laboratoire
        txtPrix.Text = Montant(m.Prix)
        txtQuantite.Text = m.Quantite.ToString()
        txtExpiration.Text = m.Expiration.ToString("dd/MM/yyyy")
        txtDispo.Text = "Non"
        If Disponible(m) Then txtDispo.Text = "Oui"
        If m.Expiration.Date < Date.Today Then
            Succes(lblEtat, "Médicament trouvé. Attention, la date d'expiration est dépassée.")
            lblEtat.ForeColor = Color.Firebrick
        Else
            Succes(lblEtat, "Médicament trouvé.")
        End If
    End Sub

    Private Sub btnRetour_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRetour.Click
        Close()
    End Sub
End Class
