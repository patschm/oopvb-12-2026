Imports System
Imports DoomsdayPreppers
Imports IDS
Imports Philips
Imports Ricol
Imports Yunex

Module Program
    Sub Main(args As String())
        Dim hek As New Hek()
        Dim kuil As New Valkuil()
        Dim lamp As New Lamp()
        Dim cam As New Camera()
        Dim lus As New Detectielus()

        lus.Connect(AddressOf hek.Open)
        lus.Connect(AddressOf kuil.Open)
        lus.Connect(AddressOf lamp.Aan)
        lus.Connect(AddressOf cam.Start)

        lus.Connect(hek)
        lus.Connect(kuil)
        lus.Connect(lamp)
        lus.Connect(cam)

        AddHandler lus.Detect, AddressOf hek.Open
        AddHandler lus.Detect, AddressOf kuil.Open
        AddHandler lus.Detect, AddressOf lamp.Aan
        AddHandler lus.Detect, AddressOf cam.Start



        lus.Detecteert()


    End Sub
End Module
