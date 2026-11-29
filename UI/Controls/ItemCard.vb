Option Strict Off
Imports System.IO

''' <summary>
''' Pemetaan ikon item: memilih file Assets\ikon_*.png berdasarkan kode_k3 / nama item.
''' Ikon yang tersedia di paket 2: senter, air_suci, talisman, kemenyan, meteran, kit (bawaan umum).
''' Taruh file ini di folder Controls\.
''' </summary>
Public Module ItemAssets
    Private ReadOnly Cache As New Dictionary(Of String, Image)

    Private Function Muat(namaFile As String) As Image
        If Cache.ContainsKey(namaFile) Then Return Cache(namaFile)
        Dim p = Path.Combine(AppContext.BaseDirectory, "Assets", namaFile)
        Dim img As Image = Nothing
        If File.Exists(p) Then
            Using fs As New FileStream(p, FileMode.Open, FileAccess.Read)
                img = Image.FromStream(fs).Clone()
            End Using
        End If
        Cache(namaFile) = img
        Return img
    End Function

    Public Function ForItem(kodeK3 As String, nama As String) As Image
        Dim s = ((If(kodeK3, "") & " " & If(nama, "")).ToLower())
        If s.Contains("meteran") OrElse s.Contains("segel") Then Return Muat("ikon_meteran.png")
        If s.Contains("senter") OrElse s.Contains("lampu") Then Return Muat("ikon_senter.png")
        If s.Contains("air") OrElse s.Contains("suci") OrElse s.Contains("holy") Then Return Muat("ikon_air_suci.png")
        If s.Contains("talisman") OrElse s.Contains("jimat") OrElse s.Contains("kertas") OrElse s.Contains("ofuda") Then Return Muat("ikon_talisman.png")
        If s.Contains("kemenyan") OrElse s.Contains("dupa") Then Return Muat("ikon_kemenyan.png")
        Return Muat("ikon_kit.png")
    End Function
End Module

''' <summary>
''' Kartu inventaris untuk stok logistik, dari satu baris ListAsync("stok")
''' (kolom: id, nama, jenis, satuan, stok_tersedia, stok_dipinjam, total, ambang_min, menipis, kode_k3).
''' Item menipis otomatis ber-border amber, sama seperti penyorotan kuning di grid lama.
''' </summary>
Public Class ItemCard
    Inherits GamePanel
    Public ReadOnly Row As DataRow
    Public ReadOnly ItemId As Integer
    Public Event Dipilih(card As ItemCard)
    Public Event MasukClicked(card As ItemCard)
    Public Event KeluarClicked(card As ItemCard)
    Private _terpilih As Boolean

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Terpilih As Boolean
        Get
            Return _terpilih
        End Get
        Set(value As Boolean)
            _terpilih = value
            WarnaBorder = If(value, GameTheme.Teal, If(Menipis, GameTheme.Amber, GameTheme.Garis))
            TebalBorder = If(value, 2.5F, 1.0F)
            Invalidate()
        End Set
    End Property

    Public ReadOnly Property Menipis As Boolean
        Get
            Return Row IsNot Nothing AndAlso Row.Table.Columns.Contains("menipis") AndAlso Not IsDBNull(Row("menipis")) AndAlso CBool(Row("menipis"))
        End Get
    End Property

    Public Sub New(r As DataRow)
        Row = r
        ItemId = GameTheme.SafeInt(r, "id")
        Size = New Size(232, 294)
        Margin = New Padding(8)
        Cursor = Cursors.Hand
        If Menipis Then WarnaBorder = GameTheme.Amber

        Dim ikon As New PictureBox With {.Location = New Point(10, 10), .Size = New Size(212, 118),
            .SizeMode = PictureBoxSizeMode.Zoom, .BackColor = Color.FromArgb(10, 14, 17)}
        Dim img = ItemAssets.ForItem(GameTheme.SafeText(r, "kode_k3"), GameTheme.SafeText(r, "nama"))
        If img IsNot Nothing Then ikon.Image = img
        Controls.Add(ikon)

        Dim y = 136
        Dim nama As New Label With {.Text = GameTheme.SafeText(r, "nama"), .Font = GameTheme.FontIsi(10.5, True),
            .ForeColor = GameTheme.Teks, .Location = New Point(12, y), .Size = New Size(208, 34), .BackColor = Color.Transparent}
        Controls.Add(nama) : y += 36

        Dim jenis As New Label With {.Text = $"{GameTheme.SafeText(r, "jenis").ToUpper()}  •  per {GameTheme.SafeText(r, "satuan")}",
            .Font = GameTheme.FontKecil(8.5), .ForeColor = GameTheme.Teal, .Location = New Point(12, y), .AutoSize = True, .BackColor = Color.Transparent}
        Controls.Add(jenis) : y += 20

        Dim stok As New Label With {.Text = $"Tersedia {GameTheme.SafeInt(r, "stok_tersedia")}", .Font = GameTheme.FontIsi(13, True),
            .ForeColor = If(Menipis, GameTheme.Amber, GameTheme.Teks), .Location = New Point(12, y), .AutoSize = True, .BackColor = Color.Transparent}
        Controls.Add(stok) : y += 24

        Dim pinjam As New Label With {.Text = $"Dipinjam {GameTheme.SafeInt(r, "stok_dipinjam")}  •  Total {GameTheme.SafeInt(r, "total")}",
            .Font = GameTheme.FontKecil(9), .ForeColor = GameTheme.TeksRedup, .Location = New Point(12, y), .AutoSize = True, .BackColor = Color.Transparent}
        Controls.Add(pinjam) : y += 20

        If Menipis Then
            Dim w As New Label With {.Text = $"⚠ MENIPIS (ambang min {GameTheme.SafeInt(r, "ambang_min")})", .Font = GameTheme.FontIsi(8.5, True),
                .ForeColor = GameTheme.Amber, .Location = New Point(12, y), .AutoSize = True, .BackColor = Color.Transparent}
            Controls.Add(w)
        End If

        Dim pnlBtn As New TableLayoutPanel With {
            .Location = New Point(10, 248),
            .Size = New Size(212, 34),
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Color.Transparent
        }
        pnlBtn.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        pnlBtn.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        pnlBtn.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        Dim btnIn As New Button With {
            .Text = "STOK MASUK", .Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 3, 0),
            .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(0, 77, 64), .ForeColor = GameTheme.Teal,
            .Font = GameTheme.FontIsi(8.0F, True), .Cursor = Cursors.Hand
        }
        btnIn.FlatAppearance.BorderColor = GameTheme.Teal
        AddHandler btnIn.Click, Sub(s, e) RaiseEvent MasukClicked(Me)

        Dim btnOut As New Button With {
            .Text = "STOK KELUAR", .Dock = DockStyle.Fill, .Margin = New Padding(3, 0, 0, 0),
            .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(62, 39, 35), .ForeColor = GameTheme.Amber,
            .Font = GameTheme.FontIsi(8.0F, True), .Cursor = Cursors.Hand
        }
        btnOut.FlatAppearance.BorderColor = GameTheme.Amber
        AddHandler btnOut.Click, Sub(s, e) RaiseEvent KeluarClicked(Me)

        pnlBtn.Controls.Add(btnIn, 0, 0)
        pnlBtn.Controls.Add(btnOut, 1, 0)
        Controls.Add(pnlBtn)

        AddHandler Me.Click, Sub(s, e) RaiseEvent Dipilih(Me)
        For Each c As Control In Controls
            If Not TypeOf c Is TableLayoutPanel Then
                AddHandler c.Click, Sub(s, e) RaiseEvent Dipilih(Me)
            End If
        Next
    End Sub
End Class
