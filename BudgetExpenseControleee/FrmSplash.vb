Public Class frmSplash

    Private ReadOnly lblAppName As New Label()
    Private ReadOnly lblTagline As New Label()
    Private ReadOnly lblLoading As New Label()
    Private WithEvents tmrDots As New System.Windows.Forms.Timer()

    Private tickCount As Integer = 0
    Private dotCount As Integer = 0

    ' DEV SWITCH: set to True only to preview the screens before MySQL is installed.
    ' Set it back to False before you commit or submit.
    Private Const SkipDatabaseCheck As Boolean = False

    Public Sub New()
        InitializeComponent()
        BuildScreen()
    End Sub

    Private Sub BuildScreen()
        Me.FormBorderStyle = FormBorderStyle.None
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.ClientSize = New Size(600, 350)
        Me.BackColor = Theme.BackgroundColor

        ConfigureLabel(lblAppName, "Budget & Expense Control", Theme.TitleFont, Theme.TextColor, 95, 60)
        ConfigureLabel(lblTagline, "Plan. Request. Approve.", Theme.SubtitleFont, Theme.MutedTextColor, 160, 30)
        ConfigureLabel(lblLoading, "Loading", Theme.BodyFont, Theme.AccentColor, 290, 28)

        tmrDots.Interval = 60
    End Sub

    Private Sub ConfigureLabel(target As Label, text As String, labelFont As Font,
                               textColor As Color, yPos As Integer, boxHeight As Integer)
        target.Text = text
        target.Font = labelFont
        target.ForeColor = textColor
        target.BackColor = Color.Transparent
        target.AutoSize = False
        target.UseMnemonic = False
        target.TextAlign = ContentAlignment.MiddleCenter
        target.SetBounds(0, yPos, Me.ClientSize.Width, boxHeight)
        Me.Controls.Add(target)
    End Sub

    Private Sub tmrDots_Tick(sender As Object, e As EventArgs) Handles tmrDots.Tick
        tickCount += 1
        If tickCount Mod 6 = 0 Then
            dotCount = (dotCount + 1) Mod 4
            lblLoading.Text = "Loading" & New String("."c, dotCount)
        End If
    End Sub

    Private Async Sub frmSplash_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Await RunStartupAsync()
    End Sub

    Private Async Function RunStartupAsync() As Task
        tmrDots.Start()

        Dim connected As Boolean
        Do
            If SkipDatabaseCheck Then
                connected = True
            Else
                connected = Await DatabaseHelper.TestConnectionAsync()
            End If

            If Not connected Then
                tmrDots.Stop()
                Dim answer As DialogResult = MessageBox.Show(
                    "We could not reach the database. Please check that MySQL is running " &
                    "and that your .env settings are correct." & vbCrLf & vbCrLf &
                    "Do you want to try again?",
                    "Budget & Expense Control",
                    MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning)

                If answer = DialogResult.Cancel Then
                    Me.Close()
                    Return
                End If
                tmrDots.Start()
            End If
        Loop Until connected

        Await Task.Delay(800)
        tmrDots.Stop()

        Dim login As New frmLogin()
        AddHandler login.FormClosed, AddressOf LoginClosed
        login.Show()
        Me.Hide()
    End Function

    Private Sub LoginClosed(sender As Object, e As FormClosedEventArgs)
        Me.Close()
    End Sub

End Class