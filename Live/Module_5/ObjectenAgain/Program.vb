Imports System

Module Program
    Sub Main(args As String())
        'Dim l1 As New Lamp With {.Intensiteit = 300, .Kleur = ConsoleColor.Red}
        'l1.Aan()
        'l1.Uit()
        'ZetAan(l1)

        Dim l2 As Lamp = New TL With {.Kleur = ConsoleColor.Green}
        l2.Aan()
        ZetAan(l2)
        Dim l3 As Lamp = New NeonLamp With {.DisplayText = "Viva Las Vegas", .Kleur = ConsoleColor.DarkGreen}
        l3.Aan()
        ZetAan(l3)
        l3.Uit()


        Dim collamp As Lamp() = New Lamp() {l2, l3}
        For Each lx As Lamp In collamp
            lx.Aan()
        Next

    End Sub
    Sub ZetAan(lamp As Lamp)
        lamp.Aan()
    End Sub
    'Sub ZetAan(lamp As TL)
    '    lamp.Aan()
    'End Sub
    'Sub ZetAan(lamp As NeonLamp)
    '    lamp.Aan()
    'End Sub
End Module
