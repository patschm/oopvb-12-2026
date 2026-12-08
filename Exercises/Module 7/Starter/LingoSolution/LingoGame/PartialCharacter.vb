Public Class PartialCharacter
    Inherits LingoCharacter

    ' TODO 2c: Modify the Draw method to accept an argument of type IDevice
    ' In the function replace the existing code for the DrawPartial method.
    Public Overrides Sub Draw()
        Console.BackgroundColor = ConsoleColor.Yellow
        Console.ForegroundColor = ConsoleColor.Black
        Console.Write(Character)
        Console.ResetColor()
    End Sub

    Public Shared Shadows Function Create(c As Char, i As Integer) As PartialCharacter
        Return New PartialCharacter With {.Character = c, .Position = i}
    End Function

End Class
