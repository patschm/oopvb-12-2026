' TODO 3: Create a class PartialCharacter which derives from LingoCharacter.
' It should draw the character with a yellow background color and a black foreground color
Public Class PartialCharacter
    Inherits LingoCharacter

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
