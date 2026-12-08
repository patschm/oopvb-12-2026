Imports System

Friend Class Lift
    Public CurrentFloor As Integer = 0

   Public Sub CallLift(ByVal floor As Integer)
        Console.WriteLine($"De lift zoemt naar de {floor}e verdieping")
        CurrentFloor = floor
    End Sub
End Class
