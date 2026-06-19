using UnityEngine;

public class KillZoneScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // ”ничтожаем всЄ, что попадает в зону
        Destroy(other.gameObject);
        Debug.Log($"{other.name} упал и умер!");
    }
}
