Public Module Session

    Public Const RoleAdministrator As String = "Administrator"
    Public Const RoleDepartmentUser As String = "Department User"
    Public Const RoleApprover As String = "Approver"

    Public Property CurrentUserID As Integer
    Public Property CurrentUsername As String = ""
    Public Property CurrentFullName As String = ""
    Public Property CurrentRole As String = ""
    Public Property CurrentDepartmentID As Integer?

    Public ReadOnly Property IsLoggedIn As Boolean
        Get
            Return CurrentUserID > 0
        End Get
    End Property

    Public Sub StartSession(userId As Integer, username As String, fullName As String,
                            role As String, departmentId As Integer?)
        CurrentUserID = userId
        CurrentUsername = username
        CurrentFullName = fullName
        CurrentRole = role
        CurrentDepartmentID = departmentId
    End Sub

    Public Sub EndSession()
        CurrentUserID = 0
        CurrentUsername = ""
        CurrentFullName = ""
        CurrentRole = ""
        CurrentDepartmentID = Nothing
    End Sub

End Module