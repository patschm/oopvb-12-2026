Imports System

Friend Module Program

    Public Sub Main(ByVal args As String())
        Dim pat As Patrick = New Patrick()
        Dim erwin As Erwin = New Erwin()

        'pat.Bestelling()
        erwin.RegelHetMaar(AddressOf pat.Bestelling)
        erwin.RegelHetMaar(AddressOf Explodeer)
    End Sub

    Private Sub Explodeer()
        Console.WriteLine("Kabooom!!!!")
    End Sub

End Module
