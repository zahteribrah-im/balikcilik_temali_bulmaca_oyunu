using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public class DukkanUI : MonoBehaviour
{
    [Header("Bağlantılar (Boş bırakılırsa otomatik oluşturulur)")]
    public GameObject dukkanPaneli;
    public EnvanterVePara envanter;
    public Text altinText;

    private Text hudAltinText;
    private Text[] balikSatirTextleri = new Text[5];
    private Button[] balikSatButonlari = new Button[5];
    private Font varsayilanFont;

    private readonly string[] balikAdlari = new string[]
    {
        "Balık 1 (Kare)",
        "Balık 2 (Üçgen)",
        "Balık 3 (Daire)",
        "Balık 4 (Oval)",
        "Balık 5 (Eşkenar)"
    };

    void Awake()
    {
        if (envanter == null)
        {
            envanter = GetComponent<EnvanterVePara>();
            if (envanter == null)
                envanter = FindFirstObjectByType<EnvanterVePara>();
        }

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<InputSystemUIInputModule>();
        }

        if (dukkanPaneli == null)
        {
            OtomatikUIOlustur();
        }

        dukkanPaneli.SetActive(false);
        ArayuzuGuncelle();
    }

    public void Ac()
    {
        if (dukkanPaneli == null) return;
        dukkanPaneli.SetActive(true);
        ArayuzuGuncelle();
    }

    public void Kapat()
    {
        if (dukkanPaneli == null) return;
        dukkanPaneli.SetActive(false);
    }

    public void TekBalikSat(int balikIndeksi)
    {
        if (envanter == null) return;
        if (envanter.BalikSat(balikIndeksi, 1))
        {
            ArayuzuGuncelle();
        }
    }

    public void ArayuzuGuncelle()
    {
        if (envanter == null) return;

        if (altinText != null)
            altinText.text = "Altın: " + envanter.altin;

        if (hudAltinText != null)
            hudAltinText.text = "Altın: " + envanter.altin;

        for (int i = 0; i < 5; i++)
        {
            int adet = (envanter.balikSayilari != null && i < envanter.balikSayilari.Length) ? envanter.balikSayilari[i] : 0;
            int fiyat = (envanter.balikFiyatlari != null && i < envanter.balikFiyatlari.Length) ? envanter.balikFiyatlari[i] : 0;

            if (balikSatirTextleri[i] != null)
                balikSatirTextleri[i].text = $"{balikAdlari[i]}: {adet}  ({fiyat} Altın)";

            if (balikSatButonlari[i] != null)
                balikSatButonlari[i].interactable = adet > 0;
        }
    }

    private void OtomatikUIOlustur()
    {
        varsayilanFont = Font.CreateDynamicFontFromOSFont(new string[] { "Segoe UI", "Arial" }, 40);
        if (varsayilanFont == null)
            varsayilanFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Sprite panelSprite = Resources.Load<Sprite>("DukkanUI/panel_arka");
        Sprite baslikSprite = Resources.Load<Sprite>("DukkanUI/baslik_bant");
        Sprite butonSprite = Resources.Load<Sprite>("DukkanUI/sat_buton");
        Sprite slotSprite = Resources.Load<Sprite>("DukkanUI/slot");
        Sprite altinIkon = Resources.Load<Sprite>("DukkanUI/altin_ikon");
        Sprite kapatIkon = Resources.Load<Sprite>("DukkanUI/kapat_ikon");

        GameObject canvasObj = new GameObject("DukkanCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = true;
        canvas.sortingOrder = 110;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // Sağ üstte (Puan kutusunun hemen solunda) ikonlu Altın sayacı
        GameObject hudAltinKutu = new GameObject("HudAltinKutusu");
        hudAltinKutu.transform.SetParent(canvasObj.transform, false);
        RectTransform hudRt = hudAltinKutu.AddComponent<RectTransform>();
        hudRt.anchorMin = new Vector2(0.67f, 0.90f);
        hudRt.anchorMax = new Vector2(0.82f, 0.97f);
        hudRt.offsetMin = Vector2.zero;
        hudRt.offsetMax = Vector2.zero;
        Image hudImg = hudAltinKutu.AddComponent<Image>();
        hudImg.color = new Color(0.08f, 0.12f, 0.20f, 0.92f);

        if (altinIkon != null)
        {
            IkonOlustur("HudAltinIkon", hudAltinKutu.transform, altinIkon, new Vector2(-88, 0), new Vector2(40, 40));
        }

        hudAltinText = TextOlustur("HudAltinText", hudAltinKutu.transform, "Altın: 0", 28, TextAnchor.MiddleCenter,
            new Vector2(18, 0), new Vector2(200, 50), new Color(1f, 0.85f, 0.35f), FontStyle.Bold);

        // Ana Dükkan Paneli
        dukkanPaneli = PanelOlustur("DukkanPaneli", canvasObj.transform, new Vector2(760, 620),
            panelSprite != null ? Color.white : new Color(0.12f, 0.17f, 0.24f, 0.96f), panelSprite);

        // Başlık Bandı
        GameObject baslikBant = PanelOlustur("BaslikBandi", dukkanPaneli.transform, new Vector2(440, 76),
            baslikSprite != null ? Color.white : new Color(0.22f, 0.45f, 0.30f, 1f), baslikSprite);
        baslikBant.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 265);

        TextOlustur("BaslikText", baslikBant.transform, "BALIKÇI DÜKKANI", 30, TextAnchor.MiddleCenter,
            Vector2.zero, new Vector2(400, 60), Color.white, FontStyle.Bold);

        // Dükkan içi Altın göstergesi
        if (altinIkon != null)
        {
            IkonOlustur("DukkanAltinIkon", dukkanPaneli.transform, altinIkon, new Vector2(-75, 195), new Vector2(42, 42));
        }

        Color yaziRengi = panelSprite != null ? new Color(0.22f, 0.14f, 0.09f) : Color.white;

        altinText = TextOlustur("AltinText", dukkanPaneli.transform, "Altın: 0", 28, TextAnchor.MiddleLeft,
            new Vector2(35, 195), new Vector2(200, 45), yaziRengi, FontStyle.Bold);

        // 5 Balık Satırı (İkon Slot + İsim/Adet/Değer + Sat Butonu)
        for (int i = 0; i < 5; i++)
        {
            int indeks = i;
            float yPos = 110f - i * 78f;

            // Balık İkon Slotu
            GameObject slotObj = PanelOlustur($"Slot_{i}", dukkanPaneli.transform, new Vector2(62, 62),
                slotSprite != null ? Color.white : new Color(0.20f, 0.25f, 0.35f), slotSprite);
            slotObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(-285, yPos);

            Sprite balikIkon = Resources.Load<Sprite>($"DukkanUI/balik_{i}");
            if (balikIkon != null)
            {
                IkonOlustur($"BalikIkon_{i}", slotObj.transform, balikIkon, Vector2.zero, new Vector2(44, 44));
            }

            balikSatirTextleri[i] = TextOlustur($"BalikText_{i}", dukkanPaneli.transform, $"{balikAdlari[i]}: 0", 23, TextAnchor.MiddleLeft,
                new Vector2(-45, yPos), new Vector2(390, 52), yaziRengi, FontStyle.Bold);

            Button satBtn = ButonOlustur($"SatButonu_{i}", dukkanPaneli.transform, "Sat", new Vector2(240, yPos), new Vector2(130, 52),
                butonSprite != null ? Color.white : new Color(0.18f, 0.62f, 0.35f), 22, butonSprite);
            satBtn.onClick.AddListener(() => TekBalikSat(indeks));
            balikSatButonlari[i] = satBtn;
        }

        // Kapat Butonu (close.png ikonu ile)
        Button kapatBtn = ButonOlustur("KapatButonu", dukkanPaneli.transform, kapatIkon != null ? "" : "X",
            new Vector2(335, 270), new Vector2(52, 52),
            kapatIkon != null ? Color.white : new Color(0.75f, 0.22f, 0.22f), 24, kapatIkon);
        kapatBtn.onClick.AddListener(Kapat);
    }

    private GameObject PanelOlustur(string ad, Transform ebeveyn, Vector2 boyut, Color renk, Sprite sprite = null)
    {
        GameObject obj = new GameObject(ad);
        obj.transform.SetParent(ebeveyn, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.sizeDelta = boyut;
        rt.anchoredPosition = Vector2.zero;

        Image img = obj.AddComponent<Image>();
        img.sprite = sprite;
        img.color = renk;
        return obj;
    }

    private void IkonOlustur(string ad, Transform ebeveyn, Sprite sprite, Vector2 konum, Vector2 boyut)
    {
        GameObject obj = new GameObject(ad);
        obj.transform.SetParent(ebeveyn, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.sizeDelta = boyut;
        rt.anchoredPosition = konum;

        Image img = obj.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
    }

    private Text TextOlustur(string ad, Transform ebeveyn, string yazi, int fontBoyutu, TextAnchor hizalama,
        Vector2 konum, Vector2 boyut, Color renk, FontStyle stil)
    {
        GameObject obj = new GameObject(ad);
        obj.transform.SetParent(ebeveyn, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.sizeDelta = boyut;
        rt.anchoredPosition = konum;

        Text txt = obj.AddComponent<Text>();
        txt.text = yazi;
        txt.font = varsayilanFont;
        txt.fontSize = fontBoyutu;
        txt.alignment = hizalama;
        txt.color = renk;
        txt.fontStyle = stil;
        return txt;
    }

    private Button ButonOlustur(string ad, Transform ebeveyn, string yazi, Vector2 konum, Vector2 boyut, Color arkaPlan, int fontBoyutu, Sprite sprite = null)
    {
        GameObject obj = new GameObject(ad);
        obj.transform.SetParent(ebeveyn, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.sizeDelta = boyut;
        rt.anchoredPosition = konum;

        Image img = obj.AddComponent<Image>();
        img.sprite = sprite;
        img.color = arkaPlan;
        img.preserveAspect = (sprite != null && string.IsNullOrEmpty(yazi));

        Button btn = obj.AddComponent<Button>();
        btn.targetGraphic = img;

        if (!string.IsNullOrEmpty(yazi))
            TextOlustur("Text", obj.transform, yazi, fontBoyutu, TextAnchor.MiddleCenter, Vector2.zero, boyut, Color.white, FontStyle.Bold);

        return btn;
    }
}
