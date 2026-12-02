using System;
using UnityEngine;

[RequireComponent(typeof(EntityHealth))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
[ExecuteInEditMode]
public class Entity : MonoBehaviour
{
    public EntityTypeSO EntityType;

    public EntityHealth Health;

    SpriteRenderer spriteRenderer;
    void OnEnable()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if(EntityType != null)
            spriteRenderer.sprite = EntityType.Sprite;

        Health = GetComponent<EntityHealth>();
    }
    
    //TODO : Logique de comportement


    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Player Entity attack
        if(collision.gameObject.CompareTag("Hurt"))
        {
            Debug.Log("OUCH !");

            Health.ChangeHealth(-1);
        }
    }
}
