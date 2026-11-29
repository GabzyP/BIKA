Option Strict Off

Imports System.IO
Imports System.Media
Imports System.Runtime.InteropServices
Imports System.Text.Json

Public Module SoundService
    Private ReadOnly BaseDir As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SI-BIKA")
    Private ReadOnly SoundsDir As String = Path.Combine(BaseDir, "sounds")
    Private ReadOnly SettingsPath As String = Path.Combine(BaseDir, "sound-settings.json")

    Private ReadOnly _map As New Dictionary(Of Integer, String)
    Private ReadOnly _wavPlayers As New Dictionary(Of Integer, SoundPlayer)
    Private ReadOnly _wmpPlayers As New Dictionary(Of Integer, Object)
    Private _loaded As Boolean

    <DllImport("winmm.dll", CharSet:=CharSet.Unicode)>
    Private Function mciSendString(command As String, buffer As Text.StringBuilder, bufferSize As Integer, hwndCallback As IntPtr) As Integer
    End Function

    Public Sub LoadSettings()
        _map.Clear()
        Try
            If File.Exists(SettingsPath) Then
                Dim json = File.ReadAllText(SettingsPath)
                Dim raw = JsonSerializer.Deserialize(Of Dictionary(Of String, String))(json)
                If raw IsNot Nothing Then
                    For Each kv In raw
                        Dim id As Integer
                        If Integer.TryParse(kv.Key, id) AndAlso Not String.IsNullOrWhiteSpace(kv.Value) Then
                            _map(id) = kv.Value
                        End If
                    Next
                End If
            End If
        Catch
            ' Abaikan file konfigurasi rusak
        End Try
        _loaded = True
    End Sub

    Private Sub EnsureLoaded()
        If Not _loaded Then LoadSettings()
    End Sub

    Private Sub SaveSettings()
        Directory.CreateDirectory(BaseDir)
        Dim raw As New Dictionary(Of String, String)
        For Each kv In _map
            raw(kv.Key.ToString()) = kv.Value
        Next
        Dim json = JsonSerializer.Serialize(raw, New JsonSerializerOptions With {.WriteIndented = True})
        File.WriteAllText(SettingsPath, json)
    End Sub

    Public Function HasSound(itemId As Integer) As Boolean
        EnsureLoaded()
        If Not _map.ContainsKey(itemId) Then Return False
        Return File.Exists(Path.Combine(SoundsDir, _map(itemId)))
    End Function

    Public Sub SetSound(itemId As Integer, sourcePath As String)
        EnsureLoaded()
        If String.IsNullOrWhiteSpace(sourcePath) OrElse Not File.Exists(sourcePath) Then Return
        Directory.CreateDirectory(SoundsDir)

        Dim origName = Path.GetFileName(sourcePath)
        For Each ch In Path.GetInvalidFileNameChars()
            origName = origName.Replace(ch, "_"c)
        Next
        Dim destName = $"{itemId}_{origName}"
        Dim destPath = Path.Combine(SoundsDir, destName)

        StopItem(itemId)
        File.Copy(sourcePath, destPath, True)
        _map(itemId) = destName
        SaveSettings()
    End Sub

    Public Sub ClearSound(itemId As Integer)
        EnsureLoaded()
        StopItem(itemId)
        If _map.ContainsKey(itemId) Then
            Dim oldFile = Path.Combine(SoundsDir, _map(itemId))
            _map.Remove(itemId)
            Try
                If File.Exists(oldFile) Then File.Delete(oldFile)
            Catch
            End Try
            SaveSettings()
        End If
    End Sub

    Public Sub PlayItem(itemId As Integer)
        EnsureLoaded()
        If Not _map.ContainsKey(itemId) Then Return
        Dim fullPath = Path.Combine(SoundsDir, _map(itemId))
        If Not File.Exists(fullPath) Then Return

        Dim ext = Path.GetExtension(fullPath).ToLowerInvariant()
        Try
            If ext = ".wav" Then
                Dim sp As SoundPlayer = Nothing
                If _wavPlayers.TryGetValue(itemId, sp) AndAlso sp IsNot Nothing Then
                    sp.Stop()
                    sp.Dispose()
                End If
                sp = New SoundPlayer(fullPath)
                _wavPlayers(itemId) = sp
                sp.Play()
            ElseIf ext = ".mp3" Then
                Dim t = Type.GetTypeFromProgID("WMPlayer.OCX")
                If t IsNot Nothing Then
                    Dim wmp As Object = Nothing
                    If Not _wmpPlayers.TryGetValue(itemId, wmp) OrElse wmp Is Nothing Then
                        wmp = Activator.CreateInstance(t)
                        _wmpPlayers(itemId) = wmp
                    End If
                    wmp.controls.stop()
                    wmp.URL = fullPath
                    wmp.controls.play()
                Else
                    Dim aliasName = $"bika_snd_{itemId}"
                    mciSendString($"close {aliasName}", Nothing, 0, IntPtr.Zero)
                    mciSendString($"open ""{fullPath}"" type mpegvideo alias {aliasName}", Nothing, 0, IntPtr.Zero)
                    mciSendString($"play {aliasName} from 0", Nothing, 0, IntPtr.Zero)
                End If
            End If
        Catch
            ' Abaikan file audio rusak/tidak valid saat pertarungan berlangsung
        End Try
    End Sub

    Private Sub StopItem(itemId As Integer)
        Try
            Dim sp As SoundPlayer = Nothing
            If _wavPlayers.TryGetValue(itemId, sp) AndAlso sp IsNot Nothing Then
                sp.Stop()
                sp.Dispose()
                _wavPlayers.Remove(itemId)
            End If
        Catch
        End Try
        Try
            Dim wmp As Object = Nothing
            If _wmpPlayers.TryGetValue(itemId, wmp) AndAlso wmp IsNot Nothing Then
                wmp.controls.stop()
            End If
        Catch
        End Try
    End Sub

    Public Sub StopAll()
        For Each id In New List(Of Integer)(_wavPlayers.Keys)
            StopItem(id)
        Next
        For Each id In New List(Of Integer)(_wmpPlayers.Keys)
            StopItem(id)
        Next
    End Sub
End Module
