using UnityEngine;

public class HealingZone : MonoBehaviour
{
    int heal = 2;

    public AudioClip healSound;

    private void OnTriggerStay2D(Collider2D objekat)
    {
        //Debug.Log("Objekat koji je pokrenuo triger: " + objekat);

        PlayerController kontrolerCrkva = objekat.GetComponent<PlayerController>();

        if (kontrolerCrkva != null && kontrolerCrkva.health > 0 && kontrolerCrkva.health < kontrolerCrkva.maxHealth)
        {
            kontrolerCrkva.ChangeHealth(heal, healSound);
            
        }

    }
}
