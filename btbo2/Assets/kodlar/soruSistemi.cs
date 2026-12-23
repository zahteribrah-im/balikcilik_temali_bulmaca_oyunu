using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

[Serializable]
public class SoruVerisi
{
    public string soru;
    public string[] siklar;
    public int dogruIndeks;
}

[Serializable]
public class ZorlukSeviyesiVerisi
{
    public string zorlukAdi;
    public int odulPuan;
    public int cezaPuan;
    public SoruVerisi[] sorular;
}

public class soruSistemi : MonoBehaviour
{
    [Header("Olta ve Balik Baglantilari")]
    public Transform ipUcu;
    public Transform ip;
    public Transform balik;
    public rastgeleSekil sekilYoneticisi;

    [Header("Olta Hareket Ayarlari")]
    public float hazirOltaAcisi = 15f;
    public float hazirIpUzunlugu = 1.6f;
    public float suAltiIpUzunlugu = 4.2f;
    public float suUstuIpUzunlugu = 2.2f;
    public float oltaCekmeAcisi = 12f;
    public float hareketSuresi = 0.8f;

    [Header("Oyun Durumu")]
    public int puan = 0;

    private ZorlukSeviyesiVerisi[] seviyeler = new ZorlukSeviyesiVerisi[5];
    private ZorlukSeviyesiVerisi aktifSeviye;
    private int aktifSeviyeIndeks = 0;
    private SoruVerisi aktifSoru;
    private bool oltaAtIstegi = false;
    private bool oltaAtilabilir = false;
    private bool cevapVerildi = false;
    private Font uiFont;
    private EnvanterVePara envanter;

    // Genel UI Elemanlari
    private Text puanText;
    private GameObject oltaAtButonObj;
    private GameObject durumKutusu;
    private Text durumText;

    // Mini-Game UI Elemanlari (Ranch Simulator Tarzi)
    private GameObject miniGamePanel;
    private Image miniGameBandImage;
    private Text miniGameBaslikText;
    private RectTransform yesilAlanRect;
    private Image yesilAlanImage;
    private RectTransform balikImlecRect;
    private Image balikImlecImage;
    private Image ilerlemeDolguImage;
    private Text ilerlemeYuzdeText;

    // Soru Paneli UI Elemanlari
    private GameObject soruPanel;
    private Image zorlukBandImage;
    private Image soruBalikIkonImage;
    private Sprite[] soruBalikSpritelari = new Sprite[5];
    private bool cozySoruTemasiVar = false;
    private Text zorlukText;
    private Text odulText;
    private Text soruText;
    private Text sonucText;
    private Button[] sikButonlari = new Button[4];
    private Text[] sikMetinleri = new Text[4];
    private Image[] sikResimleri = new Image[4];

    private readonly Color[] zorlukRenkleri = new Color[]
    {
        new Color(0.90f, 0.48f, 0.18f, 1f), // Seviye 1 - Turuncu Balik
        new Color(0.85f, 0.22f, 0.26f, 1f), // Seviye 2 - Kirmizi Balik
        new Color(0.88f, 0.68f, 0.10f, 1f), // Seviye 3 - Altin Balik
        new Color(0.24f, 0.56f, 0.88f, 1f), // Seviye 4 - Mavi Balik
        new Color(0.18f, 0.68f, 0.34f, 1f)  // Seviye 5 - Zumrut Balik
    };

    private readonly string[] balikAdlari = new string[]
    {
        "Turuncu Balık",
        "Kırmızı Balık",
        "Altın Balık",
        "Mavi Balık",
        "Zümrüt Balık"
    };

    void Start()
    {
        Animator anim = GetComponent<Animator>();
        if (anim != null)
            anim.enabled = false;

        JsonSorulariYukle();
        ArayuzuOlustur();
        BalikGorselleriniAyarla();
        PuanGuncelle();
        envanter = FindFirstObjectByType<EnvanterVePara>();

        OltaPozisyonAyarla(hazirOltaAcisi, hazirIpUzunlugu);
        if (sekilYoneticisi != null)
            sekilYoneticisi.HepsiniGizle();

        StartCoroutine(BalikTutmaDongusu());
    }

    void Update()
    {
        // Oyuncu olta hazirken Space tusuna basarak da olta atabilir
        if (oltaAtilabilir && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            OltaAtTetikle();
        }
    }

    void LateUpdate()
    {
        // Ip her zaman olta ucundan yere tam dik insin, saptan hic ayrilmasin
        if (ipUcu != null)
            ipUcu.rotation = Quaternion.identity;

        if (ip != null)
        {
            float uzunluk = ip.localScale.y;
            ip.localPosition = new Vector3(0f, -uzunluk * 0.5f, 0f);

            if (balik != null)
                balik.localPosition = new Vector3(0f, -uzunluk, 0f);
        }
    }

    void OltaAtTetikle()
    {
        if (!oltaAtilabilir)
            return;

        oltaAtilabilir = false;
        oltaAtIstegi = true;
    }

    bool CekmeTusuBasiliMi()
    {
        bool space = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;
        bool mouse = Mouse.current != null && Mouse.current.leftButton.isPressed;
        return space || mouse;
    }

    void JsonSorulariYukle()
    {
        for (int i = 0; i < 5; i++)
        {
            string dosyaYolu = "Sorular/seviye" + (i + 1);
            TextAsset jsonDosya = Resources.Load<TextAsset>(dosyaYolu);

            if (jsonDosya != null)
                seviyeler[i] = JsonUtility.FromJson<ZorlukSeviyesiVerisi>(jsonDosya.text);
            else
                Debug.LogError("JSON soru dosyasi bulunamadi: Resources/" + dosyaYolu);
        }
    }

    void OltaPozisyonAyarla(float aciZ, float ipUzunlugu)
    {
        transform.localEulerAngles = new Vector3(0f, 0f, aciZ);

        if (ipUcu != null)
            ipUcu.rotation = Quaternion.identity;

        if (ip != null)
        {
            ip.localScale = new Vector3(0.03f, ipUzunlugu, 1f);
            ip.localPosition = new Vector3(0f, -ipUzunlugu * 0.5f, 0f);
        }

        if (balik != null)
            balik.localPosition = new Vector3(0f, -ipUzunlugu, 0f);
    }

    IEnumerator BalikTutmaDongusu()
    {
        while (true)
        {
            // 1. Kullanicinin olta atmasini bekle
            OltaPozisyonAyarla(hazirOltaAcisi, hazirIpUzunlugu);
            if (sekilYoneticisi != null)
                sekilYoneticisi.HepsiniGizle();

            durumKutusu.SetActive(false);
            oltaAtButonObj.SetActive(true);
            oltaAtIstegi = false;
            oltaAtilabilir = true;

            while (!oltaAtIstegi)
                yield return null;

            oltaAtButonObj.SetActive(false);

            // 2. Oltayi suya indir
            DurumGoster("Olta suya atıldı, balık bekleniyor...");
            yield return StartCoroutine(OltaHareketEt(hazirOltaAcisi, 0f, hazirIpUzunlugu, suAltiIpUzunlugu, hareketSuresi));

            // 3. Balik vurana kadar kisa rastgele sure bekle
            float bekleme = UnityEngine.Random.Range(1.2f, 2.3f);
            yield return new WaitForSeconds(bekleme);

            // 4. Balik vurdu: 5 zorluk seviyesinden rastgele bir balik sec ve oltayi hafif titret
            int seviyeIndeks = 0;
            if (sekilYoneticisi != null)
                seviyeIndeks = sekilYoneticisi.SekilSec();
            if (sekilYoneticisi != null)
                sekilYoneticisi.HepsiniGizle();

            DurumGoster("BALIK VURDU! Yeşil alanı balığın üstünde tut!");
            yield return StartCoroutine(OltaTitret(0.35f));

            // 5. Ranch Simulator tarzi balik yakalama mini-game panelini calistir
            bool yakalandi = false;
            yield return StartCoroutine(BalikYakalamaMiniGame(seviyeIndeks, sonuc => yakalandi = sonuc));

            if (!yakalandi)
            {
                DurumGoster("Balık kaçtı! Tekrar olta at.");
                yield return StartCoroutine(OltaHareketEt(0f, hazirOltaAcisi, suAltiIpUzunlugu, hazirIpUzunlugu, hareketSuresi));
                yield return new WaitForSeconds(1.1f);
                continue;
            }

            // 6. Mini-game kazanildi: secilen baligi goster ve sudan yukari cek (soru dogru bilinirse envantere eklenecek)
            DurumGoster("Balık çekildi! Kazanmak için soruyu cevapla.");
            BaligiAktifEt(seviyeIndeks);
            yield return StartCoroutine(OltaHareketEt(0f, oltaCekmeAcisi, suAltiIpUzunlugu, suUstuIpUzunlugu, hareketSuresi));

            // 7. Genel kultur soru panelini ac
            durumKutusu.SetActive(false);
            SoruGoster(seviyeIndeks);
            cevapVerildi = false;

            while (!cevapVerildi)
                yield return null;

            yield return new WaitForSeconds(1.6f);

            // 8. Paneli kapat ve oltayi hazir konuma getir
            soruPanel.SetActive(false);
            if (sekilYoneticisi != null)
                sekilYoneticisi.HepsiniGizle();

            yield return StartCoroutine(OltaHareketEt(oltaCekmeAcisi, hazirOltaAcisi, suUstuIpUzunlugu, hazirIpUzunlugu, hareketSuresi));
        }
    }

    void BalikGorselleriniAyarla()
    {
        if (sekilYoneticisi == null || sekilYoneticisi.sekiller == null)
            return;

        for (int i = 0; i < sekilYoneticisi.sekiller.Length && i < soruBalikSpritelari.Length; i++)
        {
            if (sekilYoneticisi.sekiller[i] == null || soruBalikSpritelari[i] == null)
                continue;

            SpriteRenderer sr = sekilYoneticisi.sekiller[i].GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sprite = soruBalikSpritelari[i];
                sr.color = Color.white;
            }

            sekilYoneticisi.sekiller[i].transform.localRotation = Quaternion.identity;
            sekilYoneticisi.sekiller[i].transform.localScale = new Vector3(2.2f, 2.2f, 1f);
        }
    }

    void BaligiAktifEt(int seviyeIndeks)
    {
        if (sekilYoneticisi == null || sekilYoneticisi.sekiller == null)
            return;

        for (int i = 0; i < sekilYoneticisi.sekiller.Length; i++)
        {
            if (sekilYoneticisi.sekiller[i] != null)
                sekilYoneticisi.sekiller[i].SetActive(i == seviyeIndeks);
        }
    }

    IEnumerator OltaTitret(float sure)
    {
        float gecen = 0f;
        while (gecen < sure)
        {
            gecen += Time.deltaTime;
            float aci = Mathf.Sin(gecen * 45f) * 3.5f;
            OltaPozisyonAyarla(aci, suAltiIpUzunlugu);
            yield return null;
        }
        OltaPozisyonAyarla(0f, suAltiIpUzunlugu);
    }

    IEnumerator BalikYakalamaMiniGame(int seviyeIndeks, Action<bool> sonucCallback)
    {
        int guvenli = Mathf.Clamp(seviyeIndeks, 0, 4);
        ZorlukSeviyesiVerisi seviyeVerisi = seviyeler[guvenli];

        miniGameBandImage.color = zorlukRenkleri[guvenli];
        string seviyeAdi = seviyeVerisi != null ? seviyeVerisi.zorlukAdi : ("Seviye " + (guvenli + 1));
        miniGameBaslikText.text = "Balık Yakalama  |  " + seviyeAdi;
        balikImlecImage.color = zorlukRenkleri[guvenli];

        // Cocuklar icin kolay ve sakin zorluk ayarlari (genis yesil alan, yavas balik)
        float[] yesilGenislikler = { 0.48f, 0.44f, 0.40f, 0.36f, 0.32f };
        float[] balikHizlari = { 0.14f, 0.18f, 0.22f, 0.27f, 0.32f };

        float yesilGenislik = yesilGenislikler[guvenli];
        float balikHizi = balikHizlari[guvenli];

        float yesilMerkez = 0.5f;
        float yesilHiz = 0f;
        float balikPoz = 0.5f;
        float balikHedef = UnityEngine.Random.Range(0.25f, 0.75f);
        float hedefZamanlayici = 1.8f;
        float ilerleme = 0.40f;

        miniGamePanel.SetActive(true);

        // Oyuncunun rahatca baslamasi icin ilk koruma suresi
        float korumaSuresi = 0.8f;

        while (ilerleme > 0f && ilerleme < 1f)
        {
            float dt = Time.deltaTime;
            if (korumaSuresi > 0f)
                korumaSuresi -= dt;

            // Basit ve kaymayan yumusak kontrol: Basili tutunca saga, birakinca sola
            float hedefYesilHiz = CekmeTusuBasiliMi() ? 0.52f : -0.42f;
            yesilHiz = Mathf.MoveTowards(yesilHiz, hedefYesilHiz, 3.2f * dt);
            yesilMerkez += yesilHiz * dt;

            float yari = yesilGenislik * 0.5f;
            if (yesilMerkez < yari)
            {
                yesilMerkez = yari;
                yesilHiz = 0f;
            }
            else if (yesilMerkez > 1f - yari)
            {
                yesilMerkez = 1f - yari;
                yesilHiz = 0f;
            }

            // Balik imleci yatay bar icinde yavas ve sakin yuzer
            hedefZamanlayici -= dt;
            if (hedefZamanlayici <= 0f || Mathf.Abs(balikPoz - balikHedef) < 0.03f)
            {
                balikHedef = UnityEngine.Random.Range(0.15f, 0.85f);
                hedefZamanlayici = UnityEngine.Random.Range(1.8f, 2.8f);
            }
            balikPoz = Mathf.MoveTowards(balikPoz, balikHedef, balikHizi * dt);

            // Balik yesil alanin icinde mi?
            bool icinde = Mathf.Abs(balikPoz - yesilMerkez) <= (yari + 0.04f);
            if (icinde)
            {
                ilerleme += 0.42f * dt;
                yesilAlanImage.color = new Color(0.18f, 0.82f, 0.36f, 0.92f);
            }
            else if (korumaSuresi <= 0f)
            {
                ilerleme -= 0.08f * dt;
                yesilAlanImage.color = new Color(0.88f, 0.32f, 0.22f, 0.85f);
            }

            ilerleme = Mathf.Clamp01(ilerleme);

            // Olta cubugu balikla mucadele ederken hafifce hareket eder
            float mucadeleAci = (yesilMerkez - 0.5f) * 8f + Mathf.Sin(Time.time * 18f) * 1.2f;
            OltaPozisyonAyarla(mucadeleAci, suAltiIpUzunlugu);

            // Mini-game UI pozisyonlarini guncelle
            yesilAlanRect.anchorMin = new Vector2(yesilMerkez - yari, 0.1f);
            yesilAlanRect.anchorMax = new Vector2(yesilMerkez + yari, 0.9f);
            yesilAlanRect.offsetMin = Vector2.zero;
            yesilAlanRect.offsetMax = Vector2.zero;

            balikImlecRect.anchorMin = new Vector2(balikPoz, 0.08f);
            balikImlecRect.anchorMax = new Vector2(balikPoz, 0.92f);
            balikImlecRect.sizeDelta = new Vector2(28f, 0f);
            balikImlecRect.anchoredPosition = Vector2.zero;

            ilerlemeDolguImage.rectTransform.anchorMax = new Vector2(ilerleme, 1f);
            ilerlemeYuzdeText.text = "Yakalama: %" + Mathf.RoundToInt(ilerleme * 100f);

            yield return null;
        }

        miniGamePanel.SetActive(false);
        sonucCallback(ilerleme >= 1f);
    }

    IEnumerator OltaHareketEt(float basAci, float hedefAci, float basIp, float hedefIp, float sure)
    {
        float gecen = 0f;
        while (gecen < sure)
        {
            gecen += Time.deltaTime;
            float t = Mathf.Clamp01(gecen / sure);
            float yumusakT = Mathf.SmoothStep(0f, 1f, t);

            float aci = Mathf.Lerp(basAci, hedefAci, yumusakT);
            float ipBoy = Mathf.Lerp(basIp, hedefIp, yumusakT);
            OltaPozisyonAyarla(aci, ipBoy);

            yield return null;
        }

        OltaPozisyonAyarla(hedefAci, hedefIp);
    }

    void SoruGoster(int seviyeIndeks)
    {
        int guvenliIndeks = Mathf.Clamp(seviyeIndeks, 0, seviyeler.Length - 1);
        aktifSeviyeIndeks = guvenliIndeks;
        aktifSeviye = seviyeler[guvenliIndeks];

        if (aktifSeviye == null || aktifSeviye.sorular == null || aktifSeviye.sorular.Length == 0)
        {
            cevapVerildi = true;
            return;
        }

        int rastgeleSoruIndeks = UnityEngine.Random.Range(0, aktifSeviye.sorular.Length);
        aktifSoru = aktifSeviye.sorular[rastgeleSoruIndeks];

        zorlukBandImage.color = cozySoruTemasiVar ? Color.white : zorlukRenkleri[guvenliIndeks];
        zorlukText.text = aktifSeviye.zorlukAdi + "  (" + balikAdlari[guvenliIndeks] + ")";
        odulText.text = "Doğru: +" + aktifSeviye.odulPuan + " Puan   |   Yanlış: -" + aktifSeviye.cezaPuan + " Puan";
        soruText.text = aktifSoru.soru;
        sonucText.text = "";

        if (soruBalikIkonImage != null && soruBalikSpritelari[guvenliIndeks] != null)
        {
            soruBalikIkonImage.sprite = soruBalikSpritelari[guvenliIndeks];
            soruBalikIkonImage.enabled = true;
        }

        Color normalButonRengi = cozySoruTemasiVar ? Color.white : new Color(0.18f, 0.24f, 0.34f, 1f);
        string[] harfler = { "A) ", "B) ", "C) ", "D) " };
        for (int i = 0; i < 4; i++)
        {
            sikMetinleri[i].text = harfler[i] + aktifSoru.siklar[i];
            sikResimleri[i].color = normalButonRengi;
            sikButonlari[i].interactable = true;
        }

        soruPanel.SetActive(true);
    }

    void SikSecildi(int secilenSik)
    {
        if (cevapVerildi || aktifSoru == null || aktifSeviye == null)
            return;

        cevapVerildi = true;

        for (int i = 0; i < 4; i++)
            sikButonlari[i].interactable = false;

        Color dogruButonRengi = cozySoruTemasiVar ? new Color(0.55f, 0.95f, 0.62f, 1f) : new Color(0.16f, 0.62f, 0.30f, 1f);
        Color yanlisButonRengi = cozySoruTemasiVar ? new Color(1f, 0.56f, 0.56f, 1f) : new Color(0.78f, 0.20f, 0.22f, 1f);
        Color dogruYaziRengi = cozySoruTemasiVar ? new Color(0.10f, 0.45f, 0.16f, 1f) : new Color(0.35f, 0.95f, 0.45f, 1f);
        Color yanlisYaziRengi = cozySoruTemasiVar ? new Color(0.72f, 0.14f, 0.14f, 1f) : new Color(1f, 0.45f, 0.45f, 1f);

        if (secilenSik == aktifSoru.dogruIndeks)
        {
            puan += aktifSeviye.odulPuan;
            if (envanter != null)
                envanter.BalikEkle(aktifSeviyeIndeks, 1);

            sikResimleri[secilenSik].color = dogruButonRengi;
            sonucText.color = dogruYaziRengi;
            sonucText.text = "Doğru Cevap! +" + aktifSeviye.odulPuan + " Puan ve balık kazandın!";
        }
        else
        {
            if (sekilYoneticisi != null)
                sekilYoneticisi.HepsiniGizle();

            sikResimleri[secilenSik].color = yanlisButonRengi;
            sikResimleri[aktifSoru.dogruIndeks].color = dogruButonRengi;
            sonucText.color = yanlisYaziRengi;

            if (puan <= 0)
            {
                puan = 0;
                sonucText.text = "Yanlış Cevap! Balık kaçtı! (Puan 0 olduğu için düşmedi)";
            }
            else
            {
                int eskiPuan = puan;
                puan = Mathf.Max(0, puan - aktifSeviye.cezaPuan);
                int kayip = eskiPuan - puan;
                sonucText.text = "Yanlış Cevap! -" + kayip + " Puan kaybettin, balık kaçtı!";
            }
        }

        PuanGuncelle();
    }

    void PuanGuncelle()
    {
        if (puanText != null)
            puanText.text = "Puan: " + puan;
    }

    void DurumGoster(string mesaj)
    {
        if (durumKutusu != null && durumText != null)
        {
            durumText.text = mesaj;
            durumKutusu.SetActive(true);
        }
    }

    void ArayuzuOlustur()
    {
        // Yuksek cozunurluklu net yazi icin Windows sistem fontu (Segoe UI / Arial)
        uiFont = Font.CreateDynamicFontFromOSFont(new string[] { "Segoe UI", "Arial" }, 48);
        if (uiFont == null)
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // Yeni Input System ile tiklama icin EventSystem
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<InputSystemUIInputModule>();
        }

        // Ana Canvas (Her cozunurlukte ve ekran oraninda net ve sigan yapi)
        GameObject canvasObj = new GameObject("OyunCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = true;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        scaler.dynamicPixelsPerUnit = 2f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // --- 1. SAG UST PUAN KUTUSU ---
        GameObject puanKutu = PanelOlustur("PuanKutusu", canvasObj.transform, new Color(0.08f, 0.12f, 0.20f, 0.92f));
        AnchorAyarla(puanKutu.GetComponent<RectTransform>(), 0.83f, 0.90f, 0.98f, 0.97f);

        puanText = YaziOlustur("PuanText", puanKutu.transform, "Puan: 0", 36, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter, 20, 38);
        TamKapla(puanText.rectTransform, 12f, 6f);

        // --- 2. OLTA AT BUTONU (ALT ORTA) ---
        oltaAtButonObj = PanelOlustur("OltaAtButonu", canvasObj.transform, new Color(0.14f, 0.56f, 0.30f, 0.96f));
        AnchorAyarla(oltaAtButonObj.GetComponent<RectTransform>(), 0.36f, 0.05f, 0.64f, 0.14f);

        Button oltaBtn = oltaAtButonObj.AddComponent<Button>();
        oltaBtn.onClick.AddListener(OltaAtTetikle);

        Text oltaBtnYazi = YaziOlustur("OltaAtText", oltaAtButonObj.transform, "OLTA AT  (Space / Tıkla)", 32, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter, 18, 34);
        TamKapla(oltaBtnYazi.rectTransform, 14f, 8f);

        // --- 3. DURUM BILGI KUTUSU (UST ORTA) ---
        durumKutusu = PanelOlustur("DurumKutusu", canvasObj.transform, new Color(0.08f, 0.12f, 0.20f, 0.88f));
        AnchorAyarla(durumKutusu.GetComponent<RectTransform>(), 0.24f, 0.90f, 0.76f, 0.97f);

        durumText = YaziOlustur("DurumText", durumKutusu.transform, "", 28, FontStyle.Bold, new Color(1f, 0.92f, 0.45f, 1f), TextAnchor.MiddleCenter, 16, 30);
        TamKapla(durumText.rectTransform, 16f, 6f);
        durumKutusu.SetActive(false);

        // --- 4. RANCH SIMULATOR TARZI BALIK YAKALAMA MINI-GAME PANELI ---
        miniGamePanel = PanelOlustur("MiniGamePanel", canvasObj.transform, new Color(0.08f, 0.12f, 0.20f, 0.95f));
        AnchorAyarla(miniGamePanel.GetComponent<RectTransform>(), 0.20f, 0.14f, 0.80f, 0.48f);

        // Mini-game ust baslik bandi
        GameObject mgBand = PanelOlustur("MiniGameBandi", miniGamePanel.transform, zorlukRenkleri[0]);
        miniGameBandImage = mgBand.GetComponent<Image>();
        AnchorAyarla(mgBand.GetComponent<RectTransform>(), 0f, 0.78f, 1f, 1f);

        miniGameBaslikText = YaziOlustur("MiniGameBaslik", mgBand.transform, "Balık Yakalama", 28, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter, 16, 30);
        TamKapla(miniGameBaslikText.rectTransform, 14f, 4f);

        // Kontrol ipucu
        Text ipucuText = YaziOlustur("IpucuText", miniGamePanel.transform, "Space veya Sol Tık BASILI TUT: Sağa Çek   |   Bırak: Sola Kay", 22, FontStyle.Bold, new Color(0.88f, 0.94f, 1f, 1f), TextAnchor.MiddleCenter, 14, 24);
        AnchorAyarla(ipucuText.rectTransform, 0.04f, 0.62f, 0.96f, 0.75f);

        // Yatay yakalama bari (Track)
        GameObject trackObj = PanelOlustur("YakalamaBari", miniGamePanel.transform, new Color(0.16f, 0.22f, 0.32f, 1f));
        AnchorAyarla(trackObj.GetComponent<RectTransform>(), 0.06f, 0.34f, 0.94f, 0.58f);

        // Yesil yakalama alani
        GameObject yesilObj = PanelOlustur("YesilAlan", trackObj.transform, new Color(0.18f, 0.82f, 0.36f, 0.92f));
        yesilAlanRect = yesilObj.GetComponent<RectTransform>();
        yesilAlanImage = yesilObj.GetComponent<Image>();
        AnchorAyarla(yesilAlanRect, 0.35f, 0.1f, 0.65f, 0.9f);

        // Hareketli balik imleci
        GameObject imlecObj = PanelOlustur("BalikImleci", trackObj.transform, Color.white);
        balikImlecRect = imlecObj.GetComponent<RectTransform>();
        balikImlecImage = imlecObj.GetComponent<Image>();
        balikImlecRect.anchorMin = new Vector2(0.5f, 0.08f);
        balikImlecRect.anchorMax = new Vector2(0.5f, 0.92f);
        balikImlecRect.sizeDelta = new Vector2(28f, 0f);
        balikImlecRect.anchoredPosition = Vector2.zero;

        // Balik imlecinin kenari net gorunsun diye beyaz cerceve
        Outline imlecOutline = imlecObj.AddComponent<Outline>();
        imlecOutline.effectColor = Color.white;
        imlecOutline.effectDistance = new Vector2(3f, 3f);

        // Alt yakalama ilerleme bari (0% -> 100%)
        GameObject progArka = PanelOlustur("IlerlemeArka", miniGamePanel.transform, new Color(0.14f, 0.18f, 0.26f, 1f));
        AnchorAyarla(progArka.GetComponent<RectTransform>(), 0.06f, 0.10f, 0.94f, 0.26f);

        GameObject progDolgu = PanelOlustur("IlerlemeDolgu", progArka.transform, new Color(0.18f, 0.72f, 0.95f, 1f));
        ilerlemeDolguImage = progDolgu.GetComponent<Image>();
        AnchorAyarla(ilerlemeDolguImage.rectTransform, 0f, 0f, 0.35f, 1f);

        ilerlemeYuzdeText = YaziOlustur("IlerlemeYuzde", progArka.transform, "Yakalama: %35", 24, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter, 15, 26);
        TamKapla(ilerlemeYuzdeText.rectTransform, 8f, 2f);

        miniGamePanel.SetActive(false);

        // --- 5. SORU PANELI (ASSET2 COZY UI + ASSET1 BALIK IKONU) ---
        Sprite soruPanelSprite = Resources.Load<Sprite>("SoruUI/panel_frame");
        Sprite baslikBantSprite = Resources.Load<Sprite>("SoruUI/title_plate");
        Sprite soruKutuSprite = Resources.Load<Sprite>("SoruUI/panel_inset");
        Sprite sikButonSprite = Resources.Load<Sprite>("SoruUI/sik_buton");
        Sprite slotSprite = Resources.Load<Sprite>("SoruUI/slot_normal");
        for (int i = 0; i < 5; i++)
            soruBalikSpritelari[i] = Resources.Load<Sprite>("SoruUI/balik_" + i);

        cozySoruTemasiVar = soruPanelSprite != null;
        Color koyuYaziRengi = cozySoruTemasiVar ? new Color(0.20f, 0.12f, 0.07f, 1f) : Color.white;
        Color odulYaziRengi = cozySoruTemasiVar ? new Color(0.46f, 0.24f, 0.06f, 1f) : new Color(1f, 0.88f, 0.40f, 1f);

        soruPanel = PanelOlustur("SoruPanel", canvasObj.transform, cozySoruTemasiVar ? Color.white : new Color(0.08f, 0.12f, 0.20f, 0.96f), soruPanelSprite, 0.35f);
        AnchorAyarla(soruPanel.GetComponent<RectTransform>(), 0.44f, 0.07f, 0.97f, 0.87f);

        // Zorluk seviyesi ust bandi (title_plate.png)
        GameObject bandObj = PanelOlustur("ZorlukBandi", soruPanel.transform, cozySoruTemasiVar ? Color.white : zorlukRenkleri[0], baslikBantSprite, 0.45f);
        zorlukBandImage = bandObj.GetComponent<Image>();
        AnchorAyarla(bandObj.GetComponent<RectTransform>(), 0.05f, 0.87f, 0.95f, 1.01f);

        zorlukText = YaziOlustur("ZorlukText", bandObj.transform, "Seviye 1", 28, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter, 16, 30);
        TamKapla(zorlukText.rectTransform, 44f, 10f);

        // Yakalanan balik ikonu slotu + Odul / Ceza bilgisi
        GameObject balikSlotObj = PanelOlustur("BalikSlot", soruPanel.transform, slotSprite != null ? Color.white : new Color(0.20f, 0.14f, 0.09f, 0.25f), slotSprite, 0.4f);
        AnchorAyarla(balikSlotObj.GetComponent<RectTransform>(), 0.07f, 0.77f, 0.16f, 0.86f);

        GameObject balikIkonObj = new GameObject("BalikIkon");
        balikIkonObj.transform.SetParent(balikSlotObj.transform, false);
        soruBalikIkonImage = balikIkonObj.AddComponent<Image>();
        soruBalikIkonImage.preserveAspect = true;
        soruBalikIkonImage.enabled = false;
        TamKapla(soruBalikIkonImage.rectTransform, 8f, 8f);

        odulText = YaziOlustur("OdulText", soruPanel.transform, "Doğru: +10 Puan | Yanlış: -5 Puan", 24, FontStyle.Bold, odulYaziRengi, TextAnchor.MiddleLeft, 15, 25);
        AnchorAyarla(odulText.rectTransform, 0.18f, 0.77f, 0.93f, 0.86f);

        // Soru Metni Kutusu (panel_inset.png)
        GameObject soruKutuObj = PanelOlustur("SoruKutusu", soruPanel.transform, soruKutuSprite != null ? Color.white : new Color(0f, 0f, 0f, 0.15f), soruKutuSprite, 0.4f);
        AnchorAyarla(soruKutuObj.GetComponent<RectTransform>(), 0.07f, 0.56f, 0.93f, 0.75f);

        soruText = YaziOlustur("SoruText", soruKutuObj.transform, "Soru metni burada görünecek.", 30, FontStyle.Bold, koyuYaziRengi, TextAnchor.MiddleCenter, 18, 32);
        TamKapla(soruText.rectTransform, 22f, 12f);

        // 4 Sik Butonu (button_secondary_medium_normal.png)
        float ustY = 0.53f;
        float yukseklik = 0.095f;
        float bosluk = 0.018f;

        for (int i = 0; i < 4; i++)
        {
            int indeks = i;
            float maxY = ustY - i * (yukseklik + bosluk);
            float minY = maxY - yukseklik;

            GameObject btnObj = PanelOlustur("Sik_" + i, soruPanel.transform, sikButonSprite != null ? Color.white : new Color(0.18f, 0.24f, 0.34f, 1f), sikButonSprite, 0.35f);
            AnchorAyarla(btnObj.GetComponent<RectTransform>(), 0.07f, minY, 0.93f, maxY);

            Button btn = btnObj.AddComponent<Button>();
            btn.onClick.AddListener(() => SikSecildi(indeks));

            Text btnYazi = YaziOlustur("Yazi", btnObj.transform, "Şık " + (i + 1), 26, FontStyle.Bold, koyuYaziRengi, TextAnchor.MiddleLeft, 15, 28);
            TamKapla(btnYazi.rectTransform, 26f, 8f);

            sikButonlari[i] = btn;
            sikMetinleri[i] = btnYazi;
            sikResimleri[i] = btnObj.GetComponent<Image>();
        }

        // Alt Sonuc Mesaji
        sonucText = YaziOlustur("SonucText", soruPanel.transform, "", 25, FontStyle.Bold, koyuYaziRengi, TextAnchor.MiddleCenter, 15, 26);
        AnchorAyarla(sonucText.rectTransform, 0.07f, 0.03f, 0.93f, 0.09f);

        soruPanel.SetActive(false);
    }

    GameObject PanelOlustur(string ad, Transform ebeveyn, Color renk, Sprite sprite = null, float ppuCarpan = 1f)
    {
        GameObject obj = new GameObject(ad);
        obj.transform.SetParent(ebeveyn, false);
        Image img = obj.AddComponent<Image>();
        img.sprite = sprite;
        img.color = renk;
        if (sprite != null && sprite.border != Vector4.zero)
        {
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = ppuCarpan;
        }
        return obj;
    }

    Text YaziOlustur(string ad, Transform ebeveyn, string metin, int boyut, FontStyle stil, Color renk, TextAnchor hizalama, int minBoyut, int maxBoyut)
    {
        GameObject obj = new GameObject(ad);
        obj.transform.SetParent(ebeveyn, false);
        Text t = obj.AddComponent<Text>();
        t.font = uiFont;
        t.text = metin;
        t.fontSize = boyut;
        t.fontStyle = stil;
        t.color = renk;
        t.alignment = hizalama;
        t.resizeTextForBestFit = true;
        t.resizeTextMinSize = minBoyut;
        t.resizeTextMaxSize = maxBoyut;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Truncate;
        return t;
    }

    void AnchorAyarla(RectTransform rect, float minX, float minY, float maxX, float maxY)
    {
        rect.anchorMin = new Vector2(minX, minY);
        rect.anchorMax = new Vector2(maxX, maxY);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    void TamKapla(RectTransform rect, float yatayBosluk, float dikeyBosluk)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(yatayBosluk, dikeyBosluk);
        rect.offsetMax = new Vector2(-yatayBosluk, -dikeyBosluk);
    }
}
