using UnityEngine;

public class GamePlayScript : MonoBehaviour
{
    public int coinsCollected = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void CollectCoin()
    {
        coinsCollected++;
        Debug.Log("Coins: " + coinsCollected);
    }
}
