using System;
using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    [SerializeField] private Health _health;
    
    private int _enterCount;

    public bool IsGround { get; private set; }

    public event Action MoneyIncreased;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        _enterCount++;

        if (_enterCount > 0)
            IsGround = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        _enterCount = 0;
        IsGround = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<Coin>(out _))
        {
            MoneyIncreased?.Invoke();
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.TryGetComponent<Kit>(out Kit kit))
        {
            _health.Heal(Mathf.Abs(kit.HealingCount));
            Destroy(kit.gameObject);
        }
    }
}