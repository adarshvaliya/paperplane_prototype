using UnityEngine;

public class Character : MonoBehaviour
{
    public GameObject paperPlanePrefab; // Reference to the paper plane prefab
    public Transform throwPoint; // Point from where the plane will be thrown
    public float throwForce = 10f; // Force with which the plane will be thrown

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initialize if needed
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1")) // Assuming "Fire1" is mapped to a key/button
        {
            ThrowPaperPlane();
        }
    }

    void ThrowPaperPlane()
    {
        if (paperPlanePrefab != null && throwPoint != null)
        {
            GameObject paperPlane = Instantiate(paperPlanePrefab, throwPoint.position, throwPoint.rotation);
            Rigidbody rb = paperPlane.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(throwPoint.forward * throwForce, ForceMode.Impulse);
            }
        }
    }
}
