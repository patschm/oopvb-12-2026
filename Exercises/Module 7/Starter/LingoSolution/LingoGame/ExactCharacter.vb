Public Class ExactCharacter
    Inherits LingoCharacter

    ' TODO 2b: Modify the Draw method to accept an argument of type IDevice
    ' In the function replace the existing code for the DrawExact method.
    Public Overrides Sub Draw()
        Console.BackgroundColor = ConsoleColor.Green
        Console.ForegroundColor = ConsoleColor.Black
        Console.Write(Character)
        Console.ResetColor()
    End Sub

    Public Shared Shadows Function Create(c As Char, i As Integer) As ExactCharacter
        Return New ExactCharacter With {.Character = c, .Position = i}
    End Function

End Class
