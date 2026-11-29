Imports MaterialSkin

Public Class MainForm
    Public Logout As Boolean

    Public Sub New()
        InitializeComponent()
        Text = $"SI-BIKA - {Db.NamaUser} ({Db.Role.ToUpper()})"
        MaterialSkinManager.Instance.AddFormToManage(Me)
        Dim rolePanel As Control
        Select Case Db.Role
            Case "operator" : rolePanel = New OperatorPanel()
            Case "agen" : rolePanel = New AgenPanel()
            Case "logistik" : rolePanel = New LogistikPanel()
            Case "kepala" : rolePanel = New KepalaPanel()
            Case Else : rolePanel = Lbl("Peran tidak dikenal.")
        End Select
        rolePanel.Dock = DockStyle.Fill
        host.Controls.Add(rolePanel)
        btnKeluar.BringToFront()
    End Sub

    Private Async Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Await Guard(Async Function()
                        Await Db.LogoutAsync()
                        Logout = True
                        Close()
                    End Function)
    End Sub
End Class
