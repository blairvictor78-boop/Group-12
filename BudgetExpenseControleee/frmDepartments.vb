Public Class frmDepartments

    ' Holds the departments shown in the grid (in memory for now)
    Private departmentsTable As DataTable

    Private Sub frmDepartments_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSampleData()
    End Sub

    ' TEMPORARY: replaced by database code once Member A's connection class is on main
    Private Sub LoadSampleData()
        departmentsTable = New DataTable()
        departmentsTable.Columns.Add("DepartmentID", GetType(Integer))
        departmentsTable.Columns.Add("DepartmentName", GetType(String))
        departmentsTable.Columns.Add("IsActive", GetType(Boolean))

        departmentsTable.Rows.Add(1, "Finance", True)
        departmentsTable.Rows.Add(2, "ICT", True)
        departmentsTable.Rows.Add(3, "Human Resources", False)

        dgvDepartments.DataSource = departmentsTable
    End Sub

    ' Fires whenever the selected row in the grid changes
    Private Sub dgvDepartments_SelectionChanged(sender As Object, e As EventArgs) Handles dgvDepartments.SelectionChanged
        If dgvDepartments.CurrentRow Is Nothing Then Return

        Dim selectedRow As DataGridViewRow = dgvDepartments.CurrentRow
        txtDepartmentName.Text = Convert.ToString(selectedRow.Cells("DepartmentName").Value)
        chkIsActive.Checked = Convert.ToBoolean(selectedRow.Cells("IsActive").Value)
    End Sub

End Class