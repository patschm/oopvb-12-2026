Imports System
Imports System.Collections.Generic
Imports System.Dynamic

Friend Module Program

    Public Sub Main(ByVal args As String())
        Dim l1 As Lamp = New Lamp()
        l1.Kleur = ConsoleColor.Yellow
        l1.Intensiteit = 200
        ' l1.SetIntensiteit(300)

        l1.Aan()

        Console.WriteLine("FF een boek lezen")

        l1.Uit()

        Console.WriteLine(l1)


        Dim l2 As Lamp = New Lamp(ConsoleColor.Green, -400)
        l2.Aan()
        Console.WriteLine("Nog een boek")

        l2.Uit()


        Dim l3 As Lamp = New Lamp With {.Kleur = ConsoleColor.Green, .Intensiteit = 500}
        'l3.SetIntensiteit(400)
        l3.Aan()

        l3.Uit()


        Dim l4 As Lamp = New Lamp()
        l4.Aan()
        l4.Uit()

        Dim l5 As Lamp = New Lamp With {.Kleur = ConsoleColor.Red}
        ' l5.SetIntensiteit(-200)
        l5.Intensiteit = -200
        l5.Aan()
        Console.WriteLine("De wallen")
        l5.Uit()


        Dim nummers As Integer() = New Integer(9) {}
        Dim lampen As Lamp() = New Lamp(9) {}
        Dim list As List(Of Lamp) = New List(Of Lamp)()

    End Sub

End Module
