Option Strict On
Option Explicit On

' Propriétés des contrôles, modifiables dans le concepteur de Visual Basic 2010.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmConsultation
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTitre = New System.Windows.Forms.Label()
        Me.lblCode = New System.Windows.Forms.Label()
        Me.txtCode = New System.Windows.Forms.TextBox()
        Me.btnChercher = New System.Windows.Forms.Button()
        Me.lblCodeMed = New System.Windows.Forms.Label()
        Me.txtCodeMed = New System.Windows.Forms.TextBox()
        Me.lblNom = New System.Windows.Forms.Label()
        Me.txtNom = New System.Windows.Forms.TextBox()
        Me.lblClasse = New System.Windows.Forms.Label()
        Me.txtClasse = New System.Windows.Forms.TextBox()
        Me.lblForme = New System.Windows.Forms.Label()
        Me.txtForme = New System.Windows.Forms.TextBox()
        Me.lblDci = New System.Windows.Forms.Label()
        Me.txtDci = New System.Windows.Forms.TextBox()
        Me.lblLabo = New System.Windows.Forms.Label()
        Me.txtLabo = New System.Windows.Forms.TextBox()
        Me.lblPrix = New System.Windows.Forms.Label()
        Me.txtPrix = New System.Windows.Forms.TextBox()
        Me.lblQuantite = New System.Windows.Forms.Label()
        Me.txtQuantite = New System.Windows.Forms.TextBox()
        Me.lblDispo = New System.Windows.Forms.Label()
        Me.txtDispo = New System.Windows.Forms.TextBox()
        Me.lblExpiration = New System.Windows.Forms.Label()
        Me.txtExpiration = New System.Windows.Forms.TextBox()
        Me.btnRetour = New System.Windows.Forms.Button()
        Me.lblEtat = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        Me.lblTitre.Name = "lblTitre"
        Me.lblTitre.Location = New System.Drawing.Point(24, 20)
        Me.lblTitre.Size = New System.Drawing.Size(772, 38)
        Me.lblTitre.TabIndex = 0
        Me.lblTitre.Text = "Consulter un médicament"
        Me.lblTitre.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.Controls.Add(Me.lblTitre)
        Me.lblCode.Name = "lblCode"
        Me.lblCode.Location = New System.Drawing.Point(24, 84)
        Me.lblCode.Size = New System.Drawing.Size(190, 25)
        Me.lblCode.TabIndex = 1
        Me.lblCode.Text = "Code du médicament"
        Me.Controls.Add(Me.lblCode)
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Location = New System.Drawing.Point(220, 80)
        Me.txtCode.Size = New System.Drawing.Size(320, 28)
        Me.txtCode.TabIndex = 2
        Me.txtCode.MaxLength = 30
        Me.Controls.Add(Me.txtCode)
        Me.btnChercher.Name = "btnChercher"
        Me.btnChercher.Location = New System.Drawing.Point(560, 78)
        Me.btnChercher.Size = New System.Drawing.Size(180, 34)
        Me.btnChercher.TabIndex = 3
        Me.btnChercher.Text = "Rechercher"
        Me.btnChercher.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnChercher.ForeColor = System.Drawing.Color.White
        Me.btnChercher.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnChercher)
        Me.lblCodeMed.Name = "lblCodeMed"
        Me.lblCodeMed.Location = New System.Drawing.Point(24, 138)
        Me.lblCodeMed.Size = New System.Drawing.Size(210, 28)
        Me.lblCodeMed.TabIndex = 4
        Me.lblCodeMed.Text = "Code"
        Me.Controls.Add(Me.lblCodeMed)
        Me.txtCodeMed.Name = "txtCodeMed"
        Me.txtCodeMed.Location = New System.Drawing.Point(246, 134)
        Me.txtCodeMed.Size = New System.Drawing.Size(530, 28)
        Me.txtCodeMed.TabIndex = 5
        Me.txtCodeMed.ReadOnly = True
        Me.txtCodeMed.TabStop = False
        Me.Controls.Add(Me.txtCodeMed)
        Me.lblNom.Name = "lblNom"
        Me.lblNom.Location = New System.Drawing.Point(24, 181)
        Me.lblNom.Size = New System.Drawing.Size(210, 28)
        Me.lblNom.TabIndex = 6
        Me.lblNom.Text = "Nom"
        Me.Controls.Add(Me.lblNom)
        Me.txtNom.Name = "txtNom"
        Me.txtNom.Location = New System.Drawing.Point(246, 177)
        Me.txtNom.Size = New System.Drawing.Size(530, 28)
        Me.txtNom.TabIndex = 7
        Me.txtNom.ReadOnly = True
        Me.txtNom.TabStop = False
        Me.Controls.Add(Me.txtNom)
        Me.lblClasse.Name = "lblClasse"
        Me.lblClasse.Location = New System.Drawing.Point(24, 224)
        Me.lblClasse.Size = New System.Drawing.Size(210, 28)
        Me.lblClasse.TabIndex = 8
        Me.lblClasse.Text = "Classe thérapeutique"
        Me.Controls.Add(Me.lblClasse)
        Me.txtClasse.Name = "txtClasse"
        Me.txtClasse.Location = New System.Drawing.Point(246, 220)
        Me.txtClasse.Size = New System.Drawing.Size(530, 28)
        Me.txtClasse.TabIndex = 9
        Me.txtClasse.ReadOnly = True
        Me.txtClasse.TabStop = False
        Me.Controls.Add(Me.txtClasse)
        Me.lblForme.Name = "lblForme"
        Me.lblForme.Location = New System.Drawing.Point(24, 267)
        Me.lblForme.Size = New System.Drawing.Size(210, 28)
        Me.lblForme.TabIndex = 10
        Me.lblForme.Text = "Forme"
        Me.Controls.Add(Me.lblForme)
        Me.txtForme.Name = "txtForme"
        Me.txtForme.Location = New System.Drawing.Point(246, 263)
        Me.txtForme.Size = New System.Drawing.Size(530, 28)
        Me.txtForme.TabIndex = 11
        Me.txtForme.ReadOnly = True
        Me.txtForme.TabStop = False
        Me.Controls.Add(Me.txtForme)
        Me.lblDci.Name = "lblDci"
        Me.lblDci.Location = New System.Drawing.Point(24, 310)
        Me.lblDci.Size = New System.Drawing.Size(210, 28)
        Me.lblDci.TabIndex = 12
        Me.lblDci.Text = "DCI"
        Me.Controls.Add(Me.lblDci)
        Me.txtDci.Name = "txtDci"
        Me.txtDci.Location = New System.Drawing.Point(246, 306)
        Me.txtDci.Size = New System.Drawing.Size(530, 28)
        Me.txtDci.TabIndex = 13
        Me.txtDci.ReadOnly = True
        Me.txtDci.TabStop = False
        Me.Controls.Add(Me.txtDci)
        Me.lblLabo.Name = "lblLabo"
        Me.lblLabo.Location = New System.Drawing.Point(24, 353)
        Me.lblLabo.Size = New System.Drawing.Size(210, 28)
        Me.lblLabo.TabIndex = 14
        Me.lblLabo.Text = "Laboratoire"
        Me.Controls.Add(Me.lblLabo)
        Me.txtLabo.Name = "txtLabo"
        Me.txtLabo.Location = New System.Drawing.Point(246, 349)
        Me.txtLabo.Size = New System.Drawing.Size(530, 28)
        Me.txtLabo.TabIndex = 15
        Me.txtLabo.ReadOnly = True
        Me.txtLabo.TabStop = False
        Me.Controls.Add(Me.txtLabo)
        Me.lblPrix.Name = "lblPrix"
        Me.lblPrix.Location = New System.Drawing.Point(24, 396)
        Me.lblPrix.Size = New System.Drawing.Size(210, 28)
        Me.lblPrix.TabIndex = 16
        Me.lblPrix.Text = "Prix"
        Me.Controls.Add(Me.lblPrix)
        Me.txtPrix.Name = "txtPrix"
        Me.txtPrix.Location = New System.Drawing.Point(246, 392)
        Me.txtPrix.Size = New System.Drawing.Size(530, 28)
        Me.txtPrix.TabIndex = 17
        Me.txtPrix.ReadOnly = True
        Me.txtPrix.TabStop = False
        Me.Controls.Add(Me.txtPrix)
        Me.lblQuantite.Name = "lblQuantite"
        Me.lblQuantite.Location = New System.Drawing.Point(24, 439)
        Me.lblQuantite.Size = New System.Drawing.Size(210, 28)
        Me.lblQuantite.TabIndex = 18
        Me.lblQuantite.Text = "Quantité en stock"
        Me.Controls.Add(Me.lblQuantite)
        Me.txtQuantite.Name = "txtQuantite"
        Me.txtQuantite.Location = New System.Drawing.Point(246, 435)
        Me.txtQuantite.Size = New System.Drawing.Size(530, 28)
        Me.txtQuantite.TabIndex = 19
        Me.txtQuantite.ReadOnly = True
        Me.txtQuantite.TabStop = False
        Me.Controls.Add(Me.txtQuantite)
        Me.lblDispo.Name = "lblDispo"
        Me.lblDispo.Location = New System.Drawing.Point(24, 482)
        Me.lblDispo.Size = New System.Drawing.Size(210, 28)
        Me.lblDispo.TabIndex = 20
        Me.lblDispo.Text = "Disponibilité"
        Me.Controls.Add(Me.lblDispo)
        Me.txtDispo.Name = "txtDispo"
        Me.txtDispo.Location = New System.Drawing.Point(246, 478)
        Me.txtDispo.Size = New System.Drawing.Size(530, 28)
        Me.txtDispo.TabIndex = 21
        Me.txtDispo.ReadOnly = True
        Me.txtDispo.TabStop = False
        Me.Controls.Add(Me.txtDispo)
        Me.lblExpiration.Name = "lblExpiration"
        Me.lblExpiration.Location = New System.Drawing.Point(24, 525)
        Me.lblExpiration.Size = New System.Drawing.Size(210, 28)
        Me.lblExpiration.TabIndex = 22
        Me.lblExpiration.Text = "Date d’expiration"
        Me.Controls.Add(Me.lblExpiration)
        Me.txtExpiration.Name = "txtExpiration"
        Me.txtExpiration.Location = New System.Drawing.Point(246, 521)
        Me.txtExpiration.Size = New System.Drawing.Size(530, 28)
        Me.txtExpiration.TabIndex = 23
        Me.txtExpiration.ReadOnly = True
        Me.txtExpiration.TabStop = False
        Me.Controls.Add(Me.txtExpiration)
        Me.btnRetour.Name = "btnRetour"
        Me.btnRetour.Location = New System.Drawing.Point(638, 588)
        Me.btnRetour.Size = New System.Drawing.Size(158, 36)
        Me.btnRetour.TabIndex = 24
        Me.btnRetour.Text = "Retour à l’accueil"
        Me.btnRetour.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnRetour.ForeColor = System.Drawing.Color.White
        Me.btnRetour.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnRetour)
        Me.lblEtat.Name = "lblEtat"
        Me.lblEtat.Location = New System.Drawing.Point(24, 588)
        Me.lblEtat.Size = New System.Drawing.Size(594, 42)
        Me.lblEtat.TabIndex = 25
        Me.lblEtat.ForeColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.Controls.Add(Me.lblEtat)
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.ClientSize = New System.Drawing.Size(820, 650)
        Me.BackColor = System.Drawing.Color.FromArgb(245, 248, 247)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.AutoScroll = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pharmacie — Consulter un médicament"
        Me.Name = "FrmConsultation"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblTitre As System.Windows.Forms.Label
    Friend WithEvents lblCode As System.Windows.Forms.Label
    Friend WithEvents txtCode As System.Windows.Forms.TextBox
    Friend WithEvents btnChercher As System.Windows.Forms.Button
    Friend WithEvents lblCodeMed As System.Windows.Forms.Label
    Friend WithEvents txtCodeMed As System.Windows.Forms.TextBox
    Friend WithEvents lblNom As System.Windows.Forms.Label
    Friend WithEvents txtNom As System.Windows.Forms.TextBox
    Friend WithEvents lblClasse As System.Windows.Forms.Label
    Friend WithEvents txtClasse As System.Windows.Forms.TextBox
    Friend WithEvents lblForme As System.Windows.Forms.Label
    Friend WithEvents txtForme As System.Windows.Forms.TextBox
    Friend WithEvents lblDci As System.Windows.Forms.Label
    Friend WithEvents txtDci As System.Windows.Forms.TextBox
    Friend WithEvents lblLabo As System.Windows.Forms.Label
    Friend WithEvents txtLabo As System.Windows.Forms.TextBox
    Friend WithEvents lblPrix As System.Windows.Forms.Label
    Friend WithEvents txtPrix As System.Windows.Forms.TextBox
    Friend WithEvents lblQuantite As System.Windows.Forms.Label
    Friend WithEvents txtQuantite As System.Windows.Forms.TextBox
    Friend WithEvents lblDispo As System.Windows.Forms.Label
    Friend WithEvents txtDispo As System.Windows.Forms.TextBox
    Friend WithEvents lblExpiration As System.Windows.Forms.Label
    Friend WithEvents txtExpiration As System.Windows.Forms.TextBox
    Friend WithEvents btnRetour As System.Windows.Forms.Button
    Friend WithEvents lblEtat As System.Windows.Forms.Label
End Class
