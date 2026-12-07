Public Class frmExpenseRequest

    ' Checks every input. Returns True if all are valid.
    ' If something is wrong, it shows a message and returns False.
    Private Function ValidateInputs() As Boolean
        lblMessage.ForeColor = System.Drawing.Color.Firebrick
        lblMessage.Text = ""

        ' 1. A budget must be chosen
        If cboBudget.SelectedIndex < 0 Then
            lblMessage.Text = "Please select a budget."
            cboBudget.Focus()
            Return False
        End If

        ' 2. Description is required (max 200 characters)
        If String.IsNullOrWhiteSpace(txtDescription.Text) Then
            lblMessage.Text = "Please enter a description."
            txtDescription.Focus()
            Return False
        End If
        If txtDescription.Text.Trim().Length > 200 Then
            lblMessage.Text = "Description must be 200 characters or fewer."
            txtDescription.Focus()
            Return False
        End If

        ' 3. Amount must be a number greater than zero
        Dim amount As Decimal
        If Not Decimal.TryParse(txtAmount.Text.Trim(), amount) Then
            lblMessage.Text = "Amount must be a number."
            txtAmount.Focus()
            Return False
        End If
        If amount <= 0D Then
            lblMessage.Text = "Amount must be greater than zero."
            txtAmount.Focus()
            Return False
        End If
        If Decimal.Round(amount, 2) <> amount Then
            lblMessage.Text = "Amount can have at most 2 decimal places."
            txtAmount.Focus()
            Return False
        End If

        Return True
    End Function

    ' Runs when the Submit Request button is clicked
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If Not ValidateInputs() Then
            Return
        End If

        ' Saving to the database will be added later
        lblMessage.ForeColor = System.Drawing.Color.SeaGreen
        lblMessage.Text = "Inputs are valid. Saving will be added once the database is connected."
    End Sub

    ' Runs when the Clear button is clicked
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        cboBudget.SelectedIndex = -1
        dtpRequestDate.Value = Date.Today
        txtDescription.Clear()
        txtAmount.Clear()
        lblMessage.Text = ""
    End Sub

    ' Runs when the Close button is clicked
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

End Class