Imports System

Friend Class Jasper
    Inherits Werknemer

    Public Sub MaaktIets()
        Console.WriteLine("Jasper maakt zweet")
    End Sub

    Public Overrides Sub Werken()
        MaaktIets()
    End Sub
End Class
