Option Strict Off

Imports System.Drawing.Drawing2D
Imports System.IO

''' <summary>
''' SI-BIKA Game UI - fondasi tema gelap bergaya game.
''' Semua panel/kartu baru memakai palet & font dari sini, supaya tampilan konsisten
''' dan tidak ada lagi warna/font hardcode yang nyebar di tiap form.
''' Cara pakai: taruh file ini di folder Core\ proyek SI-BIKA.
''' </summary>
Public Module GameTheme
    ' ---- Palet utama (dark paranormal HUD) ----
    Public ReadOnly Bg As Color = Color.FromArgb(13, 18, 22)          ' latar paling gelap
    Public ReadOnly Panel As Color = Color.FromArgb(24, 33, 39)       ' kartu/panel
    Public ReadOnly PanelLight As Color = Color.FromArgb(34, 46, 53)  ' panel di atas panel
    Public ReadOnly Garis As Color = Color.FromArgb(55, 71, 79)       ' border (BlueGrey800 lama kamu)
    Public ReadOnly Teks As Color = Color.FromArgb(236, 239, 241)
    Public ReadOnly TeksRedup As Color = Color.FromArgb(144, 164, 174)
    Public ReadOnly Teal As Color = Color.FromArgb(0, 229, 197)       ' aksen utama / aksi positif
    Public ReadOnly Amber As Color = Color.FromArgb(255, 193, 7)      ' reward / peringatan ringan
    Public ReadOnly Merah As Color = Color.FromArgb(239, 83, 80)      ' bahaya / terbengkalai / death
    Public ReadOnly Ungu As Color = Color.FromArgb(178, 132, 255)     ' unknown / misteri

    ' ---- Font (satu keluarga, beda ukuran/weight saja) ----
    Public Function FontJudul(Optional ukuran As Single = 16) As Font
        Return New Font("Segoe UI", ukuran, FontStyle.Bold)
    End Function
    Public Function FontIsi(Optional ukuran As Single = 10, Optional tebal As Boolean = False) As Font
        Return New Font("Segoe UI", ukuran, If(tebal, FontStyle.Bold, FontStyle.Regular))
    End Function
    Public Function FontKecil(Optional ukuran As Single = 8.5) As Font
        Return New Font("Segoe UI", ukuran)
    End Function

    ''' <summary>Warna rarity ala game berdasarkan tier misi.</summary>
    Public Function TierColor(tier As Integer) As Color
        Select Case tier
            Case 1 : Return Color.FromArgb(144, 164, 174)  ' common - abu
            Case 2 : Return Color.FromArgb(66, 165, 245)   ' rare - biru
            Case 3 : Return Color.FromArgb(171, 71, 188)   ' epic - ungu
            Case 4 : Return Color.FromArgb(255, 167, 38)   ' legendary - emas
            Case 5 : Return Color.FromArgb(239, 83, 80)    ' mythic - merah
            Case Else : Return TeksRedup
        End Select
    End Function

    Public Function StatusColor(status As String) As Color
        Select Case status
            Case "Whisper" : Return Color.FromArgb(66, 165, 245)
            Case "Unleashed" : Return Amber
            Case "Salvation" : Return Color.FromArgb(102, 187, 106)
            Case "Exorcise" : Return Color.FromArgb(171, 71, 188)
            Case "Contain" : Return Teal
            Case "Death" : Return Merah
            Case "Silenced" : Return TeksRedup
            Case Else : Return TeksRedup
        End Select
    End Function

    Public Function RoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim p As New GraphicsPath()
        If rect.Width <= 0 OrElse rect.Height <= 0 Then Return p

        radius = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) \ 2))
        If radius = 0 Then
            p.AddRectangle(rect)
            Return p
        End If

        Dim d = radius * 2
        p.AddArc(rect.X, rect.Y, d, d, 180, 90)
        p.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        p.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        p.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        p.CloseFigure()
        Return p
    End Function

    ''' <summary>Tombol standar WinForms yang distyle jadi tombol game (flat, tanpa MaterialSkin).</summary>
    Public Sub StyleButton(b As Button, Optional primer As Boolean = False, Optional bahaya As Boolean = False)
        b.FlatStyle = FlatStyle.Flat
        b.FlatAppearance.BorderSize = 1
        b.FlatAppearance.BorderColor = If(bahaya, Merah, If(primer, Teal, Garis))
        b.BackColor = If(bahaya, Color.FromArgb(62, 32, 32), If(primer, Color.FromArgb(0, 77, 64), PanelLight))
        b.ForeColor = If(bahaya, Color.FromArgb(255, 205, 210), If(primer, Teal, Teks))
        b.Font = FontIsi(9.5, True)
        b.Cursor = Cursors.Hand
        b.AutoSize = True
        b.Padding = New Padding(10, 4, 10, 4)
        b.Margin = New Padding(4)
    End Sub

    Public Sub StyleTextBox(t As TextBox)
        t.BackColor = PanelLight : t.ForeColor = Teks : t.BorderStyle = BorderStyle.FixedSingle
        t.Font = FontIsi(10) : t.Margin = New Padding(4)
    End Sub

    Public Sub StyleCombo(c As ComboBox)
        c.BackColor = PanelLight : c.ForeColor = Teks : c.FlatStyle = FlatStyle.Flat
        c.Font = FontIsi(10) : c.DropDownStyle = ComboBoxStyle.DropDownList : c.Margin = New Padding(4)
    End Sub

    Public Function SafeText(r As DataRow, kolom As String) As String
        If r Is Nothing OrElse Not r.Table.Columns.Contains(kolom) OrElse IsDBNull(r(kolom)) Then Return ""
        Return r(kolom).ToString()
    End Function

    Public Function SafeNum(r As DataRow, kolom As String) As Decimal
        If r Is Nothing OrElse Not r.Table.Columns.Contains(kolom) OrElse IsDBNull(r(kolom)) Then Return 0D
        Return Convert.ToDecimal(r(kolom))
    End Function

    Public Function SafeInt(r As DataRow, kolom As String) As Integer
        Return CInt(SafeNum(r, kolom))
    End Function
End Module

''' <summary>Panel dengan sudut membulat + border, pengganti Panel polos untuk kartu-kartu game.</summary>
Public Class GamePanel
    Inherits Panel
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)>
    Public Property Radius As Integer = 12
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)>
    Public Property WarnaBorder As Color = GameTheme.Garis
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)>
    Public Property TebalBorder As Single = 1.0F

    Public Sub New()
        DoubleBuffered = True
        BackColor = GameTheme.Panel
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        If Width > 4 AndAlso Height > 4 Then Region = New Region(GameTheme.RoundedPath(ClientRectangle, Radius))
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect = New Rectangle(0, 0, Width - 1, Height - 1)
        Using pen As New Pen(WarnaBorder, TebalBorder)
            e.Graphics.DrawPath(pen, GameTheme.RoundedPath(rect, Radius))
        End Using
    End Sub
End Class

''' <summary>
''' Muat artwork entitas dari AssetStore (cache memori/disk + Supabase Storage publik).
''' API tetap sinkron: Image bila sudah tersedia, Nothing sementara diunduh/gagal.
''' </summary>
Public Module GameAssets
    Private Function Muat(namaFile As String) As Image
        Return AssetStore.Get(namaFile)
    End Function

    ''' <summary>Artwork entitas berdasarkan kelas katalog: bayangan/poltergeist/jin/kuno/unknown.</summary>
    Public Function ForClass(kelas As String) As Image
        Dim k = If(String.IsNullOrWhiteSpace(kelas), "unknown", kelas.Trim().ToLower())
        Select Case k
            Case "bayangan", "poltergeist", "jin", "kuno", "unknown"
                Return Muat($"entitas_{k}.png")
            Case Else
                Return Muat("entitas_unknown.png")
        End Select
    End Function

    Public Function Markas() As Image
        Return Muat("background_markas.jpg")
    End Function

    Public Function SelKosong() As Image
        Return Muat("sel_kosong.png")
    End Function

    Public Function SlotKosong() As Image
        Return Muat("slot_kosong.png")
    End Function
End Module

Public Module GejalaAssets
    Private Function Muat(namaFile As String) As Image
        Return AssetStore.Get(namaFile)
    End Function

    Public Function ForKode(kode As String) As Image
        Dim k = If(kode, "").Trim().ToLower()
        Select Case k
            Case "suara" : Return Muat("gejala_langkah.png")
            Case "bau" : Return Muat("gejala_bau.png")
            Case "elektronik" : Return Muat("gejala_lampu.png")
            Case "poltergeist" : Return Muat("gejala_benda.png")
            Case "penampakan" : Return Muat("gejala_wujud.png")
            Case "kesurupan" : Return Muat("gejala_korban.png")
        End Select

        If k.Contains("langkah") OrElse k.Contains("ketuk") Then Return Muat("gejala_langkah.png")
        If k.Contains("bau") OrElse k.Contains("melati") OrElse k.Contains("kemenyan") Then Return Muat("gejala_bau.png")
        If k.Contains("lampu") OrElse k.Contains("listrik") OrElse k.Contains("wifi") OrElse k.Contains("kedip") Then Return Muat("gejala_lampu.png")
        If k.Contains("benda") OrElse k.Contains("pintu") OrElse k.Contains("melayang") OrElse k.Contains("bergerak") Then Return Muat("gejala_benda.png")
        If k.Contains("korban") OrElse k.Contains("kesurupan") OrElse k.Contains("serangan") Then Return Muat("gejala_korban.png")
        Return Muat("gejala_wujud.png")
    End Function
End Module
