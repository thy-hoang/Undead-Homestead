/***************************************************************
*file: DamageIndicator.cs
*author: TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script is responsible for displaying damage indicators in the game. 
* When an entity takes damage, a floating text indicator will appear above it,
* showing the amount of damage taken. The indicator will float upwards and gradually 
* slow down before disappearing.
****************************************************************/
using UnityEngine;
using TMPro;

public class DamageIndicator : MonoBehaviour
{
    public float initialSpeed = 2f;
    public float deceleration = 3f;

    private float currentSpeed;
    private TextMeshPro text;

    //function: Awake
    //purpose: This function is called when the script instance is loaded
    void Awake()
    {
        currentSpeed = initialSpeed;
        text = GetComponent<TextMeshPro>();
    }

    public void SetDamage(int damage)
    {
        text.text = damage.ToString();
    }

    //function: Update
    //purpose: This function is called every frame
    void Update()
    {
        if (currentSpeed > 0)
        {
            transform.position += Vector3.up * currentSpeed * Time.deltaTime;

            currentSpeed -= deceleration * Time.deltaTime;
            currentSpeed = Mathf.Max(currentSpeed, 0);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
