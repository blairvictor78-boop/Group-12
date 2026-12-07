Public Module Theme

    Public ReadOnly BackgroundColor As Color = Color.FromArgb(24, 38, 63)
    Public ReadOnly PanelColor As Color = Color.FromArgb(36, 54, 87)
    Public ReadOnly AccentColor As Color = Color.FromArgb(46, 160, 140)
    Public ReadOnly TextColor As Color = Color.White
    Public ReadOnly MutedTextColor As Color = Color.FromArgb(190, 200, 215)
    Public ReadOnly ErrorColor As Color = Color.FromArgb(255, 140, 130)

    Public ReadOnly TitleFont As New Font("Segoe UI", 24.0F, FontStyle.Bold)
    Public ReadOnly SubtitleFont As New Font("Segoe UI", 12.0F, FontStyle.Regular)
    Public ReadOnly BodyFont As New Font("Segoe UI", 10.0F, FontStyle.Regular)
    Public ReadOnly ButtonFont As New Font("Segoe UI", 11.0F, FontStyle.Bold)

End Module
