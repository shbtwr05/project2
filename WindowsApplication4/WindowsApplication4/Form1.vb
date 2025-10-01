Public Class Form1

    Dim x, y, w, k As String

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        i = InputBox("الرجا ادخال عدد بين الصفر و 15", "صندوق الادخال")
        If i >= 0 And i <= 15 Then
            Me.BackColor = System.Drawing.ColorTranslator.FromOle(QBColor(Val(i)))
        Else
            MsgBox("ادخال خاطئ",, "تنبية")

        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Randomize()
        Me.BackColor = System.Drawing.ColorTranslator.FromOle(RGB(Rnd() *
            255, Rnd() * 255, Rnd() * 255))
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        w = Chr(13) + Chr(10)
        TextBox1.Text = "الحمدالله" + w + "رب العالمين"
        Label1.Text = "الحمدالله" + w + "رب العالمين"

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        x = "هل تريد الخروج من المشروع ؟"
        y = "تحذير"
        k = MsgBox(x, MsgBoxStyle.YesNo + MsgBoxStyle.Critical + MsgBoxStyle.MsgBoxRight, y)
        If k = 6 Then End

    End Sub

    Dim i As Integer
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        w = Chr(13) + Chr(10)
        x = "جامعة شبوة" + w
        x = x + "مركز تدريب وخدمة المجتمع" + w
        x = x + "دبلوم الحاسب الالي" + w
        x = x + "اعداد الاستاذ حذيفة" + w
        x = x + "للعام الدراسي 2026م"
        y = "حول المشروع"
        MsgBox(x, MsgBoxStyle.Critical + MsgBoxStyle.MsgBoxRight, y)

    End Sub
End Class
