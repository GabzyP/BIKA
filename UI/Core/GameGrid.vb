''' <summary>
''' Penata grid gelap: satu baris panggilan untuk menyulap DataGridView hasil MakeGrid()
''' menjadi tema game, tanpa mengubah data/logika apa pun. Cocok untuk tab-tab yang memang
''' paling enak tetap tabel: Pembayaran, Master Data, Laporan, Audit (Kepala),
''' Riwayat Mutasi (Logistik), dan dialog-dialog berbasis grid.
''' Taruh di folder Core\. Membutuhkan paket 1 (GameTheme).
'''
''' Contoh pakai (di konstruktor panel, setelah grid dibuat):
'''   GameGridStyle.Terapkan(gInv) : GameGridStyle.Terapkan(gMaster)
''' </summary>
Public Module GameGridStyle
    Public Sub Terapkan(g As DataGridView)
        If g Is Nothing Then Return
        g.BackgroundColor = GameTheme.Panel
        g.GridColor = GameTheme.Garis
        g.BorderStyle = BorderStyle.None
        g.EnableHeadersVisualStyles = False
        g.RowTemplate.Height = 34
        g.ColumnHeadersHeight = 38
        g.DefaultCellStyle.BackColor = GameTheme.Panel
        g.DefaultCellStyle.ForeColor = GameTheme.Teks
        g.DefaultCellStyle.Font = GameTheme.FontIsi(9.5)
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 77, 64)
        g.DefaultCellStyle.SelectionForeColor = GameTheme.Teal
        g.DefaultCellStyle.Padding = New Padding(4, 0, 4, 0)
        g.AlternatingRowsDefaultCellStyle.BackColor = GameTheme.PanelLight
        g.AlternatingRowsDefaultCellStyle.ForeColor = GameTheme.Teks
        g.ColumnHeadersDefaultCellStyle.BackColor = GameTheme.Bg
        g.ColumnHeadersDefaultCellStyle.ForeColor = GameTheme.Teal
        g.ColumnHeadersDefaultCellStyle.Font = GameTheme.FontIsi(9.5, True)
        g.RowHeadersDefaultCellStyle.BackColor = GameTheme.Panel
    End Sub
End Module
