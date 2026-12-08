'Friend Class Point
Friend Structure Point
    Public Property X As Integer
    Public Property Y As Integer

    Public Overrides Function ToString() As String
        Return $"({X}, {Y})"
    End Function
End Structure
