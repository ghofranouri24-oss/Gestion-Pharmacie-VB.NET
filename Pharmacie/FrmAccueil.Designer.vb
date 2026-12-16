Option Strict On
Option Explicit On

' Propriétés des contrôles, modifiables dans le concepteur de Visual Basic 2010.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAccueil
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTitre = New System.Windows.Forms.Label()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.lblResume = New System.Windows.Forms.Label()
        Me.btnConsulter = New System.Windows.Forms.Button()
        Me.btnGestion = New System.Windows.Forms.Button()
        Me.btnRecherche = New System.Windows.Forms.Button()
        Me.btnFacturation = New System.Windows.Forms.Button()
        Me.btnStatistiques = New System.Windows.Forms.Button()
        Me.btnQuitter = New System.Windows.Forms.Button()
        Me.lblDossier = New System.Windows.Forms.Label()
        Me.btnRetour = New System.Windows.Forms.Button()
        Me.lblEtat = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        Me.lblTitre.Name = "lblTitre"
        Me.lblTitre.Location = New System.Drawing.Point(24, 20)
        Me.lblTitre.Size = New System.Drawing.Size(752, 38)
        Me.lblTitre.TabIndex = 0
        Me.lblTitre.Text = "Gestion d’une pharmacie"
        Me.lblTitre.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.Controls.Add(Me.lblTitre)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Location = New System.Drawing.Point(28, 76)
        Me.lblDate.Size = New System.Drawing.Size(730, 30)
        Me.lblDate.TabIndex = 1
        Me.Controls.Add(Me.lblDate)
        Me.lblResume.Name = "lblResume"
        Me.lblResume.Location = New System.Drawing.Point(28, 118)
        Me.lblResume.Size = New System.Drawing.Size(730, 48)
        Me.lblResume.TabIndex = 2
        Me.Controls.Add(Me.lblResume)
        Me.btnConsulter.Name = "btnConsulter"
        Me.btnConsulter.Location = New System.Drawing.Point(28, 188)
        Me.btnConsulter.Size = New System.Drawing.Size(355, 68)
        Me.btnConsulter.TabIndex = 3
        Me.btnConsulter.Text = "Consulter un médicament"
        Me.btnConsulter.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnConsulter.ForeColor = System.Drawing.Color.White
        Me.btnConsulter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnConsulter)
        Me.btnGestion.Name = "btnGestion"
        Me.btnGestion.Location = New System.Drawing.Point(411, 188)
        Me.btnGestion.Size = New System.Drawing.Size(355, 68)
        Me.btnGestion.TabIndex = 4
        Me.btnGestion.Text = "Ajouter / Modifier / Supprimer"
        Me.btnGestion.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnGestion.ForeColor = System.Drawing.Color.White
        Me.btnGestion.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnGestion)
        Me.btnRecherche.Name = "btnRecherche"
        Me.btnRecherche.Location = New System.Drawing.Point(28, 284)
        Me.btnRecherche.Size = New System.Drawing.Size(355, 68)
        Me.btnRecherche.TabIndex = 5
        Me.btnRecherche.Text = "Recherche avancée"
        Me.btnRecherche.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnRecherche.ForeColor = System.Drawing.Color.White
        Me.btnRecherche.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnRecherche)
        Me.btnFacturation.Name = "btnFacturation"
        Me.btnFacturation.Location = New System.Drawing.Point(411, 284)
        Me.btnFacturation.Size = New System.Drawing.Size(355, 68)
        Me.btnFacturation.TabIndex = 6
        Me.btnFacturation.Text = "Facturation"
        Me.btnFacturation.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnFacturation.ForeColor = System.Drawing.Color.White
        Me.btnFacturation.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnFacturation)
        Me.btnStatistiques.Name = "btnStatistiques"
        Me.btnStatistiques.Location = New System.Drawing.Point(28, 380)
        Me.btnStatistiques.Size = New System.Drawing.Size(355, 68)
        Me.btnStatistiques.TabIndex = 7
        Me.btnStatistiques.Text = "Statistiques"
        Me.btnStatistiques.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnStatistiques.ForeColor = System.Drawing.Color.White
        Me.btnStatistiques.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnStatistiques)
        Me.btnQuitter.Name = "btnQuitter"
        Me.btnQuitter.Location = New System.Drawing.Point(411, 380)
        Me.btnQuitter.Size = New System.Drawing.Size(355, 68)
        Me.btnQuitter.TabIndex = 8
        Me.btnQuitter.Text = "Quitter"
        Me.btnQuitter.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnQuitter.ForeColor = System.Drawing.Color.White
        Me.btnQuitter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnQuitter)
        Me.lblDossier.Name = "lblDossier"
        Me.lblDossier.Location = New System.Drawing.Point(28, 478)
        Me.lblDossier.Size = New System.Drawing.Size(738, 62)
        Me.lblDossier.TabIndex = 9
        Me.Controls.Add(Me.lblDossier)
        Me.btnRetour.Name = "btnRetour"
        Me.btnRetour.Location = New System.Drawing.Point(618, 568)
        Me.btnRetour.Size = New System.Drawing.Size(158, 36)
        Me.btnRetour.TabIndex = 10
        Me.btnRetour.Text = "Retour à l’accueil"
        Me.btnRetour.BackColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.btnRetour.ForeColor = System.Drawing.Color.White
        Me.btnRetour.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Controls.Add(Me.btnRetour)
        Me.lblEtat.Name = "lblEtat"
        Me.lblEtat.Location = New System.Drawing.Point(24, 568)
        Me.lblEtat.Size = New System.Drawing.Size(574, 42)
        Me.lblEtat.TabIndex = 11
        Me.lblEtat.ForeColor = System.Drawing.Color.FromArgb(22, 104, 89)
        Me.Controls.Add(Me.lblEtat)
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.ClientSize = New System.Drawing.Size(800, 630)
        Me.BackColor = System.Drawing.Color.FromArgb(245, 248, 247)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.AutoScroll = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pharmacie — Gestion d’une pharmacie"
        Me.Name = "FrmAccueil"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblTitre As System.Windows.Forms.Label
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents lblResume As System.Windows.Forms.Label
    Friend WithEvents btnConsulter As System.Windows.Forms.Button
    Friend WithEvents btnGestion As System.Windows.Forms.Button
    Friend WithEvents btnRecherche As System.Windows.Forms.Button
    Friend WithEvents btnFacturation As System.Windows.Forms.Button
    Friend WithEvents btnStatistiques As System.Windows.Forms.Button
    Friend WithEvents btnQuitter As System.Windows.Forms.Button
    Friend WithEvents lblDossier As System.Windows.Forms.Label
    Friend WithEvents btnRetour As System.Windows.Forms.Button
    Friend WithEvents lblEtat As System.Windows.Forms.Label
End Class
