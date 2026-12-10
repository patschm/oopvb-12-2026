Public Class Bokito
    Implements IContract, IContractBleidorp

    Public Sub Works()
        Console.WriteLine("Bokito ramt vervelende dames in elkaar")
    End Sub

    Public Sub Werk() Implements IContract.Werk
        Works()
    End Sub

    Public Sub WerkBleidorp() Implements IContractBleidorp.Werk
        Throw New NotImplementedException()
    End Sub
End Class
