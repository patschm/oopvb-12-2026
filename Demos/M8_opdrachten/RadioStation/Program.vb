Imports System

Friend Module Program

    Public Sub Main(ByVal args As String())
        Dim r538 As Radio = New Radio()
        AddHandler r538.subscribers, AddressOf ViaTelefoon
        AddHandler r538.subscribers, AddressOf ViaSMS
        AddHandler r538.subscribers, AddressOf ViaEther
        AddHandler r538.subscribers, AddressOf ViaPostduif
        AddHandler r538.subscribers, AddressOf ViaEmail
        AddHandler r538.subscribers, AddressOf ViaTelefoon
        AddHandler r538.subscribers, AddressOf ViaSMS
        AddHandler r538.subscribers, AddressOf ViaEther
        AddHandler r538.subscribers, AddressOf ViaPostduif
        AddHandler r538.subscribers, AddressOf ViaRooksignalen
        AddHandler r538.subscribers, AddressOf ViaTelefoon
        AddHandler r538.subscribers, AddressOf ViaSMS
        AddHandler r538.subscribers, AddressOf ViaEther
        AddHandler r538.subscribers, AddressOf ViaPostduif


        r538.Broadcast()

    End Sub

    Private Sub ViaSMS(ByVal message As String)
        Console.WriteLine($"Via SMS ontvangen: {message}")
    End Sub

    Private Sub ViaEmail(ByVal message As String)
        Console.WriteLine($"Via Email ontvangen: {message}")
    End Sub

    Private Sub ViaEther(ByVal message As String)
        Console.WriteLine($"Via Eather ontvangen: {message}")
    End Sub

    Private Sub ViaPostduif(ByVal message As String)
        Console.WriteLine($"Via Postduif ontvangen: {message}")
    End Sub

    Private Sub ViaTelefoon(ByVal message As String)
        Console.WriteLine($"Via Telefoon ontvangen: {message}")
    End Sub

    Private Sub ViaRooksignalen(ByVal message As String)
        Console.WriteLine($"Via rooksignalen ontvangen: {message}")
    End Sub

End Module
