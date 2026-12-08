Imports System

' Bokito IMPLEMENTEERT de interface IContract
Friend Class Bokito
    Implements IContract

    Public Sub Werk() Implements IContract.Werk
        Bokitogedrag()
    End Sub

    Public Sub Bokitogedrag()
        Console.WriteLine("Bokito ramt vervelende dames in ellkaar")
    End Sub


End Class
