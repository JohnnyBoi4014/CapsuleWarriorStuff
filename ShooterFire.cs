using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShooterFire : MonoBehaviour
{
    [SerializeField] Transform muzzlePoint;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float bulletForce = 2000.0f;
    [SerializeField] float bulletLifespan = 3.0f;

    public float fireRate = 1f;
    public bool allowFire = true;

    public RoomBoxScript rb;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (allowFire && rb.isTHISroom)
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
    }

    IEnumerator Shoot()
    {
        allowFire = false;

        FireThisBullet();

        yield return new WaitForSeconds(fireRate);
        allowFire = true;
    }
}
