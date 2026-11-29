Imports System.Text.RegularExpressions

Public Module UiKit
    ' ── Palet Dark / Tactical Agency ──────────────────────────────────────────
    Public ReadOnly BgBase     As Color = Color.FromArgb(15,  20,  26)
    Public ReadOnly BgSurface  As Color = Color.FromArgb(24,  32,  42)
    Public ReadOnly BgElevated As Color = Color.FromArgb(32,  43,  56)
    Public ReadOnly BorderSubtle As Color = Color.FromArgb(48, 63,  80)
    Public ReadOnly AccentTeal As Color = Color.FromArgb(20,  184, 166)
    Public ReadOnly AccentAmber As Color = Color.FromArgb(245, 158, 11)
    Public ReadOnly TextPrimary As Color = Color.FromArgb(241, 245, 249)
    Public ReadOnly TextMuted  As Color = Color.FromArgb(148, 163, 184)

    ' ── Error-safe async runner ───────────────────────────────────────────────
    Public Async Function Guard(act As Func(Of Task)) As Task
        Try
            Await act()
        Catch ex As BikaException
            MessageBox.Show(ex.Message, "SI-BIKA", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "SI-BIKA", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Async Function TryRun(act As Func(Of Task)) As Task(Of Boolean)
        Try
            Await act()
            Return True
        Catch ex As BikaException
            MessageBox.Show(ex.Message, "SI-BIKA", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "SI-BIKA", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    Public Sub Info(msg As String)
        MessageBox.Show(msg, "SI-BIKA", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' ── Control factory helpers ───────────────────────────────────────────────
    Public Function Btn(text As String, act As Func(Of Task), Optional outlined As Boolean = False) As Button
        Dim b As New Button With {
            .Text         = text,
            .AutoSize     = True,
            .Margin       = New Padding(4),
            .FlatStyle    = FlatStyle.Flat,
            .BackColor    = If(outlined, BgElevated, AccentTeal),
            .ForeColor    = If(outlined, TextPrimary, BgBase),
            .Font         = New Font("Segoe UI", 9, FontStyle.Bold),
            .Cursor       = Cursors.Hand,
            .Padding      = New Padding(6, 3, 6, 3)
        }
        b.FlatAppearance.BorderColor = If(outlined, AccentTeal, AccentTeal)
        b.FlatAppearance.BorderSize  = If(outlined, 1, 0)
        AddHandler b.Click, Async Sub(s, e) Await Guard(act)
        Return b
    End Function

    Public Function Txt(hint As String, Optional w As Integer = 240, Optional pass As Boolean = False) As TextBox
        Dim t As New TextBox With {
            .Width                  = w,
            .Margin                 = New Padding(4),
            .UseSystemPasswordChar  = pass,
            .BackColor              = BgElevated,
            .ForeColor              = TextPrimary,
            .BorderStyle            = BorderStyle.FixedSingle,
            .Font                   = New Font("Segoe UI", 10)
        }
        ' Use Tag to store hint text for placeholder simulation
        t.Tag = hint
        If t.Text = "" Then
            t.ForeColor = TextMuted
            t.Text      = hint
        End If
        AddHandler t.Enter, Sub(s, ev)
                                If t.Text = hint Then t.Text = "" : t.ForeColor = TextPrimary : t.UseSystemPasswordChar = pass
                            End Sub
        AddHandler t.Leave, Sub(s, ev)
                                If t.Text = "" Then t.Text = hint : t.ForeColor = TextMuted : t.UseSystemPasswordChar = False
                            End Sub
        Return t
    End Function

    ''' <summary>Get text from a Txt() box, returning "" if placeholder is shown.</summary>
    Public Function TxtVal(t As TextBox) As String
        If t.Tag IsNot Nothing AndAlso t.Text = t.Tag.ToString() Then Return ""
        Return t.Text.Trim()
    End Function

    Public Function Combo(hint As String, Optional w As Integer = 240) As ComboBox
        Dim c As New ComboBox With {
            .Width         = w,
            .Margin        = New Padding(4),
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .BackColor     = BgElevated,
            .ForeColor     = TextPrimary,
            .FlatStyle     = FlatStyle.Flat,
            .Font          = New Font("Segoe UI", 10)
        }
        Return c
    End Function

    ''' <summary>
    ''' Ambil nilai integer dari ComboBox, baik yang diikat ke DataTable maupun item biasa.
    ''' Menangani kasus SelectedValue berupa DataRowView (binding DataTable WinForms).
    ''' </summary>
    Public Function ComboVal(c As ComboBox) As Integer
        If c.SelectedValue Is Nothing Then Throw New BikaException("Pilihan wajib diisi.")
        If TypeOf c.SelectedValue Is DataRowView Then
            Dim drv = CType(c.SelectedValue, DataRowView)
            Dim col = If(c.ValueMember <> "", c.ValueMember, drv.Row.Table.Columns(0).ColumnName)
            Return Convert.ToInt32(drv(col))
        End If
        Return Convert.ToInt32(c.SelectedValue)
    End Function

    Public Function Lbl(text As String, Optional bold As Boolean = False) As Label
        Return New Label With {
            .Text      = text,
            .AutoSize  = True,
            .Margin    = New Padding(6),
            .ForeColor = TextPrimary,
            .BackColor = Color.Transparent,
            .Font      = New Font("Segoe UI", 10, If(bold, FontStyle.Bold, FontStyle.Regular))
        }
    End Function

    Public Function Bar() As FlowLayoutPanel
        Return New FlowLayoutPanel With {
            .Dock         = DockStyle.Top,
            .AutoSize     = True,
            .WrapContents = True,
            .Padding      = New Padding(4),
            .BackColor    = BgSurface
        }
    End Function

    Public Function MakeGrid(Optional editable As Boolean = False) As DataGridView
        Dim g As New DataGridView With {
            .Dock                   = DockStyle.Fill,
            .ReadOnly               = Not editable,
            .AllowUserToAddRows     = False,
            .AllowUserToDeleteRows  = False,
            .SelectionMode          = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect            = False,
            .AutoSizeColumnsMode    = DataGridViewAutoSizeColumnsMode.AllCells,
            .BackgroundColor        = BgSurface,
            .BorderStyle            = BorderStyle.None,
            .RowHeadersVisible      = False,
            .EnableHeadersVisualStyles = False
        }
        g.ColumnHeadersDefaultCellStyle.BackColor = BgElevated
        g.ColumnHeadersDefaultCellStyle.ForeColor = AccentTeal
        g.ColumnHeadersDefaultCellStyle.Font      = New Font("Segoe UI", 9, FontStyle.Bold)
        g.DefaultCellStyle.BackColor              = BgSurface
        g.DefaultCellStyle.ForeColor              = TextPrimary
        g.AlternatingRowsDefaultCellStyle.BackColor = BgElevated
        Return g
    End Function

    ''' <summary>Terapkan gaya Dark/Tactical ke DataGridView yang sudah dibuat di Designer.</summary>
    Public Sub StyleGrid(g As DataGridView)
        g.BackgroundColor           = BgSurface
        g.GridColor                 = BgElevated
        g.BorderStyle               = BorderStyle.None
        g.RowHeadersVisible         = False
        g.AllowUserToAddRows        = False
        g.AllowUserToDeleteRows     = False
        g.ReadOnly                  = True
        g.SelectionMode             = DataGridViewSelectionMode.FullRowSelect
        g.MultiSelect               = False
        g.AutoSizeColumnsMode       = DataGridViewAutoSizeColumnsMode.AllCells
        g.EnableHeadersVisualStyles = False
        g.ColumnHeadersBorderStyle  = DataGridViewHeaderBorderStyle.None
        g.ColumnHeadersDefaultCellStyle.BackColor = BgElevated
        g.ColumnHeadersDefaultCellStyle.ForeColor = AccentTeal
        g.ColumnHeadersDefaultCellStyle.Font      = New Font("Segoe UI", 9, FontStyle.Bold)
        g.ColumnHeadersHeight       = 36
        g.DefaultCellStyle.BackColor              = BgSurface
        g.DefaultCellStyle.ForeColor              = TextPrimary
        g.DefaultCellStyle.Font                   = New Font("Segoe UI", 9.5)
        g.DefaultCellStyle.SelectionBackColor     = AccentTeal
        g.DefaultCellStyle.SelectionForeColor     = BgBase
        g.AlternatingRowsDefaultCellStyle.BackColor = BgElevated
        g.AlternatingRowsDefaultCellStyle.ForeColor = TextPrimary
        g.RowsDefaultCellStyle.BackColor          = BgSurface
        g.CellBorderStyle           = DataGridViewCellBorderStyle.SingleHorizontal
    End Sub

    ''' <summary>Apply dark owner-draw style to a TabControl.</summary>
    Public Sub StyleTab(t As TabControl)
        t.DrawMode  = TabDrawMode.OwnerDrawFixed
        t.Appearance = TabAppearance.Normal
        AddHandler t.DrawItem, Sub(s, ev)
                                   Dim gr      = ev.Graphics
                                   Dim bounds  = ev.Bounds
                                   Dim sel     = (ev.Index = t.SelectedIndex)
                                   Dim bgCol   = If(sel, AccentTeal,  BgElevated)
                                   Dim fgCol   = If(sel, BgBase,      TextMuted)
                                   Using br As New SolidBrush(bgCol)
                                       gr.FillRectangle(br, bounds)
                                   End Using
                                   Dim txt = t.TabPages(ev.Index).Text
                                   Using sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                                       Using fb As New SolidBrush(fgCol)
                                           gr.DrawString(txt, New Font("Segoe UI", 9, If(sel, FontStyle.Bold, FontStyle.Regular)), fb, RectangleF.op_Implicit(bounds), sf)
                                       End Using
                                   End Using
                               End Sub
    End Sub

    Public Sub Bind(g As DataGridView, dt As DataTable)
        g.DataSource = dt
        For Each c As DataGridViewColumn In g.Columns
            c.HeaderText = Regex.Replace(c.Name, "_", " ").ToUpper()
            If c.ValueType Is GetType(Decimal) Then
                If Regex.IsMatch(c.Name, "biaya|tarif|total|harga|estimasi|uang|sisa|pendapatan|untung|diterima|jasa|nilai") Then c.DefaultCellStyle.Format = "N0" Else c.DefaultCellStyle.Format = "0.##"
            ElseIf c.ValueType Is GetType(DateTime) Then
                c.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"
            End If
        Next
        If g.Columns.Contains("terbengkalai") Then
            For Each r As DataGridViewRow In g.Rows
                If Not IsDBNull(r.Cells("terbengkalai").Value) AndAlso CBool(r.Cells("terbengkalai").Value) Then r.DefaultCellStyle.BackColor = Color.FromArgb(80, 30, 30)
            Next
        End If
    End Sub

    Public Function SelRow(g As DataGridView) As DataRowView
        If g.CurrentRow Is Nothing OrElse g.CurrentRow.DataBoundItem Is Nothing Then Throw New BikaException("Pilih satu baris pada tabel terlebih dahulu.")
        Return CType(g.CurrentRow.DataBoundItem, DataRowView)
    End Function

    Public Function CellText(r As DataRowView, col As String) As String
        Return If(IsDBNull(r(col)), "", r(col).ToString())
    End Function

    Public Function Num(s As String, nama As String) As Decimal
        Dim d As Decimal
        If Not Decimal.TryParse(s, Globalization.NumberStyles.Number, Globalization.CultureInfo.InvariantCulture, d) Then Throw New BikaException(nama & " harus berupa angka (gunakan titik untuk desimal, tanpa pemisah ribuan).")
        Return d
    End Function

    Public Function TabPageOf(title As String, ctl As Control) As TabPage
        Dim p As New TabPage(title) With {.BackColor = BgSurface, .ForeColor = TextPrimary}
        ctl.Dock = DockStyle.Fill
        p.Controls.Add(ctl)
        Return p
    End Function

    ''' <summary>Dialog input sederhana: kembalikan nilai tiap kolom, atau Nothing bila dibatalkan.</summary>
    Public Function Ask(title As String, ParamArray labels() As String) As String()
        Using d As New DlgForm(title, 480, 140 + labels.Length * 62)
            Dim boxes As New List(Of TextBox)
            For Each l In labels
                Dim t = Txt(l, 420)
                boxes.Add(t)
                d.Body.Controls.Add(t)
            Next
            d.OkAction = Function() Task.CompletedTask
            If d.ShowDialog() <> DialogResult.OK Then Return Nothing
            Return boxes.Select(Function(b) TxtVal(b)).ToArray()
        End Using
    End Function
End Module

''' <summary>Base dialog form used by ResultDialog and inline dialogs (EditMaster, Ask, etc.).</summary>
Public Class DlgForm
    Inherits System.Windows.Forms.Form
    Public ReadOnly Body As New FlowLayoutPanel With {
        .Dock          = DockStyle.Fill,
        .FlowDirection = FlowDirection.TopDown,
        .WrapContents  = False,
        .AutoScroll    = True,
        .Padding       = New Padding(8),
        .BackColor     = BgSurface
    }
    Private ReadOnly Foot As New FlowLayoutPanel With {
        .Dock             = DockStyle.Bottom,
        .Height           = 56,
        .FlowDirection    = FlowDirection.RightToLeft,
        .BackColor        = BgElevated
    }
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property OkAction As Func(Of Task)

    Public Sub New(title As String, Optional w As Integer = 560, Optional h As Integer = 560)
        Text            = title
        Width           = w
        Height          = h
        StartPosition   = FormStartPosition.CenterParent
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox     = False
        MinimizeBox     = False
        BackColor       = BgBase
        ForeColor       = TextPrimary

        Controls.Add(Body)
        Controls.Add(Foot)

        Dim ok As New Button With {
            .Text      = "Simpan",
            .AutoSize  = True,
            .Margin    = New Padding(6, 10, 6, 6),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = AccentTeal,
            .ForeColor = BgBase,
            .Font      = New Font("Segoe UI", 9, FontStyle.Bold),
            .Padding   = New Padding(8, 3, 8, 3)
        }
        ok.FlatAppearance.BorderSize = 0

        Dim cancel As New Button With {
            .Text      = "Batal",
            .AutoSize  = True,
            .Margin    = New Padding(6, 10, 6, 6),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = BgElevated,
            .ForeColor = TextPrimary,
            .Font      = New Font("Segoe UI", 9),
            .Padding   = New Padding(8, 3, 8, 3)
        }
        cancel.FlatAppearance.BorderColor = AccentTeal
        cancel.FlatAppearance.BorderSize  = 1

        AddHandler ok.Click, Async Sub(s, e)
                                 If Await TryRun(Function() If(OkAction Is Nothing, Task.CompletedTask, OkAction())) Then DialogResult = DialogResult.OK
                             End Sub
        AddHandler cancel.Click, Sub(s, e) DialogResult = DialogResult.Cancel
        Foot.Controls.Add(ok)
        Foot.Controls.Add(cancel)
    End Sub
End Class
