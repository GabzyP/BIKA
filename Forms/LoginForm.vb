Public Class LoginForm
    Private busy As Boolean

    Public Sub New()
        InitializeComponent()
        If AppConfig.LocalMode Then
            lblMode.Text = "MODE LOKAL AKTIF (kepala / operator / logistik / agen)"
            lblMode.ForeColor = AccentAmber
        Else
            lblMode.Text = "Terhubung ke Server Biro"
        End If
    End Sub

    Private Sub LoginForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        tEmail.Focus()
    End Sub

    Private Sub pnlEmailBox_Click(sender As Object, e As EventArgs) Handles pnlEmailBox.Click
        tEmail.Focus()
    End Sub

    Private Sub pnlPassBox_Click(sender As Object, e As EventArgs) Handles pnlPassBox.Click
        tPass.Focus()
    End Sub

    Private Sub chkShowPass_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPass.CheckedChanged
        tPass.UseSystemPasswordChar = Not chkShowPass.Checked
    End Sub

    Private Async Sub tPass_KeyDown(sender As Object, e As KeyEventArgs) Handles tPass.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Await Guard(AddressOf DoLogin)
        End If
    End Sub

    Private Async Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Await Guard(AddressOf DoLogin)
    End Sub

    Private Async Function DoLogin() As Task
        If busy Then Return
        If tEmail.Text.Trim() = "" OrElse tPass.Text = "" Then Throw New BikaException("Email dan password wajib diisi.")
        busy = True
        btnLogin.Enabled = False
        btnLogin.TextButton = "MEMVERIFIKASI..."
        Try
            Await Db.LoginAsync(tEmail.Text.Trim(), tPass.Text)
            DialogResult = DialogResult.OK
        Finally
            busy = False
            btnLogin.Enabled = True
            btnLogin.TextButton = "MASUK KE SISTEM"
        End Try
    End Function
End Class
