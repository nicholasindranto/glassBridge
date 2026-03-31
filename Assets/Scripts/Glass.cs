using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Glass : MonoBehaviour
{
    public bool isBrokenGlass = false;

    // reference ke kaca yang pecah
    public GameObject brokenGlass;

    // refernce ke meshrenderer dan boxcollidernya
    private MeshRenderer meshRenderer;
    private BoxCollider boxCollider;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        boxCollider = GetComponent<BoxCollider>();
    }

    // kalau nginjek kaca pecah maka panggil this function
    public void BreakGlass()
    {
        // nggak ngerender kacanya lagi (versi nggak pecahnya)
        meshRenderer.enabled = false;

        // nggak nyala juga box collidernya
        boxCollider.enabled = false;

        // nyalain broken glassnya
        brokenGlass.SetActive(true);
    }
}
