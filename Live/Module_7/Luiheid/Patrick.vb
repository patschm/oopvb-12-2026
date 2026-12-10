Public Class Patrick
    Implements IOpdracht
    Sub Bestelling()
        Console.WriteLine("4 Koffie")
        Console.WriteLine("2 water")
        Console.WriteLine("1 Mojito")
        Console.WriteLine("Koffie melk en suiker")
        Console.WriteLine("2 Thee")
    End Sub

    Public Sub DoeIets(arg As Integer) Implements IOpdracht.DoeIets
        Bestelling()
    End Sub
End Class
