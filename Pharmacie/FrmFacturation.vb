Option Strict On
Option Explicit On

Imports System.Text

Public Class FrmFacturation
    ' Le panier contient des lignes temporaires. Le stock change à la validation.
    Private panier() As LigneVente = {}

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub FrmFacturation_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        Colonnes(grdPanier, New String() {"Code", "Médicament", "Quantité", "Prix (DT)", "Sous-total"})
        For Each m As Medicament In Medicaments
            cboMedicament.Items.Add(m.Code & " — " & m.Nom)
        Next
        If cboMedicament.Items.Count > 0 Then cboMedicament.SelectedIndex = 0
        ActualiserPanier()
    End Sub

    Private Sub AfficherStock()
        Dim i As Integer = cboMedicament.SelectedIndex
        If i < 0 Then
            lblStock.Text = "Ajoutez d'abord des médicaments dans le module Gestion."
            Return
        End If
        Dim m As Medicament = Medicaments(i)
        lblStock.Text = "Stock : " & m.Quantite.ToString() & " | Prix : " & Montant(m.Prix) & " | Expiration : " & m.Expiration.ToString("dd/MM/yyyy")
        lblStock.ForeColor = Color.FromArgb(22, 104, 89)
        If Not Disponible(m) Then
            lblStock.Text &= " — Vente indisponible"
            lblStock.ForeColor = Color.Firebrick
        End If
    End Sub

    Private Sub cboMedicament_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles cboMedicament.SelectedIndexChanged
        AfficherStock()
    End Sub

    Private Sub ActualiserPanier()
        grdPanier.Rows.Clear()
        Dim total As Decimal = 0D
        For Each l As LigneVente In panier
            grdPanier.Rows.Add(l.Code, l.Nom, l.Quantite, l.Prix.ToString("0.000", Francais), l.SousTotal.ToString("0.000", Francais))
            total += l.SousTotal
        Next
        lblTotal.Text = "Total : " & Montant(total)
        btnValider.Enabled = panier.Length > 0
        btnVider.Enabled = panier.Length > 0
        btnRetirer.Enabled = panier.Length > 0
    End Sub

    Private Sub btnAjouter_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAjouter.Click
        Dim code As String = ""
        Try
            Dim i As Integer = cboMedicament.SelectedIndex
            If i < 0 Then Throw New Exception("Choisissez un médicament.")
            Dim m As Medicament = Medicaments(i)
            code = m.Code
            If m.Expiration.Date < Date.Today Then Throw New Exception("Ce médicament est périmé. Vente refusée.")
            Dim quantite As Integer = Decimal.ToInt32(numQuantite.Value)
            Dim position As Integer = -1
            For j As Integer = 0 To panier.Length - 1
                If panier(j).Code = m.Code Then position = j
            Next
            ' Cumuler les ajouts du même médicament avant de vérifier le stock.
            If position >= 0 Then quantite += panier(position).Quantite
            If quantite > m.Quantite Then Throw New Exception("La quantité totale demandée dépasse le stock disponible.")
            Dim l As New LigneVente
            l.Code = m.Code
            l.Nom = m.Nom
            l.Quantite = quantite
            l.Prix = m.Prix
            l.SousTotal = l.Prix * l.Quantite
            If position < 0 Then
                ReDim Preserve panier(panier.Length)
                position = panier.Length - 1
            End If
            panier(position) = l
            ActualiserPanier()
            Succes(lblEtat, "Panier mis à jour. Le stock sera diminué à la validation.")
        Catch ex As Exception
            JournalEchec("PANIER", code, ex.Message)
            Echec(lblEtat, ex.Message)
        End Try
    End Sub

    Private Sub btnRetirer_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRetirer.Click
        If grdPanier.SelectedRows.Count = 0 Then
            Echec(lblEtat, "Sélectionnez une ligne du panier.")
            Return
        End If
        Dim position As Integer = grdPanier.SelectedRows(0).Index
        Dim copie(panier.Length - 2) As LigneVente
        Dim j As Integer = 0
        For i As Integer = 0 To panier.Length - 1
            If i <> position Then
                copie(j) = panier(i)
                j += 1
            End If
        Next
        panier = copie
        ActualiserPanier()
        Succes(lblEtat, "Ligne retirée. Le stock reste identique.")
    End Sub

    Private Sub btnVider_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnVider.Click
        If MessageBox.Show("Vider le panier ?", "Annulation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        panier = New LigneVente() {}
        ActualiserPanier()
        Succes(lblEtat, "Panier annulé. Le stock reste identique.")
    End Sub

    Private Sub btnValider_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnValider.Click
        If MessageBox.Show("Confirmer cette vente ?", "Facturation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Try
            Dim facture As Vente = ValiderVente(panier)
            ' Le ticket emploie les prix de la vente conservés dans l'historique.
            Dim ticket As New StringBuilder()
            ticket.AppendLine("PHARMACIE - TICKET DE VENTE")
            ticket.AppendLine("Facture N° " & facture.Numero.ToString())
            ticket.AppendLine(facture.Jour.ToString("dd/MM/yyyy HH:mm:ss"))
            ticket.AppendLine("--------------------------------")
            For Each l As LigneVente In Lignes
                If l.Numero = facture.Numero Then
                    ticket.AppendLine(l.Code & " " & l.Nom)
                    ticket.AppendLine(l.Quantite.ToString() & " x " & Montant(l.Prix) & " = " & Montant(l.SousTotal))
                End If
            Next
            ticket.AppendLine("--------------------------------")
            ticket.AppendLine("TOTAL : " & Montant(facture.Total))
            txtTicket.Text = ticket.ToString()
            panier = New LigneVente() {}
            ActualiserPanier()
            AfficherStock()
            Succes(lblEtat, "Facture " & facture.Numero.ToString() & " enregistrée. Stock mis à jour.")
        Catch ex As Exception
            JournalEchec("VENTE", "PANIER", ex.Message)
            Echec(lblEtat, ex.Message)
        End Try
    End Sub

    Private Sub btnRetour_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRetour.Click
        Close()
    End Sub

    Private Sub FrmFacturation_FormClosing(ByVal sender As Object, ByVal e As FormClosingEventArgs) Handles MyBase.FormClosing
        If panier.Length > 0 Then
            If MessageBox.Show("Le panier sera annulé. Revenir à l'accueil ?", "Panier en cours", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then e.Cancel = True
        End If
    End Sub
End Class
