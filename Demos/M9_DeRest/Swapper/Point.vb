Friend Class Point(Of T)
    Public Property X As T
    Public Property Y As T

    Public Overrides Function ToString() As String
        Return $"({X}, {Y})"
    End Function
End Class
