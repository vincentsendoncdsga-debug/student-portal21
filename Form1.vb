Imports System.Runtime.InteropServices
Imports System.Drawing.Drawing2D

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim path As New Drawing2D.GraphicsPath()

        txtPassword.UseSystemPasswordChar = True
        path.StartFigure()
        path.AddArc(New Rectangle(0, 0, 20, 20), 180, 90)
        path.AddArc(New Rectangle(pnlCard.Width - 20, 0, 20, 20), 270, 90)
        path.AddArc(New Rectangle(pnlCard.Width - 20, pnlCard.Height - 20, 20, 20), 0, 90)
        path.AddArc(New Rectangle(0, pnlCard.Height - 20, 20, 20), 90, 90)
        path.CloseFigure()
        pnlCard.Region = New Region(path)
        DoubleBuffered = True
        btnLogin.Region = New Region(New Drawing2D.GraphicsPath(
        New Point() {
        New Point(10, 0),
        New Point(btnLogin.Width - 10, 0),
        New Point(btnLogin.Width, 10),
        New Point(btnLogin.Width, btnLogin.Height - 10),
        New Point(btnLogin.Width - 10, btnLogin.Height),
        New Point(10, btnLogin.Height),
        New Point(0, btnLogin.Height - 10),
        New Point(0, 10)
    },
    New Byte() {
        1, 1, 1, 1, 1, 1, 1, 1
    }
))
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles pnlCard.Paint

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text = "admin" And txtPassword.Text = "1234" Then

            Dim dashboard As New Dashboard()
            dashboard.Show()
            Me.Hide()

        Else
            MessageBox.Show("Invalid Username or Password", "Login Failed")
        End If


    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged

    End Sub

    Private Sub btnLogin_MouseDown(sender As Object, e As MouseEventArgs) Handles btnLogin.MouseDown
        btnLogin.Size = New Size(btnLogin.Width - 4, btnLogin.Height - 4)
        btnLogin.Location = New Point(btnLogin.Location.X + 2, btnLogin.Location.Y + 2)
    End Sub
    Private Sub btnLogin_MouseUp(sender As Object, e As MouseEventArgs) Handles btnLogin.MouseUp
        btnLogin.Size = New Size(btnLogin.Width + 4, btnLogin.Height + 4)
        btnLogin.Location = New Point(btnLogin.Location.X - 2, btnLogin.Location.Y - 2)

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub txtUsername_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUsername.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtPassword.Focus()
        End If
    End Sub

    Private Sub txtPassword_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPassword.KeyDown
        If e.KeyCode = Keys.Enter Then

            ' Optional: lagay ka muna validation
            If txtUsername.Text = "admin" And txtPassword.Text = "1234" Then

                Dim dash As New Dashboard()
                dash.Show()
                Me.Hide()

            Else
                MessageBox.Show("Invalid Username or Password")
            End If

        End If
    End Sub
End Class
