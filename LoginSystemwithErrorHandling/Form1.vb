Public Class Form1

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try

            If String.IsNullOrWhiteSpace(TextBox1.Text) OrElse String.IsNullOrWhiteSpace(TextBox2.Text) Then
                Throw New ArgumentException("Username and password cannot be empty.")
            End If


            If TextBox1.Text = "hakdog" AndAlso TextBox2.Text = "ediwow" Then

                Label3.Text = "Login successful!"
            Else

                Label3.Text = "Invalid username or password."
            End If

        Catch ex As ArgumentException

            Label3.Text = ex.Message

        Catch ex As Exception

            Label3.Text = "An error occurred: " & ex.Message
        End Try
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

        Label3.Text = ""
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

        Label3.Text = ""
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class
