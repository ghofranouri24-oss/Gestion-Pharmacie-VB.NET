Option Strict On
Option Explicit On

Public Class FrmRecherche
    Public Sub New()
        InitializeComponent()
        AcceptButton = btnFiltrer
    End Sub

    Private Sub FrmRecherche_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        cboClasse.Items.Add("Toutes")
        cboClasse.Items.AddRange(Classes)
        cboForme.Items.Add("Toutes")
        cboForme.Items.AddRange(Formes)
        cboDispo.Items.AddRange(New String() {"Toutes", "Oui", "Non"})
        ColonnesMedicaments(grdResultats)
        Reinitialiser()
    End Sub

    Private Sub Reinitialiser()
        txtNom.Clear()
        txtLabo.Clear()
        cboClasse.SelectedIndex = 0
        cboForme.SelectedIndex = 0
        cboDispo.SelectedIndex = 0
        chkPrix.Checked = False
        numPrixMin.Value = 0
        numPrixMax.Value = 1000000
        chkDate.Checked = False
        dtpExpiration.Value = Date.Today
        Filtrer()
    End Sub

    Private Sub chkPrix_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkPrix.CheckedChanged
        numPrixMin.Enabled = chkPrix.Checked
        numPrixMax.Enabled = chkPrix.Checked
    End Sub

    Private Sub chkDate_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkDate.CheckedChanged
        dtpExpiration.Enabled = chkDate.Checked
    End Sub

    Private Sub Filtrer()
        If chkPrix.Checked AndAlso numPrixMin.Value > numPrixMax.Value Then
            Echec(lblEtat, "Le prix minimum doit être inférieur ou égal au prix maximum.")
            Return
        End If
        grdResultats.Rows.Clear()
        For Each m As Medicament In Medicaments
            ' Un médicament est retenu seulement s'il respecte tous les critères saisis.
            Dim garder As Boolean = True
            If m.Nom.IndexOf(txtNom.Text.Trim(), StringComparison.OrdinalIgnoreCase) < 0 Then garder = False
            If m.Laboratoire.IndexOf(txtLabo.Text.Trim(), StringComparison.OrdinalIgnoreCase) < 0 Then garder = False
            If cboClasse.SelectedIndex > 0 AndAlso m.Classe <> cboClasse.Text Then garder = False
            If cboForme.SelectedIndex > 0 AndAlso m.Forme <> cboForme.Text Then garder = False
            If chkPrix.Checked AndAlso (m.Prix < numPrixMin.Value OrElse m.Prix > numPrixMax.Value) Then garder = False
            If cboDispo.Text = "Oui" AndAlso Not Disponible(m) Then garder = False
            If cboDispo.Text = "Non" AndAlso Disponible(m) Then garder = False
            If chkDate.Checked AndAlso m.Expiration.Date > dtpExpiration.Value.Date Then garder = False
            If garder Then LigneMedicament(grdResultats, m)
        Next
        lblNombre.Text = grdResultats.Rows.Count.ToString() & " médicament(s) trouvé(s)."
        Succes(lblEtat, "Recherche terminée.")
    End Sub

    Private Sub btnFiltrer_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnFiltrer.Click
        Filtrer()
    End Sub

    Private Sub btnReset_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnReset.Click
        Reinitialiser()
    End Sub

    Private Sub btnRetour_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRetour.Click
        Close()
    End Sub
End Class
