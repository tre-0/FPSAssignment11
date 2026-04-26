using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pistol : Gun
{
    
    [SerializeField] AudioClip pistolSound;
    [SerializeField] AudioSource audioSource;

    [SerializeField] GameObject prefabPistolBlast;
    public override bool AttemptFire()
    {
        if (!base.AttemptFire())
            return false;

        var b = Instantiate(bulletPrefab, gunBarrelEnd.transform.position, gunBarrelEnd.rotation);
        b.GetComponent<Projectile>().Initialize(50, 100, 2, 50, null); // version without special effect
        //b.GetComponent<Projectile>().Initialize(1, 100, 2, 5, DoThing); // version with special effect

        Instantiate(prefabPistolBlast, gunBarrelEnd.transform.position, transform.rotation);


        if (audioSource != null && pistolSound != null)
        {
            audioSource.PlayOneShot(pistolSound);
        }

        anim.SetTrigger("shoot");
        elapsed = 0;
        ammo -= 1;

        return true;
    }

    

    // example function, make hit enemy fly upward
    void DoThing(HitData data)
    {
        Vector3 impactLocation = data.location;

        var colliders = Physics.OverlapSphere(impactLocation, 1);
        foreach(var c in colliders)
        {
            if(c.GetComponent<Rigidbody>())
            {
                c.GetComponent<Rigidbody>().AddForce(Vector3.up * 20, ForceMode.Impulse);
            }
        }
    }
}


//FOR CONTEXT:
//I wanted to make a simple pistol that feels more powerful than the normal blaster, so not only did I change the stats,
//I added particle effects and a sound effect to make the pistol more punchy than the predecessor.
//The sound effect is played through an audio source component, and the particle effect works the same way as seen in the shotgun tutorial
//I also changed the animation of the pistol to be shot at an angle, and increasing the impact through how it moves when shot.
//It's not entirely "unique", in any sense but it has more character compared to the other guns :)