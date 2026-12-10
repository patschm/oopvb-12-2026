' Blauwdruk van een functie/procedure
' Een type definitie
Public Delegate Sub Opdracht()
Public Delegate Sub Opdracht2(arg As Integer)
Public Interface IOpdracht
    Sub DoeIets(arg As Integer)
End Interface

Public Class Karel
    Sub VoertUit(iets As Opdracht2, aantal As Integer)
        Console.WriteLine("Karel voert uit:")
        iets(aantal)
    End Sub
    Sub VoertUit(iets As IOpdracht, aantal As Integer)
        Console.WriteLine("Karel voert uit:")
        iets.DoeIets(aantal)
    End Sub
End Class
