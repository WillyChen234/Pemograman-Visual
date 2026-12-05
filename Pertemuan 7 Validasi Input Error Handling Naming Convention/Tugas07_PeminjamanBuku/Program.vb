Friend Module Program

    ' Titik masuk utama aplikasi Windows Forms.
    <STAThread()>
    Friend Sub Main(args As String())
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New FrmPeminjamanBuku())
    End Sub

End Module
