Imports System.Data.Common
Imports MySql.Data.MySqlClient

Public Class frmLogin

    Private ReadOnly lblHeading As New Label()
    Private ReadOnly lblSubheading As New Label()
    Private ReadOnly lblUsername As New Label()
    Private ReadOnly lblPassword As New Label()
    Private ReadOnly txtUsername As New TextBox()
    Private ReadOnly txtPassword As New TextBox()
    Private WithEvents btnLogin As New Button()
    Private ReadOnly lblStatus As New Label()

    Public Sub New()
        InitializeComponent()
        BuildScreen()
    End Sub

    Private Sub BuildScreen()
        Me.Text = "Log in - Budget & Expense Control"
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.ClientSize = New Size(420, 440)
        Me.BackColor = Theme.BackgroundColor

        AddLabel(lblHeading, "Log in", Theme.TitleFont, Theme.TextColor, 0, 30, 420, 55, ContentAlignment.MiddleCenter)
        AddLabel(lblSubheading, "Budget & Expense Control", Theme.SubtitleFont, Theme.MutedTextColor, 0, 85, 420, 28, ContentAlignment.MiddleCenter)
        AddLabel(lblUsername, "Username", Theme.BodyFont, Theme.MutedTextColor, 40, 135, 340, 22, ContentAlignment.MiddleLeft)
        AddLabel(lblPassword, "Password", Theme.BodyFont, Theme.MutedTextColor, 40, 210, 340, 22, ContentAlignment.MiddleLeft)

        StyleTextBox(txtUsername, 40, 160)
        StyleTextBox(txtPassword, 40, 235)
        txtPassword.UseSystemPasswordChar = True

        btnLogin.Text = "Log in"
        btnLogin.Font = Theme.ButtonFont
        btnLogin.BackColor = Theme.AccentColor
        btnLogin.ForeColor = Theme.TextColor
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.Cursor = Cursors.Hand
        btnLogin.SetBounds(40, 300, 340, 44)
        Me.Controls.Add(btnLogin)

        AddLabel(lblStatus, "", Theme.BodyFont, Theme.MutedTextColor, 40, 360, 340, 50, ContentAlignment.TopCenter)

        Me.AcceptButton = btnLogin
    End Sub

    Private Sub AddLabel(target As Label, text As String, labelFont As Font, textColor As Color,
                         x As Integer, y As Integer, w As Integer, h As Integer,
                         align As ContentAlignment)
        target.Text = text
        target.Font = labelFont
        target.ForeColor = textColor
        target.BackColor = Color.Transparent
        target.AutoSize = False
        target.UseMnemonic = False
        target.TextAlign = align
        target.SetBounds(x, y, w, h)
        Me.Controls.Add(target)
    End Sub

    Private Sub StyleTextBox(box As TextBox, x As Integer, y As Integer)
        box.Font = Theme.BodyFont
        box.BackColor = Theme.PanelColor
        box.ForeColor = Theme.TextColor
        box.BorderStyle = BorderStyle.FixedSingle
        box.Location = New Point(x, y)
        box.Width = 340
        Me.Controls.Add(box)
    End Sub

    Private Sub ShowStatus(message As String, isError As Boolean)
        lblStatus.Text = message
        If isError Then
            lblStatus.ForeColor = Theme.ErrorColor
        Else
            lblStatus.ForeColor = Theme.MutedTextColor
        End If
    End Sub

    Private Async Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        If username = "" OrElse password = "" Then
            ShowStatus("Please enter your username and password.", True)
            Return
        End If

        btnLogin.Enabled = False
        ShowStatus("Checking your details...", False)

        Try
            Dim success As Boolean = Await SignInAsync(username, password)
            If success Then
                Dim main As New frmMain()
                AddHandler main.FormClosed, AddressOf MainClosed
                main.Show()
                Me.Hide()
            Else
                ShowStatus("Incorrect username or password.", True)
            End If
        Catch ex As Exception
            ShowStatus("We could not sign you in right now. Please try again.", True)
        Finally
            btnLogin.Enabled = True
        End Try
    End Sub

    Private Async Function SignInAsync(username As String, password As String) As Task(Of Boolean)
        Const sql As String =
            "SELECT u.UserID, u.FullName, u.PasswordHash, r.RoleName, u.DepartmentID " &
            "FROM Users u INNER JOIN Roles r ON r.RoleID = u.RoleID " &
            "WHERE u.Username = @username LIMIT 1;"

        Dim userId As Integer = 0
        Dim fullName As String = ""
        Dim storedHash As String = ""
        Dim roleName As String = ""
        Dim departmentId As Integer? = Nothing

        Using conn As MySqlConnection = DatabaseHelper.CreateConnection()
            Await conn.OpenAsync()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@username", username)
                Using reader As DbDataReader = Await cmd.ExecuteReaderAsync()
                    If Not Await reader.ReadAsync() Then
                        Return False
                    End If
                    userId = reader.GetInt32(0)
                    fullName = reader.GetString(1)
                    storedHash = reader.GetString(2)
                    roleName = reader.GetString(3)
                    If Not reader.IsDBNull(4) Then
                        departmentId = reader.GetInt32(4)
                    End If
                End Using
            End Using
        End Using

        If Not PasswordHasher.VerifyPassword(password, storedHash) Then
            Return False
        End If

        Session.StartSession(userId, username, fullName, roleName, departmentId)
        Return True
    End Function

    Private Sub MainClosed(sender As Object, e As FormClosedEventArgs)
        Dim main As frmMain = DirectCast(sender, frmMain)
        If main.LogoutRequested Then
            txtPassword.Clear()
            ShowStatus("You have been logged out.", False)
            Me.Show()
        Else
            Me.Close()
        End If
    End Sub

End Class