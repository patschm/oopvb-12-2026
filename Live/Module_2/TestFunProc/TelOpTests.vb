Imports FunProc
Imports Xunit


Namespace TestFunProc
    Public Class TelOpTests
        <Theory>
        <InlineData(10, 20, 30)>
        <InlineData(100, 200, 300)>
        Sub TestAdd_With_2_args(a As Integer, b As Integer, expected As Integer)
            ' Arrange
            'Dim a = 10
            'Dim b = 20
            'Dim expected = 30

            'Act
            Dim actual = Program.TelOp(a, b)

            'Assert
            Assert.Equal(expected, actual)
        End Sub

        <Theory>
        <InlineData(10, 20, 30, 60)>
        <InlineData(100, 200, 300, 600)>
        Sub TestAdd_With_3_args(a As Integer, b As Integer, c As Integer, expected As Integer)
            ' Arrange
            'Dim a = 10
            'Dim b = 20
            'Dim expected = 30

            'Act
            Dim actual = Program.TelOp(a, b, c)

            'Assert
            Assert.Equal(expected, actual)
        End Sub
    End Class
End Namespace

