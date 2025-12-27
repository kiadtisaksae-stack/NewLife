using TMPro;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class Item : Identity
{
    public ItemSO item;
    public int amount = 1;
    public TextMeshProUGUI amountText;
    private Collider _collider;
    protected Collider itemcollider {
        get {
            if (_collider == null) {
                _collider = GetComponent<Collider>();
                _collider.isTrigger = true;
            }
            return _collider;
        }
    }

    public override void SetUP() {
        base.SetUP();
        _collider = GetComponent<Collider>();
        _collider.isTrigger = true;
        this.name = item.itemName;
        RandomAmount();
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player") { 
            OnCollect(player);
        }
    }
    public virtual void OnCollect(Player player) 
    {
        InventoryCanvas invCanvas = FindFirstObjectByType<InventoryCanvas>();
        if (invCanvas != null)
        {
            invCanvas.AddItem(item, amount);
            Debug.Log("Local pickup: " + item.itemName + " x" + amount);

            // ✅ แจ้ง Quest Manager
            //if (QuestManager.Instance != null)
            //{
            //    QuestManager.Instance.OnItemCollected(item);
            //}

            
            Destroy(gameObject);
        }
    }
    public virtual void Use(Player player)
    {
        Debug.Log($"Using {Name}");
    }
    public void SetAmount(int newAmount)
    {
        amount = newAmount;
        amountText.text = amount.ToString();
    }
    public void RandomAmount()
    {
        amount = Random.Range(1, item.maxStack + 1);
        amountText.text = amount.ToString();
    }

}
