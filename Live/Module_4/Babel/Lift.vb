Public Class Lift
    Private _current As Integer = 0
    Property HuidigeEtage As Integer
        Private Set(value As Integer)
            _current = value
        End Set
        Get
            Return _current
        End Get
    End Property

    Sub [Call](number As Integer)
        Console.WriteLine($"De lift zoemt naar de {number}e verdieping")
        HuidigeEtage = number
    End Sub
End Class
