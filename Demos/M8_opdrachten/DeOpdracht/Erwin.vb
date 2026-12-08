Imports System

' Blauwdruk van een methode
Friend Delegate Sub DelNaam()

Friend Class Erwin
    Public Sub RegelHetMaar(ByVal iets As DelNaam)
        Console.WriteLine("Erwin regelt het")
        iets()
    End Sub
End Class
