Public Class LogistikPanel
    Private tabelReq As DataTable
    Private tabelStok As DataTable
    Private reqTerpilih As PermintaanCard
    Private stokTerpilih As ItemCard

    Public Sub New()
        InitializeComponent()
        GameGridStyle.Terapkan(gMut)
        Dim tt As New ToolTip()
        tt.SetToolTip(btnRefreshNav, "Segarkan tab aktif")
    End Sub

    Private Async Sub LogistikPanel_Load(sender As Object, e As EventArgs) Handles Me.Load
        If DesignMode Then Return
        btnEksporMut.Visible = (tabControl.SelectedTab Is tabMutasi)
        Await Guard(AddressOf ReloadAll)
    End Sub

    Private Sub tabControl_SelectedIndexChanged(sender As Object, e As EventArgs) Handles tabControl.SelectedIndexChanged
        btnEksporMut.Visible = (tabControl.SelectedTab Is tabMutasi)
    End Sub

    Private Async Function ReloadReq() As Task
        tabelReq = Await ListAsync("permintaan")
        reqTerpilih = Nothing
        papanReq.SuspendLayout()
        papanReq.Controls.Clear()
        For Each r As DataRow In tabelReq.Rows
            Dim card As New PermintaanCard(r)
            AddHandler card.Dipilih, AddressOf ReqDipilih
            AddHandler card.ProsesClicked, Async Sub(c) Await Guard(Function() SerahkanRow(c.Row))
            papanReq.Controls.Add(card)
        Next
        papanReq.ResumeLayout()
    End Function

    Private Async Function ReloadStok() As Task
        tabelStok = Await ListAsync("stok")
        stokTerpilih = Nothing
        papanStok.SuspendLayout()
        papanStok.Controls.Clear()
        Dim menipis = 0
        For Each r As DataRow In tabelStok.Rows
            Dim card As New ItemCard(r)
            If card.Menipis Then menipis += 1
            AddHandler card.Dipilih, AddressOf StokDipilih
            AddHandler card.MasukClicked, Async Sub(c) Await Guard(Function() StokMasukRow(c.Row))
            AddHandler card.KeluarClicked, Async Sub(c) Await Guard(Function() StokKeluarRow(c.Row))
            papanStok.Controls.Add(card)
        Next
        papanStok.ResumeLayout()
        Dim infoMenipis = If(menipis > 0, $"⚠ {menipis} item menipis (border amber di inventaris)", "Semua stok aman")
        lblInfoReq.Text = infoMenipis
        lblInfoStok.Text = infoMenipis
    End Function

    Private Async Function ReloadMutasi() As Task
        Bind(gMut, Await ListAsync("mutasi"))
    End Function

    Public Async Function ReloadAll() As Task
        Await ReloadReq()
        Await ReloadStok()
        Await ReloadMutasi()
    End Function

    Private Sub ReqDipilih(card As PermintaanCard)
        If reqTerpilih IsNot Nothing Then reqTerpilih.Terpilih = False
        reqTerpilih = card
        card.Terpilih = True
    End Sub

    Private Sub StokDipilih(card As ItemCard)
        If stokTerpilih IsNot Nothing Then stokTerpilih.Terpilih = False
        stokTerpilih = card
        card.Terpilih = True
    End Sub

    Private Function SelectedPermintaanRowView() As DataRowView
        If reqTerpilih Is Nothing OrElse tabelReq Is Nothing Then Throw New BikaException("Pilih satu kartu permintaan pada antrean terlebih dahulu.")
        Dim dv As New DataView(tabelReq, $"id = {reqTerpilih.PermintaanId}", "", DataViewRowState.CurrentRows)
        If dv.Count = 0 Then Throw New BikaException("Permintaan yang dipilih sudah tidak ada. Segarkan gudang.")
        Return dv(0)
    End Function

    Private Function SelectedStokRowView() As DataRowView
        If stokTerpilih Is Nothing OrElse tabelStok Is Nothing Then Throw New BikaException("Pilih satu kartu item pada inventaris terlebih dahulu.")
        Dim dv As New DataView(tabelStok, $"id = {stokTerpilih.ItemId}", "", DataViewRowState.CurrentRows)
        If dv.Count = 0 Then Throw New BikaException("Item yang dipilih sudah tidak ada. Segarkan gudang.")
        Return dv(0)
    End Function

    Private Async Sub btnRefreshNav_Click(sender As Object, e As EventArgs) Handles btnRefreshNav.Click
        Await Guard(Async Function()
                        If tabControl.SelectedTab Is tabReq Then
                            Await ReloadReq()
                        ElseIf tabControl.SelectedTab Is tabStok Then
                            Await ReloadStok()
                        ElseIf tabControl.SelectedTab Is tabMutasi Then
                            Await ReloadMutasi()
                        End If
                    End Function)
    End Sub

    Private Async Sub btnEksporMut_Click(sender As Object, e As EventArgs) Handles btnEksporMut.Click
        Await Guard(Function() CsvService.Export(gMut, "mutasi_stok"))
    End Sub

    Private Async Function SerahkanRow(r As DataRow) As Task
        If GameTheme.SafeText(r, "status") <> "menunggu" Then Throw New BikaException("Permintaan ini sudah diproses.")
        Dim misi = Convert.ToInt32(r("misi_id"))
        Dim dt = Await ListAsync("permintaan_item", "misi_id", misi)
        dt.Columns.Add("serahkan", GetType(Integer))
        For Each row As DataRow In dt.Rows
            row("serahkan") = Math.Min(Convert.ToInt32(row("diminta")), Convert.ToInt32(row("tersedia")))
        Next
        Using d As New DlgForm($"Penyerahan - {GameTheme.SafeText(r, "nomor")} ({GameTheme.SafeText(r, "agen")})", 900, 640)
            Dim gi = MakeGrid(True)
            GameGridStyle.Terapkan(gi)
            gi.Size = New Size(840, 440)
            d.Body.Controls.Add(Lbl("Jumlah SERAHKAN diisi otomatis sesuai stok. Stok tidak akan menjadi negatif; kekurangan dicatat sebagai risiko."))
            d.Body.Controls.Add(gi)
            Bind(gi, dt)
            For Each c As DataGridViewColumn In gi.Columns
                c.ReadOnly = (c.Name <> "serahkan")
            Next
            d.OkAction = Async Function()
                             Dim arr As New List(Of Object)
                             For Each rw As DataGridViewRow In gi.Rows
                                 arr.Add(New With {.item_id = Convert.ToInt32(rw.Cells("item_id").Value), .jumlah = Convert.ToInt32(rw.Cells("serahkan").Value)})
                             Next
                             Dim res = Await Rpc("api_serahkan", "p_misi", misi, "p_items", arr)
                             Dim sb As New Text.StringBuilder("Penyerahan tercatat. Misi berstatus Exorcise.")
                             For Each k In res("kekurangan").AsArray()
                                 sb.AppendLine().Append($"KEKURANGAN: {k("item")} diminta {k("diminta")}, diserahkan {k("diserahkan")}")
                             Next
                             If res("risiko_k3") IsNot Nothing Then sb.AppendLine().Append("RISIKO K3: " & res("risiko_k3").ToString())
                             Info(sb.ToString())
                         End Function
            If d.ShowDialog() = DialogResult.OK Then Await ReloadAll()
        End Using
    End Function

    Private Async Function StokMasukRow(r As DataRow) As Task
        Dim a = Ask("Stok masuk: " & GameTheme.SafeText(r, "nama"), "Jumlah masuk", "Alasan / sumber")
        If a Is Nothing Then Return
        Dim jml = CInt(Num(a(0), "Jumlah"))
        If jml <= 0 Then Throw New BikaException("Jumlah masuk harus lebih dari 0.")
        Await Rpc("api_stok_masuk", "p_item", Convert.ToInt32(r("id")), "p_jumlah", jml, "p_alasan", a(1))
        Await ReloadAll()
    End Function

    Private Async Function StokKeluarRow(r As DataRow) As Task
        Dim tersedia = GameTheme.SafeInt(r, "stok_tersedia")
        Dim a = Ask($"Stok keluar: {GameTheme.SafeText(r, "nama")} (tersedia {tersedia})", "Jumlah keluar", "Alasan stok keluar (wajib)")
        If a Is Nothing Then Return
        Dim jml = CInt(Num(a(0), "Jumlah keluar"))
        If jml <= 0 Then Throw New BikaException("Jumlah keluar harus lebih dari 0.")
        If jml > tersedia Then Throw New BikaException($"Jumlah keluar ({jml}) melebihi stok tersedia ({tersedia}).")
        If String.IsNullOrWhiteSpace(a(1)) Then Throw New BikaException("Alasan stok keluar wajib diisi.")
        Await Rpc("api_stok_koreksi", "p_item", Convert.ToInt32(r("id")), "p_baru", tersedia - jml, "p_alasan", a(1).Trim())
        Await ReloadAll()
    End Function
End Class
