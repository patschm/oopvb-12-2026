Imports System

Friend Module Program

    Public Sub Main(ByVal args As String())
        Dim jasper As Jasper = New Jasper()
        Dim egbert As Egbert = New Egbert()
        Dim erwin As Erwin = New Erwin()
        Dim bokito As Bokito = New Bokito()

        Dim company As ACME = New ACME()

        company.Hire(egbert)
        company.Hire(erwin)
        company.Hire(jasper)
        company.Hire(bokito)

        'company.Fire(egbert)
        company.Start()

        Console.ReadLine()
    End Sub

End Module
