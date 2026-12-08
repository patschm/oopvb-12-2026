Public Class LingoCharacter

    ' VB is case-insensitive: the fields cannot be called character/position next to the properties
    Private _character As Char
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

    Public Shared Function ExactlyEqual(a As LingoCharacter, b As LingoCharacter) As Boolean
        Return a.Character = b.Character AndAlso a.Position = b.Position
    End Function

    Public Shared Function PartialEqual(a As LingoCharacter, b As LingoCharacter) As Boolean
        Return a.Character = b.Character AndAlso a.Position <> b.Position
    End Function

    ' TODO 2a: Modify the Draw method to accept an argument of type IDevice
    ' In the function replace the existing code for the DrawDefault method. (Comment the existing code. You'll need it later)
    Public Overridable Sub Draw()
        Console.BackgroundColor = ConsoleColor.Blue
        Console.ForegroundColor = ConsoleColor.Yellow
        Console.Write(Character)
        Console.ResetColor()

    End Sub

    Public Shared Function Create(c As Char, i As Integer) As LingoCharacter
        Return New LingoCharacter With {.Character = c, .Position = i}
    End Function

End Class
