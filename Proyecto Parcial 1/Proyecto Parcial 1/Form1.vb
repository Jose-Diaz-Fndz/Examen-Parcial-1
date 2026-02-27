Public Class Form1
    Private Sub Resultado_Click(sender As Object, e As EventArgs) Handles Resultado.Click

        Dim mat1, mat2 As Double
        Dim promedio As Double

        mat1 = Val(TBX1.Text)
        mat2 = Val(TBX2.Text)

        promedio = (mat1 + mat2) / 2

        Label4.Text = "El promedio es " & promedio.ToString()

    End Sub
End Class
