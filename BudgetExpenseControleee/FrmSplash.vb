Public Class frmSplash

    Private tickCount As Integer = 0
    Private dotCount As Integer = 0

    Private Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tmrdots.Start()
    End Sub

    Private Sub tmrDots_Tick(sender As Object, e As EventArgs) Handles tmrdots.Tick
        tickCount += 1
        If tickCount Mod 6 = 0 Then
            dotCount = (dotCount + 1) Mod 4
            lblLoading.Text = "Loading" & New String("."c, dotCount)
        End If
    End Sub

End Class