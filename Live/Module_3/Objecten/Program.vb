'Imports Objecten.DotNet

Module Program
    Sub Main(args As String())
        ' Big bang
        ' l1 I een object (instantie van de class Lamp)
        Dim l1 As Lamp = New Lamp()
        ' l1.intensiteit = 200
        ' l1.kleur = ConsoleColor.Yellow
        'l1.SetIntens(299)
        l1.Intensiteit = -200

        Dim l2 As New Lamp() With {.Intensiteit = -300, .Kleur = ConsoleColor.Red}


        l1.Aan()
        l2.Aan()

        'Dim array(10) As Integer
        'Dim l3 As Lamp() = New Lamp(4) {}
        'l3(0) = New Lamp()
        'Dim l4(5) As Lamp

        'Console.WriteLine(l4(0).intensiteit)

        ' Big Crunch
    End Sub
End Module

'Namespace DotNet
' Blauwdruk van een object
' Custom type
Class Lamp
    ' Eigenschappen van de lamp slaan wij op in FIELD
    ' By default private
    Private _intensiteit As Integer = 200
    ' Private _kleur As ConsoleColor = ConsoleColor.Yellow

    ' Encapsulation
    ' Deze Neanderthaler vorm gebruikt men in C++, Java
    'Sub SetIntens(val As Integer)
    '    If (val >= 0 And val < 1000) Then
    '        _intensiteit = val
    '    End If
    'End Sub
    'Function GetIntens() As Integer
    '    Return _intensiteit
    'End Function

    ' De moderne mens gebruik properies
    Property Intensiteit As Integer
        Get
            Return _intensiteit
        End Get
        Set(value As Integer)
            If (value >= 0 And value < 1000) Then
                _intensiteit = value
            End If
        End Set
    End Property

    ' Auto generating property. Genereert zijn eigen (private) field
    Property Kleur As ConsoleColor = ConsoleColor.Blue

    ' Gedrag leggen we vast in Methods (Sjieke naam voor functies of procedures)
    ' By default public
    Public Sub Aan()
        Console.BackgroundColor = Kleur
        Console.WriteLine($"De lamp brandt met {Intensiteit} lumen")
        Console.ResetColor()
    End Sub

    ' Constructor
    ' Geeft fields een initiele waarde
    ' De default constructor vervalt hierdoor
    ' Je dwingt de gebruiker om waarden te geven
    Sub New(intensiteit As Integer, kleur As ConsoleColor)
        Me.Intensiteit = intensiteit
        Me.Kleur = kleur
    End Sub
    Sub New()
        Me.New(100, ConsoleColor.Green)
    End Sub
End Class
'End Namespace
