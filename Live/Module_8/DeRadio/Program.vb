Imports System

Module Program
    Sub Main(args As String())
        Dim r538 As New RadioStation()
        AddHandler r538.Message, New OntvangstMethode(AddressOf ViaEther)
        AddHandler r538.Message, New OntvangstMethode(AddressOf ViaMail)
        AddHandler r538.Message, New OntvangstMethode(AddressOf ViaPostduif)
        AddHandler r538.Message, New OntvangstMethode(AddressOf ViaSMS)
        AddHandler r538.Message, New OntvangstMethode(AddressOf ViaRooksignalen)
        AddHandler r538.Message, New OntvangstMethode(AddressOf ViaEther)
        AddHandler r538.Message, New OntvangstMethode(AddressOf ViaMail)
        AddHandler r538.Message, AddressOf ViaRooksignalen
        AddHandler r538.Message, New OntvangstMethode(AddressOf ViaSMS)
        AddHandler r538.Message, New OntvangstMethode(AddressOf ViaEther)


        'r538.Subscribers("Hey klojo's")
        r538.Broadcast()

    End Sub


    Sub ViaMail(msg As String)
        Console.WriteLine($"Via mail ontvangen: {msg}")
    End Sub
    Sub ViaSMS(msg As String)
        Console.WriteLine($"Via SMS ontvangen: {msg}")
    End Sub
    Sub ViaEther(msg As String)
        Console.WriteLine($"Via ether ontvangen: {msg}")
    End Sub
    Sub ViaPostduif(msg As String)
        Console.WriteLine($"Via postduif ontvangen: {msg}")
    End Sub
    Sub ViaRooksignalen(msg As String)
        Console.WriteLine($"Via rooksignalen ontvangen: {msg}")
    End Sub
End Module
