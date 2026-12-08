Imports System

Friend Class Egbert
    Inherits Werknemer

    Public Sub ZitTeStinken()
        Console.WriteLine("Egbert zit te stinken met de voeten op tafel")
    End Sub

    Public Overrides Sub Werken()
        ZitTeStinken()
    End Sub
End Class
