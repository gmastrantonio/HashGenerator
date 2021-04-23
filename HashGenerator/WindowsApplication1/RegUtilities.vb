Imports System.IO
Imports System.ComponentModel

Public Class RegUtilities

    Private backgroundWorker As System.ComponentModel.BackgroundWorker
    Dim keysReadWritePermissions As New List(Of String)
    Dim loggedReg As New List(Of String)
    Dim isSetup As Boolean = False
    Dim ignoreHkeyUser As Boolean = False


    Private Sub RegUtilities_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub

    Private Sub RegUtilities_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CenterForm(Me)
    End Sub

    Public Shared Sub CenterForm(ByVal frm As Form, Optional ByVal parent As Form = Nothing)
        Dim r As Rectangle
        If parent IsNot Nothing Then
            r = parent.RectangleToScreen(parent.ClientRectangle)
        Else
            r = Screen.FromPoint(frm.Location).WorkingArea
        End If

        Dim x = r.Left + (r.Width - frm.Width) \ 2
        Dim y = r.Top + (r.Height - frm.Height) \ 2
        frm.Location = New Point(x, y)
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        InitMenu.Show()
        Me.Hide()
    End Sub

    Private Sub btn_browse_Click(sender As Object, e As EventArgs) Handles btn_browse.Click
        If (FolderBrowserDialog2.ShowDialog().Equals(DialogResult.OK)) Then
            txtPercorso.Text = FolderBrowserDialog2.SelectedPath
        End If
    End Sub


    Private Function manageErrors() As String
        Dim result As String = String.Empty
        If String.IsNullOrEmpty(txtPercorso.Text) Then
            result = "Percorso inserito non valido"
        ElseIf txtPercorso.Text.Length < 5 Then
            result = "Il percorso che hai inserito e' inferiore a 5 char"
        End If
        Return result
    End Function

    Private Sub backgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs)
        btn_doIt.Enabled = True
        Application.DoEvents()
    End Sub


    Private Sub doIt(sender As Object, e As EventArgs) Handles btn_doIt.Click
        btn_doIt.Enabled = False
        Application.DoEvents()
        backgroundWorker = New BackgroundWorker()
        backgroundWorker.WorkerReportsProgress = True
        AddHandler backgroundWorker.DoWork, AddressOf backgroundWorker1_DoWork
        AddHandler backgroundWorker.RunWorkerCompleted, AddressOf backgroundWorker1_RunWorkerCompleted
        AddHandler backgroundWorker.ProgressChanged, AddressOf backgroundWorker1_ProgressChanged
        backgroundWorker.RunWorkerAsync()
    End Sub

    Private Sub backgroundWorker1_ProgressChanged(sender As Object, e As ProgressChangedEventArgs)
        '
    End Sub


    Private Sub backgroundWorker1_DoWork()
        Dim result As Integer = -99
        Try
            backgroundWorker.ReportProgress(0, "Working...")
            Dim errors As String = manageErrors()
            If String.IsNullOrEmpty(errors) Then
                result = utilityAnalyzer()
            Else
                MessageBox.Show(errors, "Errore!", MessageBoxButtons.OK)
            End If
            backgroundWorker.ReportProgress(100, "Complete!")
        Catch ex As Exception
            My.Application.Log.WriteException(ex, TraceEventType.Error, "Exception in doIt")
            MessageBox.Show(ex.ToString, "Errore!", MessageBoxButtons.OK)
        End Try
        My.Application.Log.WriteEntry("doIt - Result: " + result.ToString, TraceEventType.Information)
    End Sub

    Private Function utilityAnalyzer() As Integer
        Dim result As Integer = 0

        Try
            Dim FileLocation As DirectoryInfo = New DirectoryInfo(txtPercorso.Text)
            Dim fi As List(Of FileInfo) = New List(Of FileInfo)
            Dim dllDict As New Dictionary(Of String, String)

            isSetup = optButtonSetup.Checked
            ignoreHkeyUser = ckBoxHKU.Checked

            log("SETUP option enabled: " + isSetup.ToString)
            log("ignoreHkeyUser option enabled: " + ignoreHkeyUser.ToString)

            Dim extensionList As List(Of String) = New List(Of String)
            extensionList.Add(".cmd")
            extensionList.Add(".bat")
            extensionList.Add(".reg")
            log("Extension to check: cmd, bat, reg")
            backgroundWorker.ReportProgress(10, "Working...")
            For Each myFile In FileLocation.GetFiles("*", IO.SearchOption.AllDirectories)
                If (myFile IsNot Nothing) Then

                    If extensionList.Contains(Path.GetExtension(myFile.ToString.ToLower)) Then
                        log(String.Empty)
                        Select Case Path.GetExtension(myFile.ToString.ToLower)
                            Case ".cmd", ".bat"
                                If isSetup Then
                                    log("*******" + vbCrLf + "Analyzing file: " + Path.GetFullPath(myFile.FullName))
                                    result = analyzeCmd(Path.GetFullPath(myFile.FullName))
                                End If
                            Case ".reg"
                                log("*******" + vbCrLf + ("Analyzing file: " + Path.GetFullPath(myFile.FullName)))
                                result = analyzeReg(Path.GetFullPath(myFile.FullName))
                        End Select
                    End If

                End If
            Next

        Catch ex As Exception

        End Try

        Return result
    End Function

    Private Function analyzeCmd(ByVal cmdPath As String) As Integer
        Dim result As Integer = 0
        Dim lineToLog As String = String.Empty


        keysReadWritePermissions.Add("reg import")
        keysReadWritePermissions.Add("regedit")
        keysReadWritePermissions.Add("reg add")
        keysReadWritePermissions.Add("reg query")

        log(String.Empty)

        Try
            Dim lines As String() = File.ReadAllLines(cmdPath)
            backgroundWorker.ReportProgress(20, "Working...")
            For Each line As String In lines

                If Not String.IsNullOrEmpty(line) OrElse Not line.StartsWith("::") OrElse Not line.StartsWith("rem") Then

                    For Each keyPattern As String In keysReadWritePermissions

                        If line.ToLower.Contains(keyPattern) Then
                            log("Line: " + line)
                            lineToLog = line.Substring(line.ToLower.LastIndexOf(keyPattern))
                            checkAndLogToCopy(lineToLog)
                        End If

                    Next
                    backgroundWorker.ReportProgress(40, "Working...")

                End If
            Next


        Catch ex As Exception
            result = -99
        End Try

        Return result
    End Function

    Private Function analyzeReg(ByVal regPath As String) As Integer
        log("Analyzing reg: " + regPath)
        Dim result As Integer = 0
        Try
            Dim serverPath As String = txtPercorso.Text
            If Not String.IsNullOrEmpty(regPath) AndAlso regPath.Substring(1, 1).Equals(":") Then
                'the regPath is already normalized
                If File.Exists(regPath) Then
                    'reg is in U folder, under files
                    Dim lines As String() = File.ReadAllLines(regPath)
                    For Each line As String In lines
                        If line.Trim(" ").StartsWith("[H") Then
                            checkAndLogToCopy(line.Trim(" ").Trim("[").Trim("]"))
                        End If
                    Next
                Else
                    log("[WARNING] File not found in local path: " + regPath)
                    If serverPath.EndsWith("\") Then
                        serverPath = serverPath.Trim("\")
                    End If
                    serverPath = regPath.ToUpper.Replace("C:\VASSALLO", serverPath + "\data\app_vassallo")
                    If File.Exists(serverPath) Then
                        'reg is in U folder, under files
                        Dim lines As String() = File.ReadAllLines(serverPath)
                        For Each line As String In lines
                            If line.Trim(" ").StartsWith("[H") Then
                                checkAndLogToCopy(line.Trim(" ").Trim("[").Trim("]"))
                            End If
                        Next
                    Else
                        log("[WARNING] File not found in server app_vassallo path: " + serverPath)
                        serverPath = regPath.ToUpper.Replace("\data\app_vassallo", "\data\app")
                        If File.Exists(serverPath) Then
                            'reg is in U folder, under files
                            Dim lines As String() = File.ReadAllLines(serverPath)
                            For Each line As String In lines
                                If line.Trim(" ").StartsWith("[H") Then
                                    checkAndLogToCopy(line.Trim(" ").Trim("[").Trim("]"))
                                End If
                            Next
                        Else
                            log("[WARNING] File not found in server app path: " + serverPath)
                        End If
                    End If
                End If
            Else
                'regPath need to be normalized
                result = analyzeReg(normalizeRegPath(regPath))
            End If
        Catch ex As Exception
            result = -99
        End Try
        backgroundWorker.ReportProgress(80, "Working...")
        Return result
    End Function

    Private Function normalizeRegPath(ByVal regPath As String) As String
        regPath = regPath.ToUpper

        For Each element As String In keysReadWritePermissions
            regPath = regPath.Replace(element.ToUpper, String.Empty)
        Next

        regPath = regPath.Replace("/C", String.Empty)
        regPath = regPath.Replace("/D", String.Empty)
        regPath = regPath.Replace("/E", String.Empty)
        regPath = regPath.Replace("/F", String.Empty)
        regPath = regPath.Replace("/K", String.Empty)
        regPath = regPath.Replace("/S", String.Empty)
        regPath = regPath.Replace("/T", String.Empty)
        regPath = regPath.Replace("/R", String.Empty)
        regPath = regPath.Replace("/V", String.Empty)
        regPath = regPath.Replace("/Y", String.Empty)
        regPath = regPath.Replace("/Z", String.Empty)

        regPath = regPath.Replace("%REGISTRY%", "_W10")

        regPath = regPath.Replace(" ", String.Empty)

        log("File di reg normalizzato: " + regPath)

        If Not regPath.Substring(1, 1).Equals(":") Then
            log("Impossibile normalizzare " + regPath)
            regPath = String.Empty
        End If

        Return regPath

    End Function


    Private Sub log(ByVal slog As String)
        txt_log.AppendText(slog + vbCrLf)
    End Sub

    Private Sub checkAndLogToCopy(ByVal slog As String)

        If slog.ToLower.EndsWith(".reg") Then
            'is a reg file imported via cmd [regedit], we'll need to open it e check for every key in reg file
            log("analyzing reg file imported via cmd")
            analyzeReg(slog)
        Else
            If Not loggedReg.Contains(slog) Then
                loggedReg.Add(slog)
                If slog.ToLower.StartsWith("reg query") Then
                    slog = slog.Replace("%WOW%", "WOW6432Node\")
                    txt_regquery.AppendText(slog + vbCrLf)
                Else
                    If slog.StartsWith("HKEY_USERS") Or slog.StartsWith("HKEY_CURRENT_USER") Then
                        If Not ignoreHkeyUser Then
                            'is a reg import instruction via cmdline or a normalized line
                            txt_info.AppendText(slog + vbCrLf)
                        End If
                    Else
                        txt_info.AppendText(slog + vbCrLf)
                    End If
                End If
            End If
        End If

    End Sub

    'allow the users to select all textcontent
    Private Sub txt_info_KeyPress(ByVal sender As Object, ByVal _
    e As System.Windows.Forms.KeyPressEventArgs) Handles _
    txt_info.KeyPress
        If e.KeyChar = Convert.ToChar(1) Then
            DirectCast(sender, TextBox).SelectAll()
            e.Handled = True
        End If
    End Sub

    'allow the users to select all textcontent
    Private Sub txt_log_KeyPress(ByVal sender As Object, ByVal _
    e As System.Windows.Forms.KeyPressEventArgs) Handles _
    txt_log.KeyPress
        If e.KeyChar = Convert.ToChar(1) Then
            DirectCast(sender, TextBox).SelectAll()
            e.Handled = True
        End If
    End Sub

    Private Sub btn_info_copia_Click(sender As Object, e As EventArgs) Handles btn_info_copia.Click
        'txt_log_copy_all
        Clipboard.Clear()
        Clipboard.SetText(txt_log.Text)
    End Sub

    Private Sub btn_reg_copia_Click(sender As Object, e As EventArgs) Handles btn_reg_copia.Click
        'txt_info
        Clipboard.Clear()
        Clipboard.SetText(txt_info.Text)
    End Sub

    Private Sub btn_reg_query_copia_Click(sender As Object, e As EventArgs) Handles btn_reg_query_copia.Click
        'txt_regquery
        Clipboard.Clear()
        Clipboard.SetText(txt_regquery.Text)
    End Sub


End Class