using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.AI;

public class TurretScript : MonoBehaviour
{
    public Transform target;
    public int enemyHealth = 10;
    public TurretFireScript shootFire; // needs to be hooked up in Inspector

    public RoomCheckScript rc;

    public bool singleCheck;
    public GameManager manager;

    public GameObject pointer;
    Rigidbody rigid;

    NavMeshAgent agentTrackerSmarter;

    public float check;

    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody>();
        singleCheck = true;
        enemyHealth = 10;
        agentTrackerSmarter = GetComponent<NavMeshAgent>();

        allowFire = true;
    }

    void Update()
    {
        agentTrackerSmarter.SetDestination(pointer.transform.position);
        check = agentTrackerSmarter.remainingDistance;
        if (agentTrackerSmarter.remainingDistance < 80)
        {
            DoSomethingSmart();
        }
        else
        {
            transform.LookAt(new Vector3(-pointer.transform.position.x, -pointer.transform.position.y, -pointer.transform.position.z));
        }

        if (enemyHealth <= 0)
        {
            rc.enemyCount--;
            Destroy(gameObject);
        }
    }

    void DoSomethingSmart()
    {
        if (singleCheck)
        {
            singleCheck = false;
            //enemyHealth = enemyHealth * manager.lvlCount;
        }

        if (enemyHealth > 0)
        {

            if (agentTrackerSmarter.remainingDistance < 80)
            {
                shootFire.fireRate = 1.5f;
                transform.LookAt(pointer.transform.position);
            }
            else
            {
                shootFire.fireRate = int.MaxValue;
                transform.LookAt(new Vector3(-pointer.transform.position.x, -pointer.transform.position.y, -pointer.transform.position.z));
            }

            // go attack player
            Vector3 targetVector = target.transform.position;
        }
        else
        {
            // we dead
            //SceneManager.LoadScene(2);
            Destroy(gameObject);
        }
    }
    public void damage(int a)
    {
        enemyHealth -= a;
    }


    //------------------------------------------------------------------------


    [SerializeField] Transform muzzlePoint;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float bulletForce = 2000.0f;
    [SerializeField] float bulletLifespan = 3.0f;

    public float fireRate = 1.5f;
    public bool allowFire = true;

    public void FixedUpdate()
    {
        if (allowFire)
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
        tempBulletRB.AddForce(tempBulletObj.transform.up * bulletForce);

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
