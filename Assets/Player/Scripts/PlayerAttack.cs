using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    Transform cameraTransform;
    Transform gunTransform;

    float range = 100f;

    [SerializeField]
    float rawDamage = 10f;

    PlayerInput playerInput;
    InputAction attackAction;

    void Start()
    {
        gunTransform = gameObject.transform.Find("Gun");
    }


    void OnEnable()
    {
        playerInput = GetComponent<PlayerInput>();

        var map = playerInput.currentActionMap;

        attackAction = map.FindAction("Attack", true);
    }

    void Update()
    {
        if (!MenuController.IsGamePaused)
        {
            //FireWeapon();
            FireThirdPerson();
        }
    }

    void FireThirdPerson()
    {
        if (attackAction.triggered)
        {
            cameraTransform = Camera.main.transform;
            Ray cameraRay = new Ray(cameraTransform.position, cameraTransform.forward);
            RaycastHit cameraHit;
            LayerMask mask = ~LayerMask.GetMask("Player");
            Debug.DrawRay(cameraTransform.position, cameraTransform.forward * range, Color.yellow, 1f);

            if (Physics.Raycast(cameraRay, out cameraHit, range+5, mask))
            {
                if (cameraHit.transform != null)
                {
                    Vector3 shootDirection = cameraHit.transform.position - gunTransform.position;
                    Ray ray = new Ray(gunTransform.position, shootDirection);
                    RaycastHit raycastHit;
                    Debug.DrawRay(gunTransform.position, shootDirection * range, Color.lightBlue, 1f);

                    if (Physics.Raycast(ray, out raycastHit, range, mask))
                    {
                        if (raycastHit.transform != null)
                        {
                            raycastHit.collider.SendMessageUpwards("Hit", rawDamage, SendMessageOptions.DontRequireReceiver);

                        }
                    }
                    else
                    {
                        Debug.Log("NO RAYCAST");
                    }

                }
            }
            else
            {
                Debug.Log("NO RAYCAST");
            }
        }
    }

    void FireWeapon()
    {
        if (attackAction.triggered)
        {
            cameraTransform = Camera.main.transform;
            Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
            RaycastHit raycastHit;

            if (Physics.Raycast(ray, out raycastHit, range))
            {
                if (raycastHit.transform != null)
                {
                    raycastHit.collider.SendMessageUpwards("Hit", rawDamage, SendMessageOptions.DontRequireReceiver);

                }
            }
            else
            {
                Debug.Log("NO RAYCAST");
            }
        }
    }
}