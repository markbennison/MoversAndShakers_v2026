using UnityEngine;

public class HitManager : MonoBehaviour
{
    [SerializeField] float hitPoints = 25;
    [SerializeField] int pointValue = 1;

    void Hit(float rawDamage)
    {
        Debug.Log("Enemy Hit " + rawDamage + " out of " + hitPoints);
        hitPoints -= rawDamage;
        GameManager.IncrementScore(pointValue);
        if (hitPoints <= 0)
        {
            Invoke("SelfTerminate", 0f);
        }
    }

    void SelfTerminate()
    {
        Destroy(gameObject);
    }
}