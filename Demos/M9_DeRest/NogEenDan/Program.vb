Imports System

Friend Module Program

    Public Sub Main(ByVal args As String())

        'System.Drawing.Point
        'Dim day As DateTime = DateTime.Now
        Dim p1 As Point = New Point With {.X = 10, .Y = 20}
        Console.WriteLine(p1)
        DoeIets(p1)
        Console.WriteLine(p1)
    End Sub

    Private Sub DoeIets(ByVal ppp As Point)
        ppp.X = 1000
        ppp.Y = 2000
    End Sub

End Module
