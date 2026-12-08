Imports System
Imports AddisAbaba
Imports DoomsdayPreppers
Imports Heras
Imports Logitech
Imports Sick

Friend Module Program

    Public Sub Main(ByVal args As String())
        Dim lus As Detectielus = New Detectielus()
        Dim hek As Hek = New Hek()
        Dim kuil As Valkuil = New Valkuil()
        Dim cam As Camera = New Camera()
        Dim gun As AK47 = New AK47()



        AddHandler lus.Detect, AddressOf hek.Open
        AddHandler lus.Detect, AddressOf cam.Start
        AddHandler lus.Detect, AddressOf kuil.Open
        AddHandler lus.Detect, AddressOf gun.Schiet

        lus.Connect(AddressOf hek.Open)
        lus.Connect(AddressOf cam.Start)
        lus.Connect(AddressOf kuil.Open)
        lus.Connect(AddressOf gun.Schiet)


        lus.Connect(hek)
        lus.Connect(cam)
        lus.Connect(kuil)
        lus.Connect(gun)


        ' Hier komen de boze cursisten
        lus.Detecteer()
        'hek.Open() ' FOUT!!!
    End Sub

End Module
