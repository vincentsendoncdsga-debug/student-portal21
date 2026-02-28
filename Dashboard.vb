Public Class Dashboard
    Dim originalWidth As Integer
    Dim originalHeight As Integer
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Form1.txtUsername.Clear()
        Form1.txtPassword.Clear()

        Form1.Show()
        Me.Close()

        Form1.Show() ' login form
        Me.Close()
    End Sub

    Private Sub btnSubjects_Click(sender As Object, e As EventArgs) Handles btnSubjects.Click


        Dim f As New Subjects()
        f.Show()
        Me.Hide()
    End Sub
        
    Private Sub btnGrades_Click(sender As Object, e As EventArgs) Handles btnGrades.Click
        Dim f As New Grades()
        f.Show()
        Me.Hide()
    End Sub

    Private Sub btnPersonal_Click(sender As Object, e As EventArgs) Handles btnPersonal.Click
        Dim f As New Personal()
        f.Show()
        Me.Hide()
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.MouseEnter, btnPersonal.MouseEnter, btnSubjects.MouseEnter, btnGrades.MouseEnter, btnReports.MouseEnter, btnLogout.MouseEnter

        Dim btn As Button = CType(sender, Button)
        btn.Width += 10
        btn.Height += 5
    End Sub

    Private Sub Button_MouseLeave(sender As Object, e As EventArgs) _
Handles btnDashboard.MouseLeave, btnPersonal.MouseLeave, btnSubjects.MouseLeave, btnGrades.MouseLeave, btnReports.MouseLeave, btnLogout.MouseLeave

        Dim btn As Button = CType(sender, Button)
        btn.Width -= 10
        btn.Height -= 5
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click

        Dim f As New Reports()
        f.Show()
        Me.Hide()


    End Sub
End Class