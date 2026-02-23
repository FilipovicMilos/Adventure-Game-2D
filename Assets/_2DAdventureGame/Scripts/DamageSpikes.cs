using UnityEngine;

public class DamageSpikes : MonoBehaviour
{
    int damage = -1;

    public AudioClip damageClip;


    private void OnTriggerStay2D(Collider2D objekat)
    {
        //Debug.Log("Objekat koji je pokrenuo triger: " + objekat);

        PlayerController kontrolerBodlje = objekat.GetComponent<PlayerController>();

        if(kontrolerBodlje != null && kontrolerBodlje.health > 0)
        {
            kontrolerBodlje.ChangeHealth(damage, damageClip);
            
            
        }

        

    }
}
