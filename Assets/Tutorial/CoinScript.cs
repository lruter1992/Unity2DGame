using UnityEngine;

public class CoinScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D collision)
    {
        GamePlayScript playerScript = collision.GetComponent<GamePlayScript>(); //Return 

        if (playerScript != null)
        {
            playerScript.CollectCoin();
            Destroy(gameObject);
        }
    }
}
