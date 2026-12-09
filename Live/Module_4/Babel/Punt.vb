Public Class Punt
    Property X As Integer
    Property Y As Integer

    Public Shared Operator <>(a As Punt, b As Punt) As Boolean
        Return Not a = b
    End Operator
    Public Shared Operator =(a As Punt, b As Punt) As Boolean
        Return a.X = b.X And a.Y = b.Y
    End Operator
    Public Shared Operator +(a As Punt, b As Punt) As Punt
        Return New Punt With {.X = a.X + b.X, .Y = a.Y + b.Y}
    End Operator
    Sub Toon()
        Console.WriteLine($"({X}, {Y})")
    End Sub
End Class
