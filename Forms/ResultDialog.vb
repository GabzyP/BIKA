Public Class ResultDialog
    Private ReadOnly _misiId As Integer
    Private ReadOnly _kelas As String
    Private ReadOnly _percobaanId As Integer
    Private ReadOnly _att As Dictionary(Of String, Object)
    Private ReadOnly _menang As Boolean

    Public Sub New(misiId As Integer, kelas As String, percobaanId As Integer, att As Dictionary(Of String, Object), items As DataTable)
        InitializeComponent()
        _misiId = misiId
        _kelas = kelas
        _percobaanId = percobaanId
        _att = att
        _menang = CBool(att("berhasil"))

        Text = $"Laporan hasil misi #{misiId} (percobaan #{percobaanId} sebagai FINAL)"
        lblHeader.Text = $"LAPORAN HASIL MISI #{misiId}  |  PERCOBAAN #{percobaanId}"

        chkOk.Checked = _menang
        cSifat.Items.AddRange({"jinak (masuk koleksi Kepala Biro)", "jahat (masuk karantina)"})
        cSifat.SelectedIndex = 1
        cKond.Items.AddRange({"Sehat", "Luka Ringan", "Luka Berat", "Trauma Berat"})
        cKond.SelectedIndex = 0

        Dim sb As New Text.StringBuilder("Pemakaian perlengkapan pada percobaan final (sisa otomatis dikembalikan ke stok):" & vbCrLf)
        Dim pk = CType(att("pakai"), List(Of Object))
        If pk.Count = 0 Then sb.AppendLine("  (tidak ada)")
        For Each o In pk
            Dim id = CInt(o.GetType().GetProperty("item_id").GetValue(o))
            sb.AppendLine($"  - {items.Select("item_id=" & id)(0)("nama")} x{o.GetType().GetProperty("jumlah").GetValue(o)}")
        Next
        sb.AppendLine($"Segel akhir: {att("segel_akhir")}%" & If(CBool(att("segel_nol")), "  (SEGEL HABIS: jasa agen dipotong)", ""))
        If kelas = "unknown" Then sb.AppendLine(vbCrLf & "Entitas UNKNOWN: hasil akhir (berhasil/gagal, jinak/jahat) ditentukan acak oleh sistem sesuai peluang konfigurasi dan dicatat untuk audit.")
        If Not _menang Then sb.AppendLine(vbCrLf & "Percobaan ini gagal: status akan menjadi Death dan jasa agen dipotong.")
        lblRingkas.Text = sb.ToString()
    End Sub

    Private Async Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Dim ok = Await TryRun(Async Function()
                                  If tLawan.Text.Trim() = "" Then Throw New BikaException("Isi entitas yang dilawan.")
                                  Dim h As New Dictionary(Of String, Object) From {
                                      {"percobaan_id", _percobaanId},
                                      {"berhasil", chkOk.Checked},
                                      {"entitas_dilawan", tLawan.Text.Trim()},
                                      {"ditangkap", chkTangkap.Checked},
                                      {"nama_ditangkap", tNama.Text.Trim()},
                                      {"sifat", If(cSifat.SelectedIndex = 0, "jinak", "jahat")},
                                      {"kondisi_agen", cKond.Text},
                                      {"catatan", tCat.Text},
                                      {"segel_nol", _att("segel_nol")},
                                      {"pakai", _att("pakai")}
                                  }
                                  If chkOk.Checked <> _menang Then Throw New BikaException("Hasil yang dilaporkan harus sesuai hasil percobaan final (" & If(_menang, "berhasil", "gagal") & "). Ulangi simulasi bila perlu.")
                                  Dim r = Await Rpc("api_selesai", "p_misi", _misiId, "p_hasil", h)
                                  If _kelas = "unknown" Then Info("Hasil undian sistem: status akhir " & r("status").ToString())
                              End Function)
        If ok Then DialogResult = DialogResult.OK
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        DialogResult = DialogResult.Cancel
    End Sub
End Class
