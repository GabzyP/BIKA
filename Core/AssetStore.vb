Option Strict On

Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Net.Http
Imports System.Threading
Imports System.Threading.Tasks

''' <summary>
''' Pemuat aset gambar untuk .exe single-file.
''' Urutan: cache memori -> cache disk (%AppData%\SI-BIKA\aset-cache) -> folder Assets lokal
''' -> unduh dari Supabase Storage publik di latar belakang.
''' API Get() tetap sinkron: mengembalikan Image yang sudah tersedia, atau Nothing
''' sementara unduhan berjalan / gagal (pemanggil menampilkan panel gelap seperti biasa).
''' </summary>
Public Module AssetStore
    ' URL publik yang diminta. Jika host ini tidak bisa dijangkau (mis. beda/typo
    ' project ref), kode otomatis mencoba host dari AppConfig.Url sebagai cadangan.
    Private Const StorageUrl As String = "https://kxkoeybrcyftfjmtsobk.supabase.co/storage/v1/object/public/aset/"
    Private Const RetryDetik As Integer = 20

    Private ReadOnly Sync As New Object()
    Private ReadOnly Cache As New Dictionary(Of String, Image)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly Pending As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly FailedAt As New Dictionary(Of String, DateTime)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly Http As New HttpClient With {.Timeout = TimeSpan.FromSeconds(30)}

    Private ReadOnly CacheDir As String =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SI-BIKA", "aset-cache")

    ''' <summary>
    ''' Ambil gambar berdasarkan nama file (mis. "entitas_jin.png").
    ''' Tidak pernah melempar exception; mengembalikan Nothing bila belum tersedia.
    ''' </summary>
    Public Function [Get](namaFile As String) As Image
        If String.IsNullOrWhiteSpace(namaFile) Then Return Nothing
        namaFile = Path.GetFileName(namaFile.Trim())
        If namaFile = "" Then Return Nothing

        ' 1. Cache memori (hasil unduhan / pembacaan sebelumnya).
        SyncLock Sync
            Dim cached As Image = Nothing
            If Cache.TryGetValue(namaFile, cached) AndAlso cached IsNot Nothing Then Return cached
        End SyncLock

        ' 2. Cache disk hasil unduhan sebelumnya.
        Try
            Dim diskPath = Path.Combine(CacheDir, namaFile)
            If File.Exists(diskPath) Then
                Dim img = BacaGambar(diskPath)
                If img IsNot Nothing Then
                    SyncLock Sync
                        Cache(namaFile) = img
                    End SyncLock
                    Return img
                End If
            End If
        Catch
            ' Cache rusak / tidak bisa dibaca: lanjut ke aset lokal atau unduh ulang.
        End Try

        ' 3. Folder Assets lokal (saat masih ada, mis. mode pengembangan).
        Try
            Dim localPath = Path.Combine(AppContext.BaseDirectory, "Assets", namaFile)
            If File.Exists(localPath) Then
                Dim img = BacaGambar(localPath)
                If img IsNot Nothing Then
                    SyncLock Sync
                        Cache(namaFile) = img
                    End SyncLock
                    Return img
                End If
            End If
        Catch
            ' Folder aset lokal tidak ada / tidak terbaca: lanjut unduh.
        End Try

        ' 4. Belum ada: mulai unduhan latar belakang, jangan blokir UI.
        MulaiUnduh(namaFile)
        Return Nothing
    End Function

    Private Function BacaGambar(path As String) As Image
        Try
            Using fs As New FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)
                Using src = Image.FromStream(fs)
                    Return New Bitmap(src)
                End Using
            End Using
        Catch
            Return Nothing
        End Try
    End Function

    Private Function BytesKeGambar(bytes As Byte()) As Image
        Try
            Using ms As New MemoryStream(bytes, writable:=False)
                Using src = Image.FromStream(ms)
                    Return New Bitmap(src)
                End Using
            End Using
        Catch
            Return Nothing
        End Try
    End Function

    Private Sub MulaiUnduh(namaFile As String)
        SyncLock Sync
            If Pending.Contains(namaFile) Then Return

            Dim gagalPada As DateTime
            If FailedAt.TryGetValue(namaFile, gagalPada) AndAlso
               (DateTime.UtcNow - gagalPada).TotalSeconds < RetryDetik Then Return

            Pending.Add(namaFile)
        End SyncLock

        ' Jalankan di thread pool; jangan pernah menunggu di UI thread.
        Task.Run(Function() UnduhDanSimpanAsync(namaFile))
    End Sub

    Private Async Function UnduhDanSimpanAsync(namaFile As String) As Task
        Try
            Dim bytes = Await UnduhAsync(namaFile)
            If bytes Is Nothing OrElse bytes.Length = 0 Then Throw New IOException("Aset kosong.")
            Dim img = BytesKeGambar(bytes)
            If img Is Nothing Then Throw New InvalidDataException("Data bukan gambar yang valid.")

            SimpanKeDisk(namaFile, bytes)

            SyncLock Sync
                Cache(namaFile) = img
                FailedAt.Remove(namaFile)
            End SyncLock
        Catch
            ' Gagal unduh / decode / simpan: catat supaya tidak mencoba terus-menerus.
            SyncLock Sync
                FailedAt(namaFile) = DateTime.UtcNow
            End SyncLock
        Finally
            SyncLock Sync
                Pending.Remove(namaFile)
            End SyncLock
        End Try
    End Function

    Private Async Function UnduhAsync(namaFile As String) As Task(Of Byte())
        Dim escaped = Uri.EscapeDataString(namaFile)
        For Each basis In DaftarBasisUrl()
            Try
                Using resp = Await Http.GetAsync(basis & escaped, HttpCompletionOption.ResponseHeadersRead)
                    If resp.IsSuccessStatusCode Then
                        Return Await resp.Content.ReadAsByteArrayAsync()
                    End If
                End Using
            Catch
                ' Coba basis URL berikutnya (mis. host cadangan).
            End Try
        Next
        Return Nothing
    End Function

    Private Function DaftarBasisUrl() As String()
        Dim daftar As New List(Of String) From {StorageUrl}
        Try
            If Not String.IsNullOrWhiteSpace(AppConfig.Url) Then
                Dim dariConfig = AppConfig.Url.TrimEnd("/"c) & "/storage/v1/object/public/aset/"
                If Not daftar.Contains(dariConfig) Then daftar.Add(dariConfig)
            End If
        Catch
        End Try
        Return daftar.ToArray()
    End Function

    Private Sub SimpanKeDisk(namaFile As String, bytes As Byte())
        Try
            Directory.CreateDirectory(CacheDir)
            Dim target = Path.Combine(CacheDir, namaFile)
            Dim tmp = target & "." & Guid.NewGuid().ToString("N") & ".tmp"
            File.WriteAllBytes(tmp, bytes)
            If File.Exists(target) Then File.Delete(target)
            File.Move(tmp, target)
        Catch
            ' Cache disk bersifat opsional; kegagalan tidak boleh mengganggu aplikasi.
        End Try
    End Sub
End Module
