Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class RegistrationForm
    Inherits Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.header = New Panel()
        Me.brand = New Label()
        Me.startButton = New Button()
        Me.endButton = New Button()
        Me.title = New Label()
        Me.caption = New Label()
        Me.newButton = New Button()
        Me.nameLabel = New Label()
        Me.firstName = New TextBox()
        Me.saveButton = New Button()
        Me.status = New Label()
        Me.guide = New GuideView()
        Me.header.SuspendLayout()
        Me.SuspendLayout()
        '
        'header
        '
        Me.header.BackColor = Color.FromArgb(23, 45, 68)
        Me.header.Controls.Add(Me.brand)
        Me.header.Controls.Add(Me.startButton)
        Me.header.Controls.Add(Me.endButton)
        Me.header.Dock = DockStyle.Top
        Me.header.Name = "header"
        Me.header.Size = New Size(844, 76)
        Me.header.TabIndex = 0
        '
        'brand
        '
        Me.brand.Dock = DockStyle.Left
        Me.brand.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        Me.brand.ForeColor = Color.White
        Me.brand.Name = "brand"
        Me.brand.Padding = New Padding(28, 0, 0, 0)
        Me.brand.Size = New Size(260, 76)
        Me.brand.Text = "Labsoft Helper"
        Me.brand.TextAlign = ContentAlignment.MiddleLeft
        '
        'startButton
        '
        Me.startButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.startButton.BackColor = Color.FromArgb(107, 231, 207)
        Me.startButton.CausesValidation = False
        Me.startButton.FlatAppearance.BorderSize = 0
        Me.startButton.FlatStyle = FlatStyle.Flat
        Me.startButton.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        Me.startButton.Location = New Point(530, 18)
        Me.startButton.Name = "startButton"
        Me.startButton.Size = New Size(140, 40)
        Me.startButton.TabIndex = 0
        Me.startButton.Text = "Start tutorial"
        Me.startButton.UseVisualStyleBackColor = False
        '
        'endButton
        '
        Me.endButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.endButton.BackColor = Color.White
        Me.endButton.CausesValidation = False
        Me.endButton.Enabled = False
        Me.endButton.FlatAppearance.BorderSize = 0
        Me.endButton.FlatStyle = FlatStyle.Flat
        Me.endButton.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        Me.endButton.Location = New Point(682, 18)
        Me.endButton.Name = "endButton"
        Me.endButton.Size = New Size(130, 40)
        Me.endButton.TabIndex = 1
        Me.endButton.Text = "End tutorial"
        Me.endButton.UseVisualStyleBackColor = False
        '
        'title
        '
        Me.title.AutoSize = True
        Me.title.Font = New Font("Segoe UI", 17.0F, FontStyle.Bold)
        Me.title.Location = New Point(28, 98)
        Me.title.Name = "title"
        Me.title.Text = "Patient registration"
        '
        'caption
        '
        Me.caption.AutoSize = True
        Me.caption.ForeColor = Color.FromArgb(72, 93, 115)
        Me.caption.Location = New Point(30, 136)
        Me.caption.Name = "caption"
        Me.caption.Text = "Training demo — no records are stored."
        '
        'newButton
        '
        Me.newButton.BackColor = Color.White
        Me.newButton.FlatAppearance.BorderColor = Color.FromArgb(0, 107, 102)
        Me.newButton.FlatStyle = FlatStyle.Flat
        Me.newButton.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        Me.newButton.ForeColor = Color.FromArgb(0, 107, 102)
        Me.newButton.Location = New Point(32, 188)
        Me.newButton.Name = "newButton"
        Me.newButton.Size = New Size(343, 42)
        Me.newButton.TabIndex = 2
        Me.newButton.Text = "New Patient"
        Me.newButton.UseVisualStyleBackColor = False
        '
        'nameLabel
        '
        Me.nameLabel.Anchor = AnchorStyles.Left
        Me.nameLabel.AutoSize = True
        Me.nameLabel.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        Me.nameLabel.Location = New Point(30, 263)
        Me.nameLabel.Name = "nameLabel"
        Me.nameLabel.Text = "First name"
        '
        'firstName
        '
        Me.firstName.AccessibleName = "First name"
        Me.firstName.Anchor = AnchorStyles.Left
        Me.firstName.Enabled = False
        Me.firstName.Font = New Font("Segoe UI", 13.0F)
        Me.firstName.Location = New Point(32, 288)
        Me.firstName.Name = "firstName"
        Me.firstName.Size = New Size(343, 31)
        Me.firstName.TabIndex = 3
        '
        'saveButton
        '
        Me.saveButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Me.saveButton.BackColor = Color.FromArgb(230, 236, 241)
        Me.saveButton.Enabled = False
        Me.saveButton.FlatAppearance.BorderSize = 0
        Me.saveButton.FlatStyle = FlatStyle.Flat
        Me.saveButton.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        Me.saveButton.ForeColor = Color.White
        Me.saveButton.Location = New Point(32, 360)
        Me.saveButton.Name = "saveButton"
        Me.saveButton.Size = New Size(343, 42)
        Me.saveButton.TabIndex = 4
        Me.saveButton.Text = "Save"
        Me.saveButton.UseVisualStyleBackColor = False
        '
        'status
        '
        Me.status.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Me.status.BackColor = Color.FromArgb(235, 245, 247)
        Me.status.Location = New Point(32, 428)
        Me.status.Name = "status"
        Me.status.Padding = New Padding(14, 0, 14, 0)
        Me.status.Size = New Size(780, 48)
        Me.status.Text = "Select Start tutorial for guidance, or New Patient to practice on your own."
        Me.status.TextAlign = ContentAlignment.MiddleLeft
        '
        'guide
        '
        Me.guide.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        Me.guide.Location = New Point(375, 156)
        Me.guide.Name = "guide"
        Me.guide.Size = New Size(437, 272)
        Me.guide.TabStop = False
        Me.guide.Visible = False
        '
        'RegistrationForm
        '
        Me.BackColor = Color.White
        Me.ClientSize = New Size(844, 500)
        Me.Controls.Add(Me.header)
        Me.Controls.Add(Me.title)
        Me.Controls.Add(Me.caption)
        Me.Controls.Add(Me.newButton)
        Me.Controls.Add(Me.nameLabel)
        Me.Controls.Add(Me.firstName)
        Me.Controls.Add(Me.saveButton)
        Me.Controls.Add(Me.status)
        Me.Controls.Add(Me.guide)
        Me.DoubleBuffered = True
        Me.Font = New Font("Segoe UI", 10.5F)
        Me.ForeColor = Color.FromArgb(23, 45, 68)
        Me.Name = "RegistrationForm"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "Labsoft Helper — Training demo"
        Me.header.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents header As Panel
    Friend WithEvents brand As Label
    Friend WithEvents startButton As Button
    Friend WithEvents endButton As Button
    Friend WithEvents title As Label
    Friend WithEvents caption As Label
    Friend WithEvents newButton As Button
    Friend WithEvents nameLabel As Label
    Friend WithEvents firstName As TextBox
    Friend WithEvents saveButton As Button
    Friend WithEvents status As Label
    Friend WithEvents guide As GuideView
End Class
