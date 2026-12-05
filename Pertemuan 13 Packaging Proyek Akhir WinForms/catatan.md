# Pertemuan 13: Packaging Proyek Akhir WinForms

**Pemateri:** Shata Diyaul Haq  
**Mata Kuliah:** Pemrograman Visual  

---

## Capaian Pertemuan
1. Mengatur akses pengguna pada **Supabase**.
2. Menguji baca dan ubah tugas dengan **dua akun**.
3. Menerbitkan (*publish*) aplikasi **WinForms** dengan nama, ikon, dan versi.

---

## 1. Akses Data pada Aplikasi yang Dibagikan

Aplikasi akhir menggunakan **Data API** untuk mengakses PostgreSQL, bukan koneksi database langsung dari klien. Pengguna masuk memakai akun aplikasi melalui Supabase Auth.

```
WinForms  -->  Supabase Auth & Data API  -->  PostgreSQL
```

### Pemisahan Kredensial
| Kredensial | Boleh Ada di Aplikasi? | Keterangan |
| --- | --- | --- |
| **Project URL** & **Publishable Key** | Ya (boleh terlihat) | Dipakai aplikasi klien untuk berkomunikasi dengan Supabase Auth & Data API |
| **Password PostgreSQL** & **Kunci Admin** (`sb_secret_...` / `service_role`) | **Tidak** | Harus disimpan di luar aplikasi dan tidak pernah ikut terpaket saat dibagikan |

---

## 2. Menyiapkan Tabel dan Dua Akun Pengguna

1. Buat **Akun A** dan **Akun B** melalui `Dashboard → Authentication → Users`, lalu pastikan kedua akun sudah **terkonfirmasi**.
2. Buka `SQL Editor → New query`, lalu jalankan skrip `siapkan-database.sql`.
3. Buka `Table Editor → tugas_p13`, buat satu baris tugas untuk masing-masing akun.
4. Isi kolom `pemilik_id` pada setiap baris dengan **User UID** dari menu `Authentication → Users`.

---

## 3. Row Level Security (RLS) dan Hak Minimum

**RLS (*Row Level Security*)** membatasi akses data pada tingkat baris sehingga setiap pengguna hanya bisa mengakses miliknya sendiri.

### A. Aktifkan RLS dan Beri Hak Minimum
Dijalankan bersama pembuatan tabel dan kebijakan pada skrip latihan:

```sql
alter table public.tugas_p13 enable row level security;
revoke all on public.tugas_p13 from public, anon, authenticated;
grant select on public.tugas_p13 to authenticated;
grant update (judul) on public.tugas_p13 to authenticated;
```

- `revoke all ...` mencabut seluruh hak akses bawaan terlebih dahulu.
- `grant select ...` dan `grant update (judul) ...` memberikan hak minimum kepada peran `authenticated` (hanya membaca dan mengubah kolom `judul`).
- Peran `anon` (pengguna belum login) **tidak** diberi hak membaca maupun mengubah tabel.

### B. Kebijakan `SELECT`
`auth.uid()` mengembalikan ID pengguna yang sedang login:

```sql
create policy "Baca tugas sendiri"
on public.tugas_p13 for select to authenticated
using ((select auth.uid()) = pemilik_id);
```

### C. Kebijakan `UPDATE`

```sql
create policy "Ubah tugas sendiri"
on public.tugas_p13 for update to authenticated
using ((select auth.uid()) = pemilik_id)
with check ((select auth.uid()) = pemilik_id);
```

- `USING`: memeriksa baris **sebelum** diubah (hanya baris milik pengguna sendiri yang boleh disentuh).
- `WITH CHECK`: memeriksa **hasil perubahan** agar tetap memenuhi syarat kepemilikan.

### D. Pemeriksaan Pengaturan RLS
Buka `Table Editor → tugas_p13 → RLS policies`, lalu pastikan RLS aktif dan kedua kebijakan berlaku untuk peran `authenticated`:
- `SELECT` → **Baca tugas sendiri**
- `UPDATE` → **Ubah tugas sendiri**

---

## 4. Menyambungkan WinForms ke Supabase dan Menguji Dua Akun

1. Salin **Project URL** dan **Publishable Key** dari dialog **Connect** di Supabase, lalu isi kedua nilai tersebut pada `SupabaseApi.vb`.
2. Tekan `F5` untuk menjalankan aplikasi dan masuk dengan akun uji.
3. **Supabase Auth** mengembalikan **token sesi** (*session token*), lalu WinForms mengirim token tersebut pada setiap permintaan baca tugas maupun simpan perubahan judul.

### Skenario Uji Akses (Dua Akun)
| Kondisi Uji | Hasil yang Diharapkan |
| --- | --- |
| Tanpa login | Akses baca ditolak |
| Akun A mengubah tugas milik A | Judul baru tersimpan |
| Akun A mencoba mengubah tugas milik B | Data tugas B tetap utuh (tidak berubah) |

---

## 5. Mengatur Metadata Aplikasi (Nama, Ikon, dan Versi)

Pengaturan metadata dilakukan pada berkas proyek `DaftarTugas.vbproj`, sedangkan judul jendela diatur melalui properti `Text` pada Form.

| Properti / Tag | Fungsi | Contoh Nilai |
| --- | --- | --- |
| `AssemblyName` | Menentukan nama berkas `.exe` keluaran | `DaftarTugas` (`DaftarTugas.exe`) |
| `ApplicationIcon` | Menentukan berkas ikon `.ico` aplikasi | `ikon.ico` |
| `Version` | Versi paket/assembly | `1.0.0` |
| `FileVersion` | Versi file Windows (*Properties → Details → File version*) | `1.0.0.0` |
| `Form.Text` | Judul pada bilah jendela aplikasi | `"Daftar Tugas"` |

---

## 6. Menerbitkan (*Publish*) Aplikasi di Visual Studio

1. Klik kanan proyek → `Publish → Folder`.
2. Buka pengaturan profil sebelum menerbitkan dan atur opsi berikut:
   - `Configuration` → `Release`
   - `Deployment mode` → `Self-contained` (agar dapat berjalan di komputer tujuan tanpa perlu instalasi runtime terpisah)
   - `Target runtime` → `win-x64`
3. Klik **Publish**, lalu buka lokasi folder keluaran profil.

---

## 7. Membagikan dan Menguji Paket di Komputer Tujuan

### Membagikan Folder Publish
- Kompres seluruh isi folder publish ke dalam satu file **ZIP**.
- **Semua berkas pendamping** di folder publish harus tetap berada bersama `DaftarTugas.exe` (jangan hanya mengambil file `.exe`-nya saja).
- Pastikan paket ZIP **bebas** dari:
  - Password PostgreSQL
  - Kunci `sb_secret_...` atau `service_role`
  - Kata sandi akun uji

### Uji Coba pada Komputer Tujuan (Windows x64)
1. Ekstrak file ZIP di komputer Windows x64 lain.
2. Jalankan `DaftarTugas.exe` dan periksa:
   - Judul jendela aplikasi
   - Ikon aplikasi
   - Klik kanan `.exe` → `Properties → Details → File version`
3. Ulangi uji fungsional: masuk dengan akun, tampilkan tugas, ubah satu judul, lalu muat ulang untuk memastikan perubahan tersimpan ke Supabase.
