using UnityEngine;

public class ucmak : MonoBehaviour
{
    public float hiz = 2f;
    public float sinir = 10f;

    void Update()
    {
        // Martiyi saga dogru hareket ettir
        transform.Translate(Vector3.right * hiz * Time.deltaTime, Space.World);

        // Ekrandan cikinca soldan tekrar baslat
        if (transform.position.x > sinir)
        {
            Vector3 konum = transform.position;
            konum.x = -sinir;
            transform.position = konum;
        }
    }
}