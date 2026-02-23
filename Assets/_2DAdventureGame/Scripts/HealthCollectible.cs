using UnityEngine;

public class HealthCollectible : MonoBehaviour
{

    int heal = 1;

    public AudioClip collectedClip;

    private void OnTriggerEnter2D(Collider2D objekat)
    {
        //Debug.Log("Objekat koji je pokrenuo triger: " + objekat);

        PlayerController kontroler = objekat.GetComponent<PlayerController>();

        if(kontroler != null && kontroler.health < kontroler.maxHealth)
        {
            kontroler.ChangeHealth(heal, collectedClip);
            Destroy(gameObject);
        }



    }
}
