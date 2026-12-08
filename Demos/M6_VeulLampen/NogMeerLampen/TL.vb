Imports System
Imports System.Threading.Tasks

' TL erft van Lamp.
' Dit heeft de volgende voordelen:
' 1) Hergebruik
' 2) Geeft de mogelijkheid om te GENERALISEREN!!!!!!!
Friend Class TL
    Inherits Lamp

    Public Property Knippertijd As Integer = 3

    ' Met Overrides activeer ik polymorfisme.
    ' Let op: Overrides is niet verplicht
    Public Overrides Sub Aan()
        _intensiteit = 200
        For i As Integer = 0 To Knippertijd - 1
            Console.WriteLine("Knipperdeknipper")
            Task.Delay(300).Wait()
        Next
        Console.BackgroundColor = Kleur
        Console.WriteLine($"De TL is nu aan en brand met {Intensiteit} lumen")
    End Sub

    Public Overrides Sub Uit()
        Console.ResetColor()
        Console.WriteLine("De TL is nu uit.")
    End Sub
End Class
