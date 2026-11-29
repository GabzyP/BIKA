Imports MaterialSkin.Controls
Imports System.Text.Json.Nodes

Public Class OperatorPanel
    Private ReadOnly gejala As New List(Of MaterialCheckbox)
    Private seq As Integer

    Public Sub New()
        InitializeComponent()
        If missionBoard Is Nothing Then
            missionBoard = New MissionBoardPanel() With {.Dock = DockStyle.Fill, .Name = "missionBoard"}
            tabMisi.Controls.Add(missionBoard)
        End If
        AddHandler missionBoard.TugaskanDiminta, AddressOf missionBoard_TugaskanDiminta
        AddHandler missionBoard.BatalkanDiminta, AddressOf missionBoard_BatalkanDiminta
    End Sub

    Private Async Sub OperatorPanel_Load(sender As Object, e As EventArgs) Handles Me.Load
        If DesignMode Then Return
        Await Guard(AddressOf Init)
    End Sub

    Private Async Sub tbPanik_ValueChanged(sender As Object, e As EventArgs) Handles tbPanik.ValueChanged
        lblPanik.Text = $"Kepanikan klien: {tbPanik.Value} / 10 (+{tbPanik.Value * 2} poin)"
        If Not IsHandleCreated OrElse DesignMode Then Return
        Await Guard(AddressOf UpdatePreview)
    End Sub

    Private Async Sub Combo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cProp.SelectedIndexChanged, cEnt.SelectedIndexChanged
        If Not IsHandleCreated OrElse DesignMode Then Return
        Await Guard(AddressOf UpdatePreview)
    End Sub

    Private Async Sub btnSimpanLaporan_Click(sender As Object, e As EventArgs) Handles btnSimpanLaporan.Click
        Await Guard(AddressOf SimpanLaporan)
    End Sub

    Private Async Sub missionBoard_TugaskanDiminta(board As MissionBoardPanel)
        Await Guard(AddressOf Tugaskan)
    End Sub

    Private Async Sub missionBoard_BatalkanDiminta(board As MissionBoardPanel)
        Await Guard(AddressOf Batalkan)
    End Sub

    Private Async Function Init() As Task
        Dim faktor = Await ListAsync("faktor")
        Dim vp = New DataView(faktor, "kategori='properti'", "poin", DataViewRowState.CurrentRows).ToTable()
        cProp.DisplayMember = "label"
        cProp.ValueMember = "kode"
        cProp.DataSource = vp
        For Each r As DataRow In faktor.Select("kategori='gejala'", "poin")
            Dim kode = r("kode").ToString()
            Dim card As New GamePanel With {
                .Size = New Size(202, 160),
                .Margin = New Padding(4),
                .Padding = New Padding(6),
                .Radius = 10,
                .BackColor = GameTheme.Panel,
                .Cursor = Cursors.Hand
            }
            Dim pic As New PictureBox With {
                .Dock = DockStyle.Fill,
                .BackColor = Color.FromArgb(10, 14, 17),
                .SizeMode = PictureBoxSizeMode.Zoom
            }
            Dim img = GejalaAssets.ForKode(kode)
            If img IsNot Nothing Then pic.Image = img

            Dim lblInfo As New Label With {
                .Text = $"{r("label")} (+{r("poin")})",
                .Dock = DockStyle.Bottom,
                .Height = 36,
                .Font = GameTheme.FontKecil(8.5F),
                .ForeColor = GameTheme.Teks,
                .BackColor = Color.Transparent,
                .TextAlign = ContentAlignment.MiddleLeft
            }

            Dim c As New MaterialCheckbox With {
                .Text = "",
                .Tag = kode,
                .AutoSize = True,
                .Location = New Point(4, 4),
                .BackColor = Color.FromArgb(210, 13, 18, 22)
            }
            AddHandler c.CheckedChanged, Async Sub(s, e)
                                             card.WarnaBorder = If(c.Checked, GameTheme.Teal, GameTheme.Garis)
                                             card.TebalBorder = If(c.Checked, 2.0F, 1.0F)
                                             card.Invalidate()
                                             Await Guard(AddressOf UpdatePreview)
                                         End Sub
            Dim toggle As EventHandler = Sub(s, e) c.Checked = Not c.Checked
            AddHandler pic.Click, toggle
            AddHandler lblInfo.Click, toggle
            AddHandler card.Click, toggle

            card.Controls.Add(pic)
            card.Controls.Add(lblInfo)
            card.Controls.Add(c)
            c.BringToFront()

            gejala.Add(c)
            flGejala.Controls.Add(card)
        Next

        cEnt.DisplayMember = "label"
        cEnt.ValueMember = "id"
        cEnt.DataSource = Await ListAsync("katalog")

        Await UpdatePreview()
        Await missionBoard.MuatUlang()
    End Function

    Private Function Pilihan() As List(Of String)
        Return gejala.Where(Function(c) c.Checked).Select(Function(c) CStr(c.Tag)).ToList()
    End Function

    Private Async Function UpdatePreview() As Task
        If cProp.SelectedValue Is Nothing OrElse cEnt.SelectedValue Is Nothing Then Return
        Dim tiket = Threading.Interlocked.Increment(seq)
        Dim h = Await Rpc("api_preview", "p_gejala", Pilihan(), "p_katalog", Convert.ToInt32(cEnt.SelectedValue), "p_properti", CStr(cProp.SelectedValue), "p_panik", tbPanik.Value)
        If tiket <> seq Then Return
        Dim e = h("estimasi")
        Dim sb As New Text.StringBuilder()
        sb.AppendLine($"TIER {h("tier")} - {h("label")}")
        sb.AppendLine(h("alasan").ToString())
        sb.AppendLine($"Syarat agen: level {h("level_min")}+")
        If CBool(h("darurat").ToString()) Then sb.AppendLine("** Biaya darurat/ekspres berlaku (kepanikan tinggi) **")
        sb.AppendLine()
        sb.AppendLine()
        sb.AppendLine($"Tarif dasar jasa : {Rp(CDec(e("tarif").ToString()))}")
        sb.AppendLine($"Biaya analisis   : {Rp(CDec(e("analisis").ToString()))}")
        sb.AppendLine($"Biaya darurat    : {Rp(CDec(e("darurat").ToString()))}")
        sb.AppendLine($"Estimasi barang  : {Rp(CDec(e("barang").ToString()))}")
        sb.AppendLine($"ESTIMASI TOTAL   : {Rp(CDec(e("total").ToString()))}")
        sb.AppendLine($"Uang muka        : {Rp(CDec(e("uang_muka").ToString()))}")
        sb.AppendLine()
        sb.AppendLine()
        sb.AppendLine("Syarat K3 & stok:")
        For Each k In h("k3").AsArray()
            sb.AppendLine($"  [{If(CBool(k("cukup").ToString()), "OK", "KURANG")}] {k("item")} - butuh {k("qty")}, tersedia {k("tersedia")}")
        Next
        preview.Text = sb.ToString()
    End Function

    Private Async Function SimpanLaporan() As Task
        Dim r = Await Rpc("api_laporan_buat", "p_klien", tKlien.Text, "p_kontak", tKontak.Text, "p_properti", tProp.Text, "p_alamat", tAlamat.Text,
                          "p_jenis", CStr(cProp.SelectedValue), "p_katalog", ComboVal(cEnt), "p_panik", tbPanik.Value, "p_gejala", Pilihan(), "p_deskripsi", tDesk.Text)
        Info($"Laporan tersimpan (misi #{r("misi_id")}, Tier {r("tier")}). Lanjutkan dengan menugaskan agen di tab Daftar Misi.")
        For Each c As MaterialTextBox2 In New MaterialTextBox2() {tKlien, tKontak, tProp, tAlamat, tDesk}
            c.Text = ""
        Next
        For Each c In gejala
            c.Checked = False
        Next
        Await missionBoard.MuatUlang()
    End Function

    Private Async Function Tugaskan() As Task
        Dim row = missionBoard.SelectedRowView()
        Dim id = Convert.ToInt32(row("id"))
        Dim st = CellText(row, "status")
        If st <> "Whisper" AndAlso st <> "Unleashed" Then Throw New BikaException("Hanya misi berstatus Whisper/Unleashed yang dapat ditugaskan.")
        Dim an = Await ListAsync("analisis", "misi_id", id)
        If an.Rows.Count = 0 Then Throw New BikaException("Analisis tidak ditemukan.")
        Dim a = an.Rows(0)
        Dim agenDt = Await ListAsync("agen_cocok", "tier", Convert.ToInt32(a("tier")))
        Using d As New DlgForm($"Penugasan misi #{id}", 640, 620)
            Dim lblRingkas As New Label With {.AutoSize = True, .MaximumSize = New Size(580, 0), .Font = New Font("Segoe UI", 10)}
            Dim est = JsonNode.Parse(a("estimasi").ToString())
            Dim total = CDec(est("total").ToString()), um = CDec(est("uang_muka").ToString())
            lblRingkas.Text = $"{a("alasan")}{vbCrLf}Syarat: agen level {a("level_min")}+{vbCrLf}Estimasi budget: {Rp(total)} (jasa {Rp(CDec(est("tarif").ToString()))}, analisis {Rp(CDec(est("analisis").ToString()))}, darurat {Rp(CDec(est("darurat").ToString()))}, barang {Rp(CDec(est("barang").ToString()))}){vbCrLf}Risiko stok K3 saat ini: " & If(CellText(row, "risiko") = "", "-", CellText(row, "risiko"))
            Dim cA = Combo("Agen (sesuai level & ketersediaan)", 580)
            cA.DataSource = agenDt : cA.DisplayMember = "label" : cA.ValueMember = "id"
            Dim tUm = Txt("Uang muka diterima (min. sesuai persentase konfigurasi)", 580)
            tUm.Text = um.ToString("0")
            Dim tAl = Txt("Alasan (wajib untuk penugasan ulang)", 580)
            d.Body.Controls.AddRange(New Control() {lblRingkas, cA, tUm, tAl})
            d.OkAction = Async Function()
                             Dim r = Await Rpc("api_tugaskan", "p_misi", id, "p_agen", ComboVal(cA), "p_uang_muka", Num(tUm.Text, "Uang muka"), "p_alasan", tAl.Text)
                             If r("peringatan") IsNot Nothing Then Info("PERINGATAN K3: " & r("peringatan").ToString() & vbCrLf & "Risiko dicatat pada misi.")
                         End Function
            If d.ShowDialog() = DialogResult.OK Then Await missionBoard.MuatUlang()
        End Using
    End Function

    Private Async Function Batalkan() As Task
        Dim row = missionBoard.SelectedRowView()
        Dim a = Ask("Pembatalan administratif", "Alasan pembatalan")
        If a Is Nothing Then Return
        Await Rpc("api_batalkan", "p_misi", Convert.ToInt32(row("id")), "p_alasan", a(0))
        Await missionBoard.MuatUlang()
    End Function
End Class
