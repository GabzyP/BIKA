Imports MaterialSkin

Public Class ResultDialog
    Private ReadOnly misiId As Integer
    Private ReadOnly kelas As String
    Private ReadOnly percobaanId As Integer
    Private ReadOnly att As Dictionary(Of String, Object)
    Private ReadOnly menang As Boolean
    Private selectedSifat As String = "jahat"

    Public Sub New(misiId As Integer, kelas As String, percobaanId As Integer, att As Dictionary(Of String, Object), items As DataTable)
        InitializeComponent()
        Me.misiId = misiId
        Me.kelas = kelas
        Me.percobaanId = percobaanId
        Me.att = att
        Me.menang = CBool(att("berhasil"))

        Text = $"Laporan Hasil Misi #{misiId}"
        MaterialSkinManager.Instance.AddFormToManage(Me)

        If menang Then
            lblSifat.Visible = True
            tblSifat.Visible = True
            lblKalah.Visible = False
            PilihSifat("jahat")
        Else
            lblSifat.Visible = False
            tblSifat.Visible = False
            lblKalah.Visible = True
        End If
    End Sub

    Private Sub PilihSifat(sifat As String)
        selectedSifat = sifat
        Dim isJinak = (sifat = "jinak")
        btnJinak.BackColor = If(isJinak, Color.FromArgb(21, 101, 192), Color.FromArgb(24, 33, 39))
        btnJinak.FlatAppearance.BorderColor = If(isJinak, Color.FromArgb(66, 165, 245), Color.FromArgb(55, 71, 79))
        btnJinak.ForeColor = If(isJinak, Color.White, GameTheme.TeksRedup)

        btnJahat.BackColor = If(Not isJinak, Color.FromArgb(183, 28, 28), Color.FromArgb(24, 33, 39))
        btnJahat.FlatAppearance.BorderColor = If(Not isJinak, Color.FromArgb(239, 83, 80), Color.FromArgb(55, 71, 79))
        btnJahat.ForeColor = If(Not isJinak, Color.White, GameTheme.TeksRedup)
    End Sub

    Private Sub btnJinak_Click(sender As Object, e As EventArgs) Handles btnJinak.Click
        PilihSifat("jinak")
    End Sub

    Private Sub btnJahat_Click(sender As Object, e As EventArgs) Handles btnJahat.Click
        PilihSifat("jahat")
    End Sub

    Private Async Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If Await TryRun(Async Function()
                            Dim nama = tNamaEntitas.Text.Trim()
                            If nama = "" Then Throw New BikaException("Isi nama entitas.")
                            Dim h As New Dictionary(Of String, Object) From {
                                {"percobaan_id", percobaanId},
                                {"berhasil", menang},
                                {"entitas_dilawan", nama},
                                {"ditangkap", menang},
                                {"nama_ditangkap", If(menang, nama, "")},
                                {"sifat", If(menang, selectedSifat, "jahat")},
                                {"kondisi_agen", "Sehat"},
                                {"catatan", ""},
                                {"segel_nol", att("segel_nol")},
                                {"pakai", att("pakai")}
                            }
                            Dim r = Await Rpc("api_selesai", "p_misi", misiId, "p_hasil", h)
                            If kelas = "unknown" Then Info("Hasil undian sistem: status akhir " & r("status").ToString())
                        End Function) Then
            DialogResult = DialogResult.OK
        End If
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        DialogResult = DialogResult.Cancel
    End Sub
End Class
