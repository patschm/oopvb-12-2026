Public Class Punt
    Property X As Integer
    Property Y As Integer

    Public Overrides Function ToString() As String
        Return $"({X}, {Y})"
    End Function

End Class
