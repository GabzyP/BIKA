Public Class MissionBoardPanel
    Private tabel As DataTable
    Private kartuTerpilih As MissionCard

    Public Event TugaskanDiminta(board As MissionBoardPanel)
    Public Event BatalkanDiminta(board As MissionBoardPanel)

    Public Sub New()
        InitializeComponent()
        Dock = DockStyle.Fill
        cStatus.Items.AddRange({"", "Whisper", "Unleashed", "Salvation", "Exorcise", "Contain", "Death", "Silenced"})
        cStatus.SelectedIndex = 0
        cTier.Items.AddRange({"", "1", "2", "3", "4", "5"})
        cTier.SelectedIndex = 0
    End Sub

    Private Async Sub MissionBoardPanel_Load(sender As Object, e As EventArgs) Handles Me.Load
        If DesignMode Then Return
        Await Guard(AddressOf MuatUlang)
    End Sub

    ''' <summary>Muat ulang kartu dari server dengan filter yang sedang aktif di bar atas.</summary>
    Public Async Function MuatUlang() As Task
        tabel = Await ListAsync("misi", "status", cStatus.Text, "tier", cTier.Text, "q", tCari.Text.Trim(),
                                "dari", "", "sampai", "", "aktif", chkAktif.Checked)
        kartuTerpilih = Nothing
        papan.SuspendLayout()
        papan.Controls.Clear()
        papan.Controls.Add(lblKosong)
        For Each r As DataRow In tabel.Rows
            Dim card As New MissionCard(r)
            AddHandler card.Dipilih, AddressOf KartuDipilih
            papan.Controls.Add(card)
        Next
        lblKosong.Visible = (tabel.Rows.Count = 0)
        papan.ResumeLayout()
    End Function

    Private Sub KartuDipilih(card As MissionCard)
        If kartuTerpilih IsNot Nothing Then kartuTerpilih.Terpilih = False
        kartuTerpilih = card
        card.Terpilih = True
    End Sub

    ''' <summary>Baris misi yang sedang dipilih, dalam bentuk DataRowView.</summary>
    Public Function SelectedRowView() As DataRowView
        If kartuTerpilih Is Nothing OrElse tabel Is Nothing Then Throw New BikaException("Pilih satu kartu misi pada papan terlebih dahulu.")
        Dim dv As New DataView(tabel, $"id = {kartuTerpilih.MissionId}", "", DataViewRowState.CurrentRows)
        If dv.Count = 0 Then Throw New BikaException("Misi yang dipilih sudah tidak ada. Segarkan papan.")
        Return dv(0)
    End Function

    Private Async Sub btnSegar_Click(sender As Object, e As EventArgs) Handles btnSegar.Click
        Await Guard(AddressOf MuatUlang)
    End Sub

    Private Async Sub Filter_Changed(sender As Object, e As EventArgs) Handles cStatus.SelectedIndexChanged, cTier.SelectedIndexChanged, chkAktif.CheckedChanged
        If Not IsHandleCreated OrElse DesignMode Then Return
        Await Guard(AddressOf MuatUlang)
    End Sub

    Private Sub btnTugas_Click(sender As Object, e As EventArgs) Handles btnTugas.Click
        RaiseEvent TugaskanDiminta(Me)
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        RaiseEvent BatalkanDiminta(Me)
    End Sub
End Class
