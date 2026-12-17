using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public GameObject AxeOnPlayer;

    void Start()
    {
       AxeOnPlayer.SetActive(false); 
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if(Input.GetKey(KeyCode.E)) 
            {
            this.gameObject.SetActive(false);

                AxeOnPlayer.SetActive(true);
            }
        }
    }
}
