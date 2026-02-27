Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Calcular.Click
        Dim mat1, mat2 As Double
        Dim promedio As Double

        mat1 = Val(materia1.Text)
        mat2 = Val(materia2.Text)

        promedio = (mat1 + mat2) / 2

        Resultado.Text = promedio.ToString()

    End Sub
End Class
