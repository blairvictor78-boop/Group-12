Imports MySql.Data.MySqlClient

Public Class DatabaseHelper

    Private Shared envLoaded As Boolean = False

    Private Shared Sub EnsureEnvLoaded()
        If envLoaded Then Return
        dotenv.net.DotEnv.Load(New dotenv.net.DotEnvOptions(probeForEnv:=True, probeLevelsToSearch:=6))
        envLoaded = True
    End Sub

    Private Shared Function ReadSetting(name As String, defaultValue As String) As String
        Dim value As String = Environment.GetEnvironmentVariable(name)
        If String.IsNullOrWhiteSpace(value) Then
            Return defaultValue
        End If
        Return value
    End Function

    Public Shared Function GetConnectionString() As String
        EnsureEnvLoaded()

        Dim port As UInteger
        If Not UInteger.TryParse(ReadSetting("DB_PORT", "3306"), port) Then
            port = 3306UI
        End If

        Dim builder As New MySqlConnectionStringBuilder()
        builder.Server = ReadSetting("DB_HOST", "localhost")
        builder.Port = port
        builder.Database = ReadSetting("DB_NAME", "budget_expense_db")
        builder.UserID = ReadSetting("DB_USER", "budget_app")
        builder.Password = ReadSetting("DB_PASSWORD", "")
        builder.ConnectionTimeout = 5UI
        Return builder.ConnectionString
    End Function

    Public Shared Function CreateConnection() As MySqlConnection
        Return New MySqlConnection(GetConnectionString())
    End Function

    Public Shared Async Function TestConnectionAsync() As Task(Of Boolean)
        Try
            Using conn As MySqlConnection = CreateConnection()
                Await conn.OpenAsync()
            End Using
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

End Class