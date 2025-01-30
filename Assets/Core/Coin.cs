using UnityEngine;

public class Coin : MonoBehaviour
{
    public UIManager uIManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Assuming the plane has the "Player" tag
        {
            // Notify the UIManager or another system to update the coin count
            UIManager uiManager = FindObjectOfType<UIManager>();
            if (uiManager != null)
            {
                uiManager.UpdateCoins(uiManager.GetCoins() + 1);
            }
            Destroy(gameObject); // Destroy the coin after collection
        }
    }
}
