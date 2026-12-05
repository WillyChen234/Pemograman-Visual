Public Module ModValidasi

    Public Function Kosong(teks As String) As Boolean
        Return String.IsNullOrWhiteSpace(teks)
    End Function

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

End Module
