using UnityEngine;

public class rastgeleSekil : MonoBehaviour
{
    // 0: kare (Seviye 1), 1: ucgen (Seviye 2), 2: daire (Seviye 3), 3: oval (Seviye 4), 4: eskenar (Seviye 5)
    public GameObject[] sekiller;
    public int secilenIndeks = 0;

    public int SekilSec()
    {
        if (sekiller == null || sekiller.Length == 0)
            return 0;

        secilenIndeks = Random.Range(0, sekiller.Length);

        for (int i = 0; i < sekiller.Length; i++)
        {
            if (sekiller[i] != null)
                sekiller[i].SetActive(i == secilenIndeks);
        }

        return secilenIndeks;
    }

    public void HepsiniGizle()
    {
        if (sekiller == null)
            return;

        for (int i = 0; i < sekiller.Length; i++)
        {
            if (sekiller[i] != null)
                sekiller[i].SetActive(false);
        }
    }
}
