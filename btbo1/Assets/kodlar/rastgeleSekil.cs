using UnityEngine;

public class rastgeleSekil : MonoBehaviour
{
    public GameObject[] sekiller;

    void Start()
    {
        InvokeRepeating("SekilSec", 0f, 2f);
    }

    public void SekilSec()
    {
        int rastgele = Random.Range(0, sekiller.Length);

        for (int i = 0; i < sekiller.Length; i++)
        {
            if (i == rastgele)
                sekiller[i].SetActive(true);
            else
                sekiller[i].SetActive(false);
        }
    }
}
