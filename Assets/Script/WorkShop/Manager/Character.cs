using System;
using Unity.VisualScripting;
using UnityEngine;

public class Character : Identity, Idestoryable
{
    int _health;
    public int health {
        get { return _health; }
        set { _health = Mathf.Clamp(value, 0, _maxHealth); }
    }
    public int maxHealth { get => _maxHealth; set => _maxHealth = value; }
    [SerializeField]
    private int _maxHealth = 100;
    public int Damage = 10;
    public int Deffent = 10;
    public float movementSpeed;
    protected Animator animator;
    Quaternion newRotation;

    public event Action<Idestoryable> OnDestory;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void SetUP()
    {
        base.SetUP();
        health = maxHealth;
        animator = GetComponentInChildren<Animator>();
        if (animator == null)
        {
            Debug.LogError("Animator component not found on " + gameObject.name);
        }
    }
    public virtual void TakeDamage(int amount) {
        amount = Mathf.Clamp(amount- Deffent, 1, amount);
        health -= amount;
        if (health <= 0) {
            OnDestory?.Invoke(this);
            Destroy(gameObject);
        }
    }
    public virtual void Heal(int amount)
    {
        health += amount;

    }
    
    

 
}
