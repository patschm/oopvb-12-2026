Imports System.Text
Imports LingoGame

Public Class WebDevice
    Implements IDevice

    Private _builder As StringBuilder = New StringBuilder()

    Public Sub DrawDefault(c As Char) Implements IDevice.DrawDefault
        _builder.Append($"<div class=""square"">{c}</div>" & vbCrLf)
    End Sub

    Public Sub DrawExact(c As Char) Implements IDevice.DrawExact
        _builder.Append($"<div class=""square""><div class=""correct"">{c}</div></div>" & vbCrLf)
    End Sub

    Public Sub DrawPartial(c As Char) Implements IDevice.DrawPartial
        _builder.Append($"<div class=""square""><div class=""wrongplace"">{c}</div></div>" & vbCrLf)
    End Sub

    Public Overrides Function ToString() As String
        Return _builder.ToString()
    End Function

End Class
