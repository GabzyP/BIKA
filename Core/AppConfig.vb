Imports System.IO
Imports System.Text.Json

Public Module AppConfig
    ' Nilai cadangan yang tertanam di kode supaya .exe single-file tetap bisa jalan
    ' tanpa appsettings.json. Ini hanya URL proyek + publishable/anon key (aman terlihat).
    ' JANGAN pernah menaruh secret/service_role key di sini.
    Private Const DefaultUrl As String = "https://kxkoeybrcyftfjmtsobk.supabase.co"
    Private Const DefaultAnonKey As String = "sb_publishable_iUodPZw0onKkJJcKAk80iA_Pc2WwpJo"

    Public Url As String
    Public AnonKey As String

    Public Sub Load()
        Dim fileUrl As String = Nothing
        Dim fileKey As String = Nothing

        ' Coba baca appsettings.json seperti sebelumnya. Kalau file tidak ada,
        ' rusak, atau key-nya kosong, nilai di bawah akan memakai konstanta cadangan.
        Dim p = Path.Combine(AppContext.BaseDirectory, "appsettings.json")
        If File.Exists(p) Then
            Try
                Using doc = JsonDocument.Parse(File.ReadAllText(p))
                    Dim root = doc.RootElement
                    If root.ValueKind = JsonValueKind.Object Then
                        Dim el As JsonElement
                        If root.TryGetProperty("SupabaseUrl", el) AndAlso el.ValueKind = JsonValueKind.String Then
                            fileUrl = el.GetString()
                        End If
                        If root.TryGetProperty("SupabaseAnonKey", el) AndAlso el.ValueKind = JsonValueKind.String Then
                            fileKey = el.GetString()
                        End If
                    End If
                End Using
            Catch
                ' File tidak bisa dibaca / JSON rusak: biarkan memakai nilai cadangan.
            End Try
        End If

        Url = If(String.IsNullOrWhiteSpace(fileUrl), DefaultUrl, fileUrl.Trim()).TrimEnd("/"c)
        AnonKey = If(String.IsNullOrWhiteSpace(fileKey), DefaultAnonKey, fileKey.Trim())

        ' Pertahankan perilaku lama: penanda GANTI di appsettings tetap dianggap salah.
        If Url.Contains("GANTI") OrElse AnonKey.Contains("GANTI") Then
            Throw New InvalidOperationException("appsettings.json belum diisi URL/anon key Supabase.")
        End If
    End Sub
End Module
