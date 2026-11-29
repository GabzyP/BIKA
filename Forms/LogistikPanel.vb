Public Class LogistikPanel

    Private Async Sub LogistikPanel_Load(sender As Object, e As EventArgs) Handles Me.Load
        StyleGrid(gReq)
        StyleGrid(gStok)
        StyleGrid(gMut)
        StyleTab(tabMain)
        Await Guard(AddressOf ReloadAll)
    End Sub

    Private Sub StyleTab(t As TabControl)
        t.Appearance = TabAppearance.Normal
        AddHandler t.DrawItem, Sub(s, ev)
                                   Dim g = ev.Graphics
                                   Dim bounds = ev.Bounds
                                   Dim selected = (ev.Index = t.SelectedIndex)
                                   Dim bgCol = If(selected, Color.FromArgb(20, 184, 166), Color.FromArgb(32, 43, 56))
                                   Dim fgCol = If(selected, Color.FromArgb(15, 20, 26), Color.FromArgb(148, 163, 184))
                                   Using br As New SolidBrush(bgCol)
                                       g.FillRectangle(br, bounds)
                                   End Using
                                   Using br As New SolidBrush(fgCol)
                                       Dim sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                                       g.DrawString(t.TabPages(ev.Index).Text, New Font("Segoe UI", 9, FontStyle.Bold), br, bounds, sf)
                                   End Using
                               End Sub
    End Sub

    Public Async Function ReloadAll() As Task
        Bind(gReq, Await ListAsync("permintaan"))
        Dim st = Await ListAsync("stok")
        Bind(gStok, st)
        For Each r As DataGridViewRow In gStok.Rows
            If CBool(r.Cells("menipis").Value) Then r.DefaultCellStyle.BackColor = Color.FromArgb(60, 50, 10)
        Next
        lblInfo.Text = $"Item menipis: {st.Select("menipis = true").Length} item"
        Bind(gMut, Await ListAsync("mutasi"))
    End Function

    Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        Await Guard(AddressOf ReloadAll)
    End Sub

    Private Async Sub btnSerahkan_Click(sender As Object, e As EventArgs) Handles btnSerahkan.Click
        Await Guard(AddressOf Serahkan)
    End Sub

    Private Async Sub btnStokMasuk_Click(sender As Object, e As EventArgs) Handles btnStokMasuk.Click
        Await Guard(AddressOf StokMasuk)
    End Sub

    Private Async Sub btnKoreksi_Click(sender As Object, e As EventArgs) Handles btnKoreksi.Click
        Await Guard(AddressOf Koreksi)
    End Sub

    Private Async Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        Await Guard(Function() CsvService.Export(gMut, "mutasi_stok"))
    End Sub

    Private Async Function Serahkan() As Task
        Dim r = SelRow(gReq)
        If CellText(r, "status").ToLower() <> "menunggu" Then Throw New BikaException("Permintaan ini sudah diproses.")
        Dim misi = Convert.ToInt32(r("misi_id"))
        Dim dt = Await ListAsync("permintaan_item", "misi_id", misi)
        dt.Columns.Add("serahkan", GetType(Integer))
        For Each row As DataRow In dt.Rows
            row("serahkan") = Math.Min(Convert.ToInt32(row("diminta")), Convert.ToInt32(row("tersedia")))
        Next
        Using d As New DlgForm($"Penyerahan - {CellText(r, "nomor")} ({CellText(r, "agen")})", 900, 640)
            Dim gi = MakeGrid(True)
            gi.Size = New Size(840, 440)
            d.Body.Controls.Add(Lbl("Jumlah SERAHKAN diisi otomatis sesuai stok. Kekurangan dicatat sebagai risiko K3."))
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

    Private Async Function StokMasuk() As Task
        Dim r = SelRow(gStok)
        Dim a = Ask("Stok masuk: " & CellText(r, "nama"), "Jumlah masuk", "Alasan / sumber")
        If a Is Nothing Then Return
        Await Rpc("api_stok_masuk", "p_item", Convert.ToInt32(r("id")), "p_jumlah", CInt(Num(a(0), "Jumlah")), "p_alasan", a(1))
        Await ReloadAll()
    End Function

    Private Async Function Koreksi() As Task
        Dim r = SelRow(gStok)
        Dim a = Ask($"Koreksi stok: {CellText(r, "nama")} (sekarang {CellText(r, "stok_tersedia")})", "Stok tersedia yang benar", "Alasan koreksi (wajib)")
        If a Is Nothing Then Return
        Await Rpc("api_stok_koreksi", "p_item", Convert.ToInt32(r("id")), "p_baru", CInt(Num(a(0), "Stok")), "p_alasan", a(1))
        Await ReloadAll()
    End Function
End Class
