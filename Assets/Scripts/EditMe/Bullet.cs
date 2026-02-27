using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    int speed = 10;

    private IEnumerator DisableAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        gameObject.SetActive(false);
    }

    void OnEnable()
    {
        StartCoroutine(DisableAfterSeconds(3f));
    }

    // create a coroutine that waits for a few seconds and then disables this gameobject.
    // in OnEnable you can start that coroutine. in OnDisable you can StopAllCoroutines! 
    // This will allow our bullet to get disabled after a few seconds if nothing was hit. 

    private void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    // every frame, update the bullet's position using transform.Translate 
    // You probably want to make a speed variable. 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent(out IDamagable damagable))
        {
            damagable.TakeDamage(1);
            gameObject.SetActive(false);
        }
    }

    // OnTriggerEnter2D, please cause some damage if the other object is an IDamagable! 

    private void OnDisable()
    {
        StopAllCoroutines();
    }
}
