using UnityEngine;

public class EnvanterVePara : MonoBehaviour
{
    public int altin = 0;
    public int[] balikSayilari = new int[5];
    public int[] balikFiyatlari = new int[] { 5, 10, 15, 20, 25 };

    void Awake()
    {
        if (balikSayilari == null || balikSayilari.Length != 5)
            balikSayilari = new int[5];

        if (balikFiyatlari == null || balikFiyatlari.Length != 5 || HepsiSifirMi(balikFiyatlari))
            balikFiyatlari = new int[] { 5, 10, 15, 20, 25 };
    }

    private bool HepsiSifirMi(int[] dizi)
    {
        for (int i = 0; i < dizi.Length; i++)
        {
            if (dizi[i] > 0) return false;
        }
        return true;
    }

    public void BalikEkle(int balikIndeksi, int adet = 1)
    {
        if (balikIndeksi < 0 || balikIndeksi >= balikSayilari.Length || adet <= 0) return;
        balikSayilari[balikIndeksi] += adet;
    }

    public bool BalikSat(int balikIndeksi, int adet = 1)
    {
        if (balikIndeksi < 0 || balikIndeksi >= balikSayilari.Length || adet <= 0) return false;
        if (balikSayilari[balikIndeksi] < adet) return false;

        balikSayilari[balikIndeksi] -= adet;
        if (balikFiyatlari != null && balikIndeksi < balikFiyatlari.Length)
            altin += balikFiyatlari[balikIndeksi] * adet;

        return true;
    }
}
