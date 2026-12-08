Public Class ExactCharacter
    Inherits LingoCharacter

    Public Overrides Sub Draw(device As IDevice)
        device.DrawExact(Character)

    End Sub

End Class
