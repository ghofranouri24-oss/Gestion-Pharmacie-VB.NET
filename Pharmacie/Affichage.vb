Option Strict On
Option Explicit On

' Petites procédures partagées pour éviter de répéter le même affichage.
Module Affichage
    Public Sub Succes(ByVal etiquette As Label, ByVal message As String)
        etiquette.ForeColor = Color.FromArgb(22, 104, 89)
        etiquette.Text = message
    End Sub

    Public Sub Echec(ByVal etiquette As Label, ByVal message As String)
        etiquette.ForeColor = Color.Firebrick
        etiquette.Text = message
        MessageBox.Show(message, "Vérification", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Public Sub Colonnes(ByVal grille As DataGridView, ByVal titres() As String)
        grille.Columns.Clear()
        For i As Integer = 0 To titres.Length - 1
            grille.Columns.Add("Col" & i.ToString(), titres(i))
            ' L'ordre du tableau et celui des lignes restent identiques.
            grille.Columns(i).SortMode = DataGridViewColumnSortMode.NotSortable
        Next
        grille.ColumnHeadersHeight = 38
        grille.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(237, 245, 241)
        grille.DefaultCellStyle.SelectionBackColor = Color.FromArgb(22, 104, 89)
    End Sub

    Public Sub ColonnesMedicaments(ByVal grille As DataGridView)
        Colonnes(grille, New String() {"Code", "Nom", "Classe", "Forme", "DCI", "Laboratoire", "Prix (DT)", "Stock", "Disponible", "Expiration"})
    End Sub

    Public Sub LigneMedicament(ByVal grille As DataGridView, ByVal m As Medicament)
        Dim dispo As String = "Non"
        If Disponible(m) Then dispo = "Oui"
        Dim ligne As Integer = grille.Rows.Add(m.Code, m.Nom, m.Classe, m.Forme, m.Dci, m.Laboratoire, m.Prix.ToString("0.000", Francais), m.Quantite, dispo, m.Expiration.ToString("dd/MM/yyyy"))
        If m.Expiration.Date < Date.Today Then
            grille.Rows(ligne).DefaultCellStyle.BackColor = Color.MistyRose
        ElseIf m.Quantite = 0 Then
            grille.Rows(ligne).DefaultCellStyle.BackColor = Color.LemonChiffon
        End If
    End Sub
End Module
