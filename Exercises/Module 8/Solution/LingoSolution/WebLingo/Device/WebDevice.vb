Imports System.Text
Imports LingoGame

Namespace Device

    Public Class WebDevice
        Implements IDevice

        Private ReadOnly builder As New StringBuilder()

        Public Sub DrawDefault(c As Char) Implements IDevice.DrawDefault
            builder.AppendFormat("<div class='default'>{0}</div>", c)
        End Sub

        Public Sub DrawPartial(c As Char) Implements IDevice.DrawPartial
            builder.AppendFormat("<div class='partial'>{0}</div>", c)
        End Sub

        Public Sub DrawExact(c As Char) Implements IDevice.DrawExact
            builder.AppendFormat("<div class='exact'>{0}</div>", c)
        End Sub

        Public Overrides Function ToString() As String
            Return builder.ToString()
        End Function

    End Class

End Namespace
