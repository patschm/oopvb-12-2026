' TODO 3: Define a class LingoCharacter with the following members
' - public field character of type char
' - public field position of type int
' - public method Draw that draws the character on the screen
' - constructor to provide the fields with a value.
Public Class LingoCharacter

    Public character As Char
    Public position As Integer

    Public Sub Draw()
        Console.BackgroundColor = ConsoleColor.Blue
        Console.ForegroundColor = ConsoleColor.Yellow
        Console.Write(character)
        Console.ResetColor()
    End Sub

    Public Sub New(c As Char, pos As Integer)
        Me.position = pos
        Me.character = c
    End Sub

End Class
