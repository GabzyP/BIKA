Imports MaterialSkin

Public Class LoginForm
    Private busy As Boolean

    Public Sub New()
        InitializeComponent()
        MaterialSkinManager.Instance.AddFormToManage(Me)
        Dim bg = GameAssets.Markas()
        If bg IsNot Nothing Then canvas.BackgroundImage = bg
        Dim lg = GameAssets3.Logo()
        If lg IsNot Nothing Then picLogo.Image = lg
        PusatkanKartu()
    End Sub

    ''' <summary>Kartu login selalu di tengah canvas.</summary>
    Private Sub PusatkanKartu() Handles canvas.Resize
        card.Left = Math.Max(0, (canvas.ClientSize.Width - card.Width) \ 2)
        card.Top = Math.Max(0, (canvas.ClientSize.Height - card.Height) \ 2)
    End Sub

    Private Sub LoginForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        tEmail.Focus()
    End Sub

    Private Async Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Await Guard(AddressOf DoLogin)
    End Sub

    Private Async Function DoLogin() As Task
        If busy Then Return
        If tEmail.Text.Trim() = "" OrElse tPass.Text = "" Then Throw New BikaException("Email dan password wajib diisi.")
        busy = True
        Try
            Await Db.LoginAsync(tEmail.Text.Trim(), tPass.Text)
            DialogResult = DialogResult.OK
        Finally
            busy = False
        End Try
    End Function
End Class
