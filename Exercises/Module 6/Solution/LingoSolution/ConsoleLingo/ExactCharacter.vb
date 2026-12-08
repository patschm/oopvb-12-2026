' TODO 2: Create a class ExactCharacter which derives from LingoCharacter.
' It should draw the character with a green background color and a black foreground color
' Define a static Create method like the one in LingoCharacter
Public Class ExactCharacter
    Inherits LingoCharacter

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
