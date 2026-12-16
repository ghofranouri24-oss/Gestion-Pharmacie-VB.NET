Option Strict On
Option Explicit On

' Propriétés des contrôles, modifiables dans le concepteur de Visual Basic 2010.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRecherche
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTitre = New System.Windows.Forms.Label()
        Me.lblNom = New System.Windows.Forms.Label()
        Me.txtNom = New System.Windows.Forms.TextBox()
        Me.lblClasse = New System.Windows.Forms.Label()
        Me.cboClasse = New System.Windows.Forms.ComboBox()
        Me.lblForme = New System.Windows.Forms.Label()
        Me.cboForme = New System.Windows.Forms.ComboBox()
        Me.lblLabo = New System.Windows.Forms.Label()
        Me.txtLabo = New System.Windows.Forms.TextBox()
        Me.chkPrix = New System.Windows.Forms.CheckBox()
        Me.numPrixMin = New System.Windows.Forms.NumericUpDown()
        Me.lblA = New System.Windows.Forms.Label()
        Me.numPrixMax = New System.Windows.Forms.NumericUpDown()
        Me.lblDispo = New System.Windows.Forms.Label()
        Me.cboDispo = New System.Windows.Forms.ComboBox()
        Me.chkDate = New System.Windows.Forms.CheckBox()
        Me.dtpExpiration = New System.Windows.Forms.DateTimePicker()
        Me.btnFiltrer = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.lblNombre = New System.Windows.Forms.Label()
        Me.grdResultats = New System.Windows.Forms.DataGridView()
        Me.btnRetour = New System.Windows.Forms.Button()
        Me.lblEtat = New System.Windows.Forms.Label()
        CType(Me.numPrixMin, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numPrixMax, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdResultats, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        Me.lblTitre.Name = "lblTitre"
        Me.lblTitre.Location = New System.Drawing.Point(24, 20)
        Me.lblTitre.Size = New System.Drawing.Size(972, 38)
        Me.lblTitre.TabIndex = 0
        Me.lblTitre.Text = "Recherche avancée"
        Me.lblTitre.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.Controls.Add(Me.lblTitre)
        Me.lblNom.Name = "lblNom"
        Me.lblNom.Location = New System.Drawing.Point(24, 80)
        Me.lblNom.Size = New System.Drawing.Size(220, 24)
        Me.lblNom.TabIndex = 1
        Me.lblNom.Text = "Nom contient"
        Me.Controls.Add(Me.lblNom)
        Me.txtNom.Name = "txtNom"
        Me.txtNom.Location = New System.Drawing.Point(24, 108)
        Me.txtNom.Size = New System.Drawing.Size(220, 28)
        Me.txtNom.TabIndex = 2
        Me.Controls.Add(Me.txtNom)
        Me.lblClasse.Name = "lblClasse"
        Me.lblClasse.Location = New System.Drawing.Point(268, 80)
        Me.lblClasse.Size = New System.Drawing.Size(220, 24)
        Me.lblClasse.TabIndex = 3
        Me.lblClasse.Text = "Classe thérapeutique"
        Me.Controls.Add(Me.lblClasse)
        Me.cboClasse.Name = "cboClasse"
        Me.cboClasse.Location = New System.Drawing.Point(268, 108)
        Me.cboClasse.Size = New System.Drawing.Size(220, 28)
        Me.cboClasse.TabIndex = 4
        Me.cboClasse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Controls.Add(Me.cboClasse)
        Me.lblForme.Name = "lblForme"
        Me.lblForme.Location = New System.Drawing.Point(512, 80)
        Me.lblForme.Size = New System.Drawing.Size(220, 24)
        Me.lblForme.TabIndex = 5
        Me.lblForme.Text = "Forme"
        Me.Controls.Add(Me.lblForme)
        Me.cboForme.Name = "cboForme"
        Me.cboForme.Location = New System.Drawing.Point(512, 108)
        Me.cboForme.Size = New System.Drawing.Size(220, 28)
        Me.cboForme.TabIndex = 6
        Me.cboForme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Controls.Add(Me.cboForme)
        Me.lblLabo.Name = "lblLabo"
        Me.lblLabo.Location = New System.Drawing.Point(756, 80)
        Me.lblLabo.Size = New System.Drawing.Size(240, 24)
        Me.lblLabo.TabIndex = 7
        Me.lblLabo.Text = "Laboratoire contient"
        Me.Controls.Add(Me.lblLabo)
        Me.txtLabo.Name = "txtLabo"
        Me.txtLabo.Location = New System.Drawing.Point(756, 108)
        Me.txtLabo.Size = New System.Drawing.Size(240, 28)
        Me.txtLabo.TabIndex = 8
        Me.Controls.Add(Me.txtLabo)
        Me.chkPrix.Name = "chkPrix"
        Me.chkPrix.Location = New System.Drawing.Point(24, 160)
        Me.chkPrix.Size = New System.Drawing.Size(184, 26)
        Me.chkPrix.TabIndex = 9
        Me.chkPrix.Text = "Filtrer par prix (DT)"
        Me.Controls.Add(Me.chkPrix)
        Me.numPrixMin.Name = "numPrixMin"
        Me.numPrixMin.Location = New System.Drawing.Point(24, 195)
        Me.numPrixMin.Size = New System.Drawing.Size(104, 28)
        Me.numPrixMin.TabIndex = 10
        Me.numPrixMin.Maximum = New Decimal(1000000)
        Me.numPrixMin.DecimalPlaces = 3
        Me.numPrixMin.Increment = New Decimal(0.1)
        Me.numPrixMin.Enabled = False
        Me.Controls.Add(Me.numPrixMin)
        Me.lblA.Name = "lblA"
        Me.lblA.Location = New System.Drawing.Point(136, 197)
        Me.lblA.Size = New System.Drawing.Size(24, 24)
        Me.lblA.TabIndex = 11
        Me.lblA.Text = "à"
        Me.Controls.Add(Me.lblA)
        Me.numPrixMax.Name = "numPrixMax"
        Me.numPrixMax.Location = New System.Drawing.Point(162, 195)
        Me.numPrixMax.Size = New System.Drawing.Size(110, 28)
        Me.numPrixMax.TabIndex = 12
        Me.numPrixMax.Maximum = New Decimal(1000000)
        Me.numPrixMax.DecimalPlaces = 3
        Me.numPrixMax.Increment = New Decimal(0.1)
        Me.numPrixMax.Enabled = False
        Me.numPrixMax.Value = New Decimal(1000000)
        Me.Controls.Add(Me.numPrixMax)
        Me.lblDispo.Name = "lblDispo"
        Me.lblDispo.Location = New System.Drawing.Point(302, 160)
        Me.lblDispo.Size = New System.Drawing.Size(186, 26)
        Me.lblDispo.TabIndex = 13
        Me.lblDispo.Text = "Disponibilité"
        Me.Controls.Add(Me.lblDispo)
        Me.cboDispo.Name = "cboDispo"
        Me.cboDispo.Location = New System.Drawing.Point(302, 195)
        Me.cboDispo.Size = New System.Drawing.Size(186, 28)
        Me.cboDispo.TabIndex = 14
        Me.cboDispo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Controls.Add(Me.cboDispo)
        Me.chkDate.Name = "chkDate"
        Me.chkDate.Location = New System.Drawing.Point(512, 160)
        Me.chkDate.Size = New System.Drawing.Size(220, 26)
        Me.chkDate.TabIndex = 15
        Me.chkDate.Text = "Expiration au plus tard le"
        Me.Controls.Add(Me.chkDate)
        Me.dtpExpiration.Name = "dtpExpiration"
        Me.dtpExpiration.Location = New System.Drawing.Point(512, 195)
        Me.dtpExpiration.Size = New System.Drawing.Size(220, 28)
        Me.dtpExpiration.TabIndex = 16
        Me.dtpExpiration.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpExpiration.CustomFormat = "dd/MM/yyyy"
        Me.dtpExpiration.MinDate = New Date(1900, 1, 1)
        Me.dtpExpiration.MaxDate = New Date(9998, 12, 31)
        Me.dtpExpiration.Enabled = False
        Me.Controls.Add(Me.dtpExpiration)
        Me.btnFiltrer.Name = "btnFiltrer"
        Me.btnFiltrer.Location = New System.Drawing.Point(756, 155)
        Me.btnFiltrer.Size = New System.Drawing.Size(240, 34)
        Me.btnFiltrer.TabIndex = 17
        Me.btnFiltrer.Text = "Filtrer"
        Me.btnFiltrer.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnFiltrer.ForeColor = System.Drawing.Color.White
        Me.btnFiltrer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnFiltrer)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Location = New System.Drawing.Point(756, 197)
        Me.btnReset.Size = New System.Drawing.Size(240, 34)
        Me.btnReset.TabIndex = 18
        Me.btnReset.Text = "Réinitialiser"
        Me.btnReset.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnReset.ForeColor = System.Drawing.Color.White
        Me.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnReset)
        Me.lblNombre.Name = "lblNombre"
        Me.lblNombre.Location = New System.Drawing.Point(24, 258)
        Me.lblNombre.Size = New System.Drawing.Size(972, 28)
        Me.lblNombre.TabIndex = 19
        Me.Controls.Add(Me.lblNombre)
        Me.grdResultats.Name = "grdResultats"
        Me.grdResultats.Location = New System.Drawing.Point(24, 296)
        Me.grdResultats.Size = New System.Drawing.Size(972, 342)
        Me.grdResultats.TabIndex = 20
        Me.grdResultats.AllowUserToAddRows = False
        Me.grdResultats.AllowUserToDeleteRows = False
        Me.grdResultats.ReadOnly = True
        Me.grdResultats.MultiSelect = False
        Me.grdResultats.RowHeadersVisible = False
        Me.grdResultats.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.grdResultats.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.grdResultats.BackgroundColor = System.Drawing.Color.White
        Me.grdResultats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Controls.Add(Me.grdResultats)
        Me.btnRetour.Name = "btnRetour"
        Me.btnRetour.Location = New System.Drawing.Point(838, 658)
        Me.btnRetour.Size = New System.Drawing.Size(158, 36)
        Me.btnRetour.TabIndex = 21
        Me.btnRetour.Text = "Retour à l’accueil"
        Me.btnRetour.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnRetour.ForeColor = System.Drawing.Color.White
        Me.btnRetour.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnRetour)
        Me.lblEtat.Name = "lblEtat"
        Me.lblEtat.Location = New System.Drawing.Point(24, 658)
        Me.lblEtat.Size = New System.Drawing.Size(794, 42)
        Me.lblEtat.TabIndex = 22
        Me.lblEtat.ForeColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.Controls.Add(Me.lblEtat)
        CType(Me.numPrixMin, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numPrixMax, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdResultats, System.ComponentModel.ISupportInitialize).EndInit()
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.ClientSize = New System.Drawing.Size(1020, 720)
        Me.BackColor = System.Drawing.Color.FromArgb(245, 248, 247)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.AutoScroll = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pharmacie — Recherche avancée"
        Me.Name = "FrmRecherche"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblTitre As System.Windows.Forms.Label
    Friend WithEvents lblNom As System.Windows.Forms.Label
    Friend WithEvents txtNom As System.Windows.Forms.TextBox
    Friend WithEvents lblClasse As System.Windows.Forms.Label
    Friend WithEvents cboClasse As System.Windows.Forms.ComboBox
    Friend WithEvents lblForme As System.Windows.Forms.Label
    Friend WithEvents cboForme As System.Windows.Forms.ComboBox
    Friend WithEvents lblLabo As System.Windows.Forms.Label
    Friend WithEvents txtLabo As System.Windows.Forms.TextBox
    Friend WithEvents chkPrix As System.Windows.Forms.CheckBox
    Friend WithEvents numPrixMin As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblA As System.Windows.Forms.Label
    Friend WithEvents numPrixMax As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblDispo As System.Windows.Forms.Label
    Friend WithEvents cboDispo As System.Windows.Forms.ComboBox
    Friend WithEvents chkDate As System.Windows.Forms.CheckBox
    Friend WithEvents dtpExpiration As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnFiltrer As System.Windows.Forms.Button
    Friend WithEvents btnReset As System.Windows.Forms.Button
    Friend WithEvents lblNombre As System.Windows.Forms.Label
    Friend WithEvents grdResultats As System.Windows.Forms.DataGridView
    Friend WithEvents btnRetour As System.Windows.Forms.Button
    Friend WithEvents lblEtat As System.Windows.Forms.Label
End Class
