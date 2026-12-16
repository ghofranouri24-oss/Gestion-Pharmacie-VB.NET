Option Strict On
Option Explicit On

Public Class FrmStatistiques
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub FrmStatistiques_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        cboPeriode.Items.AddRange(New String() {"Jour", "Semaine", "Mois"})
        cboPeriode.SelectedIndex = 0
        Colonnes(grdVentes, New String() {"Facture", "Date", "Total (DT)"})
        Colonnes(grdTop, New String() {"Code", "Nom", "Quantités", "Montant (DT)"})
        Calculer()
    End Sub

    Private Sub Calculer()
        Dim debut As Date
        Dim fin As Date
        ' Une période contient son début. Sa borne de fin est exclue.
        Periode(dtpReference.Value, cboPeriode.Text, debut, fin)
        lblBornes.Text = "Du " & debut.ToString("dd/MM/yyyy") & " au " & fin.AddDays(-1).ToString("dd/MM/yyyy") & " inclus."
        grdVentes.Rows.Clear()
        grdTop.Rows.Clear()
        Dim total As Decimal = 0D
        Dim quantites As Long = 0
        For Each v As Vente In Ventes
            If v.Jour >= debut AndAlso v.Jour < fin Then
                grdVentes.Rows.Add(v.Numero, v.Jour.ToString("dd/MM/yyyy HH:mm"), v.Total.ToString("0.000", Francais))
                total += v.Total
            End If
        Next

        ' Ces tableaux parallèles utilisent le même indice pour le même médicament.
        Dim codes(Lignes.Length) As String
        Dim noms(Lignes.Length) As String
        Dim quantite(Lignes.Length) As Long
        Dim montants(Lignes.Length) As Decimal
        Dim nombre As Integer = 0
        For Each l As LigneVente In Lignes
            Dim vente As Integer = TrouverVente(l.Numero)
            If vente >= 0 AndAlso Ventes(vente).Jour >= debut AndAlso Ventes(vente).Jour < fin Then
                Dim position As Integer = -1
                For i As Integer = 0 To nombre - 1
                    If codes(i) = l.Code Then position = i
                Next
                If position < 0 Then
                    position = nombre
                    codes(position) = l.Code
                    noms(position) = l.Nom
                    nombre += 1
                End If
                quantite(position) += l.Quantite
                montants(position) += l.SousTotal
                quantites += l.Quantite
            End If
        Next

        ' Trier les numéros de lignes par quantité décroissante (tri à bulles).
        Dim ordre(nombre - 1) As Integer
        For i As Integer = 0 To nombre - 1
            ordre(i) = i
        Next
        For i As Integer = 0 To nombre - 2
            For j As Integer = 0 To nombre - 2 - i
                If quantite(ordre(j)) < quantite(ordre(j + 1)) Then
                    Dim temporaire As Integer = ordre(j)
                    ordre(j) = ordre(j + 1)
                    ordre(j + 1) = temporaire
                End If
            Next
        Next
        For i As Integer = 0 To nombre - 1
            Dim j As Integer = ordre(i)
            grdTop.Rows.Add(codes(j), noms(j), quantite(j), montants(j).ToString("0.000", Francais))
        Next
        lblVentes.Text = "Chiffre d'affaires : " & Montant(total) & " | Factures : " & grdVentes.Rows.Count.ToString() & " | Unités vendues : " & quantites.ToString()
        Dim dispo As Integer = 0
        Dim perimes As Integer = 0
        Dim rupture As Integer = 0
        For Each m As Medicament In Medicaments
            If Disponible(m) Then dispo += 1
            If m.Expiration.Date < Date.Today Then perimes += 1
            If m.Quantite = 0 Then rupture += 1
        Next
        lblStock.Text = "Stock actuel (toutes périodes) : " & Medicaments.Length.ToString() & " références | " & dispo.ToString() & " disponibles | " & perimes.ToString() & " périmées | " & rupture.ToString() & " en rupture."
        Succes(lblEtat, "Statistiques actualisées.")
    End Sub

    ' ByRef permet de renvoyer deux dates calculées à la procédure appelante.
    Public Shared Sub Periode(ByVal reference As Date, ByVal choix As String, ByRef debut As Date, ByRef fin As Date)
        debut = reference.Date
        If choix = "Semaine" Then
            ' DayOfWeek : dimanche=0, lundi=1, ..., samedi=6.
            Dim decalage As Integer = (CInt(reference.DayOfWeek) + 6) Mod 7
            debut = debut.AddDays(-decalage)
            fin = debut.AddDays(7)
        ElseIf choix = "Mois" Then
            debut = New Date(reference.Year, reference.Month, 1)
            fin = debut.AddMonths(1)
        Else
            fin = debut.AddDays(1)
        End If
    End Sub

    Private Sub btnCalculer_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCalculer.Click
        Calculer()
    End Sub

    Private Sub btnRetour_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRetour.Click
        Close()
    End Sub
End Class
