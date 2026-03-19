using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MafiaBossFire : MonoBehaviour
{
    [SerializeField] Transform muzzlePoint;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float bulletForce = 2000.0f;
    [SerializeField] float bulletLifespan = 3.0f;

    public float fireRate = 0.50f;
    public bool allowFire = true;

    public BossBoxScript bb;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (allowFire && bb.isTHISroom)
        {
            StartCoroutine(Shoot());
        }
    }

    void FireThisBullet()
    {
        // instantiate a bullet
        GameObject tempBulletObj;
        tempBulletObj = Instantiate(bulletPrefab,
            muzzlePoint.transform.position,
            muzzlePoint.transform.rotation) as GameObject;

        // Rigidbody propulsion
        Rigidbody tempBulletRB;
        tempBulletRB = tempBulletObj.GetComponent<Rigidbody>();
        tempBulletRB.AddForce(tempBulletObj.transform.forward * bulletForce);

        // clean up after yourself!
        Destroy(tempBulletObj, bulletLifespan);



        // instantiate a bullet
        GameObject tempBulletObj2;
        tempBulletObj2 = Instantiate(bulletPrefab,
            muzzlePoint.transform.position,
            muzzlePoint.transform.rotation) as GameObject;

        // Rigidbody propulsion
        Rigidbody tempBulletRB2;
        tempBulletRB2 = tempBulletObj2.GetComponent<Rigidbody>();
        tempBulletRB2.AddForce(tempBulletObj2.transform.forward * bulletForce * -1);

        // clean up after yourself!
        Destroy(tempBulletObj, bulletLifespan);



        // instantiate a bullet
        GameObject tempBulletObj3;
        tempBulletObj3 = Instantiate(bulletPrefab,
            muzzlePoint.transform.position,
            muzzlePoint.transform.rotation) as GameObject;

        // Rigidbody propulsion
        Rigidbody tempBulletRB3;
        tempBulletRB3 = tempBulletObj3.GetComponent<Rigidbody>();
        tempBulletRB3.AddForce(tempBulletObj3.transform.right * bulletForce);

        // clean up after yourself!
        Destroy(tempBulletObj, bulletLifespan);



        // instantiate a bullet
        GameObject tempBulletObj4;
        tempBulletObj4 = Instantiate(bulletPrefab,
            muzzlePoint.transform.position,
            muzzlePoint.transform.rotation) as GameObject;

        // Rigidbody propulsion
        Rigidbody tempBulletRB4;
        tempBulletRB4 = tempBulletObj4.GetComponent<Rigidbody>();
        tempBulletRB4.AddForce(tempBulletObj4.transform.right * bulletForce * -1);

        // clean up after yourself!
        Destroy(tempBulletObj, bulletLifespan);
    }

    IEnumerator Shoot()
    {
        allowFire = false;

        FireThisBullet();

        yield return new WaitForSeconds(fireRate);
        allowFire = true;
    }
}
