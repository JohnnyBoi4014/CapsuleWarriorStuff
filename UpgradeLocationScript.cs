using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeLocationScript : MonoBehaviour
{
    public bool didUpgrade;
    
    // Start is called before the first frame update
    void Start()
    {
        didUpgrade = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void change()
    {
        didUpgrade = !(didUpgrade);
    }
}
