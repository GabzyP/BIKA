''' <summary>
''' Kartu antrean permintaan logistik, dari satu baris ListAsync("permintaan")
''' (kolom: id, misi_id, nomor, properti, tier, agen, status, dibuat_at, ringkasan).
''' </summary>
Public Class PermintaanCard
    Inherits GamePanel
    Public ReadOnly Row As DataRow
    Public ReadOnly PermintaanId As Integer
    Public ReadOnly MisiId As Integer
    Public Event Dipilih(card As PermintaanCard)
    Public Event ProsesClicked(card As PermintaanCard)
    Private _terpilih As Boolean

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Terpilih As Boolean
        Get
            Return _terpilih
        End Get
        Set(value As Boolean)
            _terpilih = value
            WarnaBorder = If(value, GameTheme.Teal, GameTheme.Garis)
            TebalBorder = If(value, 2.5F, 1.0F)
            Invalidate()
        End Set
    End Property

    Public Sub New(r As DataRow)
        Row = r
        PermintaanId = GameTheme.SafeInt(r, "id")
        MisiId = GameTheme.SafeInt(r, "misi_id")
        Dim status = GameTheme.SafeText(r, "status")
        Dim isMenunggu = (status = "menunggu")
        Width = 318
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Padding = New Padding(14)
        Margin = New Padding(8)
        Cursor = Cursors.Hand

        Dim tier = GameTheme.SafeInt(r, "tier")
        Dim warnaStatus As Color = GameTheme.Amber
        If status = "diserahkan" Then warnaStatus = GameTheme.Teal
        If status = "dibatalkan" Then warnaStatus = GameTheme.TeksRedup

        Dim isiKartu As Color = GameTheme.Panel
        Dim susunan As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .BackColor = isiKartu,
            .ColumnCount = 1,
            .RowCount = 0,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        susunan.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 290))
        Controls.Add(susunan)

        Dim badge As New Label With {.Text = $"TIER {tier}", .AutoSize = True, .Font = GameTheme.FontIsi(9, True),
            .BackColor = GameTheme.TierColor(tier), .ForeColor = Color.FromArgb(13, 18, 22), .Padding = New Padding(7, 3, 7, 3),
            .Location = New Point(0, 0), .Anchor = AnchorStyles.Top Or AnchorStyles.Left}
        Dim pill As New Label With {.Text = status.ToUpper(), .AutoSize = True, .Font = GameTheme.FontKecil(8),
            .BackColor = GameTheme.PanelLight, .ForeColor = warnaStatus, .Padding = New Padding(7, 3, 7, 3),
            .Location = New Point(0, 0), .Anchor = AnchorStyles.Top Or AnchorStyles.Right}
        Dim pnlHeader As New Panel With {
            .BackColor = isiKartu,
            .Size = New Size(290, Math.Max(badge.PreferredSize.Height, pill.PreferredSize.Height) + 4),
            .Margin = New Padding(0, 0, 0, 8)
        }
        pnlHeader.Controls.Add(badge)
        pnlHeader.Controls.Add(pill)
        pnlHeader.PerformLayout()
        pill.Location = New Point(pnlHeader.ClientSize.Width - pill.Width, 0)
        TambahBaris(susunan, pnlHeader)

        Dim judul As New Label With {.Text = GameTheme.SafeText(r, "properti"), .Font = GameTheme.FontIsi(12, True),
            .ForeColor = GameTheme.Teks, .AutoSize = True, .MaximumSize = New Size(290, 0), .BackColor = isiKartu,
            .Margin = New Padding(0, 0, 0, 2)}

        Dim isi As New Label With {.Text = "🎒 " & GameTheme.SafeText(r, "ringkasan"), .Font = GameTheme.FontIsi(9.5),
            .ForeColor = GameTheme.Teks, .AutoSize = True, .MaximumSize = New Size(290, 0), .BackColor = isiKartu,
            .Margin = New Padding(0, 0, 0, 8)}
        Dim info As New Label With {.Text = $"{GameTheme.SafeText(r, "nomor")}  •  Agen: {GameTheme.SafeText(r, "agen")}",
            .Font = GameTheme.FontKecil(9), .ForeColor = GameTheme.TeksRedup, .AutoSize = True,
            .MaximumSize = New Size(290, 0), .BackColor = isiKartu, .Margin = New Padding(0, 0, 0, 6)}
        TambahBaris(susunan, judul)
        TambahBaris(susunan, info)
        TambahBaris(susunan, isi)

        Dim tgl = ""
        If Row.Table.Columns.Contains("dibuat_at") AndAlso Not IsDBNull(Row("dibuat_at")) Then tgl = Convert.ToDateTime(Row("dibuat_at")).ToString("dd/MM/yyyy HH:mm")
        Dim kaki As New Label With {.Text = $"Diminta: {tgl}", .Font = GameTheme.FontKecil(8.5),
            .ForeColor = GameTheme.TeksRedup, .AutoSize = True, .BackColor = isiKartu, .Margin = New Padding(0, 0, 0, 8)}
        TambahBaris(susunan, kaki)

        If isMenunggu Then
            Dim btnProses As New Button With {
                .Text = "PROSES / SERAHKAN",
                .Dock = DockStyle.Fill,
                .Height = 36,
                .FlatStyle = FlatStyle.Flat,
                .BackColor = Color.FromArgb(0, 77, 64),
                .ForeColor = GameTheme.Teal,
                .Font = GameTheme.FontIsi(9.5F, True),
                .Cursor = Cursors.Hand,
                .Margin = New Padding(0)
            }
            btnProses.FlatAppearance.BorderColor = GameTheme.Teal
            AddHandler btnProses.Click, Sub(s, e) RaiseEvent ProsesClicked(Me)
            TambahBaris(susunan, btnProses)
        End If

        AddHandler Me.Click, Sub(s, e) RaiseEvent Dipilih(Me)
        PasangKlikPilih(susunan)
    End Sub

    Private Sub TambahBaris(susunan As TableLayoutPanel, kontrol As Control)
        susunan.RowCount += 1
        susunan.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        susunan.Controls.Add(kontrol, 0, susunan.RowCount - 1)
    End Sub

    Private Sub PasangKlikPilih(kontrol As Control)
        If Not TypeOf kontrol Is Button Then
            AddHandler kontrol.Click, Sub(s, e) RaiseEvent Dipilih(Me)
        End If
        For Each anak As Control In kontrol.Controls
            PasangKlikPilih(anak)
        Next
    End Sub
End Class
