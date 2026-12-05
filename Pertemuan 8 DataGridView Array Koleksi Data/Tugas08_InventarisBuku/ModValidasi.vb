Imports System.Text

Public Module ModValidasi

    ' Memeriksa apakah teks kosong atau hanya berisi spasi.
    Public Function Kosong(teks As String) As Boolean
        Return String.IsNullOrWhiteSpace(teks)
    End Function

    ' Memeriksa apakah teks memiliki panjang tertentu dan seluruh karakternya berupa digit.
    Public Function SemuaDigit(teks As String, panjang As Integer) As Boolean
        If teks Is Nothing OrElse teks.Length <> panjang Then
            Return False
        End If

        For Each karakter As Char In teks
            If Not Char.IsDigit(karakter) Then
                Return False
            End If
        Next

        Return True
    End Function

    ' Memeriksa format kode buku: diawali "BK" (tidak peka huruf besar/kecil) diikuti tepat 4 digit angka.
    Public Function KodeBukuValid(kode As String) As Boolean
        If kode Is Nothing Then
            Return False
        End If

        Dim kodeBersih As String = kode.Trim().ToUpperInvariant()
        If kodeBersih.Length <> 6 Then
            Return False
        End If

        If Not kodeBersih.StartsWith("BK") Then
            Return False
        End If

        Return SemuaDigit(kodeBersih.Substring(2), 4)
    End Function

    ' Mengamankan karakter khusus (', [, ], *, %) agar ekspresi BindingSource.Filter tidak error.
    Public Function AmankanTeksFilter(teks As String) As String
        If teks Is Nothing Then
            Return ""
        End If

        Dim hasil As New StringBuilder()
        For Each ch As Char In teks
            Select Case ch
                Case "'"c
                    hasil.Append("''")
                Case "["c
                    hasil.Append("[[]")
                Case "]"c
                    hasil.Append("[]]")
                Case "*"c
                    hasil.Append("[*]")
                Case "%"c
                    hasil.Append("[%]")
                Case Else
                    hasil.Append(ch)
            End Select
        Next

        Return hasil.ToString()
    End Function

End Module
