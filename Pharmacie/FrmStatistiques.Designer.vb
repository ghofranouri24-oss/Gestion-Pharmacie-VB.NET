Option Strict On
Option Explicit On

' Propriétés des contrôles, modifiables dans le concepteur de Visual Basic 2010.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmStatistiques
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTitre = New System.Windows.Forms.Label()
        Me.lblPeriode = New System.Windows.Forms.Label()
        Me.cboPeriode = New System.Windows.Forms.ComboBox()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.dtpReference = New System.Windows.Forms.DateTimePicker()
        Me.btnCalculer = New System.Windows.Forms.Button()
        Me.lblBornes = New System.Windows.Forms.Label()
        Me.lblVentes = New System.Windows.Forms.Label()
        Me.lblStock = New System.Windows.Forms.Label()
        Me.lblFactures = New System.Windows.Forms.Label()
        Me.grdVentes = New System.Windows.Forms.DataGridView()
        Me.lblTop = New System.Windows.Forms.Label()
        Me.grdTop = New System.Windows.Forms.DataGridView()
        Me.btnRetour = New System.Windows.Forms.Button()
        Me.lblEtat = New System.Windows.Forms.Label()
        CType(Me.grdVentes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdTop, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        Me.lblTitre.Name = "lblTitre"
        Me.lblTitre.Location = New System.Drawing.Point(24, 20)
        Me.lblTitre.Size = New System.Drawing.Size(972, 38)
        Me.lblTitre.TabIndex = 0
        Me.lblTitre.Text = "Statistiques"
        Me.lblTitre.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.Controls.Add(Me.lblTitre)
        Me.lblPeriode.Name = "lblPeriode"
        Me.lblPeriode.Location = New System.Drawing.Point(24, 80)
        Me.lblPeriode.Size = New System.Drawing.Size(200, 25)
        Me.lblPeriode.TabIndex = 1
        Me.lblPeriode.Text = "Période"
        Me.Controls.Add(Me.lblPeriode)
        Me.cboPeriode.Name = "cboPeriode"
        Me.cboPeriode.Location = New System.Drawing.Point(24, 110)
        Me.cboPeriode.Size = New System.Drawing.Size(200, 28)
        Me.cboPeriode.TabIndex = 2
        Me.cboPeriode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Controls.Add(Me.cboPeriode)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Location = New System.Drawing.Point(250, 80)
        Me.lblDate.Size = New System.Drawing.Size(220, 25)
        Me.lblDate.TabIndex = 3
        Me.lblDate.Text = "Date de référence"
        Me.Controls.Add(Me.lblDate)
        Me.dtpReference.Name = "dtpReference"
        Me.dtpReference.Location = New System.Drawing.Point(250, 110)
        Me.dtpReference.Size = New System.Drawing.Size(220, 28)
        Me.dtpReference.TabIndex = 4
        Me.dtpReference.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpReference.CustomFormat = "dd/MM/yyyy"
        Me.dtpReference.MinDate = New Date(1900, 1, 1)
        Me.dtpReference.MaxDate = New Date(9998, 12, 31)
        Me.Controls.Add(Me.dtpReference)
        Me.btnCalculer.Name = "btnCalculer"
        Me.btnCalculer.Location = New System.Drawing.Point(496, 108)
        Me.btnCalculer.Size = New System.Drawing.Size(210, 34)
        Me.btnCalculer.TabIndex = 5
        Me.btnCalculer.Text = "Afficher les statistiques"
        Me.btnCalculer.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnCalculer.ForeColor = System.Drawing.Color.White
        Me.btnCalculer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnCalculer)
        Me.lblBornes.Name = "lblBornes"
        Me.lblBornes.Location = New System.Drawing.Point(24, 158)
        Me.lblBornes.Size = New System.Drawing.Size(972, 26)
        Me.lblBornes.TabIndex = 6
        Me.Controls.Add(Me.lblBornes)
        Me.lblVentes.Name = "lblVentes"
        Me.lblVentes.Location = New System.Drawing.Point(24, 202)
        Me.lblVentes.Size = New System.Drawing.Size(972, 30)
        Me.lblVentes.TabIndex = 7
        Me.lblVentes.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.Controls.Add(Me.lblVentes)
        Me.lblStock.Name = "lblStock"
        Me.lblStock.Location = New System.Drawing.Point(24, 248)
        Me.lblStock.Size = New System.Drawing.Size(972, 44)
        Me.lblStock.TabIndex = 8
        Me.Controls.Add(Me.lblStock)
        Me.lblFactures.Name = "lblFactures"
        Me.lblFactures.Location = New System.Drawing.Point(24, 318)
        Me.lblFactures.Size = New System.Drawing.Size(440, 26)
        Me.lblFactures.TabIndex = 9
        Me.lblFactures.Text = "Factures de la période"
        Me.Controls.Add(Me.lblFactures)
        Me.grdVentes.Name = "grdVentes"
        Me.grdVentes.Location = New System.Drawing.Point(24, 356)
        Me.grdVentes.Size = New System.Drawing.Size(440, 282)
        Me.grdVentes.TabIndex = 10
        Me.grdVentes.AllowUserToAddRows = False
        Me.grdVentes.AllowUserToDeleteRows = False
        Me.grdVentes.ReadOnly = True
        Me.grdVentes.MultiSelect = False
        Me.grdVentes.RowHeadersVisible = False
        Me.grdVentes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.grdVentes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.grdVentes.BackgroundColor = System.Drawing.Color.White
        Me.grdVentes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Controls.Add(Me.grdVentes)
        Me.lblTop.Name = "lblTop"
        Me.lblTop.Location = New System.Drawing.Point(488, 318)
        Me.lblTop.Size = New System.Drawing.Size(508, 26)
        Me.lblTop.TabIndex = 11
        Me.lblTop.Text = "Médicaments les plus achetés (quantités vendues)"
        Me.Controls.Add(Me.lblTop)
        Me.grdTop.Name = "grdTop"
        Me.grdTop.Location = New System.Drawing.Point(488, 356)
        Me.grdTop.Size = New System.Drawing.Size(508, 282)
        Me.grdTop.TabIndex = 12
        Me.grdTop.AllowUserToAddRows = False
        Me.grdTop.AllowUserToDeleteRows = False
        Me.grdTop.ReadOnly = True
        Me.grdTop.MultiSelect = False
        Me.grdTop.RowHeadersVisible = False
        Me.grdTop.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.grdTop.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.grdTop.BackgroundColor = System.Drawing.Color.White
        Me.grdTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Controls.Add(Me.grdTop)
        Me.btnRetour.Name = "btnRetour"
        Me.btnRetour.Location = New System.Drawing.Point(838, 658)
        Me.btnRetour.Size = New System.Drawing.Size(158, 36)
        Me.btnRetour.TabIndex = 13
        Me.btnRetour.Text = "Retour à l’accueil"
        Me.btnRetour.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnRetour.ForeColor = System.Drawing.Color.White
        Me.btnRetour.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnRetour)
        Me.lblEtat.Name = "lblEtat"
        Me.lblEtat.Location = New System.Drawing.Point(24, 658)
        Me.lblEtat.Size = New System.Drawing.Size(794, 42)
        Me.lblEtat.TabIndex = 14
        Me.lblEtat.ForeColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.Controls.Add(Me.lblEtat)
        CType(Me.grdVentes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdTop, System.ComponentModel.ISupportInitialize).EndInit()
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.ClientSize = New System.Drawing.Size(1020, 720)
        Me.BackColor = System.Drawing.Color.FromArgb(245, 248, 247)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.AutoScroll = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pharmacie — Statistiques"
        Me.Name = "FrmStatistiques"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblTitre As System.Windows.Forms.Label
    Friend WithEvents lblPeriode As System.Windows.Forms.Label
    Friend WithEvents cboPeriode As System.Windows.Forms.ComboBox
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents dtpReference As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnCalculer As System.Windows.Forms.Button
    Friend WithEvents lblBornes As System.Windows.Forms.Label
    Friend WithEvents lblVentes As System.Windows.Forms.Label
    Friend WithEvents lblStock As System.Windows.Forms.Label
    Friend WithEvents lblFactures As System.Windows.Forms.Label
    Friend WithEvents grdVentes As System.Windows.Forms.DataGridView
    Friend WithEvents lblTop As System.Windows.Forms.Label
    Friend WithEvents grdTop As System.Windows.Forms.DataGridView
    Friend WithEvents btnRetour As System.Windows.Forms.Button
    Friend WithEvents lblEtat As System.Windows.Forms.Label
End Class
