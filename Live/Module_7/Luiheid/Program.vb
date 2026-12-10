Imports System

Module Program
    Sub Main(args As String())
        Dim patrick As New Patrick()
        Dim karel As New Karel()
        'karel.VoertUit(AddressOf patrick.Bestelling)
        karel.VoertUit(AddressOf Explodeer, 10)
        'karel.VoertUit()
        karel.VoertUit(patrick, 42)
    End Sub

    Sub Explodeer(x As Integer)
        For i = 0 To x
            Console.WriteLine("Kaboooom")
        Next

    End Sub
End Module
