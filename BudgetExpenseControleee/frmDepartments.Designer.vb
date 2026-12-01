<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDepartments
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        lblTitle = New Label()
        dgvDepartments = New DataGridView()
        grpDetails = New GroupBox()
        chkIsActive = New CheckBox()
        txtDepartmentName = New TextBox()
        lblName = New Label()
        btnNew = New Button()
        btnSave = New Button()
        btnCancel = New Button()
        btnClose = New Button()
        CType(dgvDepartments, ComponentModel.ISupportInitialize).BeginInit()
        grpDetails.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(308, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(128, 25)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Departments"
        ' 
        ' dgvDepartments
        ' 
        dgvDepartments.AllowUserToAddRows = False
        dgvDepartments.AllowUserToDeleteRows = False
        dgvDepartments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvDepartments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDepartments.Location = New Point(21, 49)
        dgvDepartments.MultiSelect = False
        dgvDepartments.Name = "dgvDepartments"
        dgvDepartments.RowHeadersVisible = False
        dgvDepartments.SelectionMode = DataGridViewSelectionMode.FullColumnSelect
        dgvDepartments.Size = New Size(322, 234)
        dgvDepartments.TabIndex = 1
        ' 
        ' grpDetails
        ' 
        grpDetails.Controls.Add(chkIsActive)
        grpDetails.Controls.Add(txtDepartmentName)
        grpDetails.Controls.Add(lblName)
        grpDetails.Location = New Point(426, 49)
        grpDetails.Name = "grpDetails"
        grpDetails.Size = New Size(253, 120)
        grpDetails.TabIndex = 2
        grpDetails.TabStop = False
        grpDetails.Text = "Department details"
        ' 
        ' chkIsActive
        ' 
        chkIsActive.AutoSize = True
        chkIsActive.Checked = True
        chkIsActive.CheckState = CheckState.Checked
        chkIsActive.Location = New Point(159, 74)
        chkIsActive.Name = "chkIsActive"
        chkIsActive.Size = New Size(59, 19)
        chkIsActive.TabIndex = 5
        chkIsActive.Text = "Active"
        chkIsActive.UseVisualStyleBackColor = True
        ' 
        ' txtDepartmentName
        ' 
        txtDepartmentName.Location = New Point(12, 74)
        txtDepartmentName.MaxLength = 100
        txtDepartmentName.Name = "txtDepartmentName"
        txtDepartmentName.Size = New Size(100, 23)
        txtDepartmentName.TabIndex = 4
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Location = New Point(6, 35)
        lblName.Name = "lblName"
        lblName.Size = New Size(106, 15)
        lblName.TabIndex = 3
        lblName.Text = "Department name:"
        ' 
        ' btnNew
        ' 
        btnNew.Location = New Point(90, 323)
        btnNew.Name = "btnNew"
        btnNew.Size = New Size(75, 23)
        btnNew.TabIndex = 3
        btnNew.Text = "New"
        btnNew.UseVisualStyleBackColor = True
        ' 
        ' btnSave
        ' 
        btnSave.Location = New Point(241, 323)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(75, 23)
        btnSave.TabIndex = 4
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' btnCancel
        ' 
        btnCancel.Location = New Point(388, 323)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(75, 23)
        btnCancel.TabIndex = 5
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' btnClose
        ' 
        btnClose.Location = New Point(536, 323)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(75, 23)
        btnClose.TabIndex = 6
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        ' 
        ' frmDepartments
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(704, 421)
        Controls.Add(btnClose)
        Controls.Add(btnCancel)
        Controls.Add(btnSave)
        Controls.Add(btnNew)
        Controls.Add(grpDetails)
        Controls.Add(dgvDepartments)
        Controls.Add(lblTitle)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "frmDepartments"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Departments"
        CType(dgvDepartments, ComponentModel.ISupportInitialize).EndInit()
        grpDetails.ResumeLayout(False)
        grpDetails.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents dgvDepartments As DataGridView
    Friend WithEvents grpDetails As GroupBox
    Friend WithEvents lblName As Label
    Friend WithEvents chkIsActive As CheckBox
    Friend WithEvents txtDepartmentName As TextBox
    Friend WithEvents btnNew As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnClose As Button
End Class
