Public Class PartialCharacter
    Inherits LingoCharacter

    Public Overrides Sub Draw(device As IDevice)
        device.DrawPartial(Character)

    End Sub

End Class
