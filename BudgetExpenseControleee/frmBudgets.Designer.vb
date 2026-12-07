<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmBudgets
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.dgvBudgets = New System.Windows.Forms.DataGridView()
        Me.lblDepartment = New System.Windows.Forms.Label()
        Me.cboDepartment = New System.Windows.Forms.ComboBox()
        Me.lblFiscalYear = New System.Windows.Forms.Label()
        Me.txtFiscalYear = New System.Windows.Forms.TextBox()
        Me.lblAllocated = New System.Windows.Forms.Label()
        Me.txtAllocatedAmount = New System.Windows.Forms.TextBox()
        Me.lblApproved = New System.Windows.Forms.Label()
        Me.lblApprovedValue = New System.Windows.Forms.Label()
        Me.lblRemaining = New System.Windows.Forms.Label()
        Me.lblRemainingValue = New System.Windows.Forms.Label()
        Me.lblMessage = New System.Windows.Forms.Label()
        Me.btnNew = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        CType(Me.dgvBudgets, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(30, 15)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(200, 25)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Department Budgets"
        '
        'dgvBudgets
        '
        Me.dgvBudgets.AllowUserToAddRows = False
        Me.dgvBudgets.AllowUserToDeleteRows = False
        Me.dgvBudgets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvBudgets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBudgets.Location = New System.Drawing.Point(30, 55)
        Me.dgvBudgets.MultiSelect = False
        Me.dgvBudgets.Name = "dgvBudgets"
        Me.dgvBudgets.ReadOnly = True
        Me.dgvBudgets.RowHeadersVisible = False
        Me.dgvBudgets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvBudgets.Size = New System.Drawing.Size(700, 170)
        Me.dgvBudgets.TabIndex = 1
        '
        'lblDepartment
        '
        Me.lblDepartment.AutoSize = True
        Me.lblDepartment.Location = New System.Drawing.Point(30, 248)
        Me.lblDepartment.Name = "lblDepartment"
        Me.lblDepartment.Size = New System.Drawing.Size(73, 15)
        Me.lblDepartment.TabIndex = 2
        Me.lblDepartment.Text = "Department:"
        '
        'cboDepartment
        '
        Me.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDepartment.FormattingEnabled = True
        Me.cboDepartment.Location = New System.Drawing.Point(200, 245)
        Me.cboDepartment.Name = "cboDepartment"
        Me.cboDepartment.Size = New System.Drawing.Size(220, 23)
        Me.cboDepartment.TabIndex = 3
        '
        'lblFiscalYear
        '
        Me.lblFiscalYear.AutoSize = True
        Me.lblFiscalYear.Location = New System.Drawing.Point(30, 288)
        Me.lblFiscalYear.Name = "lblFiscalYear"
        Me.lblFiscalYear.Size = New System.Drawing.Size(67, 15)
        Me.lblFiscalYear.TabIndex = 4
        Me.lblFiscalYear.Text = "Fiscal year:"
        '
        'txtFiscalYear
        '
        Me.txtFiscalYear.Location = New System.Drawing.Point(200, 285)
        Me.txtFiscalYear.MaxLength = 9
        Me.txtFiscalYear.Name = "txtFiscalYear"
        Me.txtFiscalYear.Size = New System.Drawing.Size(120, 23)
        Me.txtFiscalYear.TabIndex = 5
        '
        'lblAllocated
        '
        Me.lblAllocated.AutoSize = True
        Me.lblAllocated.Location = New System.Drawing.Point(30, 328)
        Me.lblAllocated.Name = "lblAllocated"
        Me.lblAllocated.Size = New System.Drawing.Size(136, 15)
        Me.lblAllocated.TabIndex = 6
        Me.lblAllocated.Text = "Allocated amount (KES):"
        '
        'txtAllocatedAmount
        '
        Me.txtAllocatedAmount.Location = New System.Drawing.Point(200, 325)
        Me.txtAllocatedAmount.Name = "txtAllocatedAmount"
        Me.txtAllocatedAmount.Size = New System.Drawing.Size(150, 23)
        Me.txtAllocatedAmount.TabIndex = 7
        '
        'lblApproved
        '
        Me.lblApproved.AutoSize = True
        Me.lblApproved.Location = New System.Drawing.Point(460, 248)
        Me.lblApproved.Name = "lblApproved"
        Me.lblApproved.Size = New System.Drawing.Size(107, 15)
        Me.lblApproved.TabIndex = 8
        Me.lblApproved.Text = "Approved spending:"
        '
        'lblApprovedValue
        '
        Me.lblApprovedValue.AutoSize = True
        Me.lblApprovedValue.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblApprovedValue.Location = New System.Drawing.Point(610, 248)
        Me.lblApprovedValue.Name = "lblApprovedValue"
        Me.lblApprovedValue.Size = New System.Drawing.Size(31, 15)
        Me.lblApprovedValue.TabIndex = 9
        Me.lblApprovedValue.Text = "0.00"
        '
        'lblRemaining
        '
        Me.lblRemaining.AutoSize = True
        Me.lblRemaining.Location = New System.Drawing.Point(460, 288)
        Me.lblRemaining.Name = "lblRemaining"
        Me.lblRemaining.Size = New System.Drawing.Size(114, 15)
        Me.lblRemaining.TabIndex = 10
        Me.lblRemaining.Text = "Remaining balance:"
        '
        'lblRemainingValue
        '
        Me.lblRemainingValue.AutoSize = True
        Me.lblRemainingValue.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblRemainingValue.Location = New System.Drawing.Point(610, 288)
        Me.lblRemainingValue.Name = "lblRemainingValue"
        Me.lblRemainingValue.Size = New System.Drawing.Size(31, 15)
        Me.lblRemainingValue.TabIndex = 11
        Me.lblRemainingValue.Text = "0.00"
        '
        'lblMessage
        '
        Me.lblMessage.ForeColor = System.Drawing.Color.Firebrick
        Me.lblMessage.Location = New System.Drawing.Point(30, 370)
        Me.lblMessage.Name = "lblMessage"
        Me.lblMessage.Size = New System.Drawing.Size(700, 25)
        Me.lblMessage.TabIndex = 12
        '
        'btnNew
        '
        Me.btnNew.Location = New System.Drawing.Point(30, 410)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.Size = New System.Drawing.Size(130, 35)
        Me.btnNew.TabIndex = 13
        Me.btnNew.Text = "New"
        Me.btnNew.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(180, 410)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(130, 35)
        Me.btnSave.TabIndex = 14
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(330, 410)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(130, 35)
        Me.btnCancel.TabIndex = 15
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(600, 410)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(130, 35)
        Me.btnClose.TabIndex = 16
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'frmBudgets
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(760, 470)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.dgvBudgets)
        Me.Controls.Add(Me.lblDepartment)
        Me.Controls.Add(Me.cboDepartment)
        Me.Controls.Add(Me.lblFiscalYear)
        Me.Controls.Add(Me.txtFiscalYear)
        Me.Controls.Add(Me.lblAllocated)
        Me.Controls.Add(Me.txtAllocatedAmount)
        Me.Controls.Add(Me.lblApproved)
        Me.Controls.Add(Me.lblApprovedValue)
        Me.Controls.Add(Me.lblRemaining)
        Me.Controls.Add(Me.lblRemainingValue)
        Me.Controls.Add(Me.lblMessage)
        Me.Controls.Add(Me.btnNew)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnClose)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmBudgets"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Department Budgets"
        CType(Me.dgvBudgets, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents dgvBudgets As System.Windows.Forms.DataGridView
    Friend WithEvents lblDepartment As System.Windows.Forms.Label
    Friend WithEvents cboDepartment As System.Windows.Forms.ComboBox
    Friend WithEvents lblFiscalYear As System.Windows.Forms.Label
    Friend WithEvents txtFiscalYear As System.Windows.Forms.TextBox
    Friend WithEvents lblAllocated As System.Windows.Forms.Label
    Friend WithEvents txtAllocatedAmount As System.Windows.Forms.TextBox
    Friend WithEvents lblApproved As System.Windows.Forms.Label
    Friend WithEvents lblApprovedValue As System.Windows.Forms.Label
    Friend WithEvents lblRemaining As System.Windows.Forms.Label
    Friend WithEvents lblRemainingValue As System.Windows.Forms.Label
    Friend WithEvents lblMessage As System.Windows.Forms.Label
    Friend WithEvents btnNew As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button

End Class