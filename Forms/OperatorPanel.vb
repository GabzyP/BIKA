Imports MaterialSkin.Controls
Imports System.Globalization
Imports System.Text.Json.Nodes
Imports System.Text.RegularExpressions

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

        Dim currentAgenId As Integer = 0
        If row.Row.Table.Columns.Contains("agen_id") AndAlso Not IsDBNull(row("agen_id")) Then
            currentAgenId = Convert.ToInt32(row("agen_id"))
        End If
        Dim currentAgenNama = If(row.Row.Table.Columns.Contains("agen"), CellText(row, "agen").Trim(), "")

        Using d As New DlgForm($"Penugasan misi #{id}", 760, 660)
            d.Body.Padding = New Padding(16, 10, 16, 10)
            Dim contentW = 712

            ' 1. Blok ringkasan misi
            Dim est = JsonNode.Parse(a("estimasi").ToString())
            Dim total = CDec(est("total").ToString()), um = CDec(est("uang_muka").ToString())
            Dim pnlRingkas As New GamePanel With {
                .Width = contentW,
                .AutoSize = True,
                .BackColor = Color.FromArgb(30, 41, 48),
                .WarnaBorder = GameTheme.Garis,
                .TebalBorder = 1.0F,
                .Radius = 8,
                .Padding = New Padding(12),
                .Margin = New Padding(0, 0, 0, 10)
            }
            Dim lblRingkas As New Label With {
                .AutoSize = True,
                .MaximumSize = New Size(contentW - 24, 0),
                .Font = New Font("Segoe UI", 9.5F),
                .ForeColor = GameTheme.Teks,
                .BackColor = Color.Transparent,
                .Text = $"{a("alasan")}{vbCrLf}Syarat: agen level {a("level_min")}+{vbCrLf}Estimasi budget: {Rp(total)} (jasa {Rp(CDec(est("tarif").ToString()))}, analisis {Rp(CDec(est("analisis").ToString()))}, darurat {Rp(CDec(est("darurat").ToString()))}, barang {Rp(CDec(est("barang").ToString()))}){vbCrLf}Risiko stok K3 saat ini: " & If(CellText(row, "risiko") = "", "-", CellText(row, "risiko"))
            }
            pnlRingkas.Controls.Add(lblRingkas)

            ' 2. Pilih agen (kartu foto)
            Dim lblPilihAgen As New Label With {
                .Text = "PILIH AGEN",
                .AutoSize = True,
                .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
                .ForeColor = GameTheme.Teal,
                .Margin = New Padding(0, 2, 0, 4)
            }
            Dim flAgen As New FlowLayoutPanel With {
                .Width = contentW,
                .Height = 186,
                .AutoScroll = True,
                .WrapContents = True,
                .BackColor = Color.Transparent,
                .Margin = New Padding(0, 0, 0, 10)
            }

            Dim selectedAgenId As Integer = 0
            Dim selectedCard As AgenPilihCard = Nothing
            Dim pilihKartu As Action(Of AgenPilihCard) =
                Sub(card As AgenPilihCard)
                    If selectedCard IsNot Nothing Then selectedCard.Terpilih = False
                    selectedCard = card
                    selectedAgenId = card.AgenId
                    card.Terpilih = True
                End Sub

            For Each ar As DataRow In agenDt.Rows
                Dim card As New AgenPilihCard(ar)
                AddHandler card.Dipilih, Sub(c) pilihKartu(c)
                flAgen.Controls.Add(card)
                If (currentAgenId > 0 AndAlso card.AgenId = currentAgenId) OrElse
                   (currentAgenId = 0 AndAlso currentAgenNama <> "" AndAlso card.NamaAgen.Equals(currentAgenNama, StringComparison.OrdinalIgnoreCase)) Then
                    pilihKartu(card)
                End If
            Next

            ' 3. Blok uang muka besar
            Dim lblUm As New Label With {
                .Text = "UANG MUKA DITERIMA (Rp)",
                .AutoSize = True,
                .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
                .ForeColor = GameTheme.Teal,
                .Margin = New Padding(0, 2, 0, 4)
            }
            Dim pnlUm As New GamePanel With {
                .Size = New Size(contentW, 52),
                .BackColor = Color.FromArgb(24, 33, 39),
                .WarnaBorder = GameTheme.Teal,
                .TebalBorder = 2.0F,
                .Radius = 8,
                .Padding = New Padding(12, 10, 12, 8),
                .Margin = New Padding(0, 0, 0, 10)
            }
            Dim idCulture = CultureInfo.GetCultureInfo("id-ID")
            Dim tUm As New TextBox With {
                .Dock = DockStyle.Fill,
                .BorderStyle = BorderStyle.None,
                .BackColor = Color.FromArgb(24, 33, 39),
                .ForeColor = Color.White,
                .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold),
                .TextAlign = HorizontalAlignment.Center,
                .Text = um.ToString("N0", idCulture)
            }
            AddHandler tUm.KeyPress, Sub(s, e)
                                         If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
                                             e.Handled = True
                                         End If
                                     End Sub
            AddHandler tUm.Enter, Sub(s, e)
                                      tUm.Text = tUm.Text.Replace(".", "").Replace(",", "").Trim()
                                      tUm.SelectAll()
                                  End Sub
            AddHandler tUm.Leave, Sub(s, e)
                                      Dim raw = tUm.Text.Replace(".", "").Replace(",", "").Trim()
                                      Dim val As Decimal
                                      If Decimal.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, val) Then
                                          tUm.Text = val.ToString("N0", idCulture)
                                      End If
                                  End Sub
            pnlUm.Controls.Add(tUm)

            ' 4. Alasan penugasan ulang
            Dim tAl = Txt("Alasan (wajib untuk penugasan ulang)", contentW)
            tAl.Margin = New Padding(0, 2, 0, 0)

            d.Body.Controls.AddRange(New Control() {pnlRingkas, lblPilihAgen, flAgen, lblUm, pnlUm, tAl})

            d.OkAction = Async Function()
                             If selectedAgenId <= 0 Then Throw New BikaException("Pilih satu agen terlebih dahulu.")
                             Dim rawUm = tUm.Text.Replace(".", "").Replace(",", "").Trim()
                             Dim r = Await Rpc("api_tugaskan", "p_misi", id, "p_agen", selectedAgenId, "p_uang_muka", Num(rawUm, "Uang muka"), "p_alasan", tAl.Text)
                             If r("peringatan") IsNot Nothing Then Info("PERINGATAN K3: " & r("peringatan").ToString() & vbCrLf & "Risiko dicatat pada misi.")
                         End Function
            If d.ShowDialog() = DialogResult.OK Then Await missionBoard.MuatUlang()
        End Using
    End Function

    Private Class AgenPilihCard
        Inherits GamePanel
        Public ReadOnly AgenId As Integer
        Public ReadOnly NamaAgen As String
        Public Event Dipilih(card As AgenPilihCard)

        Private ReadOnly pic As New PictureBox
        Private _terpilih As Boolean

        <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
        Public Property Terpilih As Boolean
            Get
                Return _terpilih
            End Get
            Set(value As Boolean)
                _terpilih = value
                BackColor = If(value, Color.FromArgb(26, 40, 46), Color.FromArgb(18, 25, 30))
                WarnaBorder = If(value, GameTheme.Teal, GameTheme.Garis)
                TebalBorder = If(value, 2.5F, 1.0F)
                pic.BackColor = If(value, Color.FromArgb(30, 46, 52), Color.FromArgb(14, 19, 24))
                Invalidate()
            End Set
        End Property

        Public Sub New(r As DataRow)
            AgenId = GameTheme.SafeInt(r, "id")
            Dim lbl = GameTheme.SafeText(r, "label")
            NamaAgen = GameTheme.SafeText(r, "nama")
            If NamaAgen = "" AndAlso lbl <> "" Then
                Dim idx = lbl.IndexOf("("c)
                NamaAgen = If(idx > 0, lbl.Substring(0, idx).Trim(), lbl)
            End If

            Dim lv = GameTheme.SafeInt(r, "level")
            If lv = 0 AndAlso lbl <> "" Then
                Dim m = Regex.Match(lbl, "(?:Lv|Level)\s*(\d+)", RegexOptions.IgnoreCase)
                If m.Success Then Integer.TryParse(m.Groups(1).Value, lv)
            End If

            Dim spes = GameTheme.SafeText(r, "spesialisasi")
            If spes = "" AndAlso lbl <> "" Then
                Dim m = Regex.Match(lbl, "\((?:[^,]+,\s*)?([^)]+)\)")
                If m.Success Then spes = m.Groups(1).Value.Trim()
            End If

            Size = New Size(128, 168)
            Margin = New Padding(5)
            Radius = 10
            BackColor = Color.FromArgb(18, 25, 30)
            WarnaBorder = GameTheme.Garis
            TebalBorder = 1.0F
            Cursor = Cursors.Hand

            pic.Location = New Point(6, 6)
            pic.Size = New Size(116, 100)
            pic.SizeMode = PictureBoxSizeMode.Zoom
            pic.BackColor = Color.FromArgb(14, 19, 24)
            Dim potret = GameAssets3.PotretAgen(AgenId)
            If potret IsNot Nothing Then pic.Image = potret

            Dim badge As New Label With {
                .Text = $"Lv {lv}",
                .AutoSize = True,
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
                .BackColor = Color.FromArgb(215, 13, 18, 22),
                .ForeColor = GameTheme.Teal,
                .Padding = New Padding(5, 2, 5, 2)
            }
            badge.Location = New Point(pic.Right - badge.PreferredWidth - 4, pic.Top + 4)

            Dim lblNama As New Label With {
                .Text = NamaAgen,
                .Location = New Point(6, 110),
                .Size = New Size(116, 22),
                .Font = New Font("Segoe UI", 10.5F, FontStyle.Bold),
                .ForeColor = GameTheme.Teks,
                .TextAlign = ContentAlignment.MiddleCenter,
                .AutoEllipsis = True,
                .BackColor = Color.Transparent
            }

            Dim lblSpes As New Label With {
                .Text = spes,
                .Location = New Point(6, 134),
                .Size = New Size(116, 20),
                .Font = New Font("Segoe UI", 8.5F),
                .ForeColor = GameTheme.TeksRedup,
                .TextAlign = ContentAlignment.MiddleCenter,
                .AutoEllipsis = True,
                .BackColor = Color.Transparent
            }

            Controls.AddRange({pic, badge, lblNama, lblSpes})
            badge.BringToFront()

            AddHandler Me.Click, Sub(s, e) RaiseEvent Dipilih(Me)
            For Each c As Control In Controls
                AddHandler c.Click, Sub(s, e) RaiseEvent Dipilih(Me)
            Next
        End Sub
    End Class

    Private Async Function Batalkan() As Task
        Dim row = missionBoard.SelectedRowView()
        Dim a = Ask("Pembatalan administratif", "Alasan pembatalan")
        If a Is Nothing Then Return
        Await Rpc("api_batalkan", "p_misi", Convert.ToInt32(row("id")), "p_alasan", a(0))
        Await missionBoard.MuatUlang()
    End Function
End Class
