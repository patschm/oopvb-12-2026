' TODO 0: We'll try to take advantage of polymorphism by letting derived classes from LingoCharacter
' override the draw method. There will be 2 derived classes:
'    - ExactCharacter which draws the right characters in the right place.
'    - PartialCharacter which draws the character if it is part of the word but not in the right place

' TODO 1: Make this class ready for polymorphism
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
