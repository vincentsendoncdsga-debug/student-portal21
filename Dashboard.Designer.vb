<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlSidebar = New Panel()
        btnDashboard = New Button()
        btnLogout = New Button()
        Label1 = New Label()
        btnReports = New Button()
        btnGrades = New Button()
        btnPersonal = New Button()
        btnSubjects = New Button()
        pnlMain = New Panel()
        Label2 = New Label()
        pnlSidebar.SuspendLayout()
        pnlMain.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.MediumPurple
        pnlSidebar.Controls.Add(btnDashboard)
        pnlSidebar.Controls.Add(btnLogout)
        pnlSidebar.Controls.Add(Label1)
        pnlSidebar.Controls.Add(btnReports)
        pnlSidebar.Controls.Add(btnGrades)
        pnlSidebar.Controls.Add(btnPersonal)
        pnlSidebar.Controls.Add(btnSubjects)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Location = New Point(0, 0)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(269, 450)
        pnlSidebar.TabIndex = 0
        ' 
        ' btnDashboard
        ' 
        btnDashboard.FlatAppearance.BorderSize = 0
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Microsoft YaHei UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDashboard.ForeColor = Color.White
        btnDashboard.Location = New Point(12, 71)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(130, 29)
        btnDashboard.TabIndex = 0
        btnDashboard.Text = "Dashboard"
        btnDashboard.UseVisualStyleBackColor = True
        ' 
        ' btnLogout
        ' 
        btnLogout.FlatAppearance.BorderColor = Color.Fuchsia
        btnLogout.FlatAppearance.BorderSize = 0
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Microsoft YaHei UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(29, 192)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(73, 35)
        btnLogout.TabIndex = 5
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(29, 34)
        Label1.Name = "Label1"
        Label1.Size = New Size(140, 24)
        Label1.TabIndex = 0
        Label1.Text = "Student Portal"
        ' 
        ' btnReports
        ' 
        btnReports.FlatAppearance.BorderSize = 0
        btnReports.FlatStyle = FlatStyle.Flat
        btnReports.Font = New Font("Microsoft YaHei UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReports.ForeColor = Color.White
        btnReports.Location = New Point(29, 168)
        btnReports.Name = "btnReports"
        btnReports.Size = New Size(73, 31)
        btnReports.TabIndex = 4
        btnReports.Text = "Reports"
        btnReports.UseVisualStyleBackColor = True
        ' 
        ' btnGrades
        ' 
        btnGrades.FlatAppearance.BorderSize = 0
        btnGrades.FlatStyle = FlatStyle.Flat
        btnGrades.Font = New Font("Microsoft YaHei UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnGrades.ForeColor = Color.White
        btnGrades.Location = New Point(29, 145)
        btnGrades.Name = "btnGrades"
        btnGrades.Size = New Size(73, 30)
        btnGrades.TabIndex = 3
        btnGrades.Text = "Grades"
        btnGrades.UseVisualStyleBackColor = True
        ' 
        ' btnPersonal
        ' 
        btnPersonal.FlatAppearance.BorderSize = 0
        btnPersonal.FlatStyle = FlatStyle.Flat
        btnPersonal.Font = New Font("Microsoft YaHei UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPersonal.ForeColor = Color.White
        btnPersonal.Location = New Point(28, 90)
        btnPersonal.Name = "btnPersonal"
        btnPersonal.Size = New Size(168, 39)
        btnPersonal.TabIndex = 1
        btnPersonal.Text = "Personal Information"
        btnPersonal.UseVisualStyleBackColor = True
        ' 
        ' btnSubjects
        ' 
        btnSubjects.FlatAppearance.BorderSize = 0
        btnSubjects.FlatStyle = FlatStyle.Flat
        btnSubjects.Font = New Font("Microsoft YaHei UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSubjects.ForeColor = Color.White
        btnSubjects.Location = New Point(29, 118)
        btnSubjects.Name = "btnSubjects"
        btnSubjects.Size = New Size(81, 33)
        btnSubjects.TabIndex = 2
        btnSubjects.Text = "Subjects"
        btnSubjects.UseVisualStyleBackColor = True
        ' 
        ' pnlMain
        ' 
        pnlMain.BackColor = Color.WhiteSmoke
        pnlMain.Controls.Add(Label2)
        pnlMain.Dock = DockStyle.Fill
        pnlMain.Location = New Point(269, 0)
        pnlMain.Name = "pnlMain"
        pnlMain.Size = New Size(531, 450)
        pnlMain.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Purple
        Label2.Location = New Point(15, 9)
        Label2.Name = "Label2"
        Label2.Size = New Size(320, 32)
        Label2.TabIndex = 0
        Label2.Text = "Welcome, Vincent Sendon "
        ' 
        ' Dashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(pnlMain)
        Controls.Add(pnlSidebar)
        Name = "Dashboard"
        Text = "Form2"
        pnlSidebar.ResumeLayout(False)
        pnlSidebar.PerformLayout()
        pnlMain.ResumeLayout(False)
        pnlMain.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents pnlMain As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnPersonal As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnReports As Button
    Friend WithEvents btnGrades As Button
    Friend WithEvents btnSubjects As Button
    Friend WithEvents Label2 As Label
End Class
