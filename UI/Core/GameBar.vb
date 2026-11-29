Option Strict Off

Imports System.IO

''' <summary>
''' Bar HUD bergaya game (pengganti ProgressBar bawaan Windows): rel gelap + isian berwarna
''' yang lebarnya mengikuti Persen, plus teks persen opsional di kanan dalam.
''' Dipakai Simulasi (perlawanan/segel) dan kartu sel Karantina (integritas segel).
''' Taruh di folder Core\. Membutuhkan paket 1 (GameTheme).
''' </summary>
Public Class GameBar
    Inherits Panel
    Private ReadOnly isi As New Panel With {.Location = New Point(0, 0)}
    Private ReadOnly lbl As New Label With {.AutoSize = False, .TextAlign = ContentAlignment.MiddleRight,
        .BackColor = Color.Transparent, .ForeColor = Color.White, .Font = GameTheme.FontIsi(9, True)}
    Private _persen As Double = 100

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)>
    Public Property WarnaIsi As Color
        Get
            Return isi.BackColor
        End Get
        Set(value As Color)
            isi.BackColor = value
        End Set
    End Property

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)>
    Public Property TampilTeks As Boolean
        Get
            Return lbl.Visible
        End Get
        Set(value As Boolean)
            lbl.Visible = value
        End Set
    End Property

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)>
    Public Property Persen As Double
        Get
            Return _persen
        End Get
        Set(value As Double)
            _persen = Math.Max(0, Math.Min(100, value))
            AturLebar()
            lbl.Text = $"{CInt(_persen)}%"
        End Set
    End Property

    Public Sub New()
        Height = 22
        BackColor = Color.FromArgb(10, 14, 17)
        isi.BackColor = GameTheme.Teal
        isi.Height = Height
        Controls.Add(isi)
        lbl.Dock = DockStyle.Fill
        Controls.Add(lbl)
        lbl.BringToFront()
        AddHandler Me.Resize, Sub(s, e) AturLebar()
    End Sub

    Private Sub AturLebar()
        isi.Height = Height
        isi.Width = CInt(Width * _persen / 100.0)
    End Sub
End Class

''' <summary>Aset paket 3: logo, arena simulasi, ruang karantina, potret agen (agen_1..agen_4.png).</summary>
Public Module GameAssets3
    Private Function Muat(namaFile As String) As Image
        Return AssetStore.Get(namaFile)
    End Function

    Public Function Logo() As Image
        Return Muat("logo_hantu.png")
    End Function

    Public Function Arena() As Image
        Return Muat("arena_simulasi.jpg")
    End Function

    Public Function RuangKarantina() As Image
        Return Muat("ruang_karantina.jpg")
    End Function

    ''' <summary>Potret agen bergilir berdasarkan id agen (1-4), untuk header/roster.</summary>
    Public Function PotretAgen(agenId As Integer) As Image
        Dim n = ((Math.Max(1, agenId) - 1) Mod 4) + 1
        Return Muat($"agen_{n}.png")
    End Function
End Module
