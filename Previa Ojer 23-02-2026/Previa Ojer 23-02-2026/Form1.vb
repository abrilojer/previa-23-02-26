Public Class Form1
    Dim Hector As Directivo("Hector", "Rodriguez", "Directivo", 600000, 55000)
    Dim Laura As Directivo("Laura", "Quispe", "Directivo", 600000, 100000)
    Dim Leo As Vendedor("Leo", "Salinas", "Vendedor", 500000, 60000)
    Dim Sofia As Vendedor("Sofia", "Vallejos", "Vendedor", 500000, 90000)
    Private Sub BTN_Calcularuno_Click(sender As Object, e As EventArgs) Handles BTN_Calcularuno.Click
        If RBN_Hector.Checked Then
            Hector.CalcularSalario()
            MsgBox("el salario de Hector es: $", MsgBoxStyle.OkOnly)
        ElseIf RBN_Laura.Checked Then
            Laura.CalcularSalario()
            MsgBox("el salario de Laura es: $", MsgBoxStyle.OkOnly)
        ElseIf RBN_Leo.Checked Then
            Leo.CalcularSalario()
            MsgBox("el salario de Leo es: $", MsgBoxStyle.OkOnly)
        ElseIf RBN_Sofia.Checked Then
            Sofia.CalcularSalario()
            MsgBox("el salario de Sofia es: $", MsgBoxStyle.OkOnly)
        End If
    End Sub

    Private Sub BTN_deposito_Click(sender As Object, e As EventArgs) Handles BTN_deposito.Click

    End Sub
End Class
