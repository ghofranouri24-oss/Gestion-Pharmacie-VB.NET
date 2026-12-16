Option Strict On
Option Explicit On

' Propriétés des contrôles, modifiables dans le concepteur de Visual Basic 2010.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmGestion
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTitre = New System.Windows.Forms.Label()
        Me.lblCode = New System.Windows.Forms.Label()
        Me.txtCode = New System.Windows.Forms.TextBox()
        Me.lblNom = New System.Windows.Forms.Label()
        Me.txtNom = New System.Windows.Forms.TextBox()
        Me.lblClasse = New System.Windows.Forms.Label()
        Me.cboClasse = New System.Windows.Forms.ComboBox()
        Me.lblForme = New System.Windows.Forms.Label()
        Me.cboForme = New System.Windows.Forms.ComboBox()
        Me.lblDci = New System.Windows.Forms.Label()
        Me.txtDci = New System.Windows.Forms.TextBox()
        Me.lblLabo = New System.Windows.Forms.Label()
        Me.txtLabo = New System.Windows.Forms.TextBox()
        Me.lblPrix = New System.Windows.Forms.Label()
        Me.numPrix = New System.Windows.Forms.NumericUpDown()
        Me.lblQuantite = New System.Windows.Forms.Label()
        Me.numQuantite = New System.Windows.Forms.NumericUpDown()
        Me.lblExpiration = New System.Windows.Forms.Label()
        Me.dtpExpiration = New System.Windows.Forms.DateTimePicker()
        Me.lblDispo = New System.Windows.Forms.Label()
        Me.btnNouveau = New System.Windows.Forms.Button()
        Me.btnAjouter = New System.Windows.Forms.Button()
        Me.btnModifier = New System.Windows.Forms.Button()
        Me.btnSupprimer = New System.Windows.Forms.Button()
        Me.grdMedicaments = New System.Windows.Forms.DataGridView()
        Me.btnRetour = New System.Windows.Forms.Button()
        Me.lblEtat = New System.Windows.Forms.Label()
        CType(Me.numPrix, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numQuantite, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdMedicaments, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        Me.lblTitre.Name = "lblTitre"
        Me.lblTitre.Location = New System.Drawing.Point(24, 20)
        Me.lblTitre.Size = New System.Drawing.Size(972, 38)
        Me.lblTitre.TabIndex = 0
        Me.lblTitre.Text = "Gestion des médicaments"
        Me.lblTitre.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.Controls.Add(Me.lblTitre)
        Me.lblCode.Name = "lblCode"
        Me.lblCode.Location = New System.Drawing.Point(24, 78)
        Me.lblCode.Size = New System.Drawing.Size(302, 23)
        Me.lblCode.TabIndex = 1
        Me.lblCode.Text = "Code"
        Me.Controls.Add(Me.lblCode)
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Location = New System.Drawing.Point(24, 104)
        Me.txtCode.Size = New System.Drawing.Size(302, 29)
        Me.txtCode.TabIndex = 2
        Me.Controls.Add(Me.txtCode)
        Me.lblNom.Name = "lblNom"
        Me.lblNom.Location = New System.Drawing.Point(348, 78)
        Me.lblNom.Size = New System.Drawing.Size(302, 23)
        Me.lblNom.TabIndex = 3
        Me.lblNom.Text = "Nom"
        Me.Controls.Add(Me.lblNom)
        Me.txtNom.Name = "txtNom"
        Me.txtNom.Location = New System.Drawing.Point(348, 104)
        Me.txtNom.Size = New System.Drawing.Size(302, 29)
        Me.txtNom.TabIndex = 4
        Me.Controls.Add(Me.txtNom)
        Me.lblClasse.Name = "lblClasse"
        Me.lblClasse.Location = New System.Drawing.Point(672, 78)
        Me.lblClasse.Size = New System.Drawing.Size(302, 23)
        Me.lblClasse.TabIndex = 5
        Me.lblClasse.Text = "Classe thérapeutique"
        Me.Controls.Add(Me.lblClasse)
        Me.cboClasse.Name = "cboClasse"
        Me.cboClasse.Location = New System.Drawing.Point(672, 104)
        Me.cboClasse.Size = New System.Drawing.Size(302, 29)
        Me.cboClasse.TabIndex = 6
        Me.cboClasse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Controls.Add(Me.cboClasse)
        Me.lblForme.Name = "lblForme"
        Me.lblForme.Location = New System.Drawing.Point(24, 152)
        Me.lblForme.Size = New System.Drawing.Size(302, 23)
        Me.lblForme.TabIndex = 7
        Me.lblForme.Text = "Forme"
        Me.Controls.Add(Me.lblForme)
        Me.cboForme.Name = "cboForme"
        Me.cboForme.Location = New System.Drawing.Point(24, 178)
        Me.cboForme.Size = New System.Drawing.Size(302, 29)
        Me.cboForme.TabIndex = 8
        Me.cboForme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Controls.Add(Me.cboForme)
        Me.lblDci.Name = "lblDci"
        Me.lblDci.Location = New System.Drawing.Point(348, 152)
        Me.lblDci.Size = New System.Drawing.Size(302, 23)
        Me.lblDci.TabIndex = 9
        Me.lblDci.Text = "DCI"
        Me.Controls.Add(Me.lblDci)
        Me.txtDci.Name = "txtDci"
        Me.txtDci.Location = New System.Drawing.Point(348, 178)
        Me.txtDci.Size = New System.Drawing.Size(302, 29)
        Me.txtDci.TabIndex = 10
        Me.Controls.Add(Me.txtDci)
        Me.lblLabo.Name = "lblLabo"
        Me.lblLabo.Location = New System.Drawing.Point(672, 152)
        Me.lblLabo.Size = New System.Drawing.Size(302, 23)
        Me.lblLabo.TabIndex = 11
        Me.lblLabo.Text = "Laboratoire"
        Me.Controls.Add(Me.lblLabo)
        Me.txtLabo.Name = "txtLabo"
        Me.txtLabo.Location = New System.Drawing.Point(672, 178)
        Me.txtLabo.Size = New System.Drawing.Size(302, 29)
        Me.txtLabo.TabIndex = 12
        Me.Controls.Add(Me.txtLabo)
        Me.lblPrix.Name = "lblPrix"
        Me.lblPrix.Location = New System.Drawing.Point(24, 226)
        Me.lblPrix.Size = New System.Drawing.Size(302, 23)
        Me.lblPrix.TabIndex = 13
        Me.lblPrix.Text = "Prix (DT)"
        Me.Controls.Add(Me.lblPrix)
        Me.numPrix.Name = "numPrix"
        Me.numPrix.Location = New System.Drawing.Point(24, 252)
        Me.numPrix.Size = New System.Drawing.Size(302, 29)
        Me.numPrix.TabIndex = 14
        Me.numPrix.Maximum = New Decimal(1000000)
        Me.numPrix.DecimalPlaces = 3
        Me.numPrix.Increment = New Decimal(0.1)
        Me.Controls.Add(Me.numPrix)
        Me.lblQuantite.Name = "lblQuantite"
        Me.lblQuantite.Location = New System.Drawing.Point(348, 226)
        Me.lblQuantite.Size = New System.Drawing.Size(302, 23)
        Me.lblQuantite.TabIndex = 15
        Me.lblQuantite.Text = "Quantité"
        Me.Controls.Add(Me.lblQuantite)
        Me.numQuantite.Name = "numQuantite"
        Me.numQuantite.Location = New System.Drawing.Point(348, 252)
        Me.numQuantite.Size = New System.Drawing.Size(302, 29)
        Me.numQuantite.TabIndex = 16
        Me.numQuantite.Maximum = New Decimal(1000000)
        Me.Controls.Add(Me.numQuantite)
        Me.lblExpiration.Name = "lblExpiration"
        Me.lblExpiration.Location = New System.Drawing.Point(672, 226)
        Me.lblExpiration.Size = New System.Drawing.Size(302, 23)
        Me.lblExpiration.TabIndex = 17
        Me.lblExpiration.Text = "Expiration"
        Me.Controls.Add(Me.lblExpiration)
        Me.dtpExpiration.Name = "dtpExpiration"
        Me.dtpExpiration.Location = New System.Drawing.Point(672, 252)
        Me.dtpExpiration.Size = New System.Drawing.Size(302, 29)
        Me.dtpExpiration.TabIndex = 18
        Me.dtpExpiration.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpExpiration.CustomFormat = "dd/MM/yyyy"
        Me.dtpExpiration.MinDate = New Date(1900, 1, 1)
        Me.dtpExpiration.MaxDate = New Date(9998, 12, 31)
        Me.Controls.Add(Me.dtpExpiration)
        Me.lblDispo.Name = "lblDispo"
        Me.lblDispo.Location = New System.Drawing.Point(24, 304)
        Me.lblDispo.Size = New System.Drawing.Size(940, 27)
        Me.lblDispo.TabIndex = 19
        Me.Controls.Add(Me.lblDispo)
        Me.btnNouveau.Name = "btnNouveau"
        Me.btnNouveau.Location = New System.Drawing.Point(24, 346)
        Me.btnNouveau.Size = New System.Drawing.Size(226, 36)
        Me.btnNouveau.TabIndex = 20
        Me.btnNouveau.Text = "Nouveau / Annuler"
        Me.btnNouveau.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnNouveau.ForeColor = System.Drawing.Color.White
        Me.btnNouveau.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnNouveau)
        Me.btnAjouter.Name = "btnAjouter"
        Me.btnAjouter.Location = New System.Drawing.Point(266, 346)
        Me.btnAjouter.Size = New System.Drawing.Size(226, 36)
        Me.btnAjouter.TabIndex = 21
        Me.btnAjouter.Text = "Ajouter"
        Me.btnAjouter.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnAjouter.ForeColor = System.Drawing.Color.White
        Me.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnAjouter)
        Me.btnModifier.Name = "btnModifier"
        Me.btnModifier.Location = New System.Drawing.Point(508, 346)
        Me.btnModifier.Size = New System.Drawing.Size(226, 36)
        Me.btnModifier.TabIndex = 22
        Me.btnModifier.Text = "Modifier"
        Me.btnModifier.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnModifier.ForeColor = System.Drawing.Color.White
        Me.btnModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnModifier)
        Me.btnSupprimer.Name = "btnSupprimer"
        Me.btnSupprimer.Location = New System.Drawing.Point(750, 346)
        Me.btnSupprimer.Size = New System.Drawing.Size(226, 36)
        Me.btnSupprimer.TabIndex = 23
        Me.btnSupprimer.Text = "Supprimer"
        Me.btnSupprimer.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnSupprimer.ForeColor = System.Drawing.Color.White
        Me.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnSupprimer)
        Me.grdMedicaments.Name = "grdMedicaments"
        Me.grdMedicaments.Location = New System.Drawing.Point(24, 402)
        Me.grdMedicaments.Size = New System.Drawing.Size(972, 236)
        Me.grdMedicaments.TabIndex = 24
        Me.grdMedicaments.AllowUserToAddRows = False
        Me.grdMedicaments.AllowUserToDeleteRows = False
        Me.grdMedicaments.ReadOnly = True
        Me.grdMedicaments.MultiSelect = False
        Me.grdMedicaments.RowHeadersVisible = False
        Me.grdMedicaments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.grdMedicaments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.grdMedicaments.BackgroundColor = System.Drawing.Color.White
        Me.grdMedicaments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Controls.Add(Me.grdMedicaments)
        Me.btnRetour.Name = "btnRetour"
        Me.btnRetour.Location = New System.Drawing.Point(838, 658)
        Me.btnRetour.Size = New System.Drawing.Size(158, 36)
        Me.btnRetour.TabIndex = 25
        Me.btnRetour.Text = "Retour à l’accueil"
        Me.btnRetour.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnRetour.ForeColor = System.Drawing.Color.White
        Me.btnRetour.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnRetour)
        Me.lblEtat.Name = "lblEtat"
        Me.lblEtat.Location = New System.Drawing.Point(24, 658)
        Me.lblEtat.Size = New System.Drawing.Size(794, 42)
        Me.lblEtat.TabIndex = 26
        Me.lblEtat.ForeColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.Controls.Add(Me.lblEtat)
        CType(Me.numPrix, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numQuantite, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdMedicaments, System.ComponentModel.ISupportInitialize).EndInit()
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.ClientSize = New System.Drawing.Size(1020, 720)
        Me.BackColor = System.Drawing.Color.FromArgb(245, 248, 247)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.AutoScroll = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pharmacie — Gestion des médicaments"
        Me.Name = "FrmGestion"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblTitre As System.Windows.Forms.Label
    Friend WithEvents lblCode As System.Windows.Forms.Label
    Friend WithEvents txtCode As System.Windows.Forms.TextBox
    Friend WithEvents lblNom As System.Windows.Forms.Label
    Friend WithEvents txtNom As System.Windows.Forms.TextBox
    Friend WithEvents lblClasse As System.Windows.Forms.Label
    Friend WithEvents cboClasse As System.Windows.Forms.ComboBox
    Friend WithEvents lblForme As System.Windows.Forms.Label
    Friend WithEvents cboForme As System.Windows.Forms.ComboBox
    Friend WithEvents lblDci As System.Windows.Forms.Label
    Friend WithEvents txtDci As System.Windows.Forms.TextBox
    Friend WithEvents lblLabo As System.Windows.Forms.Label
    Friend WithEvents txtLabo As System.Windows.Forms.TextBox
    Friend WithEvents lblPrix As System.Windows.Forms.Label
    Friend WithEvents numPrix As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblQuantite As System.Windows.Forms.Label
    Friend WithEvents numQuantite As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblExpiration As System.Windows.Forms.Label
    Friend WithEvents dtpExpiration As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblDispo As System.Windows.Forms.Label
    Friend WithEvents btnNouveau As System.Windows.Forms.Button
    Friend WithEvents btnAjouter As System.Windows.Forms.Button
    Friend WithEvents btnModifier As System.Windows.Forms.Button
    Friend WithEvents btnSupprimer As System.Windows.Forms.Button
    Friend WithEvents grdMedicaments As System.Windows.Forms.DataGridView
    Friend WithEvents btnRetour As System.Windows.Forms.Button
    Friend WithEvents lblEtat As System.Windows.Forms.Label
End Class
