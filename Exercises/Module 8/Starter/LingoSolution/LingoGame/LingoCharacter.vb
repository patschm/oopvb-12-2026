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

    Public Overridable Sub Draw(device As IDevice)
        device.DrawDefault(Character)

    End Sub

    ' TODO 1: Modify the following methods to a generic method.
    Public Overridable Function ToExact() As LingoCharacter
        Return New ExactCharacter With {.Character = Me.Character, .Position = Me._position}
    End Function

    Public Overridable Function ToPartial() As LingoCharacter
        Return New PartialCharacter With {.Character = Me.Character, .Position = Me._position}
    End Function

End Class
