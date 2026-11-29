Imports System.Text.Json.Nodes

Public Class AgenPanel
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

        Dim cards As New List(Of ItemStepperCard)
        Using d As New DlgForm($"Permintaan logistik - misi #{id}", 910, 680)
            Dim lblKet = Lbl("Syarat Wajib K3 & Meteran Segel otomatis terkunci. Atur jumlah item tambahan menggunakan tombol [−] / [+].")
            lblKet.ForeColor = GameTheme.Teks
            lblKet.MaximumSize = New Size(860, 0)
            d.Body.Controls.Add(lblKet)

            Dim flCards As New FlowLayoutPanel With {
                .Size = New Size(868, 492),
                .AutoScroll = True,
                .WrapContents = True,
                .BackColor = GameTheme.Bg,
                .Padding = New Padding(4)
            }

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
                cards.Add(card)
                flCards.Controls.Add(card)
            Next
            d.Body.Controls.Add(flCards)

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
        Private ReadOnly maxStok As Integer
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
            Dim hasStok = row.Table.Columns.Contains("stok_tersedia") AndAlso Not IsDBNull(row("stok_tersedia"))
            maxStok = If(hasStok, Math.Max(0, GameTheme.SafeInt(row, "stok_tersedia")), Integer.MaxValue)

            Size = New Size(268, 238)
            Margin = New Padding(6)
            Padding = New Padding(10)
            Radius = 10
            BackColor = GameTheme.Panel
            WarnaBorder = If(locked, GameTheme.Amber, GameTheme.Garis)
            TebalBorder = If(locked, 1.5F, 1.0F)

            Dim nama = GameTheme.SafeText(row, "nama")
            Dim kodeK3 = GameTheme.SafeText(row, "kode_k3")
            Dim harga = GameTheme.SafeNum(row, "harga")
            If harga = 0D Then harga = GameTheme.SafeNum(row, "harga_satuan")
            If harga = 0D Then harga = GameTheme.SafeNum(row, "biaya")

            Dim pic As New PictureBox With {
                .Location = New Point(10, 10),
                .Size = New Size(248, 96),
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
                .Size = New Size(248, 34),
                .Font = GameTheme.FontIsi(9.5F, True),
                .ForeColor = GameTheme.Teks,
                .BackColor = Color.Transparent,
                .AutoEllipsis = True
            }
            Controls.Add(lblNama)

            Dim infoTeks = Rp(harga)
            If hasStok Then infoTeks &= $"  •  Stok: {maxStok}"
            Dim lblHarga As New Label With {
                .Text = infoTeks,
                .Location = New Point(10, 148),
                .Size = New Size(248, 20),
                .Font = GameTheme.FontKecil(8.5F),
                .ForeColor = GameTheme.Amber,
                .BackColor = Color.Transparent
            }
            Controls.Add(lblHarga)

            btnMinus.Text = "−"
            btnMinus.Size = New Size(44, 34)
            btnMinus.Location = New Point(10, 184)
            GameTheme.StyleButton(btnMinus)
            btnMinus.AutoSize = False

            lblQty.Location = New Point(60, 184)
            lblQty.Size = New Size(148, 34)
            lblQty.TextAlign = ContentAlignment.MiddleCenter
            lblQty.Font = GameTheme.FontJudul(13.0F)
            lblQty.ForeColor = If(locked, GameTheme.Amber, GameTheme.Teks)
            lblQty.BackColor = Color.FromArgb(10, 14, 17)

            btnPlus.Text = "+"
            btnPlus.Size = New Size(44, 34)
            btnPlus.Location = New Point(214, 184)
            GameTheme.StyleButton(btnPlus, True)
            btnPlus.AutoSize = False

            AddHandler btnMinus.Click, Sub(s, e)
                                           If _jumlah > 0 AndAlso Not Terkunci Then
                                               _jumlah -= 1
                                               RefreshStepper()
                                           End If
                                       End Sub
            AddHandler btnPlus.Click, Sub(s, e)
                                          If Not Terkunci AndAlso _jumlah < maxStok Then
                                              _jumlah += 1
                                              RefreshStepper()
                                          End If
                                      End Sub

            Controls.Add(btnMinus)
            Controls.Add(lblQty)
            Controls.Add(btnPlus)
            RefreshStepper()
        End Sub

        Private Sub RefreshStepper()
            lblQty.Text = _jumlah.ToString()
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
