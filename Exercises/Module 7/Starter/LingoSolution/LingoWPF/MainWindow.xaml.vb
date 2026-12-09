Imports System.Windows
Imports System.Windows.Controls
Imports LingoGame

Class MainWindow

    Private _device As New WpfDevice()
    Private _round As LingoRound

    Public Sub New()
        InitializeComponent()
        StartNewGame()
    End Sub

    Private Sub StartNewGame()
        _round = New LingoRound()
        StatusText.Text = $"Guess the {LingoRound.WORD_LENGTH}-letter word in {LingoRound.MAX_ATTEMPTS} attempts"
        GuessTextBox.Clear()
        GuessTextBox.IsEnabled = True
        GuessButton.IsEnabled = True
        DrawBoard()
        GuessTextBox.Focus()
    End Sub

    Private Sub DrawBoard(Optional animateLastRow As Boolean = False)
        BoardPanel.Children.Clear()
        For row As Integer = 0 To LingoRound.MAX_ATTEMPTS - 1
            Dim rowPanel As New StackPanel With {.Orientation = Orientation.Horizontal,
                                                 .HorizontalAlignment = HorizontalAlignment.Center}
            BoardPanel.Children.Add(rowPanel)
            _device.Target = rowPanel
            _device.Animate = animateLastRow AndAlso row = _round.Guesses.Count - 1

            If row < _round.Guesses.Count Then
                _round.Guesses(row).Show(_device)
            Else
                ' not guessed yet: draw empty tiles
                Dim empty As New LingoWord(New String(" "c, LingoRound.WORD_LENGTH))
                empty.Show(_device)
            End If
        Next

        ' Game over without the word being guessed: reveal the word below the board
        If _round.IsFinished AndAlso Not _round.IsGuessed Then
            Dim answerPanel As New StackPanel With {.Orientation = Orientation.Horizontal,
                                                    .HorizontalAlignment = HorizontalAlignment.Center,
                                                    .Margin = New Thickness(0, 12, 0, 0)}
            BoardPanel.Children.Add(answerPanel)
            _device.Target = answerPanel
            _device.Animate = animateLastRow
            _device.Offset = LingoRound.WORD_LENGTH ' wait until the last guess is shown
            For Each lc As LingoCharacter In _round.WordToBeGuessed
                _device.DrawExact(lc.Character)
            Next
            _device.Offset = 0
        End If
    End Sub

    Private Sub GuessButton_Click(sender As Object, e As RoutedEventArgs)
        If _round.Guess(GuessTextBox.Text) Then
            GuessTextBox.Clear()
            DrawBoard(True)
        End If
        StatusText.Text = _round.Status

        If _round.IsFinished Then
            GuessTextBox.IsEnabled = False
            GuessButton.IsEnabled = False
        Else
            GuessTextBox.Focus()
        End If
    End Sub

    Private Sub NewGameButton_Click(sender As Object, e As RoutedEventArgs)
        StartNewGame()
    End Sub

End Class
