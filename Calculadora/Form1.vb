Public Class Form1

    Dim primerNumero As Double
    Dim operación As String
    Dim nuevoNumero As Boolean = True

    Private Sub AgregarNumero(sender As Object, e As EventArgs) _
        Handles btnBorrar.Click, btn0.Click, btn1.Click, btn2.Click, btn3.Click,
                btn4.Click, btn5.Click, btn6.Click, btn7.Click,
                btn8.Click, btn9.Click

        Dim botón As Button = CType(sender, Button)

        If nuevoNumero Then
            txtDisplay.Text = ""
            nuevoNumero = False
        End If

        If botón.Text = "." AndAlso txtDisplay.Text.Contains(".") Then
            Exit Sub
        End If

        txtDisplay.Text &= botón.Text
    End Sub

    Private Sub Operadores(sender As Object, e As EventArgs) _
        Handles btnSuma.Click, btnResta.Click, btnMulti.Click, btnDiv.Click

        Dim botón As Button = CType(sender, Button)
        primerNumero = Val(txtDisplay.Text)
        operación = botón.Text
        nuevoNumero = True
    End Sub

    Private Sub btnIgual_Click(sender As Object, e As EventArgs) Handles btnIgual.Click
        Dim segundoNumero As Double = Val(txtDisplay.Text)
        Dim resultado As Double

        Select Case operación
            Case "+"
                resultado = primerNumero + segundoNumero
            Case "-"
                resultado = primerNumero - segundoNumero
            Case "*"
                resultado = primerNumero * segundoNumero
            Case "/"
                If segundoNumero <> 0 Then
                    resultado = primerNumero / segundoNumero
                Else
                    MessageBox.Show("Error: División por cero")
                    Exit Sub
                End If
        End Select

        txtDisplay.Text = resultado.ToString()
        nuevoNumero = True
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnBorrar.Click
        txtDisplay.Text = "0"
        primerNumero = 0
        operación = ""
        nuevoNumero = True
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub
End Class

