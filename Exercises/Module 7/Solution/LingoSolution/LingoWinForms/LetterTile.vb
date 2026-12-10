Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Windows.Forms

' A rectangular tile with a letter in a coloured circle.
Public Class LetterTile
    Inherits Control

    Private ReadOnly _letter As String
    Private ReadOnly _circleColor As Color
    Private ReadOnly _letterColor As Color
    Private _progress As Single = 1

    ' Milliseconds to wait before the circle appears
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Delay As Integer

    ' How far the circle has appeared: 0 = invisible, 1 = completely
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Progress As Single
        Get
            Return _progress
        End Get
        Set(value As Single)
            value = Math.Clamp(value, 0.0F, 1.0F)
            If value <> _progress Then
                _progress = value
                Invalidate()
            End If
        End Set
    End Property

    Public Sub New(letter As Char, circleColor As Color, letterColor As Color)
        _letter = Char.ToUpper(letter).ToString()
        _circleColor = circleColor
        _letterColor = letterColor
        Size = New Size(64, 64)
        Margin = New Padding(2)
        BackColor = Color.MidnightBlue
        DoubleBuffered = True
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit

        Using border As New Pen(Color.SteelBlue)
            g.DrawRectangle(border, 0, 0, Width - 1, Height - 1)
        End Using

        If Progress <= 0 Then Return

        ' Fade and grow the circle from the centre of the tile
        Dim alpha As Integer = CInt(255 * Progress)
        g.TranslateTransform(Width / 2.0F, Height / 2.0F)
        g.ScaleTransform(Progress, Progress)

        Dim diameter As Single = Math.Min(Width, Height) * 0.84F
        Dim bounds As New RectangleF(-diameter / 2, -diameter / 2, diameter, diameter)
        Using fill As New SolidBrush(Color.FromArgb(alpha, _circleColor))
            g.FillEllipse(fill, bounds)
        End Using

        Using textBrush As New SolidBrush(Color.FromArgb(alpha, _letterColor)),
              letterFont As New Font("Segoe UI", diameter * 0.56F, FontStyle.Bold, GraphicsUnit.Pixel),
              format As New StringFormat With {.Alignment = StringAlignment.Center,
                                               .LineAlignment = StringAlignment.Center}
            g.DrawString(_letter, letterFont, textBrush, bounds, format)
        End Using
    End Sub

End Class
