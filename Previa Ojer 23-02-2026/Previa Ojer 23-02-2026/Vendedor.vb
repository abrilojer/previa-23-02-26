Public Class Vendedor
    'Herencia
    Inherits empleado
    Public Sub New(N As String, A As String, T As String, S As Integer)
        MyBase.New(N, A, T, S)
    End Sub
    Private Comision As Integer

    'encapsulamiento
    Public Property C As String
        Get
            Return Comision
        End Get
        Set(value As String)
            Comision = value
        End Set
    End Property

    Public Function CalcularSalario()
        S += C
    End Function
End Class
