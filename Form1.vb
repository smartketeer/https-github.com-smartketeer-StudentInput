Public Class Form1
    Public SelectedRowIndex As Integer

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Setup DataGridView columns
        With DataGrid
            .Columns.Add("FirstName", "First Name")
            .Columns.Add("LastName", "Last Name")
        End With
    End Sub

    ' Add Student
    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        If txtfirstname.Text.Trim() <> "" And txtlastname.Text.Trim() <> "" Then
            DataGrid.Rows.Add(txtfirstname.Text, txtlastname.Text)
            txtfirstname.Clear()
            txtlastname.Clear()
        Else
            MessageBox.Show("Please enter both First Name and Last Name.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' Remove Student
    Private Sub btnremove_Click(sender As Object, e As EventArgs) Handles btnremove.Click
        If DataGrid.SelectedRows.Count > 0 Then
            DataGrid.Rows.RemoveAt(DataGrid.SelectedRows(0).Index)
        Else
            MessageBox.Show("Please select a row to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' Edit Student (Open EditStudent form)
    Private Sub btnedit_Click(sender As Object, e As EventArgs) Handles btnedit.Click
        If DataGrid.SelectedRows.Count > 0 Then
            SelectedRowIndex = DataGrid.SelectedRows(0).Index

            ' Create instance of EditStudent form
            Dim editForm As New EditStudent()

            ' Pass current values to the EditStudent form textboxes
            editForm.txtupdatefirst.Text = DataGrid.Rows(SelectedRowIndex).Cells("FirstName").Value.ToString()
            editForm.txtupdatelast.Text = DataGrid.Rows(SelectedRowIndex).Cells("LastName").Value.ToString()

            ' Show Edit form
            editForm.ShowDialog()
        Else
            MessageBox.Show("Please select a student to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' Load selected row data into textboxes (optional for quick view)
    Private Sub DataGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGrid.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGrid.Rows(e.RowIndex)
            txtfirstname.Text = row.Cells("FirstName").Value.ToString()
            txtlastname.Text = row.Cells("LastName").Value.ToString()
        End If
    End Sub

End Class
