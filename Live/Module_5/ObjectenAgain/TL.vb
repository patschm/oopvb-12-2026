Friend Class TL
    Inherits Lamp
    ' TL erft nu van Lamp en daarmee ook diens eigenschappen en gedrag
    ' Je kunt maar van 1 class erfen
    ' Voordelen: Bevordert hergebruik (DRY)
    Property StartTijd As Integer = 4

    ' Protected kunnen alleen afgeleiden bij
    Protected Sub Knipper()
        For idx = 0 To StartTijd
            Console.BackgroundColor = Kleur
            Console.Write("Knipper ")
            Console.ResetColor()
            Task.Delay(300).Wait()
            '   Console.Clear()
        Next
        Console.WriteLine()
    End Sub
    Public Overrides Sub Aan()
        Knipper()
        Console.BackgroundColor = Kleur
        Console.WriteLine($"De TL brandt met {Intensiteit} lumen")
        Console.ResetColor()
    End Sub

    Public Overrides Sub Uit()
        Console.WriteLine("TL Uit")
    End Sub
End Class
