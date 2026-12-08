Imports System

Friend Module Program

    Public Sub Main(ByVal args As String())
        Dim p1 As Point = New Point With {.x = 10, .y = 20}
        Dim p2 As Point = New Point With {.x = 100, .y = 200}

        p1.Show()
        p2.Show()

        'Dim p3 As Point = Point.Add(p1, p2)

        Dim p3 As Point = p1 + p2
        p3.Show()
    End Sub

End Module

Friend Class Point
    Public x As Integer
    Public y As Integer

    Public Shared Operator +(ByVal a As Point, ByVal b As Point) As Point
        Return New Point With {.x = a.x + b.x, .y = a.y + b.y}
    End Operator

    Public Sub Show()
        Console.WriteLine($"({x}, {y})")
    End Sub
End Class
