Imports System.Drawing.Imaging
Imports System.IO
Imports System.Security.Cryptography

Public Class Hash

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Dim errors As String = manageErrors()
            If String.IsNullOrEmpty(errors) Then
                generaHash()
            Else
                MessageBox.Show(errors, "Errore!", MessageBoxButtons.OK)
            End If

        Catch ex As Exception
            My.Application.Log.WriteException(ex, TraceEventType.Error, "Exception in ExceptionLogTest ")
        End Try

    End Sub

    Private Function manageErrors() As String
        Dim result As String = String.Empty
        If String.IsNullOrEmpty(txtPercorso.Text) Then
            result = "Percorso inserito non valido"
        ElseIf Not batCheckBox.Checked AndAlso Not exeCheckBox.Checked AndAlso Not cmdCheckBox.Checked AndAlso Not ps1CheckBox.Checked AndAlso Not regCheckBox.Checked Then
            result = "Devi selezionare almeno una checkBox"
        ElseIf Not ckboxMD5.Checked AndAlso Not ckboxSHA256.Checked Then
            result = "Devi selezionare almeno un algoritmo tra SHA256 e MD5"
        End If
        Return result
    End Function

    Private Function replacePath(ByVal myPath As String) As String
        Dim bmyPath As String = String.Empty
        If myPath.ToUpper.Contains("APP_TEMP") Then
            bmyPath = myPath.Replace(txtPercorso.Text, "C:\temp")
        ElseIf myPath.ToUpper.Contains("APP_VASSALLO") Then
            bmyPath = myPath.Replace(txtPercorso.Text, "C:\Vassallo")
        Else
            bmyPath = myPath.Replace(txtPercorso.Text, "C:")
        End If
        Return bmyPath
    End Function

    Private Sub generaHash()
        Dim FileLocation As DirectoryInfo = New DirectoryInfo(txtPercorso.Text)
        Dim fi As List(Of FileInfo) = New List(Of FileInfo)
        Dim dllDict As New Dictionary(Of String, String)
        Dim itemFounded As Boolean = False
        Dim extensionDict As New Dictionary(Of String, Boolean)
        If exeCheckBox.Checked Then
            extensionDict.Add(exeCheckBox.Text, exeCheckBox.Checked)
        End If
        If cmdCheckBox.Checked Then
            extensionDict.Add(cmdCheckBox.Text, cmdCheckBox.Checked)
        End If
        If batCheckBox.Checked Then
            extensionDict.Add(batCheckBox.Text, batCheckBox.Checked)
        End If
        If ps1CheckBox.Checked Then
            extensionDict.Add(ps1CheckBox.Text, ps1CheckBox.Checked)
        End If
        If regCheckBox.Checked Then
            extensionDict.Add(regCheckBox.Text, regCheckBox.Checked)
        End If
        extensionDict.Add(".dll", True)
        For Each myFile In FileLocation.GetFiles("*", IO.SearchOption.AllDirectories)
            If (myFile IsNot Nothing) Then
                If extensionDict.ContainsKey(Path.GetExtension(myFile.ToString.ToLower)) Then
                    itemFounded = True
                    If (Path.GetExtension(myFile.ToString.ToLower) = ".dll") Then
                        Console.WriteLine("dll: " + myFile.ToString)
                        'If Not dllDict.ContainsKey(myFile.Name) Then
                        'dllDict.Add(myFile.Name, myFile.Name)
                        Console.WriteLine("dll aggiunta: " + myFile.Name)
                        Dim myPath As String = Path.GetFullPath(myFile.FullName)
                        ListBox4.Items.Add(replacePath(myPath))
                        ListBox5.Items.Add(myFile.Name)
                        If ckboxSHA256.Checked Then
                            Dim mySHA256 As SHA256 = SHA256Managed.Create()
                            Dim hashValue() As Byte
                            hashValue = mySHA256.ComputeHash(File.ReadAllBytes(myFile.FullName))
                            ListBox6.Items.Add(byteArrayToString(hashValue))
                        End If
                        If ckboxMD5.Checked Then
                            Dim myMD5 As MD5 = MD5CryptoServiceProvider.Create
                            Dim hashValueMD5() As Byte
                            hashValueMD5 = myMD5.ComputeHash(File.ReadAllBytes(myFile.FullName))
                            ListBox8.Items.Add(byteArrayToString(hashValueMD5))
                        End If

                        'End If
                    Else
                        ListBox2.Items.Add(myFile.Name)
                        If ckboxSHA256.Checked Then
                            Dim mySHA256 As SHA256 = SHA256Managed.Create()
                            Dim hashValue() As Byte
                            hashValue = mySHA256.ComputeHash(File.ReadAllBytes(myFile.FullName))
                            ListBox3.Items.Add(byteArrayToString(hashValue))
                        End If
                        If ckboxMD5.Checked Then
                            Dim myMD5 As MD5 = MD5CryptoServiceProvider.Create
                            Dim hashValueMD5() As Byte
                            hashValueMD5 = myMD5.ComputeHash(File.ReadAllBytes(myFile.FullName))
                            ListBox7.Items.Add(byteArrayToString(hashValueMD5))
                        End If

                        Dim myPath As String = Path.GetFullPath(myFile.FullName)
                        'If myPath.ToUpper.Contains("APP_TEMP") Then
                        '    myPath = myPath.Replace(txtPercorso.Text, "C:\temp")
                        'ElseIf myPath.ToUpper.Contains("APP_VASSALLO") Then
                        '    myPath = myPath.Replace(txtPercorso.Text, "C:\Vassallo")
                        'Else
                        '    myPath = myPath.Replace(txtPercorso.Text, "C:")
                        'End If
                        ListBox1.Items.Add(replacePath(myPath))
                    End If
                End If
            End If
        Next
        If Not itemFounded Then
            MsgBox("Nessun elemento trovato", MsgBoxStyle.Information, "Attenzione")
        End If
        Console.WriteLine("test")
    End Sub



    Public Function byteArrayToString(ByVal array() As Byte) As String
        Dim i As Integer
        Dim result As String = String.Empty
        For i = 0 To array.Length - 1
            result += (String.Format("{0:X2}", array(i)))
        Next i
        Return result

    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ListBox2.Items.Count > 0 Then
            Dim s1 As String = ""
            For Each itm In ListBox1.Items
                s1 += itm.ToString
                s1 += Chr(13)
            Next
            Clipboard.Clear()
            Clipboard.SetText(s1)
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        clearAll()
    End Sub

    Private Sub clearAll()
        ListBox1.Items.Clear()
        ListBox2.Items.Clear()
        ListBox3.Items.Clear()
        ListBox4.Items.Clear()
        ListBox5.Items.Clear()
        ListBox6.Items.Clear()
        ListBox7.Items.Clear()
        ListBox8.Items.Clear()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If ListBox2.Items.Count > 0 Then
            Dim s1 As String = ""
            For Each itm In ListBox2.Items
                s1 += itm.ToString
                s1 += Chr(13)
            Next
            Clipboard.Clear()
            Clipboard.SetText(s1)
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If ListBox3.Items.Count > 0 Then
            Dim s1 As String = ""
            For Each itm In ListBox3.Items
                s1 += itm.ToString
                s1 += Chr(13)
            Next
            Clipboard.Clear()
            Clipboard.SetText(s1)
        End If
    End Sub



    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If (FolderBrowserDialog1.ShowDialog().Equals(DialogResult.OK)) Then
            txtPercorso.Text = FolderBrowserDialog1.SelectedPath
        End If
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        If ListBox4.Items.Count > 0 Then
            Dim s1 As String = ""
            For Each itm In ListBox4.Items
                s1 += itm.ToString
                s1 += Chr(13)
            Next
            Clipboard.Clear()
            Clipboard.SetText(s1)
        End If
    End Sub

    Private Sub Hash_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        clearAll()
    End Sub


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load
        CenterForm(Me)
    End Sub

    Public Shared Sub CenterForm(ByVal frm As Form, Optional ByVal parent As Form = Nothing)
        '' Note: call this from frm's Load event!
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

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        If ListBox5.Items.Count > 0 Then
            Dim s1 As String = ""
            For Each itm In ListBox5.Items
                s1 += itm.ToString
                s1 += Chr(13)
            Next
            Clipboard.Clear()
            Clipboard.SetText(s1)
        End If
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        If ListBox6.Items.Count > 0 Then
            Dim s1 As String = ""
            For Each itm In ListBox6.Items
                s1 += itm.ToString
                s1 += Chr(13)
            Next
            Clipboard.Clear()
            Clipboard.SetText(s1)
        End If
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        InitMenu.Show()
        Me.Hide()
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        If ListBox7.Items.Count > 0 Then
            Dim s1 As String = ""
            For Each itm In ListBox7.Items
                s1 += itm.ToString
                s1 += Chr(13)
            Next
            Clipboard.Clear()
            Clipboard.SetText(s1)
        End If
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        If ListBox8.Items.Count > 0 Then
            Dim s1 As String = ""
            For Each itm In ListBox8.Items
                s1 += itm.ToString
                s1 += Chr(13)
            Next
            Clipboard.Clear()
            Clipboard.SetText(s1)
        End If
    End Sub
End Class