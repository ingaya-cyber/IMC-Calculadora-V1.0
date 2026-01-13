Public Class Form1
    ' As variáveis devem estar aqui fora se quiseres usá-las em vários botões
    Dim Genero As String
    Dim ValorIMC As Double
    Dim Observações As String

    Private Sub btnSair_Click(sender As Object, e As EventArgs) Handles btnSair.Click
        Application.Exit()
    End Sub

    Private Sub btnLimpar_Click(sender As Object, e As EventArgs) Handles btnLimpar.Click
        ' Limpa todos os campos
        nupAltura.Value = 0
        nupPeso.Value = 0
        rdbMasculino.Checked = False
        rdbFeminino.Checked = False
        LblValor.Text = "0.00"
        txtObservações.Text = ""
    End Sub

    Private Sub btnCalcular_Click(sender As Object, e As EventArgs) Handles btnCalcular.Click
        ' 1. Captura de valores
        Dim Altura As Double = Convert.ToDouble(nupAltura.Value)
        Dim Peso As Double = Convert.ToDouble(nupPeso.Value)

        ' 2. Validação: Género selecionado?
        If Not (rdbMasculino.Checked Or rdbFeminino.Checked) Then
            MessageBox.Show("Por favor, selecione o gênero.")
            Exit Sub
        End If

        ' 3. Validação: Altura e Peso válidos?
        If Altura > 0 AndAlso Peso > 0 Then
            ' Cálculo do IMC
            ValorIMC = Peso / (Altura ^ 2)
            LblValor.Text = ValorIMC.ToString("F2")

            Dim isMasculino As Boolean = rdbMasculino.Checked
            Genero = If(isMasculino, "Masculino", "Feminino")

            ' Lógica de Observação
            Select Case ValorIMC
                Case < If(isMasculino, 20, 19)
                    Observações = "Abaixo do peso"
                Case < If(isMasculino, 25, 24)
                    Observações = "Peso normal"
                Case < If(isMasculino, 30, 29)
                    Observações = "Sobrepeso"
                Case Else
                    Observações = "Obesidade"
            End Select

            LblObs.Text = Observações
        Else
            MessageBox.Show("Por favor, insira valores válidos para altura e peso.")
        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
