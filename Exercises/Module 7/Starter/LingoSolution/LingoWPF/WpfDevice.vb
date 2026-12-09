Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media
Imports LingoGame

' The WPF implementation of IDevice: every character is drawn as a coloured tile
' that is added to the panel that is currently set as Target.
Public Class WpfDevice
    Implements IDevice

    ' Milliseconds between the appearance of two characters
    Private Const CharacterDelay As Integer = 250

    Private _target As Panel
    Private _index As Integer

    ' When True the characters appear one by one instead of all at once
    Public Property Animate As Boolean

    ' Number of characters to wait for before the first character of a row appears
    Public Property Offset As Integer

    Public Property Target As Panel
        Get
            Return _target
        End Get
        Set(value As Panel)
            _target = value
            _index = 0
        End Set
    End Property

    Public Sub DrawDefault(c As Char) Implements IDevice.DrawDefault
        AddTile(c, Brushes.RoyalBlue, Brushes.Yellow)
    End Sub

    Public Sub DrawPartial(c As Char) Implements IDevice.DrawPartial
        AddTile(c, Brushes.Gold, Brushes.Black)
    End Sub

    Public Sub DrawExact(c As Char) Implements IDevice.DrawExact
        AddTile(c, Brushes.LimeGreen, Brushes.Black)
    End Sub

    Private Sub AddTile(c As Char, background As Brush, foreground As Brush)
        ' A coloured circle with the letter, on a rectangular background
        Dim circle As New Border With {
            .Width = 54,
            .Height = 54,
            .CornerRadius = New CornerRadius(27),
            .Background = background,
            .Child = New TextBlock With {
                .Text = Char.ToUpper(c).ToString(),
                .FontSize = 30,
                .FontWeight = FontWeights.Bold,
                .Foreground = foreground,
                .HorizontalAlignment = HorizontalAlignment.Center,
                .VerticalAlignment = VerticalAlignment.Center
            }
        }
        Dim tile As New Border With {
            .Width = 64,
            .Height = 64,
            .Margin = New Thickness(2),
            .Background = Brushes.MidnightBlue,
            .BorderBrush = Brushes.SteelBlue,
            .BorderThickness = New Thickness(1),
            .Child = circle
        }
        Target.Children.Add(tile)

        If Animate Then
            ' Fade and grow the circle in, each character a bit later than the previous one
            Dim begin As TimeSpan = TimeSpan.FromMilliseconds((_index + Offset) * CharacterDelay)
            Dim duration As New Duration(TimeSpan.FromMilliseconds(300))
            Dim scale As New ScaleTransform(0, 0)
            circle.RenderTransformOrigin = New Point(0.5, 0.5)
            circle.RenderTransform = scale
            circle.Opacity = 0

            circle.BeginAnimation(UIElement.OpacityProperty,
                                  New Animation.DoubleAnimation(0, 1, duration) With {.BeginTime = begin})
            Dim grow As New Animation.DoubleAnimation(0, 1, duration) With {.BeginTime = begin}
            scale.BeginAnimation(ScaleTransform.ScaleXProperty, grow)
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, grow)
        End If
        _index += 1
    End Sub

End Class
