using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public Transform holdPoint;
    public float pickupRange = 1f;
    public KeyCode pickupKey = KeyCode.E;
    
    private GameObject heldObject;
    private Rigidbody2D heldRb;
    
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(pickupKey))
        {
            Debug.Log("Pickup");
            if (heldObject == null)
            {
                TryPickup();
            }
            else
            {
                DropObject();
            }
        }

        if (heldObject != null)
        {
            heldObject.transform.position = holdPoint.position;
        }
        
    }

    void TryPickup()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, pickupRange);
        
        foreach (Collider2D hit in hits)
            {
                if (hit.CompareTag("Pickup"))
                {
                    heldObject = hit.gameObject;
                    heldRb = heldObject.GetComponent<Rigidbody2D>();
                    heldRb.isKinematic = true;
                    heldObject.transform.position = holdPoint.position;
                    heldObject.transform.SetParent(holdPoint);
                    break;
                }
              
            }
    }

    void DropObject()
    {
        heldObject.transform.SetParent(null);
        heldRb.isKinematic = false;
        heldObject = null;
        heldRb = null;
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }
    
}
