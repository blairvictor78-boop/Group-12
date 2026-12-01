<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSplash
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
        components = New ComponentModel.Container()
        tmrdots = New Timer(components)
        lblLoading = New Label()
        SuspendLayout()
        ' 
        ' tmrdots
        ' 
        tmrdots.Interval = 60
        ' 
        ' lblLoading
        ' 
        lblLoading.AutoSize = True
        lblLoading.Location = New Point(165, 26)
        lblLoading.Name = "lblLoading"
        lblLoading.Size = New Size(76, 25)
        lblLoading.TabIndex = 0
        lblLoading.Text = "Loading"
        ' 
        ' frmSplash
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Control
        ClientSize = New Size(600, 350)
        Controls.Add(lblLoading)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmSplash"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents tmrdots As Timer
    Friend WithEvents lblLoading As Label
End Class
