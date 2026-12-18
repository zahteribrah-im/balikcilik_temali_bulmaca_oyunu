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
        ArayuzuGuncelle();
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
        varsayilanFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject canvasObj = new GameObject("DukkanCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 110;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasObj.AddComponent<GraphicRaycaster>();

        // Sağ üstte (Puan kutusunun hemen altında) her zaman görünür Altın sayacı
        GameObject hudAltinKutu = new GameObject("HudAltinKutusu");
        hudAltinKutu.transform.SetParent(canvasObj.transform, false);
        RectTransform hudRt = hudAltinKutu.AddComponent<RectTransform>();
        hudRt.anchorMin = new Vector2(0.83f, 0.82f);
        hudRt.anchorMax = new Vector2(0.98f, 0.89f);
        hudRt.offsetMin = Vector2.zero;
        hudRt.offsetMax = Vector2.zero;
        Image hudImg = hudAltinKutu.AddComponent<Image>();
        hudImg.color = new Color(0.08f, 0.12f, 0.20f, 0.92f);

        hudAltinText = TextOlustur("HudAltinText", hudAltinKutu.transform, "Altın: 0", 28, TextAnchor.MiddleCenter,
            Vector2.zero, Vector2.zero, new Color(1f, 0.85f, 0.35f), FontStyle.Bold);
        hudAltinText.rectTransform.anchorMin = Vector2.zero;
        hudAltinText.rectTransform.anchorMax = Vector2.one;
        hudAltinText.rectTransform.offsetMin = new Vector2(10f, 4f);
        hudAltinText.rectTransform.offsetMax = new Vector2(-10f, -4f);

        dukkanPaneli = PanelOlustur("DukkanPaneli", canvasObj.transform, new Vector2(640, 560), new Color(0.12f, 0.17f, 0.24f, 0.96f));

        TextOlustur("BaslikText", dukkanPaneli.transform, "BALIKÇI DÜKKANI", 34, TextAnchor.MiddleCenter,
            new Vector2(0, 225), new Vector2(500, 55), new Color(1f, 0.85f, 0.35f), FontStyle.Bold);

        altinText = TextOlustur("AltinText", dukkanPaneli.transform, "Altın: 0", 26, TextAnchor.MiddleCenter,
            new Vector2(0, 165), new Vector2(500, 45), Color.white, FontStyle.Bold);

        for (int i = 0; i < 5; i++)
        {
            int indeks = i;
            float yPos = 90f - i * 68f;

            balikSatirTextleri[i] = TextOlustur($"BalikText_{i}", dukkanPaneli.transform, $"{balikAdlari[i]}: 0", 22, TextAnchor.MiddleLeft,
                new Vector2(-80, yPos), new Vector2(390, 50), new Color(0.85f, 0.93f, 1f), FontStyle.Normal);

            Button satBtn = ButonOlustur($"SatButonu_{i}", dukkanPaneli.transform, "Sat", new Vector2(195, yPos), new Vector2(120, 46),
                new Color(0.18f, 0.62f, 0.35f), 22);
            satBtn.onClick.AddListener(() => TekBalikSat(indeks));
            balikSatButonlari[i] = satBtn;
        }

        Button kapatBtn = ButonOlustur("KapatButonu", dukkanPaneli.transform, "X", new Vector2(280, 240), new Vector2(50, 50),
            new Color(0.75f, 0.22f, 0.22f), 24);
        kapatBtn.onClick.AddListener(Kapat);
    }

    private GameObject PanelOlustur(string ad, Transform ebeveyn, Vector2 boyut, Color renk)
    {
        GameObject obj = new GameObject(ad);
        obj.transform.SetParent(ebeveyn, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.sizeDelta = boyut;
        rt.anchoredPosition = Vector2.zero;

        Image img = obj.AddComponent<Image>();
        img.color = renk;
        return obj;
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

    private Button ButonOlustur(string ad, Transform ebeveyn, string yazi, Vector2 konum, Vector2 boyut, Color arkaPlan, int fontBoyutu)
    {
        GameObject obj = new GameObject(ad);
        obj.transform.SetParent(ebeveyn, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.sizeDelta = boyut;
        rt.anchoredPosition = konum;

        Image img = obj.AddComponent<Image>();
        img.color = arkaPlan;

        Button btn = obj.AddComponent<Button>();
        btn.targetGraphic = img;

        TextOlustur("Text", obj.transform, yazi, fontBoyutu, TextAnchor.MiddleCenter, Vector2.zero, boyut, Color.white, FontStyle.Bold);
        return btn;
    }
}
