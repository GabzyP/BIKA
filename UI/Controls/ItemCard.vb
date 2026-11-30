Option Strict Off
Imports System.IO

Public Module ItemAssets
    Private ReadOnly Cache As New Dictionary(Of String, Image)

    Private Function Muat(namaFile As String) As Image
        If Cache.ContainsKey(namaFile) Then Return Cache(namaFile)
        Dim img As Image = Nothing
        ' 1. File lokal di folder Assets (mode pengembangan / folder publish).
        Try
            Dim p = Path.Combine(AppContext.BaseDirectory, "Assets", namaFile)
            If File.Exists(p) Then
                Using fs As New FileStream(p, FileMode.Open, FileAccess.Read, FileShare.Read)
                    Using src = Image.FromStream(fs)
                        img = New Bitmap(src)
                    End Using
                End Using
            End If
        Catch
            img = Nothing
        End Try
        ' 2. AssetStore: cache disk / unduhan Supabase Storage (untuk .exe tunggal).
        If img Is Nothing Then
            Try
                img = AssetStore.Get(namaFile)
            Catch
                img = Nothing
            End Try
        End If
        Cache(namaFile) = img
        Return img
    End Function

    Public Function ForItem(kodeK3 As String, nama As String) As Image
        Dim k = If(kodeK3, "").Trim().ToUpper()
        Dim s = " " & If(nama, "").ToLower() & " "

        ' Kode K3 eksplisit didahulukan.
        Select Case k
            Case "EMF" : Return Muat("ikon_emf.png")
            Case "KONTAINER" : Return Muat("ikon_kontainer.png")
            Case "METERAN" : Return Muat("ikon_meteran.png")
            Case "GARAM" : Return Muat("ikon_garam.png")
            Case "KEMENYAN" : Return Muat("ikon_kemenyan.png")
            Case "SEGEL_REHAB" : Return Muat("ikon_benang.png")
        End Select

        ' --- ALAT (kata khas benda dulu) ---
        If s.Contains("sangkakala") Then Return Muat("ikon_sangkakala.png")
        If s.Contains("astrolab") Then Return Muat("ikon_astrolab.png")
        If s.Contains("aspersorium") Then Return Muat("ikon_aspersorium.png")
        If s.Contains("kandelabr") Then Return Muat("ikon_kandelabr.png")
        If s.Contains("tabut") Then Return Muat("ikon_tabut.png")
        If s.Contains("perisai") Then Return Muat("ikon_perisai.png")
        If s.Contains("cincin") Then Return Muat("ikon_cincin.png")
        If s.Contains("bilah") Then Return Muat("ikon_bilah.png")
        If s.Contains("mangkuk") Then Return Muat("ikon_mangkuk.png")
        If s.Contains("bejana") Then Return Muat("ikon_bejana.png")
        If s.Contains("cawan") Then Return Muat("ikon_cawan.png")
        If s.Contains("pedupaan") OrElse s.Contains("thurible") Then Return Muat("ikon_pedupaan.png")
        If s.Contains("lonceng") Then Return Muat("ikon_lonceng.png")
        If s.Contains("jubah") Then Return Muat("ikon_jubah.png")
        If s.Contains("kerudung") Then Return Muat("ikon_kerudung.png")
        If s.Contains("rantai") Then Return Muat("ikon_rantai.png")
        If s.Contains("paku") Then Return Muat("ikon_paku.png")
        If s.Contains("tombak") Then Return Muat("ikon_tombak.png")
        If s.Contains("rosario") Then Return Muat("ikon_rosario.png")
        If s.Contains("tasbih") Then Return Muat("ikon_tasbih.png")
        If s.Contains("cermin perunggu") Then Return Muat("ikon_cermin_perunggu.png")
        If s.Contains("cermin") Then Return Muat("ikon_cermin_perak.png")
        If s.Contains("lentera katakomba") Then Return Muat("ikon_lentera_katakomba.png")
        If s.Contains("lentera") Then Return Muat("ikon_lentera_kuningan.png")
        If s.Contains("salib patriarkat") Then Return Muat("ikon_salib_patriarkat.png")
        If s.Contains("salib medali") Then Return Muat("ikon_salib_medali.png")
        If s.Contains("salib") Then Return Muat("ikon_salib_kayu.png")
        If s.Contains("tongkat gembala") Then Return Muat("ikon_tongkat_gembala.png")
        If s.Contains("tongkat harun") Then Return Muat("ikon_tongkat_harun.png")
        If s.Contains("tongkat") Then Return Muat("ikon_tongkat_zaitun.png")

        ' --- PERLENGKAPAN ---
        If s.Contains("garam laut") Then Return Muat("ikon_garam_laut.png")
        If s.Contains("garam bukit") Then Return Muat("ikon_garam_bukit.png")
        If s.Contains("garam") Then Return Muat("ikon_garam.png")
        If s.Contains("getah") Then Return Muat("ikon_getah.png")
        If s.Contains("buhur") Then Return Muat("ikon_buhur.png")
        If s.Contains("kemenyan") OrElse s.Contains("dupa") Then Return Muat("ikon_kemenyan.png")
        If s.Contains("gaharu") Then Return Muat("ikon_gaharu.png")
        If s.Contains("bidara") Then Return Muat("ikon_bidara.png")
        If s.Contains("minyak urapan") Then Return Muat("ikon_minyak_urapan.png")
        If s.Contains("minyak krisma") Then Return Muat("ikon_minyak_krisma.png")
        If s.Contains("minyak santo") Then Return Muat("ikon_minyak_benediktus.png")
        If s.Contains("minyak kasturi") Then Return Muat("ikon_minyak_kasturi.png")
        If s.Contains("minyak zaitun") Then Return Muat("ikon_minyak_zaitun.png")
        If s.Contains("minyak") Then Return Muat("ikon_minyak_umum.png")
        If s.Contains("lilin paskah") Then Return Muat("ikon_lilin_paskah.png")
        If s.Contains("lilin") Then Return Muat("ikon_lilin_novena.png")
        If s.Contains("yordan") OrElse s.Contains("sungai") Then Return Muat("ikon_air_yordan.png")
        If s.Contains("lourdes") Then Return Muat("ikon_air_lourdes.png")
        If s.Contains("basilika") Then Return Muat("ikon_air_basilika.png")
        If s.Contains("zamzam") Then Return Muat("ikon_air_zamzam.png")
        If s.Contains("hujan") OrElse s.Contains("lailatul") Then Return Muat("ikon_air_qadar.png")
        If s.Contains("air") Then Return Muat("ikon_air_suci.png")
        If s.Contains("tanah suci golgota") OrElse s.Contains("golgota") Then Return Muat("ikon_tanah_golgota.png")
        If s.Contains("tanah") Then Return Muat("ikon_tanah_bakka.png")
        If s.Contains("kelopak") OrElse s.Contains("mawar") Then Return Muat("ikon_kelopak_mawar.png")
        If s.Contains("perkamen") Then Return Muat("ikon_perkamen.png")
        If s.Contains("hosti") Then Return Muat("ikon_hosti.png")
        If s.Contains("kapur") Then Return Muat("ikon_kapur.png")
        If s.Contains("anggur") Then Return Muat("ikon_anggur.png")
        If s.Contains("abu") Then Return Muat("ikon_abu.png")
        If s.Contains("palma") Then Return Muat("ikon_daun_palma.png")
        If s.Contains("benang") Then Return Muat("ikon_benang.png")

        ' --- Cadangan umum ---
        If s.Contains("senter") OrElse s.Contains("lampu") Then Return Muat("ikon_senter.png")
        If s.Contains("talisman") OrElse s.Contains("jimat") OrElse s.Contains("ofuda") Then Return Muat("ikon_talisman.png")
        If s.Contains("segel") Then Return Muat("ikon_segel.png")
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
        Size = New Size(232, 272)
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
        Controls.Add(stok) : y += Math.Max(32, stok.PreferredHeight + 8)

        Dim isiBawah As Integer = y

        If Menipis Then
            Dim w As New Label With {.Text = $"⚠ MENIPIS (ambang min {GameTheme.SafeInt(r, "ambang_min")})", .Font = GameTheme.FontIsi(8.5, True),
                .ForeColor = GameTheme.Amber, .Location = New Point(12, y), .AutoSize = True, .BackColor = Color.Transparent}
            Controls.Add(w)
            isiBawah = y + w.PreferredHeight
        End If

        Height = Math.Max(272, isiBawah + 54)
        Dim pnlBtn As New TableLayoutPanel With {
            .Location = New Point(10, Height - 46),
            .Size = New Size(212, 34),
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Color.Transparent,
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        }
        pnlBtn.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        pnlBtn.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        pnlBtn.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        Dim btnIn As New Button With {
            .Text = "MASUK", .Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 3, 0),
            .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(0, 77, 64), .ForeColor = GameTheme.Teal,
            .Font = GameTheme.FontIsi(8.0F, True), .Cursor = Cursors.Hand
        }
        btnIn.FlatAppearance.BorderColor = GameTheme.Teal
        AddHandler btnIn.Click, Sub(s, e) RaiseEvent MasukClicked(Me)

        Dim btnOut As New Button With {
            .Text = "KELUAR", .Dock = DockStyle.Fill, .Margin = New Padding(3, 0, 0, 0),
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
