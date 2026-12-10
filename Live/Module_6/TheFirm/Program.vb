Imports System

Module Program
    Sub Main(args As String())
        Dim brian As IContract = New Brian()
        Dim acme As New ACME()
        Dim michel As New Michel()
        Dim remco As New Remco()
        Dim bokito As New Bokito()

        acme.Hire(brian)
        acme.Hire(michel)
        acme.Hire(remco)
        acme.Hire(bokito)



        acme.StartProducing()

    End Sub
End Module
