Imports System

Friend Class Erwin
    Inherits Werknemer

    Public Sub Zwijgt()
        Console.WriteLine("Erwin doet stilletjes zijn werk")
    End Sub

    Public Overrides Sub Werken()
        Zwijgt()
    End Sub
End Class
