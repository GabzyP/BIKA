''' <summary>
''' Kartu quest untuk Papan Misi. Dibangun dari satu baris DataTable hasil ListAsync("misi", ...)
''' (view v_misi): id, nomor, klien, properti, alamat, tier, status, agen, estimasi_awal,
''' kelas, dugaan_entitas, kepanikan, terbengkalai, risiko.
''' Klik kartu (atau kontrol apa pun di dalamnya) memicu event Dipilih.
''' Cara pakai: taruh file ini di folder Controls\ proyek SI-BIKA.
''' </summary>
Public Class MissionCard
    Inherits GamePanel
    Public ReadOnly Row As DataRow
    Public ReadOnly MissionId As Integer
    Public Event Dipilih(card As MissionCard)
    Private _terpilih As Boolean

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Terpilih As Boolean
        Get
            Return _terpilih
        End Get
        Set(value As Boolean)
            _terpilih = value
            WarnaBorder = If(value, GameTheme.Teal, If(Terbengkalai, GameTheme.Merah, GameTheme.Garis))
            TebalBorder = If(value, 2.5F, 1.0F)
            Invalidate()
        End Set
    End Property

    Public ReadOnly Property Terbengkalai As Boolean
        Get
            Return Row IsNot Nothing AndAlso Row.Table.Columns.Contains("terbengkalai") AndAlso Not IsDBNull(Row("terbengkalai")) AndAlso CBool(Row("terbengkalai"))
        End Get
    End Property

    Public Sub New(r As DataRow)
        Row = r
        MissionId = GameTheme.SafeInt(r, "id")
        Size = New Size(260, 240)
        Margin = New Padding(8)
        Cursor = Cursors.Hand

        Dim tier = GameTheme.SafeInt(r, "tier")
        Dim kelas = GameTheme.SafeText(r, "kelas")

        ' ---- artwork entitas di bagian atas kartu ----
        Dim art As New PictureBox With {.Location = New Point(10, 10), .Size = New Size(240, 148),
            .SizeMode = PictureBoxSizeMode.Zoom, .BackColor = Color.FromArgb(10, 14, 17)}
        Dim img = GameAssets.ForClass(kelas)
        If img IsNot Nothing Then art.Image = img
        Controls.Add(art)

        ' ---- badge tier (rarity) menimpa artwork ----
        Dim badge As New Label With {.Text = $"TIER {tier}", .AutoSize = True, .Font = GameTheme.FontIsi(9, True),
            .BackColor = GameTheme.TierColor(tier), .ForeColor = Color.FromArgb(13, 18, 22), .Padding = New Padding(7, 3, 7, 3),
            .Location = New Point(18, 18)}
        Controls.Add(badge)
        badge.BringToFront()

        ' ---- nama tempat & estimasi harga ----
        Dim judul As New Label With {.Text = GameTheme.SafeText(r, "properti"), .Font = GameTheme.FontIsi(11.5F, True),
            .ForeColor = GameTheme.Teks, .Location = New Point(14, 166), .Size = New Size(232, 26), .AutoEllipsis = True, .BackColor = Color.Transparent}
        Controls.Add(judul)

        Dim reward As New Label With {.Text = Rp(GameTheme.SafeNum(r, "estimasi_awal")), .Font = GameTheme.FontIsi(12.0F, True),
            .ForeColor = GameTheme.Amber, .Location = New Point(14, 198), .AutoSize = True, .BackColor = Color.Transparent}
        Controls.Add(reward)

        ' klik di mana pun pada kartu = memilih kartu ini
        AddHandler Me.Click, Sub(s, e) RaiseEvent Dipilih(Me)
        For Each c As Control In Controls
            AddHandler c.Click, Sub(s, e) RaiseEvent Dipilih(Me)
        Next
    End Sub
End Class
