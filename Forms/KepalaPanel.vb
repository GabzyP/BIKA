Imports MaterialSkin.Controls
Imports System.Text.Json
Imports System.Text.Json.Nodes

Public Class KepalaPanel
    Private ReadOnly pk As New Dictionary(Of String, String()) From {{"katalog_anomali", {"id"}}, {"item", {"id"}}, {"agen", {"id"}}, {"konfigurasi", {"kunci"}}, {"faktor_skor", {"kategori", "kode"}}, {"tier_config", {"tier"}}}
    Private ReadOnly serial As New HashSet(Of String) From {"katalog_anomali", "item", "agen"}
    Private tabelKarantina As DataTable
    Private selTerpilih As PrisonCellCard

    Public Sub New()
        InitializeComponent()
        kKasus.SetTitle("Total Kasus", GameTheme.Teal)
        kWinrate.SetTitle("Winrate", GameTheme.Amber)
        kUntung.SetTitle("Keuntungan", GameTheme.Teal)

        cTabel.Items.AddRange({"item", "katalog_anomali", "agen", "faktor_skor", "tier_config", "konfigurasi"})
        cTabel.SelectedIndex = 0
        cLap.Items.AddRange({"laporan_kasus", "laporan_keuangan", "laporan_stok", "laporan_agen", "pengguna", "koleksi"})
        cLap.SelectedIndex = 0

        GameGridStyle.Terapkan(gInv)
        GameGridStyle.Terapkan(gMaster)
        GameGridStyle.Terapkan(gLap)
        GameGridStyle.Terapkan(gAudit)

        If Not DesignMode Then
            Dim bgMarkas = GameAssets.Markas()
            If bgMarkas IsNot Nothing Then headerMarkas.BackgroundImage = bgMarkas
            Dim bgKar = GameAssets3.RuangKarantina()
            If bgKar IsNot Nothing Then headerKarantina.BackgroundImage = bgKar
        End If
    End Sub

    Private Async Sub KepalaPanel_Load(sender As Object, e As EventArgs) Handles Me.Load
        If DesignMode Then Return
        Await Guard(AddressOf LoadDashboard)
        Await Guard(AddressOf LoadKarantina)
        Await Guard(AddressOf LoadKoleksi)
        Await Guard(AddressOf LoadInv)
        Await Guard(AddressOf LoadMaster)
        tmr.Start()
    End Sub

    Private Async Sub tmr_Tick(sender As Object, e As EventArgs) Handles tmr.Tick
        If tabControl.SelectedTab IsNot Nothing AndAlso tabControl.SelectedTab.Text.StartsWith("Karantina") Then
            Await Guard(AddressOf LoadKarantina)
        End If
    End Sub

    Private Async Sub tabControl_SelectedIndexChanged(sender As Object, e As EventArgs) Handles tabControl.SelectedIndexChanged
        If tabControl.SelectedTab Is Nothing Then Return
        Dim n = tabControl.SelectedTab.Text
        If n = "Dashboard" Then Await Guard(AddressOf LoadDashboard)
        If n = "Koleksi" Then Await Guard(AddressOf LoadKoleksi)
        If n = "Audit" Then Await Guard(AddressOf LoadAudit)
        If n.StartsWith("Pembayaran") Then Await Guard(AddressOf LoadInv)
    End Sub

    Private Async Sub btnSegarDash_Click(sender As Object, e As EventArgs) Handles btnSegarDash.Click
        Await Guard(AddressOf LoadDashboard)
    End Sub

    Private Async Sub btnSegarKar_Click(sender As Object, e As EventArgs) Handles btnSegarKar.Click
        Await Guard(AddressOf LoadKarantina)
    End Sub

    Private Async Sub btnSegarKoleksi_Click(sender As Object, e As EventArgs) Handles btnSegarKoleksi.Click
        Await Guard(AddressOf LoadKoleksi)
    End Sub

    Private Async Sub btnRehab_Click(sender As Object, e As EventArgs) Handles btnRehab.Click
        Await Guard(AddressOf Rehab)
    End Sub

    Private Async Sub btnSegel_Click(sender As Object, e As EventArgs) Handles btnSegel.Click
        Await Guard(AddressOf Segel)
    End Sub

    Private Async Sub btnSegarInv_Click(sender As Object, e As EventArgs) Handles btnSegarInv.Click
        Await Guard(AddressOf LoadInv)
    End Sub

    Private Async Sub btnLunas_Click(sender As Object, e As EventArgs) Handles btnLunas.Click
        Await Guard(AddressOf Lunas)
    End Sub

    Private Async Sub btnCetakInvoice_Click(sender As Object, e As EventArgs) Handles btnCetakInvoice.Click
        Await Guard(AddressOf CetakInvoice)
    End Sub

    Private Async Sub btnCetakSertifikat_Click(sender As Object, e As EventArgs) Handles btnCetakSertifikat.Click
        Await Guard(AddressOf CetakSertifikat)
    End Sub

    Private Async Sub btnMuatMaster_Click(sender As Object, e As EventArgs) Handles btnMuatMaster.Click
        Await Guard(AddressOf LoadMaster)
    End Sub

    Private Async Sub btnTambahMaster_Click(sender As Object, e As EventArgs) Handles btnTambahMaster.Click
        Await Guard(Function() EditMaster(False))
    End Sub

    Private Async Sub btnUbahMaster_Click(sender As Object, e As EventArgs) Handles btnUbahMaster.Click
        Await Guard(Function() EditMaster(True))
    End Sub

    Private Async Sub btnTampilLap_Click(sender As Object, e As EventArgs) Handles btnTampilLap.Click
        Await Guard(AddressOf LoadLap)
    End Sub

    Private Async Sub btnEksporLap_Click(sender As Object, e As EventArgs) Handles btnEksporLap.Click
        Await Guard(Function() CsvService.Export(gLap, cLap.Text))
    End Sub

    Private Async Sub btnSegarAudit_Click(sender As Object, e As EventArgs) Handles btnSegarAudit.Click
        Await Guard(AddressOf LoadAudit)
    End Sub

    Private Async Function LoadDashboard() As Task
        Dim dt = Await ListAsync("ringkasan")
        If dt.Rows.Count > 0 Then
            Dim r = dt.Rows(0)
            kKasus.SetValue(GameTheme.SafeInt(r, "kasus").ToString(), "")
            Dim contain = GameTheme.SafeInt(r, "contain")
            Dim death = GameTheme.SafeInt(r, "death")
            Dim totalSelesai = contain + death
            Dim winrateTeks = If(totalSelesai = 0, "—", $"{Math.Round(contain * 100.0 / totalSelesai)}%")
            kWinrate.SetValue(winrateTeks, "")
            kUntung.SetValue(Rp(GameTheme.SafeNum(r, "keuntungan")), "", GameTheme.Teal)
        End If
    End Function

    Private Async Function LoadKarantina() As Task
        Await Rpc("api_rehab_sweep")
        tabelKarantina = Await ListAsync("karantina")
        selTerpilih = Nothing
        tblSel.SuspendLayout()
        tblSel.Controls.Clear()
        For i = 1 To 6
            Dim rw As DataRow = Nothing
            If tabelKarantina IsNot Nothing AndAlso tabelKarantina.Rows.Count > 0 Then
                If tabelKarantina.Columns.Contains("sel_no") Then
                    Dim rows = tabelKarantina.Select("sel_no = " & i)
                    If rows.Length > 0 Then rw = rows(0)
                ElseIf i - 1 < tabelKarantina.Rows.Count Then
                    rw = tabelKarantina.Rows(i - 1)
                End If
            End If
            Dim cell As New PrisonCellCard(i, rw)
            AddHandler cell.Dipilih, AddressOf SelDipilih
            tblSel.Controls.Add(cell, (i - 1) Mod 3, (i - 1) \ 3)
        Next
        tblSel.ResumeLayout()
    End Function

    Private Async Function LoadKoleksi() As Task
        Dim koleksi = Await ListAsync("koleksi")
        Dim totalSlots = Math.Max(12, koleksi.Rows.Count)
        papanKoleksi.SuspendLayout()
        papanKoleksi.Controls.Clear()
        For i = 0 To totalSlots - 1
            Dim rw As DataRow = If(i < koleksi.Rows.Count, koleksi.Rows(i), Nothing)
            papanKoleksi.Controls.Add(New KoleksiSlotCard(i + 1, rw))
        Next
        papanKoleksi.ResumeLayout()
        lblInfoKoleksi.Text = $"Rak Koleksi Jinak  •  {koleksi.Rows.Count} / {totalSlots} slot terisi"
    End Function

    Private Sub SelDipilih(card As PrisonCellCard)
        If selTerpilih IsNot Nothing Then selTerpilih.Terpilih = False
        selTerpilih = card
        card.Terpilih = True
    End Sub

    Private Function SelectedKarantinaRowView() As DataRowView
        If selTerpilih Is Nothing OrElse tabelKarantina Is Nothing Then Throw New BikaException("Pilih satu kotak sel pada karantina terlebih dahulu.")
        If Not selTerpilih.Terisi Then Throw New BikaException($"Sel #{selTerpilih.SelNo} sedang kosong.")
        Dim dv As New DataView(tabelKarantina, $"id = {selTerpilih.EntitasId}", "", DataViewRowState.CurrentRows)
        If dv.Count = 0 Then Throw New BikaException("Entitas yang dipilih sudah tidak ada. Segarkan karantina.")
        Return dv(0)
    End Function

    Private Async Function Rehab() As Task
        Dim r = SelectedKarantinaRowView()
        Await Rpc("api_rehab_mulai", "p_entitas", Convert.ToInt32(r("id")))
        Await LoadKarantina()
    End Function

    Private Async Function Segel() As Task
        Dim r = SelectedKarantinaRowView()
        Await Rpc("api_segel_ulang", "p_entitas", Convert.ToInt32(r("id")))
        Await LoadKarantina()
    End Function

    Private Async Function LoadInv() As Task
        Bind(gInv, Await ListAsync("invoice_list"))
    End Function

    Private Async Function Lunas() As Task
        Dim r = SelRow(gInv)
        If MessageBox.Show($"Catat pelunasan {CellText(r, "nomor")} sebesar {Rp(r("sisa"))}?", "Konfirmasi", MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return
        Dim res = Await Rpc("api_bayar_lunas", "p_misi", Convert.ToInt32(r("misi_id")), "p_metode", "Transfer")
        Info("Pembayaran tercatat." & If(res("sertifikat") IsNot Nothing, " Sertifikat " & res("sertifikat").ToString() & " siap dicetak.", ""))
        Await LoadInv()
    End Function

    Private Async Function Detail(misi As Integer) As Task(Of JsonNode)
        Dim n = Await Rpc("api_list", "p_nama", "invoice_detail", "p_args", Params("misi_id", misi))
        Return n.AsArray()(0)
    End Function

    Private Async Function CetakInvoice() As Task
        Dim r = SelRow(gInv)
        Dim d = Await Detail(Convert.ToInt32(r("misi_id")))
        Using sfd As New SaveFileDialog With {.Filter = "PDF|*.pdf", .FileName = CellText(r, "nomor") & ".pdf"}
            If sfd.ShowDialog() <> DialogResult.OK Then Return
            PdfService.Invoice(sfd.FileName, d)
            Process.Start(New ProcessStartInfo(sfd.FileName) With {.UseShellExecute = True})
        End Using
    End Function

    Private Async Function CetakSertifikat() As Task
        Dim r = SelRow(gInv)
        Dim d = Await Detail(Convert.ToInt32(r("misi_id")))
        If d("sertifikat_nomor") Is Nothing Then Throw New BikaException("Sertifikat hanya terbit untuk misi berstatus Contain yang invoice-nya sudah lunas.")
        Using sfd As New SaveFileDialog With {.Filter = "PDF|*.pdf", .FileName = d("sertifikat_nomor").ToString() & ".pdf"}
            If sfd.ShowDialog() <> DialogResult.OK Then Return
            PdfService.Sertifikat(sfd.FileName, d)
            Process.Start(New ProcessStartInfo(sfd.FileName) With {.UseShellExecute = True})
        End Using
    End Function

    Private Async Function LoadMaster() As Task
        Bind(gMaster, Await ListAsync(If(cTabel.Text = "item", "item", MasterList(cTabel.Text))))
    End Function

    Private Function MasterList(tabel As String) As String
        Select Case tabel
            Case "katalog_anomali" : Return "katalog"
            Case "faktor_skor" : Return "faktor"
            Case "tier_config" : Return "tier"
            Case "konfigurasi" : Return "config"
            Case Else : Return tabel
        End Select
    End Function

    Private Async Function EditMaster(edit As Boolean) As Task
        Dim tabel = cTabel.Text
        Dim dt = CType(gMaster.DataSource, DataTable)
        If dt Is Nothing OrElse dt.Columns.Count = 0 Then Throw New BikaException("Tabel kosong: tambahkan lewat SQL Editor atau muat ulang.")
        Dim row As DataRowView = If(edit, SelRow(gMaster), Nothing)
        Dim skip = {"stok_tersedia", "stok_dipinjam", "label", "dibuat_at", "total"}
        Using d As New DlgForm((If(edit, "Ubah ", "Tambah ")) & tabel, 600, 720)
            Dim boxes As New Dictionary(Of String, Control)
            For Each c As DataColumn In dt.Columns
                If skip.Contains(c.ColumnName) OrElse (tabel = "katalog_anomali" AndAlso c.ColumnName = "label") Then Continue For
                If Not edit AndAlso serial.Contains(tabel) AndAlso c.ColumnName = "id" Then Continue For
                Dim isKey = pk(tabel).Contains(c.ColumnName)
                If c.DataType Is GetType(Boolean) Then
                    Dim cb As New MaterialCheckbox With {.Text = c.ColumnName, .AutoSize = True, .Checked = edit AndAlso Not IsDBNull(row(c.ColumnName)) AndAlso CBool(row(c.ColumnName))}
                    If Not edit Then cb.Checked = True
                    boxes(c.ColumnName) = cb : d.Body.Controls.Add(cb)
                Else
                    Dim tb = Txt(c.ColumnName & If(isKey, " (kunci)", ""), 540)
                    If edit Then tb.Text = CellText(row, c.ColumnName)
                    If edit AndAlso isKey Then tb.Enabled = False
                    boxes(c.ColumnName) = tb : d.Body.Controls.Add(tb)
                End If
            Next
            d.OkAction = Async Function()
                             Dim data As New Dictionary(Of String, Object)
                             For Each kv In boxes
                                 Dim col = dt.Columns(kv.Key)
                                 If TypeOf kv.Value Is MaterialCheckbox Then
                                     data(kv.Key) = CType(kv.Value, MaterialCheckbox).Checked
                                     Continue For
                                 End If
                                 Dim s = CType(kv.Value, MaterialTextBox2).Text.Trim()
                                 If s = "" Then
                                     If pk(tabel).Contains(kv.Key) Then Throw New BikaException("Kolom kunci " & kv.Key & " wajib diisi.")
                                     data(kv.Key) = Nothing
                                 ElseIf col.DataType Is GetType(Decimal) Then
                                     data(kv.Key) = Num(s, kv.Key)
                                 ElseIf s.StartsWith("[") OrElse s.StartsWith("{") Then
                                     data(kv.Key) = JsonSerializer.Deserialize(Of JsonElement)(s)
                                 Else
                                     data(kv.Key) = s
                                 End If
                             Next
                             If edit AndAlso serial.Contains(tabel) Then data("id") = Convert.ToInt32(row("id"))
                             Await Rpc("api_master_simpan", "p_tabel", tabel, "p_data", data)
                         End Function
            If d.ShowDialog() = DialogResult.OK Then Await LoadMaster()
        End Using
    End Function

    Private Async Function LoadLap() As Task
        Bind(gLap, Await ListAsync(cLap.Text))
    End Function

    Private Async Function LoadAudit() As Task
        Bind(gAudit, Await ListAsync("audit"))
    End Function

    Private Class PrisonCellCard
        Inherits GamePanel
        Public ReadOnly SelNo As Integer
        Public ReadOnly EntitasId As Integer
        Public ReadOnly Terisi As Boolean
        Private _terpilih As Boolean
        Private ReadOnly warnaDasar As Color

        Public Event Dipilih(card As PrisonCellCard)

        <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
        Public Property Terpilih As Boolean
            Get
                Return _terpilih
            End Get
            Set(value As Boolean)
                _terpilih = value
                WarnaBorder = If(_terpilih, GameTheme.Teal, warnaDasar)
                TebalBorder = If(_terpilih, 2.5F, 1.5F)
                Invalidate()
            End Set
        End Property

        Public Sub New(noSel As Integer, r As DataRow)
            SelNo = noSel
            Terisi = (r IsNot Nothing)
            Dock = DockStyle.Fill
            Margin = New Padding(8)
            Padding = New Padding(8)
            Radius = 10
            BackColor = Color.FromArgb(18, 24, 29)
            Cursor = Cursors.Hand

            Dim segelPct As Double = If(Terisi, CDbl(GameTheme.SafeNum(r, "segel_persen")), 0)
            Dim kritis = Terisi AndAlso segelPct < 25
            warnaDasar = If(kritis, GameTheme.Merah, GameTheme.Garis)
            WarnaBorder = warnaDasar
            TebalBorder = If(kritis, 2.0F, 1.5F)

            Dim lblNo As New Label With {
                .Text = $"SEL #{noSel}",
                .Dock = DockStyle.Top,
                .Height = 22,
                .Font = GameTheme.FontIsi(9.5F, True),
                .ForeColor = If(Terisi, If(kritis, GameTheme.Merah, GameTheme.Teal), GameTheme.TeksRedup),
                .BackColor = Color.Transparent
            }

            Dim pic As New PictureBox With {
                .Dock = DockStyle.Fill,
                .BackColor = Color.FromArgb(10, 14, 17),
                .SizeMode = If(Terisi, PictureBoxSizeMode.Zoom, PictureBoxSizeMode.StretchImage)
            }
            If Terisi Then
                EntitasId = GameTheme.SafeInt(r, "id")
                Dim img = GameAssets.ForClass(GameTheme.SafeText(r, "kelas"))
                If img IsNot Nothing Then pic.Image = img
                AddHandler pic.Paint, Sub(s, e)
                                          Using br As New SolidBrush(Color.FromArgb(165, 10, 14, 18)), pen As New Pen(Color.FromArgb(200, 45, 58, 66), 1)
                                              Dim cols = 5
                                              Dim stepW = pic.Width / (cols + 1)
                                              For idx = 1 To cols
                                                  Dim x = CInt(idx * stepW) - 3
                                                  e.Graphics.FillRectangle(br, x, 0, 6, pic.Height)
                                                  e.Graphics.DrawRectangle(pen, x, 0, 6, pic.Height)
                                              Next
                                          End Using
                                      End Sub
            Else
                Dim kosongImg = GameAssets.SelKosong()
                If kosongImg IsNot Nothing Then pic.Image = kosongImg
            End If

            Dim pnlBawah As New Panel With {.Dock = DockStyle.Bottom, .Height = 54, .BackColor = Color.Transparent, .Padding = New Padding(0, 4, 0, 0)}
            Dim lblNama As New Label With {
                .Text = If(Terisi, GameTheme.SafeText(r, "nama"), "SEL KOSONG"),
                .Dock = DockStyle.Top,
                .Height = 20,
                .Font = GameTheme.FontIsi(10.0F, True),
                .ForeColor = If(Terisi, GameTheme.Teks, GameTheme.TeksRedup),
                .BackColor = Color.Transparent,
                .AutoEllipsis = True
            }
            Dim statusTeks = ""
            If Terisi Then
                Dim st = GameTheme.SafeText(r, "status")
                Dim rehab = If(r.Table.Columns.Contains("rehab_persen") AndAlso Not IsDBNull(r("rehab_persen")), $" • Rehab {CInt(r("rehab_persen"))}%", "")
                statusTeks = $"Segel {CInt(segelPct)}% • {st}{rehab}"
            End If
            Dim lblStatus As New Label With {
                .Text = statusTeks,
                .Dock = DockStyle.Top,
                .Height = 16,
                .Font = GameTheme.FontKecil(8.5F),
                .ForeColor = If(kritis, GameTheme.Merah, GameTheme.TeksRedup),
                .BackColor = Color.Transparent
            }
            Dim bar As New GameBar With {
                .Dock = DockStyle.Bottom,
                .Height = 12,
                .TampilTeks = False,
                .Persen = segelPct,
                .WarnaIsi = If(kritis, GameTheme.Merah, GameTheme.Teal),
                .Visible = Terisi
            }
            pnlBawah.Controls.Add(bar)
            pnlBawah.Controls.Add(lblStatus)
            pnlBawah.Controls.Add(lblNama)

            Controls.Add(pic)
            Controls.Add(pnlBawah)
            Controls.Add(lblNo)

            Dim klik As EventHandler = Sub(s, e) RaiseEvent Dipilih(Me)
            AddHandler Me.Click, klik
            For Each c As Control In New Control() {lblNo, pic, pnlBawah, lblNama, lblStatus, bar}
                AddHandler c.Click, klik
            Next
        End Sub
    End Class

    Private Class KoleksiSlotCard
        Inherits GamePanel

        Public Sub New(slotNo As Integer, r As DataRow)
            Dim terisi = (r IsNot Nothing)
            Size = New Size(200, 232)
            Margin = New Padding(8)
            Padding = New Padding(8)
            Radius = 10
            BackColor = Color.FromArgb(18, 24, 29)

            Dim tier = If(terisi, GameTheme.SafeInt(r, "tier"), 0)
            WarnaBorder = If(terisi, GameTheme.TierColor(tier), GameTheme.Garis)
            TebalBorder = If(terisi, 1.5F, 1.0F)

            Dim lblSlot As New Label With {
                .Text = If(terisi, $"SLOT #{slotNo}  •  TIER {tier}", $"SLOT #{slotNo}"),
                .Dock = DockStyle.Top,
                .Height = 20,
                .Font = GameTheme.FontKecil(8.5F),
                .ForeColor = If(terisi, GameTheme.TierColor(tier), GameTheme.TeksRedup),
                .BackColor = Color.Transparent
            }

            Dim pic As New PictureBox With {
                .Dock = DockStyle.Fill,
                .BackColor = Color.FromArgb(10, 14, 17),
                .SizeMode = If(terisi, PictureBoxSizeMode.Zoom, PictureBoxSizeMode.StretchImage)
            }
            If terisi Then
                Dim img = GameAssets.ForClass(GameTheme.SafeText(r, "kelas"))
                If img IsNot Nothing Then pic.Image = img
            Else
                Dim imgKosong = GameAssets.SlotKosong()
                If imgKosong IsNot Nothing Then pic.Image = imgKosong
            End If

            Dim pnlInfo As New Panel With {.Dock = DockStyle.Bottom, .Height = 44, .BackColor = Color.Transparent, .Padding = New Padding(0, 4, 0, 0)}
            Dim lblNama As New Label With {
                .Text = If(terisi, GameTheme.SafeText(r, "nama"), "SLOT KOSONG"),
                .Dock = DockStyle.Top,
                .Height = 20,
                .Font = GameTheme.FontIsi(10.0F, True),
                .ForeColor = If(terisi, GameTheme.Teks, GameTheme.TeksRedup),
                .BackColor = Color.Transparent,
                .AutoEllipsis = True
            }
            Dim lblKelas As New Label With {
                .Text = If(terisi, $"Kelas: {GameTheme.SafeText(r, "kelas").ToUpper()}", "Menunggu entitas jinak"),
                .Dock = DockStyle.Top,
                .Height = 16,
                .Font = GameTheme.FontKecil(8.5F),
                .ForeColor = GameTheme.TeksRedup,
                .BackColor = Color.Transparent
            }
            pnlInfo.Controls.Add(lblKelas)
            pnlInfo.Controls.Add(lblNama)

            Controls.Add(pic)
            Controls.Add(pnlInfo)
            Controls.Add(lblSlot)
        End Sub
    End Class
End Class
