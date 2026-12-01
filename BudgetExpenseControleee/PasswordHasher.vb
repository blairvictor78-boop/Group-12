Imports System.Security.Cryptography

Public Module PasswordHasher

    Private Const SaltSize As Integer = 16
    Private Const HashSize As Integer = 32
    Private Const HashIterations As Integer = 100000

    Public Function HashPassword(password As String) As String
        Dim salt As Byte() = RandomNumberGenerator.GetBytes(SaltSize)
        Dim hash As Byte() = Rfc2898DeriveBytes.Pbkdf2(password, salt, HashIterations,
                                                       HashAlgorithmName.SHA256, HashSize)
        Return HashIterations.ToString() & "." & Convert.ToBase64String(salt) & "." &
               Convert.ToBase64String(hash)
    End Function

    Public Function VerifyPassword(password As String, stored As String) As Boolean
        Try
            Dim parts As String() = stored.Split("."c)
            If parts.Length <> 3 Then Return False

            Dim rounds As Integer
            If Not Integer.TryParse(parts(0), rounds) Then Return False

            Dim salt As Byte() = Convert.FromBase64String(parts(1))
            Dim expected As Byte() = Convert.FromBase64String(parts(2))
            Dim actual As Byte() = Rfc2898DeriveBytes.Pbkdf2(password, salt, rounds,
                                                             HashAlgorithmName.SHA256, expected.Length)
            Return CryptographicOperations.FixedTimeEquals(actual, expected)
        Catch ex As FormatException
            Return False
        End Try
    End Function

End Module