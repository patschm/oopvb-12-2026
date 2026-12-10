Public Delegate Function Berekening(a As Integer, b As Integer) As Integer

Public Class WillemKlein
    Sub Reken(opdracht As Berekening, x As Integer, y As Integer)
        Console.WriteLine("Willem gaat nu rekenen....")
        Dim result As Integer = opdracht(x, y)

        Console.WriteLine($"Willem kraait: Het antwoord op de optracht {opdracht.Method.Name } is {result}")
    End Sub
End Class
