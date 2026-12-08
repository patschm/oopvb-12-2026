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
    Public Shared Function AreExactlyEqual(a As LingoCharacter, b As LingoCharacter) As Boolean
        ' Object.Equals keeps the C# null semantics (null = null is True); VB's = on nullables gives Nothing
        Return Object.Equals(a?.Character, b?.Character) AndAlso Object.Equals(a?.Position, b?.Position)
    End Function

    ' TODO 1b: Create a method that checks if 2 LingoCharacters are partial equal
    ' based on character and not position
    Public Shared Function ArePartialEqual(a As LingoCharacter, b As LingoCharacter) As Boolean
        Return Object.Equals(a?.Character, b?.Character) AndAlso Not Object.Equals(a?.Position, b?.Position)
    End Function

    Public Sub Draw()
        Console.BackgroundColor = ConsoleColor.Blue
        Console.ForegroundColor = ConsoleColor.Yellow
        Console.Write(Character)
        Console.ResetColor()
    End Sub

    ' TODO 2a: We're trying to get rid of the constructor.
    ' Create a method that creates LingoCharacter object.
    Public Shared Function Create(c As Char, i As Integer) As LingoCharacter
        Dim obj As New LingoCharacter()
        obj.Character = c
        obj.Position = i
        Return obj
    End Function

    ' TODO 2b: Remove the constructor and change the code accordingly
    Private Sub New()

    End Sub

End Class
