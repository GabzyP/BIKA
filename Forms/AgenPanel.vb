Imports System.Globalization
Imports System.Runtime.InteropServices
Imports System.Text.Json.Nodes

Public Class AgenPanel
    <DllImport("uxtheme.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SetWindowTheme(hWnd As IntPtr, pszSubAppName As String, pszSubIdList As String) As Integer
    End Function

    Private tabel As DataTable
    Private kartuTerpilih As AgentMissionCard

    Public Sub New()
        InitializeComponent()
        kTotal.SetTitle("Total Misi Ditugaskan", GameTheme.Teal)
        kAktif.SetTitle("Misi Aktif", GameTheme.Amber)
        kContain.SetTitle("Berhasil (Contain)", GameTheme.Teal)
        kDeath.SetTitle("Gagal (Death)", GameTheme.Merah)
        If Not DesignMode Then
            lblNama.Text = If(String.IsNullOrEmpty(Db.NamaUser), "Agen BIKA", Db.NamaUser)
            lblPeran.Text = $"AGEN LAPANGAN  •  ID Agen #{Db.AgenId}  •  Dek Misi Pribadi"
            Dim potret = GameAssets3.PotretAgen(Db.AgenId)
            If potret IsNot Nothing Then picAvatar.Image = potret
        End If
    End Sub

    Private Async Sub AgenPanel_Load(sender As Object, e As EventArgs) Handles Me.Load
        If DesignMode Then Return
        barisKpi_Resize(barisKpi, EventArgs.Empty)
        Await Guard(AddressOf Reload)
    End Sub

    Private Sub barisKpi_Resize(sender As Object, e As EventArgs) Handles barisKpi.Resize
        btnSegar.Height = kDeath.Height
        btnSegar.Width = Math.Max(140, barisKpi.ClientSize.Width - kDeath.Right - 24)
    End Sub

    Private Async Function Reload() As Task
        tabel = Await ListAsync("misi_agen")
        kartuTerpilih = Nothing
        Dim total = 0, aktif = 0, contain = 0, death = 0
        papan.SuspendLayout()
        papan.Controls.Clear()
        papan.Controls.Add(lblKosong)
        For Each r As DataRow In tabel.Rows
            Dim ditolak = tabel.Columns.Contains("ditolak") AndAlso Not IsDBNull(r("ditolak")) AndAlso CBool(r("ditolak"))
            If ditolak Then Continue For
            total += 1
            Dim st = GameTheme.SafeText(r, "status")
            If st = "Unleashed" OrElse st = "Salvation" OrElse st = "Exorcise" Then aktif += 1
            If st = "Contain" Then contain += 1
            If st = "Death" Then death += 1
            Dim card As New AgentMissionCard(r)
            AddHandler card.Dipilih, AddressOf KartuDipilih
            AddHandler card.TerimaClicked, Async Sub(c) Await Guard(Function() TerimaMisi(c.MissionId, True))
            AddHandler card.TolakClicked, Async Sub(c) Await Guard(Function() TerimaMisi(c.MissionId, False))
            AddHandler card.MintaClicked, Async Sub(c) Await Guard(Function() MintaMisi(c.MissionId))
            AddHandler card.FightClicked, Async Sub(c) Await Guard(Function() SimulasiMisi(c.Row))
            papan.Controls.Add(card)
        Next
        lblKosong.Visible = (total = 0)
        papan.ResumeLayout()
        kTotal.SetValue(total.ToString(), "Sepanjang penugasanmu")
        kAktif.SetValue(aktif.ToString(), "Unleashed / Salvation / Exorcise", If(aktif > 0, GameTheme.Amber, GameTheme.Teks))
        kContain.SetValue(contain.ToString(), "Entitas berhasil dikendalikan")
        kDeath.SetValue(death.ToString(), "Misi yang gagal", If(death > 0, GameTheme.Merah, GameTheme.Teks))
    End Function

    Private Sub KartuDipilih(card As AgentMissionCard)
        If kartuTerpilih IsNot Nothing Then kartuTerpilih.Terpilih = False
        kartuTerpilih = card
        card.Terpilih = True
    End Sub

    Private Async Sub btnSegar_Click(sender As Object, e As EventArgs) Handles btnSegar.Click
        Await Guard(AddressOf Reload)
    End Sub

    Private Async Function TerimaMisi(id As Integer, ok As Boolean) As Task
        Dim alasan As String = ""
        If Not ok Then
            Dim a = Ask("Tolak misi", "Alasan penolakan")
            If a Is Nothing Then Return
            alasan = a(0)
        End If
        Await Rpc("api_terima", "p_misi", id, "p_terima", ok, "p_alasan", alasan)
        Await Reload()
    End Function

    Private Async Function MintaMisi(id As Integer) As Task
        Dim items = Await ListAsync("item")
        Dim an = Await ListAsync("analisis", "misi_id", id)
        Dim k3 = JsonNode.Parse(an.Rows(0)("k3_cek").ToString()).AsArray()
        Dim sorted = New DataView(items, "", "jenis, nama", DataViewRowState.CurrentRows).ToTable()

        Dim danaMisi As Decimal = 0D
        If tabel IsNot Nothing Then
            Dim found = tabel.Select("id = " & id)
            If found.Length > 0 Then danaMisi = GameTheme.SafeNum(found(0), "uang_muka")
        End If
        If danaMisi <= 0D AndAlso an.Rows.Count > 0 AndAlso an.Rows(0).Table.Columns.Contains("estimasi") Then
            Dim est = JsonNode.Parse(an.Rows(0)("estimasi").ToString())
            If est?("uang_muka") IsNot Nothing Then Decimal.TryParse(est("uang_muka").ToString(), danaMisi)
        End If

        Dim idCulture = CultureInfo.GetCultureInfo("id-ID")
        Dim fmtRp = Function(v As Decimal) "Rp " & v.ToString("N0", idCulture)

        Dim cards As New List(Of ItemStepperCard)
        Using d As New DlgForm($"Permintaan logistik - misi #{id}", 1000, 740)
            d.Body.Padding = New Padding(12, 8, 12, 8)
            Dim contentW = 958

            ' Bar dana misi & total permintaan
            Dim pnlDana As New GamePanel With {
                .Size = New Size(contentW, 44),
                .BackColor = GameTheme.Panel,
                .WarnaBorder = GameTheme.Garis,
                .TebalBorder = 1.0F,
                .Radius = 8,
                .Padding = New Padding(14, 10, 14, 10),
                .Margin = New Padding(0, 0, 0, 10)
            }
            Dim lblDana As New Label With {
                .Text = $"Dana misi (uang muka diterima): {fmtRp(danaMisi)}",
                .Dock = DockStyle.Left,
                .AutoSize = True,
                .Font = GameTheme.FontIsi(10.0F, True),
                .ForeColor = GameTheme.Teks,
                .BackColor = Color.Transparent
            }
            Dim lblTotalReq As New Label With {
                .Text = $"Total permintaan: {fmtRp(0D)} (0 item)",
                .Dock = DockStyle.Right,
                .AutoSize = True,
                .Font = GameTheme.FontIsi(10.0F, True),
                .ForeColor = GameTheme.Teal,
                .BackColor = Color.Transparent
            }
            pnlDana.Controls.Add(lblTotalReq)
            pnlDana.Controls.Add(lblDana)
            d.Body.Controls.Add(pnlDana)

            Dim lblKet = Lbl("Syarat Wajib K3 & Meteran Segel otomatis terkunci. Atur jumlah item tambahan menggunakan tombol [−] / [+].")
            lblKet.ForeColor = GameTheme.TeksRedup
            lblKet.MaximumSize = New Size(contentW, 0)
            lblKet.Margin = New Padding(2, 0, 2, 10)
            d.Body.Controls.Add(lblKet)

            Dim flCards As New FlowLayoutPanel With {
                .Size = New Size(contentW, 504),
                .AutoScroll = True,
                .WrapContents = True,
                .BackColor = GameTheme.Bg,
                .Padding = New Padding(4),
                .Margin = New Padding(0)
            }
            AddHandler flCards.HandleCreated, Sub(s, e)
                                                  Try
                                                      SetWindowTheme(flCards.Handle, "DarkMode_Explorer", Nothing)
                                                  Catch
                                                  End Try
                                              End Sub

            Dim updateTotals =
                Sub()
                    Dim totalBiaya As Decimal = 0D
                    Dim totalUnit As Integer = 0
                    Dim jenisDipilih As Integer = 0
                    For Each c In cards
                        If c.Jumlah > 0 Then
                            jenisDipilih += 1
                            totalUnit += c.Jumlah
                            totalBiaya += c.Harga * c.Jumlah
                        End If
                    Next
                    lblTotalReq.Text = $"Total permintaan: {fmtRp(totalBiaya)} ({totalUnit} item)"
                    If danaMisi > 0D AndAlso totalBiaya > danaMisi Then
                        lblTotalReq.ForeColor = GameTheme.Merah
                    Else
                        lblTotalReq.ForeColor = GameTheme.Teal
                    End If
                    d.FooterLeft.Text = $"{jenisDipilih} jenis item dipilih"
                End Sub

            For Each row As DataRow In sorted.Rows
                Dim itemId = Convert.ToInt32(row("id"))
                Dim kodeK3 = GameTheme.SafeText(row, "kode_k3")
                Dim qtyK3 = 0
                For Each k In k3
                    If k("item_id") IsNot Nothing AndAlso itemId = CInt(k("item_id").ToString()) Then
                        qtyK3 = Math.Max(qtyK3, CInt(k("qty").ToString()))
                    End If
                Next
                Dim isMeteran = (kodeK3.ToUpper() = "METERAN")
                Dim terkunci = (qtyK3 > 0) OrElse isMeteran
                Dim awal = If(isMeteran AndAlso qtyK3 = 0, 1, qtyK3)
                Dim card As New ItemStepperCard(row, awal, terkunci)
                AddHandler card.JumlahBerubah, updateTotals
                cards.Add(card)
                flCards.Controls.Add(card)
            Next
            d.Body.Controls.Add(flCards)
            updateTotals()

            d.OkAction = Async Function()
                             Dim arr As New List(Of Object)
                             For Each c In cards
                                 If c.Jumlah > 0 Then
                                     arr.Add(New With {.item_id = c.ItemId, .jumlah = c.Jumlah})
                                 End If
                             Next
                             If arr.Count = 0 Then
                                 Throw New BikaException("Tidak ada item yang dipilih. Tambahkan minimal 1 item terlebih dahulu.")
                             End If
                             Await Rpc("api_minta", "p_misi", id, "p_items", arr)
                         End Function
            If d.ShowDialog() = DialogResult.OK Then
                Info("Permintaan dikirim ke Petugas Logistik.")
                Await Reload()
            End If
        End Using
    End Function

    Private Async Function SimulasiMisi(r As DataRow) As Task
        If GameTheme.SafeText(r, "status") <> "Exorcise" Then Throw New BikaException("Simulasi hanya tersedia setelah perlengkapan diserahkan (status Exorcise).")
        Dim id = Convert.ToInt32(r("id"))
        Dim items = Await ListAsync("item_misi", "misi_id", id)
        Dim cfg = Await ListAsync("config")
        Dim susut As Double = 1.0
        For Each row As DataRow In cfg.Rows
            If row("kunci").ToString() = "segel_susut_per_detik" Then susut = Convert.ToDouble(row("nilai"))
        Next
        Using f As New SimulasiForm(id, Convert.ToInt32(r("tier")), GameTheme.SafeText(r, "dugaan_entitas"), GameTheme.SafeText(r, "kelas"), items, susut)
            f.ShowDialog(Me)
        End Using
        Await Reload()
    End Function

    Private Class ItemStepperCard
        Inherits GamePanel
        Public ReadOnly ItemId As Integer
        Public ReadOnly Terkunci As Boolean
        Public ReadOnly Harga As Decimal
        Public Event JumlahBerubah()

        Private ReadOnly hasStok As Boolean
        Private ReadOnly maxStok As Integer
        Private ReadOnly lblInfo As New Label
        Private ReadOnly lblQty As New Label
        Private ReadOnly btnMinus As New Button
        Private ReadOnly btnPlus As New Button
        Private _jumlah As Integer

        Public ReadOnly Property Jumlah As Integer
            Get
                Return _jumlah
            End Get
        End Property

        Public Sub New(row As DataRow, awal As Integer, locked As Boolean)
            ItemId = GameTheme.SafeInt(row, "id")
            Terkunci = locked
            _jumlah = Math.Max(0, awal)
            hasStok = row.Table.Columns.Contains("stok_tersedia") AndAlso Not IsDBNull(row("stok_tersedia"))
            maxStok = If(hasStok, Math.Max(0, GameTheme.SafeInt(row, "stok_tersedia")), Integer.MaxValue)

            Size = New Size(300, 242)
            Margin = New Padding(5)
            Padding = New Padding(10)
            Radius = 10
            BackColor = GameTheme.Panel
            WarnaBorder = If(locked, GameTheme.Amber, GameTheme.Garis)
            TebalBorder = If(locked, 1.5F, 1.0F)

            Dim nama = GameTheme.SafeText(row, "nama")
            Dim kodeK3 = GameTheme.SafeText(row, "kode_k3")
            Harga = GameTheme.SafeNum(row, "harga")
            If Harga = 0D Then Harga = GameTheme.SafeNum(row, "harga_satuan")
            If Harga = 0D Then Harga = GameTheme.SafeNum(row, "biaya")

            Dim pic As New PictureBox With {
                .Location = New Point(10, 10),
                .Size = New Size(280, 96),
                .SizeMode = PictureBoxSizeMode.Zoom,
                .BackColor = Color.FromArgb(10, 14, 17)
            }
            Dim img = ItemAssets.ForItem(kodeK3, nama)
            If img IsNot Nothing Then pic.Image = img
            Controls.Add(pic)

            If locked Then
                Dim badge As New Label With {
                    .Text = "WAJIB K3",
                    .AutoSize = True,
                    .Font = GameTheme.FontKecil(8.0F),
                    .BackColor = GameTheme.Amber,
                    .ForeColor = Color.FromArgb(13, 18, 22),
                    .Padding = New Padding(6, 2, 6, 2),
                    .Location = New Point(14, 14)
                }
                Controls.Add(badge)
                badge.BringToFront()
            End If

            Dim lblNama As New Label With {
                .Text = nama,
                .Location = New Point(10, 112),
                .AutoSize = True,
                .MaximumSize = New Size(280, 0),
                .Font = GameTheme.FontIsi(9.5F, True),
                .ForeColor = GameTheme.Teks,
                .BackColor = Color.Transparent
            }
            Controls.Add(lblNama)

            lblInfo.Location = New Point(10, 158)
            lblInfo.Size = New Size(280, 22)
            lblInfo.Font = GameTheme.FontKecil(8.5F)
            lblInfo.ForeColor = GameTheme.Amber
            lblInfo.BackColor = Color.Transparent
            Controls.Add(lblInfo)

            btnMinus.Text = "−"
            btnMinus.Size = New Size(46, 36)
            btnMinus.Location = New Point(10, 190)
            GameTheme.StyleButton(btnMinus)
            btnMinus.AutoSize = False

            lblQty.Location = New Point(62, 190)
            lblQty.Size = New Size(176, 36)
            lblQty.TextAlign = ContentAlignment.MiddleCenter
            lblQty.Font = GameTheme.FontJudul(13.0F)
            lblQty.ForeColor = If(locked, GameTheme.Amber, GameTheme.Teks)
            lblQty.BackColor = Color.FromArgb(10, 14, 17)

            btnPlus.Text = "+"
            btnPlus.Size = New Size(46, 36)
            btnPlus.Location = New Point(244, 190)
            GameTheme.StyleButton(btnPlus, True)
            btnPlus.AutoSize = False

            AddHandler btnMinus.Click, Sub(s, e)
                                           If _jumlah > 0 AndAlso Not Terkunci Then
                                               _jumlah -= 1
                                               RefreshStepper()
                                               RaiseEvent JumlahBerubah()
                                           End If
                                       End Sub
            AddHandler btnPlus.Click, Sub(s, e)
                                          If Not Terkunci AndAlso _jumlah < maxStok Then
                                              _jumlah += 1
                                              RefreshStepper()
                                              RaiseEvent JumlahBerubah()
                                          End If
                                      End Sub

            Controls.Add(btnMinus)
            Controls.Add(lblQty)
            Controls.Add(btnPlus)
            RefreshStepper()
        End Sub

        Private Sub RefreshStepper()
            lblQty.Text = _jumlah.ToString()
            Dim fmtHarga = "Rp " & Harga.ToString("N0", CultureInfo.GetCultureInfo("id-ID"))
            If hasStok Then
                Dim sisa = Math.Max(0, maxStok - _jumlah)
                lblInfo.Text = $"{fmtHarga}  •  Stok: {sisa}"
                lblInfo.ForeColor = If(sisa = 0, GameTheme.Merah, GameTheme.Amber)
            Else
                lblInfo.Text = fmtHarga
            End If
            btnMinus.Enabled = (Not Terkunci) AndAlso (_jumlah > 0)
            btnPlus.Enabled = (Not Terkunci) AndAlso (_jumlah < maxStok)
            If Not Terkunci Then
                WarnaBorder = If(_jumlah > 0, GameTheme.Teal, GameTheme.Garis)
                TebalBorder = If(_jumlah > 0, 2.0F, 1.0F)
                Invalidate()
            End If
        End Sub
    End Class
End Class
