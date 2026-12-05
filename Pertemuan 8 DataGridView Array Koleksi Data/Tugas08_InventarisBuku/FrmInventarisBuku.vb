Public Class FrmInventarisBuku

    ' Tabel inventaris buku yang disimpan di memori.
    Private tabelBuku As DataTable
    ' Penanda agar event pencarian/pengurutan tidak berjalan sebelum Load selesai.
    Private sedangInisialisasi As Boolean = True

    ' Menyiapkan struktur tabel dan minimal 10 data buku awal dari keempat kategori.
    Private Function BuatTabelBuku() As DataTable
        Dim tabel As New DataTable("Buku")
        tabel.Columns.Add("KodeBuku", GetType(String))
        tabel.Columns.Add("Judul", GetType(String))
        tabel.Columns.Add("Penulis", GetType(String))
        tabel.Columns.Add("Kategori", GetType(String))
        tabel.Columns.Add("Tahun", GetType(Integer))
        tabel.Columns.Add("Stok", GetType(Integer))

        tabel.Rows.Add("BK0001", "Laskar Pelangi", "Andrea Hirata", "Fiksi", 2005, 8)
        tabel.Rows.Add("BK0002", "Bumi Manusia", "Pramoedya Ananta Toer", "Fiksi", 1980, 0)
        tabel.Rows.Add("BK0003", "Negeri 5 Menara", "Ahmad Fuadi", "Fiksi", 2009, 5)
        tabel.Rows.Add("BK0004", "Filosofi Teras", "Henry Manampiring", "Nonfiksi", 2018, 6)
        tabel.Rows.Add("BK0005", "Atomic Habits", "James Clear", "Nonfiksi", 2018, 4)
        tabel.Rows.Add("BK0006", "Clean Code", "Robert C. Martin", "Referensi", 2008, 3)
        tabel.Rows.Add("BK0007", "Algoritma dan Pemrograman", "Rinaldi Munir", "Referensi", 2016, 0)
        tabel.Rows.Add("BK0008", "Kamus Besar Bahasa Indonesia", "Tim Penyusun KBBI", "Referensi", 2016, 2)
        tabel.Rows.Add("BK0009", "National Geographic Indonesia", "Redaksi NGI", "Majalah", 2024, 7)
        tabel.Rows.Add("BK0010", "Tempo Edisi Pendidikan", "Redaksi Tempo", "Majalah", 2025, 3)

        Return tabel
    End Function

    ' Menginisialisasi DataTable, BindingSource, tampilan kolom, dan ringkasan saat form dibuka.
    Private Sub FrmInventarisBuku_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tabelBuku = BuatTabelBuku()
        bsBuku.DataSource = tabelBuku
        dgvBuku.DataSource = bsBuku

        AturKolom()

        cboFilterKategori.SelectedIndex = 0
        cboUrut.SelectedIndex = 0
        sedangInisialisasi = False

        PerbaruiRingkasan()
    End Sub

    ' Merapikan judul, lebar, dan perataan kolom DataGridView setelah DataSource diisi.
    Private Sub AturKolom()
        dgvBuku.Columns("KodeBuku").HeaderText = "Kode Buku"
        dgvBuku.Columns("KodeBuku").FillWeight = 85
        dgvBuku.Columns("Judul").FillWeight = 210
        dgvBuku.Columns("Penulis").FillWeight = 155
        dgvBuku.Columns("Kategori").FillWeight = 95
        dgvBuku.Columns("Tahun").FillWeight = 70
        dgvBuku.Columns("Stok").FillWeight = 65
        dgvBuku.Columns("Tahun").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvBuku.Columns("Stok").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    ' Memeriksa apakah kode buku sudah terdaftar di dalam tabelBuku.
    Private Function KodeSudahAda(kode As String) As Boolean
        For Each baris As DataRow In tabelBuku.Rows
            If baris("KodeBuku").ToString().ToUpperInvariant() = kode Then
                Return True
            End If
        Next
        Return False
    End Function

    ' Memvalidasi seluruh input tambah buku dan menandai kesalahan lewat errBuku.
    Private Function ValidasiInput() As Boolean
        errBuku.Clear()
        Dim valid As Boolean = True

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpperInvariant()
        If Not KodeBukuValid(kode) Then
            errBuku.SetError(txtKodeBuku, "Kode buku harus diawali BK dan diikuti 4 digit angka (contoh: BK0011).")
            valid = False
        ElseIf KodeSudahAda(kode) Then
            errBuku.SetError(txtKodeBuku, "Kode buku sudah ada di inventaris.")
            valid = False
        End If

        If Kosong(txtJudul.Text) Then
            errBuku.SetError(txtJudul, "Judul buku wajib diisi.")
            valid = False
        End If

        If Kosong(txtPenulis.Text) Then
            errBuku.SetError(txtPenulis, "Nama penulis wajib diisi.")
            valid = False
        End If

        If cboKategori.SelectedIndex = -1 Then
            errBuku.SetError(cboKategori, "Kategori wajib dipilih.")
            valid = False
        End If

        Dim tahun As Integer
        If Not Integer.TryParse(txtTahun.Text.Trim(), tahun) OrElse
           tahun < 1900 OrElse tahun > Date.Today.Year Then
            errBuku.SetError(txtTahun, "Tahun harus bilangan bulat antara 1900 sampai " & Date.Today.Year.ToString() & ".")
            valid = False
        End If

        Dim stok As Integer
        If Not Integer.TryParse(txtStok.Text.Trim(), stok) OrElse stok < 0 Then
            errBuku.SetError(txtStok, "Stok harus bilangan bulat 0 atau lebih.")
            valid = False
        End If

        Return valid
    End Function

    ' Mengosongkan isian input dan menghapus seluruh ikon ErrorProvider.
    Private Sub BersihkanForm()
        txtKodeBuku.Clear()
        txtJudul.Clear()
        txtPenulis.Clear()
        cboKategori.SelectedIndex = -1
        txtTahun.Clear()
        txtStok.Clear()
        errBuku.Clear()
        txtKodeBuku.Focus()
    End Sub

    ' Menyusun dan menerapkan Filter gabungan (teks, kategori, dan stok habis) ke BindingSource.
    Private Sub TerapkanFilter()
        If sedangInisialisasi Then
            Return
        End If

        Dim syaratTeks As String = ""
        Dim kataCari As String = AmankanTeksFilter(txtCari.Text.Trim())
        If kataCari <> "" Then
            syaratTeks = "(Judul LIKE '%" & kataCari & "%' OR Penulis LIKE '%" & kataCari & "%')"
        End If

        Dim syaratKategori As String = ""
        If cboFilterKategori.SelectedIndex > 0 Then
            Dim kategoriDipilih As String = AmankanTeksFilter(cboFilterKategori.Text)
            syaratKategori = "Kategori = '" & kategoriDipilih & "'"
        End If

        Dim syaratStok As String = ""
        If chkStokHabis.Checked Then
            syaratStok = "Stok = 0"
        End If

        Dim ekspresi As String = ""
        If syaratTeks <> "" Then
            ekspresi = syaratTeks
        End If
        If syaratKategori <> "" Then
            If ekspresi <> "" Then
                ekspresi &= " AND "
            End If
            ekspresi &= syaratKategori
        End If
        If syaratStok <> "" Then
            If ekspresi <> "" Then
                ekspresi &= " AND "
            End If
            ekspresi &= syaratStok
        End If

        If ekspresi = "" Then
            bsBuku.RemoveFilter()
        Else
            bsBuku.Filter = ekspresi
        End If

        PerbaruiRingkasan()
    End Sub

    ' Menghitung jumlah baris tampil dan total stoknya dari dgvBuku.Rows.
    Private Sub PerbaruiRingkasan()
        Dim jumlahTampil As Integer = dgvBuku.Rows.Count
        Dim totalBuku As Integer = tabelBuku.Rows.Count
        Dim totalStok As Integer = 0

        For Each baris As DataGridViewRow In dgvBuku.Rows
            If baris.Cells("Stok").Value IsNot Nothing Then
                totalStok += CInt(baris.Cells("Stok").Value)
            End If
        Next

        lblJumlah.Text = "Menampilkan " & jumlahTampil.ToString() & " dari " & totalBuku.ToString() & " buku"
        lblTotalStok.Text = "Total stok: " & totalStok.ToString()
    End Sub

    ' Menambahkan buku baru ke tabelBuku setelah seluruh validasi lolos.
    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If Not ValidasiInput() Then
            Return
        End If

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpperInvariant()
        Dim judul As String = txtJudul.Text.Trim()
        Dim penulis As String = txtPenulis.Text.Trim()
        Dim kategori As String = cboKategori.Text
        Dim tahun As Integer = Integer.Parse(txtTahun.Text.Trim())
        Dim stok As Integer = Integer.Parse(txtStok.Text.Trim())

        tabelBuku.Rows.Add(kode, judul, penulis, kategori, tahun, stok)
        BersihkanForm()
        PerbaruiRingkasan()
    End Sub

    ' Mengosongkan form input beserta ikon ErrorProvider.
    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        BersihkanForm()
    End Sub

    ' Memperbarui filter saat kata kunci pencarian diubah.
    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        TerapkanFilter()
    End Sub

    ' Memperbarui filter saat kategori filter diganti.
    Private Sub cboFilterKategori_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterKategori.SelectedIndexChanged
        TerapkanFilter()
    End Sub

    ' Memperbarui filter saat opsi hanya stok habis diubah.
    Private Sub chkStokHabis_CheckedChanged(sender As Object, e As EventArgs) Handles chkStokHabis.CheckedChanged
        TerapkanFilter()
    End Sub

    ' Mengatur pengurutan data pada BindingSource sesuai pilihan cboUrut.
    Private Sub cboUrut_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboUrut.SelectedIndexChanged
        If sedangInisialisasi Then
            Return
        End If

        Select Case cboUrut.Text
            Case "Judul A-Z"
                bsBuku.Sort = "Judul ASC"
            Case "Tahun terbaru"
                bsBuku.Sort = "Tahun DESC"
            Case "Stok terbanyak"
                bsBuku.Sort = "Stok DESC"
            Case Else
                bsBuku.Sort = ""
        End Select

        PerbaruiRingkasan()
    End Sub

End Class
