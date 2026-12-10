Imports System

Module Program
    Sub Main(args As String())
        Dim willem As New WillemKlein()
        Dim simon As New SimonVdMeer()

        willem.Reken(AddressOf simon.Add, 1, 2)
        willem.Reken(AddressOf simon.Subtract, 1, 2)

        Dim m1 As Berekening = AddressOf simon.Add
        Dim m2 As Berekening = AddressOf simon.Subtract

        Dim mr As Berekening = [Delegate].Combine(m1, m2, m1, m2)
        mr = [Delegate].Remove(mr, m2)
        For Each f In mr.GetInvocationList()
            Console.WriteLine(f.Method.Name)
        Next
        ' m1 = [Delegate].Remove(m1, m2)
        Dim result = mr(1, 2)
        Console.WriteLine(result)

    End Sub
End Module
