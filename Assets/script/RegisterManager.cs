using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using TMPro;

public class RegisterManager : MonoBehaviour
{
    // Tarik komponen Input Field dari Unity Inspector ke sini
    public TMP_InputField InputUsername;
    public TMP_InputField InputPassword;

    // Fungsi ini yang nanti ditempel di Tombol Register (Event OnClick)
    public void Register()
    {
        Debug.Log("Tombol Register ditekan, memproses data...");
        StartCoroutine(RegisterRequest());
    }

    IEnumerator RegisterRequest()
    {
        // 1. Bungkus data username dan password buat dikirim ke PHP
        WWWForm form = new WWWForm();
        form.AddField("username", InputUsername.text);
        form.AddField("password", InputPassword.text);

        // 2. Tembak data ke file register.php yang ada di localhost lu
        UnityWebRequest www = UnityWebRequest.Post("http://localhost/pawrents/register.php", form);

        // Tunggu sampai server ngasih respon balik
        yield return www.SendWebRequest();

        // 3. Cek apakah koneksi jaringan aman
        if (www.result == UnityWebRequest.Result.Success)
        {
            // Tangkap teks jawaban dari PHP dan bersihin spasi gaib
            string response = www.downloadHandler.text.Trim();
            Debug.Log("Respon Server: " + response);

            // 4. Pilah respon dari server sesuai logika PHP kemarin
            if (response == "REGISTER_SUCCESS")
            {
                Debug.Log("MANTAP! Akun baru berhasil kesimpen di MySQL!");
                // NOTE: Di sini lu bisa nambahin kode buat otomatis pindah scene ke Login
            }
            else if (response == "USERNAME_ALREADY_TAKEN")
            {
                Debug.Log("GAGAL: Username ini udah ada yang punya, bro. Ganti yang lain!");
            }
            else if (response == "EMPTY_FIELDS")
            {
                Debug.Log("GAGAL: Username atau password gak boleh kosong!");
            }
            else
            {
                Debug.Log("Gagal daftar karena alasan lain: " + response);
            }
        }
        else
        {
            // Kalau XAMPP lu mati atau URL-nya salah, larinya ke sini
            Debug.Log("Error Jaringan / Server Mati: " + www.error);
        }
    }
}