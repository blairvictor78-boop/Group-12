Public Class frmMain

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property LogoutRequested As Boolean = False

    Private ReadOnly menuBar As New MenuStrip()
    Private ReadOnly mnuDashboard As New ToolStripMenuItem("Dashboard") With {.Name = "dashboard"}
    Private ReadOnly mnuDepartments As New ToolStripMenuItem("Departments") With {.Name = "departments"}
    Private ReadOnly mnuBudgets As New ToolStripMenuItem("Budgets") With {.Name = "budgets"}
    Private ReadOnly mnuUsers As New ToolStripMenuItem("Users") With {.Name = "users"}
    Private ReadOnly mnuRequests As New ToolStripMenuItem("Expense requests") With {.Name = "requests"}
    Private ReadOnly mnuApprovals As New ToolStripMenuItem("Approvals") With {.Name = "approvals"}
    Private ReadOnly mnuReports As New ToolStripMenuItem("Reports") With {.Name = "reports"}
    Private ReadOnly mnuLogout As New ToolStripMenuItem("Log out") With {.Name = "logout"}

    Private ReadOnly lblWelcome As New Label()
    Private ReadOnly lblRole As New Label()
    Private ReadOnly lblHint As New Label()

    Public Sub New()
        InitializeComponent()
        BuildScreen()
        ApplyRoleAccess()
    End Sub

    Private Sub BuildScreen()
        Me.Text = "Budget & Expense Control"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.ClientSize = New Size(960, 560)
        Me.BackColor = Theme.BackgroundColor

        menuBar.BackColor = Theme.PanelColor
        menuBar.ForeColor = Theme.TextColor
        menuBar.Font = Theme.BodyFont
        mnuLogout.Alignment = ToolStripItemAlignment.Right
        menuBar.Items.AddRange(New ToolStripItem() {mnuDashboard, mnuDepartments, mnuBudgets,
                               mnuUsers, mnuRequests, mnuApprovals, mnuReports, mnuLogout})

        For Each item As ToolStripMenuItem In menuBar.Items
            AddHandler item.Click, AddressOf MenuItem_Click
        Next

        AddLabel(lblWelcome, "Welcome, " & Session.CurrentFullName, Theme.TitleFont, Theme.TextColor, 30, 70, 900, 55)
        AddLabel(lblRole, "Signed in as: " & Session.CurrentRole, Theme.SubtitleFont, Theme.AccentColor, 30, 130, 900, 30)
        AddLabel(lblHint, "Menu items open their screens once your team's forms are added.", Theme.BodyFont, Theme.MutedTextColor, 30, 180, 900, 26)

        Me.MainMenuStrip = menuBar
        Me.Controls.Add(menuBar)
    End Sub

    Private Sub AddLabel(target As Label, text As String, labelFont As Font, textColor As Color,
                         x As Integer, y As Integer, w As Integer, h As Integer)
        target.Text = text
        target.Font = labelFont
        target.ForeColor = textColor
        target.BackColor = Color.Transparent
        target.AutoSize = False
        target.UseMnemonic = False
        target.TextAlign = ContentAlignment.MiddleLeft
        target.SetBounds(x, y, w, h)
        Me.Controls.Add(target)
    End Sub

    Private Sub ApplyRoleAccess()
        mnuDepartments.Visible = False
        mnuBudgets.Visible = False
        mnuUsers.Visible = False
        mnuRequests.Visible = False
        mnuApprovals.Visible = False
        mnuReports.Visible = False

        Select Case Session.CurrentRole
            Case Session.RoleAdministrator
                mnuDepartments.Visible = True
                mnuBudgets.Visible = True
                mnuUsers.Visible = True
                mnuReports.Visible = True
            Case Session.RoleDepartmentUser
                mnuRequests.Visible = True
            Case Session.RoleApprover
                mnuApprovals.Visible = True
        End Select
    End Sub

    Private Sub MenuItem_Click(sender As Object, e As EventArgs)
        Dim item As ToolStripMenuItem = DirectCast(sender, ToolStripMenuItem)

        Select Case item.Name
            Case "logout"
                LogoutRequested = True
                Me.Close()
                ' Later, when a teammate's form is merged, add a line like:
                ' Case "departments"
                '     frmDepartments.ShowDialog()
            Case Else
                MessageBox.Show(item.Text & " is not connected yet.",
                                "Budget & Expense Control",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Select
    End Sub

    Private Sub frmMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Session.EndSession()
    End Sub

End Class