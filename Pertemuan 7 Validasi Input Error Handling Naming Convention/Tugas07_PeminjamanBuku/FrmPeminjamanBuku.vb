Imports System.ComponentModel
Imports System.IO
Imports System.Text

Public Class FrmPeminjamanBuku

    ' Menyimpan daftar kode buku yang sedang dipinjam agar tidak dipinjam dua kali.
    Private ReadOnly daftarKodeDipinjam As New List(Of String)()

    ' Memvalidasi seluruh isian form sekaligus dan menandai kontrol yang salah dengan errPinjam.
    Private Function ValidasiInput() As Boolean
        errPinjam.Clear()
        Dim valid As Boolean = True

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpperInvariant()
        If Not KodeBukuValid(kode) Then
            errPinjam.SetError(txtKodeBuku, "Kode buku harus diawali BK dan diikuti 4 digit angka (contoh: BK0012).")
            valid = False
        ElseIf BukuSedangDipinjam(kode) Then
            errPinjam.SetError(txtKodeBuku, "Buku ini sedang dipinjam.")
            valid = False
        End If

        If Kosong(txtJudul.Text) Then
            errPinjam.SetError(txtJudul, "Judul buku wajib diisi.")
            valid = False
        End If

        If cboKategori.SelectedIndex = -1 Then
            errPinjam.SetError(cboKategori, "Kategori wajib dipilih.")
            valid = False
        End If

        If txtNamaPeminjam.Text.Trim().Length < 3 Then
            errPinjam.SetError(txtNamaPeminjam, "Nama peminjam minimal 3 karakter.")
            valid = False
        End If

        Dim lamaPinjam As Integer
        If Not Integer.TryParse(txtLamaPinjam.Text.Trim(), lamaPinjam) OrElse
           lamaPinjam < 1 OrElse lamaPinjam > 14 Then
            errPinjam.SetError(txtLamaPinjam, "Lama pinjam harus bilangan bulat 1 sampai 14 hari.")
            valid = False
        End If

        Return valid
    End Function

    ' Memeriksa apakah kode buku sudah tercatat dalam daftar peminjaman aktif.
    Private Function BukuSedangDipinjam(kode As String) As Boolean
        For Each kodeAda As String In daftarKodeDipinjam
            If kodeAda = kode Then
                Return True
            End If
        Next
        Return False
    End Function

    ' Mengosongkan semua kontrol input dan menghapus seluruh ikon ErrorProvider.
    Private Sub BersihkanForm()
        txtKodeBuku.Clear()
        txtJudul.Clear()
        cboKategori.SelectedIndex = -1
        txtNamaPeminjam.Clear()
        txtLamaPinjam.Clear()
        errPinjam.Clear()
        txtKodeBuku.Focus()
    End Sub

    ' Memperbarui teks status sesuai jumlah peminjaman yang sudah tercatat.
    Private Sub PerbaruiStatus()
        lblStatus.Text = "Jumlah peminjaman: " & lstPeminjaman.Items.Count.ToString()
    End Sub

    ' Memvalidasi format dan duplikasi kode buku saat fokus meninggalkan txtKodeBuku.
    Private Sub txtKodeBuku_Validating(sender As Object, e As CancelEventArgs) Handles txtKodeBuku.Validating
        Dim teksKode As String = txtKodeBuku.Text.Trim()
        If teksKode = "" Then
            errPinjam.SetError(txtKodeBuku, "")
            Return
        End If

        Dim kode As String = teksKode.ToUpperInvariant()
        If Not KodeBukuValid(kode) Then
            errPinjam.SetError(txtKodeBuku, "Kode buku harus diawali BK dan diikuti 4 digit angka (contoh: BK0012).")
        ElseIf BukuSedangDipinjam(kode) Then
            errPinjam.SetError(txtKodeBuku, "Buku ini sedang dipinjam.")
        Else
            errPinjam.SetError(txtKodeBuku, "")
        End If
    End Sub

    ' Mencatat data peminjaman ke ListBox setelah seluruh validasi lolos.
    Private Sub btnPinjam_Click(sender As Object, e As EventArgs) Handles btnPinjam.Click
        If Not ValidasiInput() Then
            lblStatus.Text = "Periksa isian yang bertanda merah."
            Return
        End If

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpperInvariant()
        Dim judul As String = txtJudul.Text.Trim()
        Dim kategori As String = cboKategori.Text
        Dim peminjam As String = txtNamaPeminjam.Text.Trim()
        Dim lamaPinjam As Integer = Integer.Parse(txtLamaPinjam.Text.Trim())
        Dim tanggalKembali As String = Date.Today.AddDays(lamaPinjam).ToString("dd/MM/yyyy")

        Dim baris As String = kode & " | " & judul & " | " & kategori & " | " &
                              peminjam & " | " & lamaPinjam.ToString() & " hari | kembali " & tanggalKembali

        lstPeminjaman.Items.Add(baris)
        daftarKodeDipinjam.Add(kode)
        BersihkanForm()
        PerbaruiStatus()
    End Sub

    ' Mengosongkan form input dan menghapus tanda error tanpa memicu validasi.
    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        BersihkanForm()
        PerbaruiStatus()
    End Sub

    ' Mengekspor daftar peminjaman ke file peminjaman.csv di folder Documents dengan penanganan error.
    Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        If lstPeminjaman.Items.Count = 0 Then
            lblStatus.Text = "Daftar peminjaman masih kosong."
            MessageBox.Show("Daftar peminjaman masih kosong. Catat minimal satu peminjaman sebelum mengekspor.",
                            "Ekspor CSV", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim jalurFile As String = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "peminjaman.csv")

        Dim penulis As StreamWriter = Nothing
        Try
            penulis = New StreamWriter(jalurFile, False, Encoding.UTF8)
            penulis.WriteLine("Kode Buku;Judul Buku;Kategori;Nama Peminjam;Lama Pinjam;Tanggal Kembali")

            For Each item As Object In lstPeminjaman.Items
                Dim barisCsv As String = item.ToString().Replace(" | ", ";")
                penulis.WriteLine(barisCsv)
            Next

            lblStatus.Text = "Data diekspor ke " & jalurFile
            MessageBox.Show("Daftar peminjaman berhasil diekspor ke:" & Environment.NewLine & jalurFile,
                            "Ekspor Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As IOException
            lblStatus.Text = "Ekspor gagal: file sedang dipakai."
            MessageBox.Show("File peminjaman.csv sedang dipakai atau dibuka oleh program lain (misalnya Excel)." & Environment.NewLine &
                            "Tutup file tersebut terlebih dahulu, lalu klik Ekspor lagi." & Environment.NewLine & Environment.NewLine &
                            "Detail: " & ex.Message,
                            "Ekspor Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As UnauthorizedAccessException
            lblStatus.Text = "Ekspor gagal: akses ditolak."
            MessageBox.Show("Aplikasi tidak memiliki izin untuk menulis file peminjaman.csv di folder Documents." & Environment.NewLine &
                            "Periksa izin folder atau hapus atribut read-only pada file, lalu coba lagi." & Environment.NewLine & Environment.NewLine &
                            "Detail: " & ex.Message,
                            "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If penulis IsNot Nothing Then
                penulis.Close()
            End If
        End Try
    End Sub

End Class
