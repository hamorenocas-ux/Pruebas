Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Convertidor de Tasas Efectivas"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(500, 400)
        
        ' Configurar controles
        ConfigurarControles()
    End Sub
    
    Private Sub ConfigurarControles()
        ' Etiqueta y TextBox para tasa original
        Dim lblTasaOriginal As New Label()
        lblTasaOriginal.Text = "Tasa Original (%):"
        lblTasaOriginal.Location = New Point(20, 20)
        lblTasaOriginal.AutoSize = True
        Me.Controls.Add(lblTasaOriginal)
        
        Dim txtTasaOriginal As New TextBox()
        txtTasaOriginal.Name = "txtTasaOriginal"
        txtTasaOriginal.Location = New Point(150, 20)
        txtTasaOriginal.Width = 150
        Me.Controls.Add(txtTasaOriginal)
        
        ' Etiqueta y ComboBox para período original
        Dim lblPeriodoOriginal As New Label()
        lblPeriodoOriginal.Text = "Período Original:"
        lblPeriodoOriginal.Location = New Point(20, 60)
        lblPeriodoOriginal.AutoSize = True
        Me.Controls.Add(lblPeriodoOriginal)
        
        Dim cboPeriodoOriginal As New ComboBox()
        cboPeriodoOriginal.Name = "cboPeriodoOriginal"
        cboPeriodoOriginal.Location = New Point(150, 60)
        cboPeriodoOriginal.Width = 150
        cboPeriodoOriginal.Items.AddRange(New String() {"Diario", "Semanal", "Mensual", "Trimestral", "Semestral", "Anual"})
        cboPeriodoOriginal.SelectedIndex = 2 ' Mensual por defecto
        Me.Controls.Add(cboPeriodoOriginal)
        
        ' Etiqueta y ComboBox para período destino
        Dim lblPeriodoDestino As New Label()
        lblPeriodoDestino.Text = "Período Destino:"
        lblPeriodoDestino.Location = New Point(20, 100)
        lblPeriodoDestino.AutoSize = True
        Me.Controls.Add(lblPeriodoDestino)
        
        Dim cboPeriodoDestino As New ComboBox()
        cboPeriodoDestino.Name = "cboPeriodoDestino"
        cboPeriodoDestino.Location = New Point(150, 100)
        cboPeriodoDestino.Width = 150
        cboPeriodoDestino.Items.AddRange(New String() {"Diario", "Semanal", "Mensual", "Trimestral", "Semestral", "Anual"})
        cboPeriodoDestino.SelectedIndex = 5 ' Anual por defecto
        Me.Controls.Add(cboPeriodoDestino)
        
        ' Botón Calcular
        Dim btnCalcular As New Button()
        btnCalcular.Text = "Calcular"
        btnCalcular.Location = New Point(150, 150)
        btnCalcular.Width = 150
        btnCalcular.Height = 40
        AddHandler btnCalcular.Click, AddressOf BtnCalcular_Click
        Me.Controls.Add(btnCalcular)
        
        ' Etiqueta y TextBox para resultado
        Dim lblResultado As New Label()
        lblResultado.Text = "Tasa Convertida (%):"
        lblResultado.Location = New Point(20, 210)
        lblResultado.AutoSize = True
        Me.Controls.Add(lblResultado)
        
        Dim txtResultado As New TextBox()
        txtResultado.Name = "txtResultado"
        txtResultado.Location = New Point(150, 210)
        txtResultado.Width = 150
        txtResultado.ReadOnly = True
        txtResultado.BackColor = SystemColors.Control
        Me.Controls.Add(txtResultado)
        
        ' Etiqueta informativa
        Dim lblInfo As New Label()
        lblInfo.Text = "Fórmula: Te = (1 + i)^(t2/t1) - 1" & vbCrLf & "Te: Tasa efectiva convertida" & vbCrLf & "i: Tasa original" & vbCrLf & "t2: Períodos destino | t1: Períodos origen"
        lblInfo.Location = New Point(20, 260)
        lblInfo.Width = 450
        lblInfo.Height = 100
        lblInfo.AutoSize = False
        lblInfo.BorderStyle = BorderStyle.Fixed3D
        lblInfo.BackColor = SystemColors.Info
        Me.Controls.Add(lblInfo)
    End Sub
    
    Private Sub BtnCalcular_Click(sender As Object, e As EventArgs)
        Try
            ' Obtener valores de los controles
            Dim tasaOriginal As Double = CDbl(Me.Controls("txtTasaOriginal").Text) / 100
            Dim cboPeriodoOriginal As ComboBox = CType(Me.Controls("cboPeriodoOriginal"), ComboBox)
            Dim cboPeriodoDestino As ComboBox = CType(Me.Controls("cboPeriodoDestino"), ComboBox)
            Dim txtResultado As TextBox = CType(Me.Controls("txtResultado"), TextBox)
            
            ' Obtener cantidad de períodos
            Dim t1 As Integer = ObtenerPeriodos(cboPeriodoOriginal.SelectedItem.ToString())
            Dim t2 As Integer = ObtenerPeriodos(cboPeriodoDestino.SelectedItem.ToString())
            
            ' Calcular tasa efectiva convertida
            Dim tasaConvertida As Double = (Math.Pow(1 + tasaOriginal, CDbl(t2) / CDbl(t1)) - 1) * 100
            
            ' Mostrar resultado
            txtResultado.Text = tasaConvertida.ToString("F6")
            
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message & vbCrLf & "Por favor, ingrese un número válido en la tasa original.", "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    Private Function ObtenerPeriodos(periodo As String) As Integer
        Select Case periodo
            Case "Diario"
                Return 365
            Case "Semanal"
                Return 52
            Case "Mensual"
                Return 12
            Case "Trimestral"
                Return 4
            Case "Semestral"
                Return 2
            Case "Anual"
                Return 1
            Case Else
                Return 1
        End Select
    End Function
End Class
