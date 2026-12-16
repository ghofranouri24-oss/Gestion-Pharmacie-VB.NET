Option Strict On
Option Explicit On

Public Class FrmGestion
    ' -1 signifie qu'aucun médicament n'est sélectionné pour une modification.
    Private position As Integer = -1
    Private chargement As Boolean = False

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub FrmGestion_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        cboClasse.Items.AddRange(Classes)
        cboForme.Items.AddRange(Formes)
        ColonnesMedicaments(grdMedicaments)
        RemplirGrille()
        Nouveau()
    End Sub

    Private Sub RemplirGrille()
        chargement = True ' Éviter de traiter SelectionChanged pendant ce remplissage.
        grdMedicaments.Rows.Clear()
        For Each m As Medicament In Medicaments
            LigneMedicament(grdMedicaments, m)
        Next
        grdMedicaments.ClearSelection()
        chargement = False
    End Sub

    Private Sub Nouveau()
        position = -1
        txtCode.ReadOnly = False
        txtCode.Clear()
        txtNom.Clear()
        txtDci.Clear()
        txtLabo.Clear()
        cboClasse.SelectedIndex = -1
        cboForme.SelectedIndex = -1
        numPrix.Value = 0
        numQuantite.Value = 0
        dtpExpiration.Value = Date.Today.AddYears(1)
        grdMedicaments.ClearSelection()
        btnAjouter.Enabled = True
        btnModifier.Enabled = False
        btnSupprimer.Enabled = False
        ActualiserDisponibilite()
        txtCode.Focus()
    End Sub

    Private Function LireChamps() As Medicament
        Dim m As New Medicament
        m.Code = txtCode.Text.Trim().ToUpperInvariant()
        m.Nom = txtNom.Text.Trim()
        m.Classe = cboClasse.Text
        m.Forme = cboForme.Text
        m.Dci = txtDci.Text.Trim()
        m.Laboratoire = txtLabo.Text.Trim()
        m.Prix = numPrix.Value
        m.Quantite = Decimal.ToInt32(numQuantite.Value)
        m.Expiration = dtpExpiration.Value.Date
        VerifierMedicament(m)
        Return m
    End Function

    Private Sub ActualiserDisponibilite()
        lblDispo.ForeColor = Color.FromArgb(22, 104, 89)
        lblDispo.Text = "Disponibilité calculée : Non"
        If numQuantite.Value > 0 AndAlso dtpExpiration.Value.Date >= Date.Today Then lblDispo.Text = "Disponibilité calculée : Oui"
        If dtpExpiration.Value.Date < Date.Today Then
            lblDispo.Text &= " — Attention, médicament périmé."
            lblDispo.ForeColor = Color.Firebrick
        End If
    End Sub

    Private Sub StockOuDate_Changed(ByVal sender As Object, ByVal e As EventArgs) Handles numQuantite.ValueChanged, dtpExpiration.ValueChanged
        ActualiserDisponibilite()
    End Sub

    Private Sub grdMedicaments_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles grdMedicaments.SelectionChanged
        If chargement OrElse grdMedicaments.SelectedRows.Count = 0 Then Return
        Dim code As String = CStr(grdMedicaments.SelectedRows(0).Cells(0).Value)
        position = TrouverMedicament(code)
        If position < 0 Then Return
        Dim m As Medicament = Medicaments(position)
        txtCode.Text = m.Code
        txtCode.ReadOnly = True
        txtNom.Text = m.Nom
        cboClasse.Text = m.Classe
        cboForme.Text = m.Forme
        txtDci.Text = m.Dci
        txtLabo.Text = m.Laboratoire
        numPrix.Value = m.Prix
        numQuantite.Value = m.Quantite
        dtpExpiration.Value = m.Expiration
        btnAjouter.Enabled = False
        btnModifier.Enabled = True
        btnSupprimer.Enabled = True
    End Sub

    Private Sub btnNouveau_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnNouveau.Click
        Nouveau()
        Succes(lblEtat, "Saisissez un nouveau médicament.")
    End Sub

    Private Sub btnAjouter_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAjouter.Click
        Try
            Dim m As Medicament = LireChamps()
            AjouterMedicament(m)
            RemplirGrille()
            Nouveau()
            Succes(lblEtat, "Médicament ajouté et enregistré.")
            If m.Expiration.Date < Date.Today Then lblEtat.Text &= " Attention, il est périmé."
        Catch ex As Exception
            JournalEchec("AJOUT", txtCode.Text.Replace(";", ","), ex.Message)
            Echec(lblEtat, ex.Message)
        End Try
    End Sub

    Private Sub btnModifier_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnModifier.Click
        Try
            Dim m As Medicament = LireChamps()
            If MessageBox.Show("Confirmer les modifications de " & m.Code & " ?", "Modification", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                Succes(lblEtat, "Modification annulée.")
                Return
            End If
            ModifierMedicament(position, m)
            RemplirGrille()
            Nouveau()
            Succes(lblEtat, "Modifications enregistrées.")
            If m.Expiration.Date < Date.Today Then lblEtat.Text &= " Attention, il est périmé."
        Catch ex As Exception
            JournalEchec("MODIFICATION", txtCode.Text.Replace(";", ","), ex.Message)
            Echec(lblEtat, ex.Message)
        End Try
    End Sub

    Private Sub btnSupprimer_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSupprimer.Click
        If position < 0 Then Return
        If MessageBox.Show("Supprimer " & txtCode.Text & " ? L'historique des ventes sera conservé.", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Succes(lblEtat, "Suppression annulée.")
            Return
        End If
        Try
            SupprimerMedicament(position)
            RemplirGrille()
            Nouveau()
            Succes(lblEtat, "Médicament supprimé.")
        Catch ex As Exception
            JournalEchec("SUPPRESSION", txtCode.Text.Replace(";", ","), ex.Message)
            Echec(lblEtat, ex.Message)
        End Try
    End Sub

    Private Sub btnRetour_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRetour.Click
        Close()
    End Sub
End Class
