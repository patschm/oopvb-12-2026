Imports System

Friend Module Program

    Public Sub Main(ByVal args As String())
        Dim lampen As Lamp() = New Lamp(2) {New TL(), New DimLicht(), New TL()}
        For Each l As Lamp In lampen
            DoeAan(l)
            Console.WriteLine("stripboek")
            l.Uit()
        Next


        ' Hier generaliseer ik een TL naar Lamp
        Dim t1 As Lamp = New TL With {.Kleur = ConsoleColor.Red, .Intensiteit = 300, .Knippertijd = 5}

        '(TryCast(t1, TL)).Knippertijd

        't1.Aan()
        DoeAan(t1)
        Console.WriteLine("Lees boek")
        t1.Uit()


        'Dim l1 As Lamp = New Lamp With {.Kleur = ConsoleColor.Yellow, .Intensiteit = 1000}
        '' l1.Aan()
        'DoeAan(l1)
        'Console.WriteLine("Lees ander boek")
        'l1.Uit()


        Dim l3 As Lamp = New DimLicht With {.Kleur = ConsoleColor.Green, .Intensiteit = 600}
        'l3.Aan()
        DoeAan(l3)
        For i As Integer = 0 To 9
            'l3.Dimmen(-30)
        Next

        l3.Uit()
    End Sub

    Private Sub DoeAan(ByVal lx As Lamp)
        lx.Aan()
    End Sub

End Module
