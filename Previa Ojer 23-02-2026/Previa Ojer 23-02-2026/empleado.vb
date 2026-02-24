Public Class empleado
    Private Nombre As String
    Private Apellido As String
    Private Tipo As String
    Private Salario As Integer

    Public Sub New(N As String, A As String, T As String, S As Integer)
        Me.Nombre = N
        Me.Apellido = A
        Me.Tipo = T
        Me.Salario = S
    End Sub

    'encapsulamiento
    Public Property N As String
        Get
            Return Nombre
        End Get
        Set(value As String)
            Nombre = value
        End Set
    End Property
    Public Property A As String
        Get
            Return Apellido
        End Get
        Set(value As String)
            Apellido = value
        End Set
    End Property
    Public Property T As String
        Get
            Return Tipo
        End Get
        Set(value As String)
            Tipo = value
        End Set
    End Property
    Public Property S As String
        Get
            Return Salario
        End Get
        Set(value As String)
            Salario = value
        End Set
    End Property

End Class
