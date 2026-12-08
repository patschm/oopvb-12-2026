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

    ' TODO 1a: Create a method that checks if 2 LingoCharacters are exactly equal
    ' based on position and character


    ' TODO 1b: Create a method that checks if 2 LingoCharacters are partial equal
    ' based on character and not position


    Public Sub Draw()
        Console.BackgroundColor = ConsoleColor.Blue
        Console.ForegroundColor = ConsoleColor.Yellow
        Console.Write(Character)
        Console.ResetColor()
    End Sub

    ' TODO 2a: We're trying to get rid of the constructor.
    ' Create a (factory) method that creates LingoCharacter object.


    ' TODO 2b: Remove the constructor and change the code accordingly
    Public Sub New(c As Char, pos As Integer)
        Character = c
        Position = pos
    End Sub

End Class
