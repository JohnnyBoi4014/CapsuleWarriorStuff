using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PotionScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<InventoryScript>().slot1.texture = collision.gameObject.GetComponent<InventoryScript>().potionIMG.texture;
            Destroy(this.gameObject);
        }
    }
}
