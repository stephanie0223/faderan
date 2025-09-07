Public Class Form1
    Private txtName As Object
    Private lblName As Object

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If TextBox1.Text = "" Then
            Label1.Text = "please enter your name!"
        Else
            Label1.Text = "Hello " & TextBox1.Text & "!welcome to VB.NET"
        End If
    End Sub
End Class
