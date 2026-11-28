using Unity.Mathematics;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int health;
    public int maxHealth;
    public GameObject popupDamage;

    void Start()
    {
        health = maxHealth;
    }

    public void ReduceHealth(int damage)
    {
        Popup popup = Instantiate(popupDamage, transform.position, Quaternion.identity).GetComponent<Popup>();
        popup.Setup(1, damage.ToString());

        health -= damage;
        if(health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
