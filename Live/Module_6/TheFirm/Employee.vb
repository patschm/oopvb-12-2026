Public MustInherit Class Employee
    Inherits Person
    Implements IContract

    MustOverride Sub Works()

    Public Sub Werk() Implements IContract.Werk
        Works()
    End Sub
End Class
