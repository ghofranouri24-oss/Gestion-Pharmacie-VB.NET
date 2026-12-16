Option Strict On
Option Explicit On

' Propriétés des contrôles, modifiables dans le concepteur de Visual Basic 2010.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmFacturation
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTitre = New System.Windows.Forms.Label()
        Me.lblMed = New System.Windows.Forms.Label()
        Me.cboMedicament = New System.Windows.Forms.ComboBox()
        Me.lblQte = New System.Windows.Forms.Label()
        Me.numQuantite = New System.Windows.Forms.NumericUpDown()
        Me.btnAjouter = New System.Windows.Forms.Button()
        Me.lblStock = New System.Windows.Forms.Label()
        Me.grdPanier = New System.Windows.Forms.DataGridView()
        Me.lblTicket = New System.Windows.Forms.Label()
        Me.txtTicket = New System.Windows.Forms.TextBox()
        Me.btnRetirer = New System.Windows.Forms.Button()
        Me.btnVider = New System.Windows.Forms.Button()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.btnValider = New System.Windows.Forms.Button()
        Me.btnRetour = New System.Windows.Forms.Button()
        Me.lblEtat = New System.Windows.Forms.Label()
        CType(Me.numQuantite, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdPanier, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        Me.lblTitre.Name = "lblTitre"
        Me.lblTitre.Location = New System.Drawing.Point(24, 20)
        Me.lblTitre.Size = New System.Drawing.Size(972, 38)
        Me.lblTitre.TabIndex = 0
        Me.lblTitre.Text = "Facturation"
        Me.lblTitre.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.Controls.Add(Me.lblTitre)
        Me.lblMed.Name = "lblMed"
        Me.lblMed.Location = New System.Drawing.Point(24, 80)
        Me.lblMed.Size = New System.Drawing.Size(530, 24)
        Me.lblMed.TabIndex = 1
        Me.lblMed.Text = "Médicament"
        Me.Controls.Add(Me.lblMed)
        Me.cboMedicament.Name = "cboMedicament"
        Me.cboMedicament.Location = New System.Drawing.Point(24, 108)
        Me.cboMedicament.Size = New System.Drawing.Size(530, 30)
        Me.cboMedicament.TabIndex = 2
        Me.cboMedicament.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Controls.Add(Me.cboMedicament)
        Me.lblQte.Name = "lblQte"
        Me.lblQte.Location = New System.Drawing.Point(578, 80)
        Me.lblQte.Size = New System.Drawing.Size(150, 24)
        Me.lblQte.TabIndex = 3
        Me.lblQte.Text = "Quantité demandée"
        Me.Controls.Add(Me.lblQte)
        Me.numQuantite.Name = "numQuantite"
        Me.numQuantite.Location = New System.Drawing.Point(578, 108)
        Me.numQuantite.Size = New System.Drawing.Size(150, 30)
        Me.numQuantite.TabIndex = 4
        Me.numQuantite.Maximum = New Decimal(1000000)
        Me.numQuantite.Minimum = New Decimal(1)
        Me.numQuantite.Value = New Decimal(1)
        Me.Controls.Add(Me.numQuantite)
        Me.btnAjouter.Name = "btnAjouter"
        Me.btnAjouter.Location = New System.Drawing.Point(752, 106)
        Me.btnAjouter.Size = New System.Drawing.Size(244, 36)
        Me.btnAjouter.TabIndex = 5
        Me.btnAjouter.Text = "Ajouter au panier"
        Me.btnAjouter.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnAjouter.ForeColor = System.Drawing.Color.White
        Me.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnAjouter)
        Me.lblStock.Name = "lblStock"
        Me.lblStock.Location = New System.Drawing.Point(24, 154)
        Me.lblStock.Size = New System.Drawing.Size(972, 40)
        Me.lblStock.TabIndex = 6
        Me.Controls.Add(Me.lblStock)
        Me.grdPanier.Name = "grdPanier"
        Me.grdPanier.Location = New System.Drawing.Point(24, 214)
        Me.grdPanier.Size = New System.Drawing.Size(620, 262)
        Me.grdPanier.TabIndex = 7
        Me.grdPanier.AllowUserToAddRows = False
        Me.grdPanier.AllowUserToDeleteRows = False
        Me.grdPanier.ReadOnly = True
        Me.grdPanier.MultiSelect = False
        Me.grdPanier.RowHeadersVisible = False
        Me.grdPanier.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.grdPanier.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.grdPanier.BackgroundColor = System.Drawing.Color.White
        Me.grdPanier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Controls.Add(Me.grdPanier)
        Me.lblTicket.Name = "lblTicket"
        Me.lblTicket.Location = New System.Drawing.Point(670, 196)
        Me.lblTicket.Size = New System.Drawing.Size(326, 24)
        Me.lblTicket.TabIndex = 8
        Me.lblTicket.Text = "Dernier ticket validé"
        Me.Controls.Add(Me.lblTicket)
        Me.txtTicket.Name = "txtTicket"
        Me.txtTicket.Location = New System.Drawing.Point(670, 230)
        Me.txtTicket.Size = New System.Drawing.Size(326, 408)
        Me.txtTicket.TabIndex = 9
        Me.txtTicket.Multiline = True
        Me.txtTicket.ReadOnly = True
        Me.txtTicket.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtTicket.WordWrap = False
        Me.txtTicket.Font = New System.Drawing.Font("Consolas", 9.0!)
        Me.Controls.Add(Me.txtTicket)
        Me.btnRetirer.Name = "btnRetirer"
        Me.btnRetirer.Location = New System.Drawing.Point(24, 492)
        Me.btnRetirer.Size = New System.Drawing.Size(196, 36)
        Me.btnRetirer.TabIndex = 10
        Me.btnRetirer.Text = "Retirer la sélection"
        Me.btnRetirer.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnRetirer.ForeColor = System.Drawing.Color.White
        Me.btnRetirer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnRetirer)
        Me.btnVider.Name = "btnVider"
        Me.btnVider.Location = New System.Drawing.Point(240, 492)
        Me.btnVider.Size = New System.Drawing.Size(196, 36)
        Me.btnVider.TabIndex = 11
        Me.btnVider.Text = "Annuler le panier"
        Me.btnVider.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnVider.ForeColor = System.Drawing.Color.White
        Me.btnVider.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnVider)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Location = New System.Drawing.Point(24, 552)
        Me.lblTotal.Size = New System.Drawing.Size(620, 36)
        Me.lblTotal.TabIndex = 12
        Me.lblTotal.Text = "Total : 0,000 DT"
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.Controls.Add(Me.lblTotal)
        Me.btnValider.Name = "btnValider"
        Me.btnValider.Location = New System.Drawing.Point(24, 602)
        Me.btnValider.Size = New System.Drawing.Size(620, 36)
        Me.btnValider.TabIndex = 13
        Me.btnValider.Text = "Valider la vente"
        Me.btnValider.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnValider.ForeColor = System.Drawing.Color.White
        Me.btnValider.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnValider)
        Me.btnRetour.Name = "btnRetour"
        Me.btnRetour.Location = New System.Drawing.Point(838, 658)
        Me.btnRetour.Size = New System.Drawing.Size(158, 36)
        Me.btnRetour.TabIndex = 14
        Me.btnRetour.Text = "Retour à l’accueil"
        Me.btnRetour.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnRetour.ForeColor = System.Drawing.Color.White
        Me.btnRetour.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnRetour)
        Me.lblEtat.Name = "lblEtat"
        Me.lblEtat.Location = New System.Drawing.Point(24, 658)
        Me.lblEtat.Size = New System.Drawing.Size(794, 42)
        Me.lblEtat.TabIndex = 15
        Me.lblEtat.ForeColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.Controls.Add(Me.lblEtat)
        CType(Me.numQuantite, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdPanier, System.ComponentModel.ISupportInitialize).EndInit()
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.ClientSize = New System.Drawing.Size(1020, 720)
        Me.BackColor = System.Drawing.Color.FromArgb(245, 248, 247)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.AutoScroll = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pharmacie — Facturation"
        Me.Name = "FrmFacturation"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblTitre As System.Windows.Forms.Label
    Friend WithEvents lblMed As System.Windows.Forms.Label
    Friend WithEvents cboMedicament As System.Windows.Forms.ComboBox
    Friend WithEvents lblQte As System.Windows.Forms.Label
    Friend WithEvents numQuantite As System.Windows.Forms.NumericUpDown
    Friend WithEvents btnAjouter As System.Windows.Forms.Button
    Friend WithEvents lblStock As System.Windows.Forms.Label
    Friend WithEvents grdPanier As System.Windows.Forms.DataGridView
    Friend WithEvents lblTicket As System.Windows.Forms.Label
    Friend WithEvents txtTicket As System.Windows.Forms.TextBox
    Friend WithEvents btnRetirer As System.Windows.Forms.Button
    Friend WithEvents btnVider As System.Windows.Forms.Button
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents btnValider As System.Windows.Forms.Button
    Friend WithEvents btnRetour As System.Windows.Forms.Button
    Friend WithEvents lblEtat As System.Windows.Forms.Label
End Class
