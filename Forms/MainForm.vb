Public Class MainForm
    Public Logout As Boolean

    Public Sub New()
        InitializeComponent()
        Dim roleText = If(Db.Role, "").ToUpperInvariant()
        Text = $"SI-BIKA - {Db.NamaUser} ({roleText})"
        lblUser.Text = Db.NamaUser
        lblRoleBadge.Text = roleText

        Select Case Db.Role
            Case "operator" : pnlHost.Controls.Add(New OperatorPanel())
            Case "agen" : pnlHost.Controls.Add(New AgenPanel())
            Case "logistik" : pnlHost.Controls.Add(New LogistikPanel())
            Case "kepala" : pnlHost.Controls.Add(New KepalaPanel())
            Case Else : pnlHost.Controls.Add(Lbl("Peran tidak dikenal."))
        End Select
    End Sub

    Private Async Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Await Guard(Async Function()
                        Await Db.LogoutAsync()
                        Logout = True
                        Close()
                    End Function)
    End Sub
End Class
