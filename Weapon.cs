using UnityEngine;
using System.Collections;

public class Weapon : MonoBehaviour
{
    public Camera fpsCam;
    public int magazineSize = 30;
    public int currentAmmo;
    public int reserveAmmo = 90;
    public float fireRate = 10f; 
    public float reloadTime = 1.5f;
    public int damage = 25;
    public float range = 100f;

    public LayerMask hitMask = ~0;

    bool isReloading = false;
    float nextTimeToFire = 0f;

    void Start()
    {
        currentAmmo = magazineSize;
        if (fpsCam == null) fpsCam = Camera.main;
    }

    void Update()
    {
        if (isReloading) return;

        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        if (Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + 1f / fireRate;
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(Reload());
        }

        if (Input.GetMouseButton(1))
            fpsCam.fieldOfView = Mathf.Lerp(fpsCam.fieldOfView, 80f, Time.deltaTime * 10f);
        else
            fpsCam.fieldOfView = Mathf.Lerp(fpsCam.fieldOfView, 100f, Time.deltaTime * 10f);
    }

    IEnumerator Reload()
    {
        if (isReloading || reserveAmmo <= 0) yield break;
        isReloading = true;
        yield return new WaitForSeconds(reloadTime);
        int need = magazineSize - currentAmmo;
        int taken = Mathf.Min(need, reserveAmmo);
        currentAmmo += taken;
        reserveAmmo -= taken;
        isReloading = false;
        HudManager.Instance?.UpdateAmmo(currentAmmo, magazineSize);
    }

    public void AddAmmo(int amount)
    {
        currentAmmo = Mathf.Min(currentAmmo + amount, magazineSize);
        HudManager.Instance?.UpdateAmmo(currentAmmo, magazineSize);
    }

    public void RefillAmmo()
    {
        currentAmmo = magazineSize;
        reserveAmmo = 90;
    }

    void Shoot()
    {
        if (currentAmmo <= 0) return;
        currentAmmo--;
        HudManager.Instance?.UpdateAmmo(currentAmmo, magazineSize);

        RaycastHit hit;
        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range, hitMask))
        {
            EnemyHealth eh = hit.transform.GetComponent<EnemyHealth>();
            if (eh != null)
            {
                eh.TakeDamage(damage);
                HudManager.Instance?.ShowHitmarker();
            }
        }
    }
}