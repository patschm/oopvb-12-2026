Imports System.Drawing
Imports System.Windows.Forms
Imports LingoGame

' The Windows Forms implementation of IDevice: every character is drawn as a LetterTile
' that is added to the panel that is currently set as Target.
Public Class WinFormsDevice
    Implements IDevice

    ' Milliseconds between the appearance of two characters
    Private Const CharacterDelay As Integer = 250

    Private _target As Control
    Private _index As Integer

    ' When True the characters appear one by one instead of all at once
    Public Property Animate As Boolean

    ' Number of characters to wait for before the first character of a row appears
    Public Property Offset As Integer

    Public Property Target As Control
        Get
            Return _target
        End Get
        Set(value As Control)
            _target = value
            _index = 0
        End Set
    End Property

    Public Sub DrawDefault(c As Char) Implements IDevice.DrawDefault
        AddTile(c, Color.RoyalBlue, Color.Yellow)
    End Sub

    Public Sub DrawPartial(c As Char) Implements IDevice.DrawPartial
        AddTile(c, Color.Gold, Color.Black)
    End Sub

    Public Sub DrawExact(c As Char) Implements IDevice.DrawExact
        AddTile(c, Color.LimeGreen, Color.Black)
    End Sub

    Private Sub AddTile(c As Char, circleColor As Color, letterColor As Color)
        Dim tile As New LetterTile(c, circleColor, letterColor)
        If Animate Then
            tile.Delay = (_index + Offset) * CharacterDelay
            tile.Progress = 0
        End If
        ' Tiles are created in code, so they have to be scaled for the screen DPI here
        Dim factor As Single = Target.DeviceDpi / 96.0F
        tile.Scale(New SizeF(factor, factor))
        Target.Controls.Add(tile)
        _index += 1
    End Sub

End Class
