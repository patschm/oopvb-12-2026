Public Class LingoCharacter

    ' TODO 1: Make sure that this character field only contains lowercase characters.
    ' Refactor the code
    ' Hint: Check char's members (char.)
    Public character As Char
    ' TODO 2: Make sure that position  cannot be less than 0
    Public position As Integer

    ' TODO 3: Make sure that these properties are used instead of the fields.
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
