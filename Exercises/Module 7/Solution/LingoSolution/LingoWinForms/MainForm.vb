Imports System.Diagnostics
Imports System.Drawing
Imports System.Windows.Forms
Imports LingoGame

Public Class MainForm
    Inherits Form

    ' Milliseconds it takes for one circle to fade and grow in
    Private Const FadeDuration As Single = 300

    Private ReadOnly _device As New WinFormsDevice()
    Private _round As LingoRound

    Private ReadOnly _boardPanel As FlowLayoutPanel = CreatePanel(FlowDirection.TopDown)
    Private ReadOnly _guessTextBox As New TextBox With {.Width = 180, .MaxLength = LingoRound.WORD_LENGTH,
        .CharacterCasing = CharacterCasing.Lower, .Font = New Font("Segoe UI", 16)}
    Private ReadOnly _guessButton As New Button With {.Text = "Guess", .Size = New Size(90, 38),
        .Font = New Font("Segoe UI", 12), .BackColor = SystemColors.Control, .ForeColor = SystemColors.ControlText}
    Private ReadOnly _statusLabel As New Label With {.AutoSize = False, .Size = New Size(340, 55),
        .TextAlign = ContentAlignment.MiddleCenter, .Font = New Font("Segoe UI", 11)}
    Private ReadOnly _newGameButton As New Button With {.Text = "New game", .Size = New Size(120, 36),
        .Font = New Font("Segoe UI", 11), .BackColor = SystemColors.Control, .ForeColor = SystemColors.ControlText}

    Private ReadOnly _timer As New Timer With {.Interval = 15}
    Private ReadOnly _clock As New Stopwatch()

    Public Sub New()
        SuspendLayout()
        AutoScaleDimensions = New SizeF(96, 96)
        AutoScaleMode = AutoScaleMode.Dpi
        Text = "Lingo"
        BackColor = Color.FromArgb(30, 42, 74)
        ForeColor = Color.White
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        StartPosition = FormStartPosition.CenterScreen
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink

        Dim title As New Label With {.Text = "LINGO", .AutoSize = True, .Font = New Font("Segoe UI", 28, FontStyle.Bold)}
        Dim inputPanel As FlowLayoutPanel = CreatePanel(FlowDirection.LeftToRight)
        inputPanel.Margin = New Padding(0, 15, 0, 0)
        inputPanel.Controls.AddRange({_guessTextBox, _guessButton})

        Dim layout As FlowLayoutPanel = CreatePanel(FlowDirection.TopDown)
        layout.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        layout.Padding = New Padding(20)
        For Each control As Control In New Control() {title, _boardPanel, inputPanel, _statusLabel, _newGameButton}
            control.Anchor = AnchorStyles.None ' centre horizontally
            layout.Controls.Add(control)
        Next
        Controls.Add(layout)

        AcceptButton = _guessButton ' Enter also submits the guess
        AddHandler _guessButton.Click, AddressOf GuessButton_Click
        AddHandler _newGameButton.Click, Sub() StartNewGame()
        AddHandler _timer.Tick, AddressOf Timer_Tick

        ResumeLayout(True)
        StartNewGame()
    End Sub

    Private Shared Function CreatePanel(direction As FlowDirection) As FlowLayoutPanel
        Return New FlowLayoutPanel With {.FlowDirection = direction, .WrapContents = False, .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink, .Margin = New Padding(0), .Anchor = AnchorStyles.None}
    End Function

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        _guessTextBox.Focus()
    End Sub

    Private Sub StartNewGame()
        _round = New LingoRound()
        _statusLabel.Text = $"Guess the {LingoRound.WORD_LENGTH}-letter word in {LingoRound.MAX_ATTEMPTS} attempts"
        _guessTextBox.Clear()
        _guessTextBox.Enabled = True
        _guessButton.Enabled = True
        DrawBoard()
        _guessTextBox.Focus()
    End Sub

    Private Sub DrawBoard(Optional animateLastRow As Boolean = False)
        _timer.Stop()
        _boardPanel.SuspendLayout()
        ' Dispose also removes the control from the panel
        While _boardPanel.Controls.Count > 0
            _boardPanel.Controls(0).Dispose()
        End While

        For row As Integer = 0 To LingoRound.MAX_ATTEMPTS - 1
            AddRow()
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
            AddRow().Margin = New Padding(0, 12 * DeviceDpi \ 96, 0, 0)
            _device.Animate = animateLastRow
            _device.Offset = LingoRound.WORD_LENGTH ' wait until the last guess is shown
            For Each lc As LingoCharacter In _round.WordToBeGuessed
                _device.DrawExact(lc.Character)
            Next
            _device.Offset = 0
        End If
        _boardPanel.ResumeLayout(True)

        If animateLastRow Then
            _clock.Restart()
            _timer.Start()
        End If
    End Sub

    ' Adds a row to the board and makes it the target of the device
    Private Function AddRow() As FlowLayoutPanel
        Dim rowPanel As FlowLayoutPanel = CreatePanel(FlowDirection.LeftToRight)
        _boardPanel.Controls.Add(rowPanel)
        _device.Target = rowPanel
        Return rowPanel
    End Function

    ' Lets the delayed characters appear
    Private Sub Timer_Tick(sender As Object, e As EventArgs)
        Dim busy As Boolean = False
        For Each rowPanel As Control In _boardPanel.Controls
            For Each tile As LetterTile In rowPanel.Controls
                tile.Progress = (_clock.ElapsedMilliseconds - tile.Delay) / FadeDuration
                If tile.Progress < 1 Then busy = True
            Next
        Next
        If Not busy Then _timer.Stop()
    End Sub

    Private Sub GuessButton_Click(sender As Object, e As EventArgs)
        If _round.Guess(_guessTextBox.Text) Then
            _guessTextBox.Clear()
            DrawBoard(True)
        End If
        _statusLabel.Text = _round.Status

        If _round.IsFinished Then
            _guessTextBox.Enabled = False
            _guessButton.Enabled = False
        Else
            _guessTextBox.Focus()
        End If
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then _timer.Dispose()
        MyBase.Dispose(disposing)
    End Sub

End Class
