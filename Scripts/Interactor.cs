using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

interface IInteractable
{
    string GetInteractText();
    void Interact();
}

public class Interactor : MonoBehaviour
{
    public Transform interactor;
    public float jarakInteract;
    public TextMeshProUGUI teksInteract;

    private IInteractable currentInteractable;

    void Update()
    {
        // Default: Sembunyikan UI jika tidak ada collider terdeteksi
        if (teksInteract != null)
        {
            teksInteract.gameObject.SetActive(false);
        }

        Ray ray = new Ray(interactor.position, interactor.forward);
        if (Physics.Raycast(ray, out RaycastHit hitInfo, jarakInteract))
        {
            if (hitInfo.collider.gameObject.TryGetComponent(out IInteractable interactObj))
            {
                currentInteractable = interactObj;
                if (teksInteract != null)
                {
                    teksInteract.text = interactObj.GetInteractText();
                    teksInteract.gameObject.SetActive(true);
                }

                if (Input.GetKeyDown(KeyCode.E))
                {
                    currentInteractable.Interact();
                }
            }
        }
    }
}