Public Class اله_حاسبة_متقدمة
    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub ButtonExecute_Click(sender As Object, e As EventArgs) Handles Button1.Click
        x = Integer.Parse(TextBox1.Text)
        y = Integer.Parse(TextBox2.Text)

        If RadioButton1.Checked = True Then
            TextBox3.Text = (x Mod y).ToString
        End If

        If RadioButton2.Checked = True Then
            TextBox3.Text = (x ^ y).ToString
        End If
        If RadioButton3.Checked Then
            TextBox3.Text = Math.Sqrt(x).ToString()

        End If
        If RadioButton4.Checked Then
            TextBox3.Text = Math.Abs(x).ToString()


        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        Form1.Show()
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged


    End Sub
End Class