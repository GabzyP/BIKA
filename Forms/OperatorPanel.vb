Imports System.Text.Json.Nodes

Public Class OperatorPanel
    Private gejala As New List(Of CheckBox)
    Private seq As Integer

    Private Async Sub OperatorPanel_Load(sender As Object, e As EventArgs) Handles Me.Load
        StyleGrid(gMisi)
        StyleTab(tabMain)
        cStatus.Items.AddRange({"", "Whisper", "Unleashed", "Salvation", "Exorcise", "Contain", "Death", "Dibatalkan"})
        cTier.Items.AddRange({"", "1", "2", "3", "4", "5"})
        cStatus.SelectedIndex = 0 : cTier.SelectedIndex = 0
        Await Guard(AddressOf Init)
    End Sub

    Private Async Function Init() As Task
        Dim faktor = Await ListAsync("faktor")
        Dim vp = New DataView(faktor, "kategori='properti'", "poin", DataViewRowState.CurrentRows).ToTable()
        cProp.DataSource = vp : cProp.DisplayMember = "label" : cProp.ValueMember = "kode"
        pnlGejala.Controls.Clear()
        gejala.Clear()
        For Each r As DataRow In faktor.Select("kategori='gejala'", "poin")
            Dim c As New CheckBox With {
                .Text     = $"{r("label")} (+{r("poin")})",
                .Tag      = r("kode").ToString(),
                .AutoSize = True,
                .ForeColor = Color.FromArgb(241, 245, 249),
                .Font     = New Font("Segoe UI", 9.5),
                .Margin   = New Padding(2, 4, 2, 4)
            }
            AddHandler c.CheckedChanged, Async Sub(s, e) Await Guard(AddressOf UpdatePreview)
            gejala.Add(c)
            pnlGejala.Controls.Add(c)
        Next
        Dim katalog = Await ListAsync("katalog")
        cEnt.DataSource = katalog : cEnt.DisplayMember = "label" : cEnt.ValueMember = "id"
        Await UpdatePreview()
        Await LoadMisi()
    End Function

    Private Function Pilihan() As List(Of String)
        Return gejala.Where(Function(c) c.Checked).Select(Function(c) CStr(c.Tag)).ToList()
    End Function

    Private Async Sub tbPanik_ValueChanged(sender As Object, e As EventArgs) Handles tbPanik.ValueChanged
        lblPanik.Text = $"{tbPanik.Value} / 10 (+{tbPanik.Value * 2} poin)"
        Await Guard(AddressOf UpdatePreview)
    End Sub

    Private Async Sub cProp_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cProp.SelectedIndexChanged
        Await Guard(AddressOf UpdatePreview)
    End Sub

    Private Async Sub cEnt_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cEnt.SelectedIndexChanged
        Await Guard(AddressOf UpdatePreview)
    End Sub

    Private Async Function UpdatePreview() As Task
        If cProp.SelectedValue Is Nothing OrElse cEnt.SelectedValue Is Nothing Then Return
        Dim tiket = Threading.Interlocked.Increment(seq)
        Dim h = Await Rpc("api_preview", "p_gejala", Pilihan(), "p_katalog", Convert.ToInt32(cEnt.SelectedValue), "p_properti", CStr(cProp.SelectedValue), "p_panik", tbPanik.Value)
        If tiket <> seq Then Return
        Dim est = h("estimasi")
        Dim sb As New Text.StringBuilder()
        sb.AppendLine($"TIER {h("tier")} - {h("label")}")
        sb.AppendLine(h("alasan").ToString())
        sb.AppendLine($"Syarat agen: level {h("level_min")}+")
        If CBool(h("darurat").ToString()) Then sb.AppendLine("** Biaya darurat berlaku (kepanikan tinggi) **")
        sb.AppendLine()
        sb.AppendLine($"Tarif dasar jasa : {Rp(CDec(est("tarif").ToString()))}")
        sb.AppendLine($"Biaya analisis   : {Rp(CDec(est("analisis").ToString()))}")
        sb.AppendLine($"Biaya darurat    : {Rp(CDec(est("darurat").ToString()))}")
        sb.AppendLine($"Estimasi barang  : {Rp(CDec(est("barang").ToString()))}")
        sb.AppendLine($"ESTIMASI TOTAL   : {Rp(CDec(est("total").ToString()))}")
        sb.AppendLine($"Uang muka        : {Rp(CDec(est("uang_muka").ToString()))}")
        sb.AppendLine()
        sb.AppendLine("Syarat K3 & stok:")
        For Each k In h("k3").AsArray()
            Dim ok = CBool(k("cukup").ToString())
            sb.AppendLine($"  [{If(ok, "OK", "KURANG")}] {k("item")} - butuh {k("qty")}, tersedia {k("tersedia")}")
        Next
        preview.Text = sb.ToString()
    End Function

    Private Async Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Await Guard(AddressOf SimpanLaporan)
    End Sub

    Private Async Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        Await Guard(AddressOf LoadMisi)
    End Sub

    Private Async Sub btnTugaskan_Click(sender As Object, e As EventArgs) Handles btnTugaskan.Click
        Await Guard(AddressOf Tugaskan)
    End Sub

    Private Async Sub btnBatalkan_Click(sender As Object, e As EventArgs) Handles btnBatalkan.Click
        Await Guard(AddressOf Batalkan)
    End Sub

    Private Async Function SimpanLaporan() As Task
        If tKlien.Text.Trim() = "" OrElse tKlien.Text = tKlien.Watermark Then Throw New BikaException("Nama klien wajib diisi.")
        If tProp.Text.Trim() = "" OrElse tProp.Text = tProp.Watermark Then Throw New BikaException("Nama properti wajib diisi.")
        If cProp.SelectedValue Is Nothing Then Throw New BikaException("Pilih jenis properti.")
        If cEnt.SelectedValue Is Nothing Then Throw New BikaException("Pilih dugaan entitas.")
        Dim r = Await Rpc("api_laporan_buat", "p_klien", tKlien.Text, "p_kontak", tKontak.Text,
                          "p_properti", tProp.Text, "p_alamat", tAlamat.Text,
                          "p_jenis", CStr(cProp.SelectedValue), "p_katalog", Convert.ToInt32(cEnt.SelectedValue),
                          "p_panik", tbPanik.Value, "p_gejala", Pilihan(), "p_deskripsi", tDesk.Text)
        Info($"Laporan tersimpan (misi #{r("misi_id")}, Tier {r("tier")}). Lanjutkan dengan menugaskan agen di tab Daftar Misi.")
        tKlien.Text = "" : tKontak.Text = "" : tProp.Text = "" : tAlamat.Text = "" : tDesk.Text = ""
        For Each c In gejala
            c.Checked = False
        Next
        tbPanik.Value = 5
        Await LoadMisi()
    End Function

    Private Async Function LoadMisi() As Task
        Dim dt = Await ListAsync("misi", "status", cStatus.Text, "tier", cTier.Text, "q", tCari.Text.Trim(),
            "dari", If(dDari.Checked, dDari.Value.ToString("yyyy-MM-dd"), ""), "sampai", If(dSampai.Checked, dSampai.Value.ToString("yyyy-MM-dd"), ""), "aktif", chkAktif.Checked)
        Bind(gMisi, dt)
    End Function

    Private Async Function Tugaskan() As Task
        Dim row = SelRow(gMisi)
        Dim id = Convert.ToInt32(row("id"))
        Dim st = CellText(row, "status")
        If st <> "Whisper" AndAlso st <> "Unleashed" Then Throw New BikaException("Hanya misi berstatus Whisper/Unleashed yang dapat ditugaskan.")
        Dim an = Await ListAsync("analisis", "misi_id", id)
        If an.Rows.Count = 0 Then Throw New BikaException("Analisis tidak ditemukan.")
        Dim a = an.Rows(0)
        Dim agenDt = Await ListAsync("agen_cocok", "tier", Convert.ToInt32(a("tier")))
        Using d As New DlgForm($"Penugasan misi #{id}", 640, 620)
            Dim lblRingkas As New Label With {.AutoSize = True, .MaximumSize = New Size(580, 0), .Font = New Font("Segoe UI", 10), .ForeColor = Color.FromArgb(241, 245, 249)}
            Dim est = JsonNode.Parse(a("estimasi").ToString())
            Dim total = CDec(est("total").ToString()), um = CDec(est("uang_muka").ToString())
            lblRingkas.Text = $"{a("alasan")}{vbCrLf}Syarat: agen level {a("level_min")}+{vbCrLf}Estimasi: {Rp(total)}{vbCrLf}Risiko K3: {If(CellText(row, "risiko") = "", "-", CellText(row, "risiko"))}"
            Dim cA = Combo("Agen (sesuai level & ketersediaan)", 580)
            cA.DataSource = agenDt : cA.DisplayMember = "label" : cA.ValueMember = "id"
            Dim tUm = Txt("Uang muka diterima", 580)
            tUm.Text = um.ToString("0") : tUm.ForeColor = Color.FromArgb(241, 245, 249)
            Dim tAl = Txt("Alasan (wajib untuk penugasan ulang)", 580)
            d.Body.Controls.AddRange(New Control() {lblRingkas, cA, tUm, tAl})
            d.OkAction = Async Function()
                             Dim res = Await Rpc("api_tugaskan", "p_misi", id, "p_agen", ComboVal(cA), "p_uang_muka", Num(tUm.Text, "Uang muka"), "p_alasan", tAl.Text)
                             If res("peringatan") IsNot Nothing Then Info("PERINGATAN K3: " & res("peringatan").ToString())
                         End Function
            If d.ShowDialog() = DialogResult.OK Then Await LoadMisi()
        End Using
    End Function

    Private Async Function Batalkan() As Task
        Dim row = SelRow(gMisi)
        Dim a = Ask("Pembatalan administratif", "Alasan pembatalan")
        If a Is Nothing Then Return
        Await Rpc("api_batalkan", "p_misi", Convert.ToInt32(row("id")), "p_alasan", a(0))
        Await LoadMisi()
    End Function
End Class
