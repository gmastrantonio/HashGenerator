Public Class InitMenu

    Private Sub btn_Hash_Click(sender As Object, e As EventArgs) Handles btn_Hash.Click
        Hash.Show()
        Me.Hide()
    End Sub

    Private Sub InitMenu_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub

    Private Sub InitMenu_Load(sender As Object, e As EventArgs) Handles Me.Load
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

    Private Sub btn_Reg_Click(sender As Object, e As EventArgs) Handles btn_Reg.Click
        RegUtilities.Show()
        Me.Hide()
    End Sub
End Class