Imports FontAwesome.Sharp
Imports MaterialSkin

Public Class SimulasiForm
    Private ReadOnly misiId As Integer, tier As Integer, kelas As String, susutBase As Double
    Private ReadOnly items As DataTable
    Private ReadOnly rnd As New Random()
    Private ReadOnly sisa As New Dictionary(Of Integer, Integer)
    Private ReadOnly pakai As New Dictionary(Of Integer, Integer)
    Private ReadOnly cooldown As New Dictionary(Of SimulasiItemCard, Integer)
    Private entitasPersen As Double = 50.0, segelPersen As Double = 50.0
    Private waktuMulai As DateTime
    Private running As Boolean, selesaiSudah As Boolean, attackedThisTick As Boolean
    Private shakeSisa As Integer, picBase As Point
    Private lastAttempt As Dictionary(Of String, Object), lastId As Integer

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(misi As Integer, tierMisi As Integer, dugaan As String, kelasEntitas As String, itm As DataTable, susut As Double)
        Me.New()
        misiId = misi : tier = tierMisi : kelas = kelasEntitas : items = itm : susutBase = susut
        Text = $"Simulasi Misi #{misi} - Tier {tier} - {dugaan}"
        lblJudul.Text = $"⚔  SIMULASI MISI #{misi}  •  TIER {tier}  •  {dugaan}"
        MaterialSkinManager.Instance.AddFormToManage(Me)

        Dim arena = GameAssets3.Arena()
        If arena IsNot Nothing Then stage.BackgroundImage = arena
        Dim entImg = GameAssets.ForClass(kelas)
        If entImg IsNot Nothing Then picEntitas.Image = entImg
        SoundService.LoadSettings()
        BuildActions()
        UpdateBars()
    End Sub

    Private Sub SimulasiForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        WindowState = FormWindowState.Maximized
        stage_Resize(stage, EventArgs.Empty)
        pnlTombolTengah_Resize(pnlTombolTengah, EventArgs.Empty)
    End Sub

    Private Sub pnlTombolTengah_Resize(sender As Object, e As EventArgs) Handles pnlTombolTengah.Resize
        btnMulai.Location = New Point(Math.Max(0, (pnlTombolTengah.ClientSize.Width - btnMulai.Width) \ 2),
                                      Math.Max(0, (pnlTombolTengah.ClientSize.Height - btnMulai.Height) \ 2))
        btnFinal.Location = New Point(Math.Max(0, (pnlTombolTengah.ClientSize.Width - btnFinal.Width) \ 2),
                                      Math.Max(0, (pnlTombolTengah.ClientSize.Height - btnFinal.Height) \ 2))
    End Sub

    Private Sub stage_Resize(sender As Object, e As EventArgs) Handles stage.Resize
        Dim availH = Math.Max(120, stage.ClientSize.Height - lblStatus.Height - 16)
        Dim availW = Math.Max(100, stage.ClientSize.Width - 32)
        If picEntitas.Image IsNot Nothing Then
            Dim ratio = picEntitas.Image.Width / CDbl(picEntitas.Image.Height)
            Dim targetH = availH
            Dim targetW = CInt(Math.Round(targetH * ratio))
            If targetW > availW Then
                targetW = availW
                targetH = CInt(Math.Round(targetW / ratio))
            End If
            picEntitas.Size = New Size(Math.Max(60, targetW), Math.Max(80, targetH))
        End If
        picBase = New Point(Math.Max(0, (stage.ClientSize.Width - picEntitas.Width) \ 2),
                            Math.Max(0, (stage.ClientSize.Height - lblStatus.Height - picEntitas.Height) \ 2))
        If shakeSisa = 0 Then picEntitas.Location = picBase
    End Sub

    Private Sub shakeTm_Tick(sender As Object, e As EventArgs) Handles shakeTm.Tick
        If shakeSisa > 0 Then
            picEntitas.Location = New Point(picBase.X + rnd.Next(-7, 8), picBase.Y + rnd.Next(-4, 5))
            shakeSisa -= 1
        Else
            picEntitas.Location = picBase
            shakeTm.Stop()
        End If
    End Sub

    Private Sub SimulasiForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        tm.Stop()
        shakeTm.Stop()
        SoundService.StopAll()
    End Sub

    Private Sub BuildActions()
        flAksi.Controls.Clear()
        If items Is Nothing Then Return
        For Each r As DataRow In items.Rows
            If r("kode_k3").ToString() = "METERAN" Then Continue For
            Dim idItem = Convert.ToInt32(r("item_id"))
            Dim nama = r("nama").ToString()
            Dim jenis = r("jenis").ToString()
            Dim ikon = If(items.Columns.Contains("kode_k3"), ItemAssets.ForItem(r("kode_k3").ToString(), nama), Nothing)
            Dim card As New SimulasiItemCard(idItem, nama, jenis, ikon)
            card.SetEnabledState(False)
            AddHandler card.Dipilih, Sub(c) Aksi(c)
            flAksi.Controls.Add(card)
        Next
        RefreshLabels()
    End Sub

    Private Sub RefreshLabels()
        For Each card As SimulasiItemCard In flAksi.Controls
            If card.Jenis = "alat" Then
                Dim cd = If(cooldown.ContainsKey(card), cooldown(card), 0)
                card.UpdateAlat(cd, 2)
                card.SetEnabledState(running AndAlso cd <= 0)
            Else
                Dim st = If(sisa.ContainsKey(card.ItemId), sisa(card.ItemId), 0)
                card.UpdatePerlengkapan(st)
                card.SetEnabledState(running AndAlso st > 0)
            End If
        Next
    End Sub

    Private Async Sub btnMulai_Click(sender As Object, e As EventArgs) Handles btnMulai.Click
        Await Guard(AddressOf Mulai)
    End Sub

    Private Async Sub btnFinal_Click(sender As Object, e As EventArgs) Handles btnFinal.Click
        Await Guard(AddressOf Finalkan)
    End Sub

    Private Async Function Mulai() As Task
        If running OrElse selesaiSudah Then Return
        entitasPersen = 50.0
        segelPersen = 50.0
        running = True
        attackedThisTick = False
        sisa.Clear() : pakai.Clear() : cooldown.Clear()
        For Each r As DataRow In items.Rows
            sisa(Convert.ToInt32(r("item_id"))) = Convert.ToInt32(r("diserahkan"))
        Next
        waktuMulai = DateTime.Now
        pnlTombolTengah.Visible = False
        flAksi.Visible = True
        lblStatus.Text = "Pertarungan dimulai! Capai SEGEL 100% sebelum ENTITAS mencapai 100%."
        RefreshLabels() : UpdateBars()
        tm.Start()
        Await Task.CompletedTask
    End Function

    Private Sub Aksi(card As SimulasiItemCard)
        If Not running Then Return
        If card.Jenis = "alat" Then
            If cooldown.ContainsKey(card) AndAlso cooldown(card) > 0 Then Return
            attackedThisTick = True
            SoundService.PlayItem(card.ItemId)
            Dim d = 6 + rnd.Next(0, 7)
            Dim s = 4 + rnd.Next(0, 5)
            entitasPersen = Math.Max(0.0, entitasPersen - d)
            segelPersen = Math.Min(100.0, segelPersen + s)
            cooldown(card) = 2
            lblStatus.Text = $"{card.NamaItem}: ENTITAS -{d}%, SEGEL +{s}% (cooldown 2 dtk)"
        Else
            If Not sisa.ContainsKey(card.ItemId) OrElse sisa(card.ItemId) <= 0 Then Return
            attackedThisTick = True
            SoundService.PlayItem(card.ItemId)
            sisa(card.ItemId) -= 1
            pakai(card.ItemId) = If(pakai.ContainsKey(card.ItemId), pakai(card.ItemId) + 1, 1)
            Dim d = 15 + rnd.Next(0, 11)
            entitasPersen = Math.Max(0.0, entitasPersen - d)
            segelPersen = Math.Min(100.0, segelPersen + 8.0)
            lblStatus.Text = $"{card.NamaItem}: ENTITAS -{d}%, SEGEL +8%"
        End If
        RefreshLabels()
        shakeSisa = 6 : shakeTm.Start()
        UpdateBars()
        If segelPersen >= 100.0 Then
            Selesai(True)
        ElseIf entitasPersen >= 100.0 Then
            Selesai(False)
        End If
    End Sub

    Private Sub tm_Tick(sender As Object, e As EventArgs) Handles tm.Tick
        If Not running Then Return
        If Not attackedThisTick Then
            Dim entitasNaik = 1.5 + 0.5 * tier
            Dim segelTurun = Math.Max(0.8, susutBase * (0.8 + 0.3 * tier))
            entitasPersen = Math.Min(100.0, entitasPersen + entitasNaik)
            segelPersen = Math.Max(0.0, segelPersen - segelTurun)
        End If
        attackedThisTick = False
        For Each c As SimulasiItemCard In New List(Of SimulasiItemCard)(cooldown.Keys)
            cooldown(c) -= 1
            If cooldown(c) <= 0 Then cooldown.Remove(c)
        Next
        RefreshLabels()
        UpdateBars()
        If segelPersen >= 100.0 Then
            Selesai(True)
        ElseIf entitasPersen >= 100.0 Then
            Selesai(False)
        End If
    End Sub

    Private Sub UpdateBars()
        lblEntitasPersen.Text = $"{CInt(Math.Round(Math.Max(0, Math.Min(100, entitasPersen))))}%"
        lblSegelPersen.Text = $"{CInt(Math.Round(Math.Max(0, Math.Min(100, segelPersen))))}%"
    End Sub

    Private Async Sub Selesai(menang As Boolean)
        running = False
        selesaiSudah = True
        tm.Stop()
        RefreshLabels()
        UpdateBars()
        lblStatus.Text = If(menang, "MENANG! Meteran segel mencapai 100%.", "KALAH! Entitas mencapai 100%.")
        Dim lst As New List(Of Object)
        For Each kv In pakai
            lst.Add(New With {.item_id = kv.Key, .jumlah = kv.Value})
        Next
        lastAttempt = New Dictionary(Of String, Object) From {
            {"berhasil", menang},
            {"durasi", CInt((DateTime.Now - waktuMulai).TotalSeconds)},
            {"segel_akhir", CInt(Math.Round(Math.Max(0, Math.Min(100, segelPersen))))},
            {"resistensi_akhir", CInt(Math.Round(Math.Max(0, Math.Min(100, entitasPersen))))},
            {"segel_nol", False},
            {"pakai", lst}
        }
        Await Guard(Async Function()
                        lastId = CInt((Await Rpc("api_simpan_percobaan", "p_misi", misiId, "p_data", lastAttempt)).ToString())
                        btnMulai.Visible = False
                        btnFinal.Visible = True
                        btnFinal.Enabled = True
                        pnlAksi.Height = 250
                        pnlTombolTengah.Visible = True
                        pnlTombolTengah_Resize(pnlTombolTengah, EventArgs.Empty)
                    End Function)
    End Sub

    Private Async Function Finalkan() As Task
        If lastAttempt Is Nothing OrElse running Then Throw New BikaException("Selesaikan pertarungan terlebih dahulu.")
        Using d As New ResultDialog(misiId, kelas, lastId, lastAttempt, items)
            If d.ShowDialog(Me) = DialogResult.OK Then
                Info("Hasil misi tersimpan. Status, stok, invoice, dan karantina/koleksi telah diperbarui.")
                Close()
            End If
        End Using
        Await Task.CompletedTask
    End Function

    Private Class SimulasiItemCard
        Inherits GamePanel
        Public ReadOnly ItemId As Integer
        Public ReadOnly NamaItem As String
        Public ReadOnly Jenis As String
        Public Event Dipilih(card As SimulasiItemCard)

        Private ReadOnly pic As New PictureBox
        Private ReadOnly lblNama As New Label
        Private ReadOnly lblInfo As New Label
        Private ReadOnly barCd As New GameBar
        Private ReadOnly btnSpeaker As New IconButton
        Private _aksiAktif As Boolean

        Public Sub New(id As Integer, nama As String, jenisItem As String, ikon As Image)
            ItemId = id : NamaItem = nama : Jenis = jenisItem
            Size = New Size(260, 156)
            Margin = New Padding(8)
            Padding = New Padding(10, 8, 10, 8)
            Radius = 10
            BackColor = GameTheme.PanelLight
            WarnaBorder = GameTheme.Garis
            TebalBorder = 1.5F
            Cursor = Cursors.Hand

            pic.Size = New Size(68, 68)
            pic.Location = New Point((Width - pic.Width) \ 2, 10)
            pic.SizeMode = PictureBoxSizeMode.Zoom
            pic.BackColor = Color.Transparent
            pic.Image = ikon

            btnSpeaker.Size = New Size(30, 30)
            btnSpeaker.Location = New Point(Width - 36, 6)
            btnSpeaker.FlatStyle = FlatStyle.Flat
            btnSpeaker.FlatAppearance.BorderSize = 0
            btnSpeaker.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 52, 60)
            btnSpeaker.BackColor = Color.Transparent
            btnSpeaker.IconChar = IconChar.VolumeHigh
            btnSpeaker.IconSize = 18
            btnSpeaker.Cursor = Cursors.Hand
            btnSpeaker.TabStop = False

            Dim tt As New ToolTip()
            tt.SetToolTip(btnSpeaker, "Klik kiri: pilih suara (.wav/.mp3) | Klik kanan: hapus suara")

            Dim ctx As New ContextMenuStrip()
            Dim miPilih = ctx.Items.Add("Pilih suara serangan...")
            Dim miHapus = ctx.Items.Add("Hapus suara")
            AddHandler miPilih.Click, Sub(s, e) PilihSuara()
            AddHandler miHapus.Click, Sub(s, e)
                                          SoundService.ClearSound(ItemId)
                                          RefreshSpeakerState()
                                      End Sub
            AddHandler ctx.Opening, Sub(s, e) miHapus.Enabled = SoundService.HasSound(ItemId)
            btnSpeaker.ContextMenuStrip = ctx
            AddHandler btnSpeaker.Click, Sub(s, e) PilihSuara()

            lblNama.Text = nama
            lblNama.Font = GameTheme.FontIsi(10, True)
            lblNama.ForeColor = GameTheme.Teks
            lblNama.TextAlign = ContentAlignment.MiddleCenter
            lblNama.AutoEllipsis = True
            lblNama.Location = New Point(8, 82)
            lblNama.Size = New Size(Width - 16, 22)

            lblInfo.Font = GameTheme.FontIsi(9.5F, True)
            lblInfo.ForeColor = GameTheme.Teal
            lblInfo.TextAlign = ContentAlignment.MiddleCenter
            lblInfo.Location = New Point(8, 108)
            lblInfo.Size = New Size(Width - 16, 20)

            barCd.Location = New Point(16, 134)
            barCd.Size = New Size(Width - 32, 10)
            barCd.BackColor = Color.FromArgb(13, 18, 22)
            barCd.WarnaIsi = GameTheme.Amber
            barCd.TampilTeks = False
            barCd.Persen = 0
            barCd.Visible = (jenisItem = "alat")

            Controls.AddRange({pic, lblNama, lblInfo, barCd, btnSpeaker})
            btnSpeaker.BringToFront()
            RefreshSpeakerState()

            AddHandler Me.Click, AddressOf OnCardClick
            For Each c As Control In Controls
                If c IsNot btnSpeaker Then
                    AddHandler c.Click, AddressOf OnCardClick
                End If
            Next
        End Sub

        Private Sub PilihSuara()
            Using ofd As New OpenFileDialog()
                ofd.Title = $"Pilih suara serangan untuk {NamaItem}"
                ofd.Filter = "File Audio (*.wav;*.mp3)|*.wav;*.mp3"
                ofd.Multiselect = False
                If ofd.ShowDialog(FindForm()) = DialogResult.OK Then
                    SoundService.SetSound(ItemId, ofd.FileName)
                    RefreshSpeakerState()
                End If
            End Using
        End Sub

        Private Sub RefreshSpeakerState()
            Dim ada = SoundService.HasSound(ItemId)
            btnSpeaker.IconColor = If(ada, GameTheme.Teal, Color.FromArgb(90, 108, 118))
        End Sub

        Private Sub OnCardClick(sender As Object, e As EventArgs)
            If _aksiAktif Then RaiseEvent Dipilih(Me)
        End Sub

        Public Sub UpdateAlat(sisaCd As Integer, maxCd As Integer)
            If sisaCd > 0 Then
                lblInfo.Text = $"Cooldown: {sisaCd} dtk"
                lblInfo.ForeColor = GameTheme.Amber
                barCd.Persen = Math.Min(100, (sisaCd / CDbl(Math.Max(1, maxCd))) * 100.0)
            Else
                lblInfo.Text = "SIAP"
                lblInfo.ForeColor = GameTheme.Teal
                barCd.Persen = 0
            End If
        End Sub

        Public Sub UpdatePerlengkapan(stokSisa As Integer)
            lblInfo.Text = $"Sisa {stokSisa}"
            lblInfo.ForeColor = If(stokSisa > 0, GameTheme.Teal, GameTheme.Merah)
        End Sub

        Public Sub SetEnabledState(isActive As Boolean)
            _aksiAktif = isActive
            BackColor = If(isActive, GameTheme.PanelLight, Color.FromArgb(16, 22, 26))
            WarnaBorder = If(isActive, GameTheme.Teal, Color.FromArgb(40, 50, 56))
            lblNama.ForeColor = If(isActive, GameTheme.Teks, GameTheme.TeksRedup)
            Cursor = If(isActive, Cursors.Hand, Cursors.Default)
            Invalidate()
        End Sub
    End Class
End Class
