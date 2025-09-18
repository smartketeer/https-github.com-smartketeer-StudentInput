Public Class EditStudent
    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If txtupdatefirst.Text.Trim() <> "" And txtupdatelast.Text.Trim() <> "" Then
            ' Update the selected row in Form1
            Form1.DataGrid.Rows(Form1.SelectedRowIndex).Cells("FirstName").Value = txtupdatefirst.Text
            Form1.DataGrid.Rows(Form1.SelectedRowIndex).Cells("LastName").Value = txtupdatelast.Text

            Me.Close()
        Else
            MessageBox.Show("Please enter both First and Last Name.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.Close()
    End Sub
End Class
