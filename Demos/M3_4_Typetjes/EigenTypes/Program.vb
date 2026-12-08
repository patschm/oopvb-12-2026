Imports System
Imports Blah

Namespace EigenTypes

    Friend Module Program

        Public Sub Main(ByVal args As String())
            Dim day As Integer = 2
            Dim dag As DagVanWeek = DagVanWeek.Donderdag
            Console.WriteLine(CInt(dag))

            Dim dag2 As DagVanWeek = CType(5, DagVanWeek)
            Console.WriteLine(dag2)

        End Sub

    End Module

End Namespace
