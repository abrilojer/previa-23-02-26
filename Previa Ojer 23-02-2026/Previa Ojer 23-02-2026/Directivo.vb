Public Class Directivo
    'Herencia
    Inherits empleado
    Public Sub New(N As String, A As String, T As String, S As Integer)
        MyBase.New(N, A, T, S)
    End Sub
    Private Bono As Integer

    'encapsulamiento
    Public Property B As String
        Get
            Return Bono
        End Get
        Set(value As String)
            Bono = value
        End Set
    End Property

    Public Function CalcularSalario()
        S += B
    End Function

End Class
