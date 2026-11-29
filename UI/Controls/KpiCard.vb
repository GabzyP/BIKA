''' <summary>
''' Kartu angka ringkasan untuk Dashboard: judul kecil di atas, angka besar, keterangan kecil di bawah,
''' garis aksen berwarna di sisi kiri. Pengganti Label KPI teks panjang ala KepalaPanel lama.
''' Cara pakai: taruh file ini di folder Controls\ proyek SI-BIKA.
''' </summary>
Public Class KpiCard
    Inherits GamePanel
    Private ReadOnly lblJudul As New Label With {.AutoSize = True, .ForeColor = GameTheme.TeksRedup, .Font = GameTheme.FontKecil(9), .BackColor = Color.Transparent}
    Private ReadOnly lblNilai As New Label With {.AutoSize = True, .ForeColor = GameTheme.Teks, .Font = GameTheme.FontJudul(20), .BackColor = Color.Transparent}
    Private ReadOnly lblSub As New Label With {.AutoSize = True, .ForeColor = GameTheme.TeksRedup, .Font = GameTheme.FontKecil(9), .BackColor = Color.Transparent}
    Private ReadOnly aksen As New Panel With {.Width = 5, .Dock = DockStyle.Left}

    Public Sub New()
        Me.New("KPI")
    End Sub

    Public Sub New(judul As String, Optional warnaAksen As Color = Nothing)
        Size = New Size(360, 108)
        Margin = New Padding(8)
        Padding = New Padding(16, 12, 14, 10)
        If warnaAksen = Nothing Then warnaAksen = GameTheme.Teal
        aksen.BackColor = warnaAksen
        lblJudul.Text = judul.ToUpper()
        lblNilai.Text = "-"
        Dim lay As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .BackColor = Color.Transparent}
        lay.RowStyles.Add(New RowStyle(SizeType.Absolute, 20))
        lay.RowStyles.Add(New RowStyle(SizeType.Absolute, 42))
        lay.RowStyles.Add(New RowStyle(SizeType.Absolute, 18))
        lay.Controls.Add(lblJudul, 0, 0)
        lay.Controls.Add(lblNilai, 0, 1)
        lay.Controls.Add(lblSub, 0, 2)
        Controls.Add(lay)
        Controls.Add(aksen)
    End Sub

    Public Sub SetTitle(judul As String, Optional warnaAksen As Color = Nothing)
        lblJudul.Text = judul.ToUpper()
        If warnaAksen <> Nothing Then aksen.BackColor = warnaAksen
    End Sub

    Public Sub SetValue(nilai As String, Optional subTeks As String = "", Optional warnaNilai As Color = Nothing)
        lblNilai.Text = nilai
        If warnaNilai <> Nothing Then lblNilai.ForeColor = warnaNilai
        lblSub.Text = subTeks
        lblSub.Visible = Not String.IsNullOrEmpty(subTeks)
    End Sub
End Class
