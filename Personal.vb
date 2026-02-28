Public Class Personal
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Dim dash As New Dashboard()
        dash.Show()
        Me.Close()
    End Sub
End Class