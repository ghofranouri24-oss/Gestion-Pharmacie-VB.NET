Option Strict On
Option Explicit On

Imports System.IO
Imports System.Globalization
Imports System.Text

' Ce module contient les données communes aux six fenêtres.
' Une Structure regroupe les propriétés d'un seul élément.
' Un tableau contient plusieurs éléments de la même structure.
Module Donnees
    Public Structure Medicament
        Public Code As String
        Public Nom As String
        Public Classe As String
        Public Forme As String
        Public Dci As String
        Public Laboratoire As String
        Public Prix As Decimal
        Public Quantite As Integer
        Public Expiration As Date
    End Structure

    Public Structure Vente
        Public Numero As Integer
        Public Jour As Date
        Public Total As Decimal
    End Structure

    Public Structure LigneVente
        Public Numero As Integer
        Public Code As String
        Public Nom As String
        Public Quantite As Integer
        Public Prix As Decimal
        Public SousTotal As Decimal
    End Structure

    ' Au départ, ces trois tableaux sont vides. ReDim Preserve les agrandit.
    Public Medicaments() As Medicament = {}
    Public Ventes() As Vente = {}
    Public Lignes() As LigneVente = {}
    Public Dossier As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Donnees")
    Public ReadOnly Francais As New CultureInfo("fr-FR")
    Public ReadOnly Classes() As String = {"Antalgique", "Antibiotique", "Anti-inflammatoire", "Antihistaminique", "Antiseptique", "Vitamines", "Autre"}
    Public ReadOnly Formes() As String = {"Comprimé", "Gélule", "Sirop", "Pommade", "Injectable", "Gouttes", "Autre"}

    Private ReadOnly NomsFichiers() As String = {"medicaments.txt", "ventes.txt", "lignes_vente.txt", "journal.txt"}
    ' Le fichier verrou reste ouvert jusqu'à la fermeture de l'application.
    ' Une deuxième instance ne pourra donc pas vendre le même stock en parallèle.
    Private Verrou As FileStream

    Public Function Montant(ByVal valeur As Decimal) As String
        Return valeur.ToString("0.000", Francais) & " DT"
    End Function

    Public Function Disponible(ByVal m As Medicament) As Boolean
        ' La date indiquée est le dernier jour de validité du médicament.
        Return m.Quantite > 0 AndAlso m.Expiration.Date >= Date.Today
    End Function

    Public Function TexteValide(ByVal texte As String) As Boolean
        ' Le séparateur ; et les retours à la ligne sont réservés au fichier.
        Return Not String.IsNullOrWhiteSpace(texte) AndAlso Not texte.Contains(";") AndAlso Not texte.Contains(vbCr) AndAlso Not texte.Contains(vbLf)
    End Function

    Public Function TrouverMedicament(ByVal code As String) As Integer
        For i As Integer = 0 To Medicaments.Length - 1
            If String.Equals(Medicaments(i).Code, code.Trim(), StringComparison.OrdinalIgnoreCase) Then Return i
        Next
        Return -1 ' Aucune ligne ne possède ce code.
    End Function

    Public Function TrouverVente(ByVal numero As Integer) As Integer
        For i As Integer = 0 To Ventes.Length - 1
            If Ventes(i).Numero = numero Then Return i
        Next
        Return -1
    End Function

    Public Sub VerifierMedicament(ByVal m As Medicament)
        If Not TexteValide(m.Code) OrElse m.Code.Length > 30 Then Throw New Exception("Le code est obligatoire (30 caractères maximum, sans point-virgule).")
        For Each c As Char In m.Code
            If Char.IsWhiteSpace(c) Then Throw New Exception("Le code doit être sans espace.")
        Next
        If Not TexteValide(m.Nom) OrElse Not TexteValide(m.Dci) OrElse Not TexteValide(m.Laboratoire) Then
            Throw New Exception("Le nom, la DCI et le laboratoire sont obligatoires, sans point-virgule.")
        End If
        If Array.IndexOf(Classes, m.Classe) < 0 OrElse Array.IndexOf(Formes, m.Forme) < 0 Then Throw New Exception("Choisissez une classe et une forme dans les listes.")
        If m.Prix <= 0 OrElse m.Prix > 1000000D OrElse Decimal.Round(m.Prix, 3) <> m.Prix Then Throw New Exception("Le prix doit être positif, au maximum 1 000 000 DT, avec trois décimales au plus.")
        If m.Quantite < 0 OrElse m.Quantite > 1000000 Then Throw New Exception("La quantité doit être comprise entre 0 et 1 000 000.")
        If m.Expiration.Year < 1900 OrElse m.Expiration.Year > 9998 Then Throw New Exception("L'année d'expiration doit être comprise entre 1900 et 9998.")
    End Sub

    Public Sub Demarrer()
        Directory.CreateDirectory(Dossier)
        Verrou = New FileStream(Path.Combine(Dossier, "application.verrou"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None)
        ' Après un arrêt brutal pendant une écriture, restaurer l'état précédent.
        RecupererSauvegarde()
        For Each nom As String In NomsFichiers
            Dim chemin As String = Path.Combine(Dossier, nom)
            If Not File.Exists(chemin) Then File.WriteAllText(chemin, "", Encoding.UTF8)
        Next
        Charger()
    End Sub

    Public Sub Fermer()
        If Verrou IsNot Nothing Then
            Verrou.Dispose()
            Verrou = Nothing
        End If
    End Sub

    Private Function LireDecimal(ByVal texte As String) As Decimal
        Dim valeur As Decimal
        ' Le fichier emploie la virgule, comme l'exemple du sujet. Le point est aussi accepté.
        If Not Decimal.TryParse(texte.Replace(",", "."), NumberStyles.AllowDecimalPoint Or NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, valeur) Then
            Throw New Exception("Nombre décimal invalide : " & texte)
        End If
        Return valeur
    End Function

    Private Function LireEntier(ByVal texte As String) As Integer
        Dim valeur As Integer
        If Not Integer.TryParse(texte, valeur) OrElse valeur < 0 Then Throw New Exception("Entier positif ou nul attendu : " & texte)
        Return valeur
    End Function

    Private Function LireDate(ByVal texte As String, ByVal format As String) As Date
        Dim valeur As Date
        If Not Date.TryParseExact(texte, format, CultureInfo.InvariantCulture, DateTimeStyles.None, valeur) Then Throw New Exception("Date invalide : " & texte)
        Return valeur
    End Function

    Private Sub Charger()
        ' On charge d'abord dans des tableaux temporaires pour éviter un chargement partiel.
        Dim meds() As Medicament = {}
        Dim factures() As Vente = {}
        Dim details() As LigneVente = {}
        Dim fichier As String = "medicaments.txt"
        Dim numeroLigne As Integer = 0
        Try
            For Each ligne As String In File.ReadAllLines(Path.Combine(Dossier, fichier), Encoding.UTF8)
                numeroLigne += 1
                If ligne.Trim() = "" OrElse ligne = "Code;Nom;Classe;Forme;DCI;Laboratoire;Prix;Quantite;DateExpiration" Then Continue For
                Dim champs() As String = ligne.Split(";"c)
                If champs.Length <> 9 Then Throw New Exception("Neuf champs sont attendus.")
                Dim m As New Medicament
                m.Code = champs(0).Trim().ToUpperInvariant()
                m.Nom = champs(1).Trim()
                m.Classe = champs(2)
                m.Forme = champs(3)
                m.Dci = champs(4).Trim()
                m.Laboratoire = champs(5).Trim()
                m.Prix = LireDecimal(champs(6))
                m.Quantite = LireEntier(champs(7))
                m.Expiration = LireDate(champs(8), "dd/MM/yyyy")
                VerifierMedicament(m)
                For Each ancien As Medicament In meds
                    If String.Equals(ancien.Code, m.Code, StringComparison.OrdinalIgnoreCase) Then Throw New Exception("Code en double : " & m.Code)
                Next
                ReDim Preserve meds(meds.Length)
                meds(meds.Length - 1) = m
            Next

            fichier = "ventes.txt"
            numeroLigne = 0
            For Each ligne As String In File.ReadAllLines(Path.Combine(Dossier, fichier), Encoding.UTF8)
                numeroLigne += 1
                If ligne.Trim() = "" OrElse ligne = "Numero;Date;Total" Then Continue For
                Dim champs() As String = ligne.Split(";"c)
                If champs.Length <> 3 Then Throw New Exception("Trois champs sont attendus.")
                Dim v As New Vente
                v.Numero = LireEntier(champs(0))
                v.Jour = LireDate(champs(1), "dd/MM/yyyy HH:mm:ss")
                v.Total = LireDecimal(champs(2))
                If v.Numero = 0 OrElse v.Total <= 0 Then Throw New Exception("Numéro et total de facture strictement positifs attendus.")
                For Each ancienne As Vente In factures
                    If ancienne.Numero = v.Numero Then Throw New Exception("Numéro de facture en double.")
                Next
                ReDim Preserve factures(factures.Length)
                factures(factures.Length - 1) = v
            Next

            fichier = "lignes_vente.txt"
            numeroLigne = 0
            For Each ligne As String In File.ReadAllLines(Path.Combine(Dossier, fichier), Encoding.UTF8)
                numeroLigne += 1
                If ligne.Trim() = "" OrElse ligne = "Numero;Code;Nom;Quantite;PrixUnitaire;SousTotal" Then Continue For
                Dim champs() As String = ligne.Split(";"c)
                If champs.Length <> 6 Then Throw New Exception("Six champs sont attendus.")
                Dim l As New LigneVente
                l.Numero = LireEntier(champs(0))
                l.Code = champs(1)
                l.Nom = champs(2)
                l.Quantite = LireEntier(champs(3))
                l.Prix = LireDecimal(champs(4))
                l.SousTotal = LireDecimal(champs(5))
                If Not TexteValide(l.Code) OrElse Not TexteValide(l.Nom) OrElse l.Numero = 0 OrElse l.Quantite <= 0 OrElse l.Prix <= 0 OrElse l.SousTotal <> l.Quantite * l.Prix Then Throw New Exception("Ligne de vente incohérente.")
                Dim trouve As Boolean = False
                For Each v As Vente In factures
                    If v.Numero = l.Numero Then trouve = True
                Next
                If Not trouve Then Throw New Exception("La facture de cette ligne est introuvable.")
                ReDim Preserve details(details.Length)
                details(details.Length - 1) = l
            Next
            For Each v As Vente In factures
                Dim somme As Decimal = 0D
                For Each l As LigneVente In details
                    If l.Numero = v.Numero Then somme += l.SousTotal
                Next
                If somme <> v.Total Then Throw New Exception("Le total de la facture " & v.Numero.ToString() & " ne correspond pas à ses lignes.")
            Next
            Medicaments = meds
            Ventes = factures
            Lignes = details
        Catch ex As Exception
            Throw New Exception(fichier & ", ligne " & numeroLigne.ToString() & " : " & ex.Message & vbCrLf & "Les fichiers ont été conservés. Corrigez la ligne indiquée avant de relancer.", ex)
        End Try
    End Sub

    Private Sub RecupererSauvegarde()
        Dim sauvegarde As String = Path.Combine(Dossier, "Sauvegarde")
        Dim marqueur As String = Path.Combine(Dossier, "ecriture_en_cours.txt")
        If Not File.Exists(marqueur) Then Return
        For Each nom As String In NomsFichiers
            File.Copy(Path.Combine(sauvegarde, nom), Path.Combine(Dossier, nom), True)
        Next
        File.Delete(marqueur)
    End Sub

    Private Sub Enregistrer(ByVal meds() As Medicament, ByVal factures() As Vente, ByVal details() As LigneVente, ByVal operation As String, ByVal code As String)
        ' Une vente modifie plusieurs fichiers. Une copie de l'ancien état permet
        ' de tous les restaurer en cas d'erreur, même après une coupure du programme.
        Dim sauvegarde As String = Path.Combine(Dossier, "Sauvegarde")
        Dim marqueur As String = Path.Combine(Dossier, "ecriture_en_cours.txt")
        Dim texte As New StringBuilder()
        If File.Exists(marqueur) Then Throw New Exception("Une restauration est nécessaire. Fermez puis relancez l'application avant une autre modification.")
        Try
            Directory.CreateDirectory(sauvegarde)
            For Each nom As String In NomsFichiers
                File.Copy(Path.Combine(Dossier, nom), Path.Combine(sauvegarde, nom), True)
            Next
            File.WriteAllText(marqueur, "Restauration nécessaire si ce fichier existe au démarrage.", Encoding.UTF8)

            texte.AppendLine("Code;Nom;Classe;Forme;DCI;Laboratoire;Prix;Quantite;DateExpiration")
            For Each m As Medicament In meds
                texte.AppendLine(m.Code & ";" & m.Nom & ";" & m.Classe & ";" & m.Forme & ";" & m.Dci & ";" & m.Laboratoire & ";" & m.Prix.ToString("0.000", Francais) & ";" & m.Quantite.ToString(CultureInfo.InvariantCulture) & ";" & m.Expiration.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture))
            Next
            File.WriteAllText(Path.Combine(Dossier, "medicaments.txt"), texte.ToString(), Encoding.UTF8)
            texte.Clear()
            texte.AppendLine("Numero;Date;Total")
            For Each v As Vente In factures
                texte.AppendLine(v.Numero.ToString(CultureInfo.InvariantCulture) & ";" & v.Jour.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture) & ";" & v.Total.ToString("0.000", Francais))
            Next
            File.WriteAllText(Path.Combine(Dossier, "ventes.txt"), texte.ToString(), Encoding.UTF8)
            texte.Clear()
            texte.AppendLine("Numero;Code;Nom;Quantite;PrixUnitaire;SousTotal")
            For Each l As LigneVente In details
                texte.AppendLine(l.Numero.ToString(CultureInfo.InvariantCulture) & ";" & l.Code & ";" & l.Nom & ";" & l.Quantite.ToString(CultureInfo.InvariantCulture) & ";" & l.Prix.ToString("0.000", Francais) & ";" & l.SousTotal.ToString("0.000", Francais))
            Next
            File.WriteAllText(Path.Combine(Dossier, "lignes_vente.txt"), texte.ToString(), Encoding.UTF8)
            Journal(operation, code, "SUCCES")
            File.Delete(marqueur) ' La suppression confirme que tout a été enregistré.
        Catch ex As Exception
            Try
                RecupererSauvegarde()
            Catch restauration As Exception
                ' Bloquer les prochaines écritures jusqu'à la réparation au redémarrage.
                Throw New Exception("Sauvegarde interrompue. Fermez puis relancez l'application pour restaurer les données. " & restauration.Message, ex)
            End Try
            Throw New Exception("Opération annulée, données précédentes conservées. " & ex.Message, ex)
        End Try
        ' Les tableaux communs changent seulement après la réussite des écritures.
        Medicaments = meds
        Ventes = factures
        Lignes = details
    End Sub

    Public Sub Journal(ByVal operation As String, ByVal code As String, ByVal resultat As String)
        ' Les textes du journal sont nettoyés pour garder une seule ligne.
        code = code.Replace(";", ",").Replace(vbCr, " ").Replace(vbLf, " ")
        Dim ligne As String = Date.Now.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture) & ";" & operation & ";" & code & ";" & resultat.Replace(";", ",").Replace(vbCr, " ").Replace(vbLf, " ")
        File.AppendAllText(Path.Combine(Dossier, "journal.txt"), ligne & Environment.NewLine, Encoding.UTF8)
    End Sub

    Public Sub JournalEchec(ByVal operation As String, ByVal code As String, ByVal raison As String)
        Try
            Journal(operation, code, "ECHEC - " & raison)
        Catch
            ' L'erreur principale sera affichée par le formulaire.
        End Try
    End Sub

    Public Sub AjouterMedicament(ByVal m As Medicament)
        VerifierMedicament(m)
        If TrouverMedicament(m.Code) >= 0 Then Throw New Exception("Ce code existe déjà.")
        Dim copie() As Medicament = DirectCast(Medicaments.Clone(), Medicament())
        ReDim Preserve copie(copie.Length)
        copie(copie.Length - 1) = m
        Enregistrer(copie, Ventes, Lignes, "AJOUT", m.Code)
    End Sub

    Public Sub ModifierMedicament(ByVal position As Integer, ByVal m As Medicament)
        VerifierMedicament(m)
        If position < 0 OrElse position >= Medicaments.Length Then Throw New Exception("Sélectionnez un médicament.")
        If m.Code <> Medicaments(position).Code Then Throw New Exception("Le code reste fixe pendant une modification.")
        Dim copie() As Medicament = DirectCast(Medicaments.Clone(), Medicament())
        copie(position) = m
        Enregistrer(copie, Ventes, Lignes, "MODIFICATION", m.Code)
    End Sub

    Public Sub SupprimerMedicament(ByVal position As Integer)
        If position < 0 OrElse position >= Medicaments.Length Then Throw New Exception("Sélectionnez un médicament.")
        Dim copie(Medicaments.Length - 2) As Medicament
        Dim j As Integer = 0
        For i As Integer = 0 To Medicaments.Length - 1
            If i <> position Then
                copie(j) = Medicaments(i)
                j += 1
            End If
        Next
        Enregistrer(copie, Ventes, Lignes, "SUPPRESSION", Medicaments(position).Code)
    End Sub

    Public Function ValiderVente(ByVal panier() As LigneVente) As Vente
        If panier.Length = 0 Then Throw New Exception("Le panier est vide.")
        Dim facture As New Vente
        facture.Numero = 1
        For Each v As Vente In Ventes
            If v.Numero >= facture.Numero Then facture.Numero = v.Numero + 1
        Next
        facture.Jour = Date.Now
        Dim stock() As Medicament = DirectCast(Medicaments.Clone(), Medicament())
        Dim nouvellesLignes() As LigneVente = DirectCast(Lignes.Clone(), LigneVente())
        For Each l As LigneVente In panier
            Dim i As Integer = TrouverMedicament(l.Code)
            If i < 0 Then Throw New Exception("Médicament introuvable : " & l.Code)
            If stock(i).Expiration.Date < facture.Jour.Date Then Throw New Exception("Médicament périmé : " & l.Code)
            If l.Quantite <= 0 OrElse l.Quantite > stock(i).Quantite Then Throw New Exception("Stock insuffisant pour " & l.Code)
            If l.Prix <> stock(i).Prix Then Throw New Exception("Le prix a changé. Refaites le panier pour " & l.Code)
            stock(i).Quantite -= l.Quantite
            l.Numero = facture.Numero
            l.Nom = stock(i).Nom
            l.SousTotal = l.Prix * l.Quantite
            facture.Total += l.SousTotal
            ReDim Preserve nouvellesLignes(nouvellesLignes.Length)
            nouvellesLignes(nouvellesLignes.Length - 1) = l
        Next
        Dim nouvellesVentes() As Vente = DirectCast(Ventes.Clone(), Vente())
        ReDim Preserve nouvellesVentes(nouvellesVentes.Length)
        nouvellesVentes(nouvellesVentes.Length - 1) = facture
        Enregistrer(stock, nouvellesVentes, nouvellesLignes, "VENTE", facture.Numero.ToString())
        Return facture
    End Function
End Module
