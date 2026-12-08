Imports System

Module Program
    Sub Main(args As String())
        Dim dag As WeekDay = WeekDay.Donderdag
        Dim dag1 As WeekDay = 16

        Dim mask = WeekDay.Dinsdag Or WeekDay.Donderdag

        Console.WriteLine((mask And WeekDay.Donderdag).ToString())


    End Sub
End Module

Enum WeekDay As Byte
    Zondag = 1
    Maandag = 2
    Dinsdag = 4
    Woensdag = 8
    Donderdag = 16
    Vrijdag = 32
    Zaterdag = 64
End Enum
