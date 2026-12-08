Imports System
Imports System.Windows.Forms

Friend Module Program

    ''' <summary>
    '''  The main entry point for the application.
    ''' </summary>
    <STAThread()>
    Public Sub Main()
        ' C# gebruikt ApplicationConfiguration.Initialize(); dat bestaat alleen voor C#.
        ' In VB roep je de onderdelen ervan zelf aan.
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.Run(New Form1())
    End Sub

End Module
