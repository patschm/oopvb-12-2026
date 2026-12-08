Public Class LingoCharacter

    ' TODO 1: Make sure that this character field only contains lowercase characters.
    ' Refactor the code
    ' Hint: Check char's members (char.)
    Private _character As Char
    ' TODO 2: Make sure that position  cannot be less than 0
    Private _position As Integer

    Public Property Character As Char
        Get
            Return _character
        End Get
        Set(value As Char)
            _character = Char.ToLower(value)
        End Set
    End Property

    Public Property Position As Integer
        Get
            Return _position
        End Get
        Set(value As Integer)
            If value >= 0 Then
                _position = value
            End If
        End Set
    End Property
    ' TODO 3: Make sure that these properties are used instead of the fields.

    Public Sub Draw()
        Console.BackgroundColor = ConsoleColor.Blue
        Console.ForegroundColor = ConsoleColor.Yellow
        Console.Write(Character)
        Console.ResetColor()
    End Sub

    Public Sub New(c As Char, pos As Integer)
        Me.Position = pos
        Me.Character = c
    End Sub

End Class
