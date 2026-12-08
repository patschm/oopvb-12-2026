Imports LingoGame

' TODO 4: Define a class ConsoleDevice which implements the interface IDevice
' The implementations should do exactly the same as the LingoCharacter, PartialCharacter
' and ExactCharacter did previously.
Public Class ConsoleDevice
    Implements IDevice

    Public Sub DrawDefault(c As Char) Implements IDevice.DrawDefault
        Console.BackgroundColor = ConsoleColor.Blue
        Console.ForegroundColor = ConsoleColor.Yellow
        Console.Write(c)
        Console.ResetColor()
    End Sub

    Public Sub DrawPartial(c As Char) Implements IDevice.DrawPartial
        Console.BackgroundColor = ConsoleColor.Yellow
        Console.ForegroundColor = ConsoleColor.Black
        Console.Write(c)
        Console.ResetColor()
    End Sub

    Public Sub DrawExact(c As Char) Implements IDevice.DrawExact
        Console.BackgroundColor = ConsoleColor.Green
        Console.ForegroundColor = ConsoleColor.Black
        Console.Write(c)
        Console.ResetColor()
    End Sub

End Class
