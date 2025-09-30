using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private SegmentGenerator segmentGenerator;
    [SerializeField] private PlayerMovement playerMovement;

    void Awake()
    {
        // Ensure components are properly initialized on the main thread
        ValidateComponents();
    }

    void ValidateComponents()
    {
        if (segmentGenerator == null)
        {
            segmentGenerator = FindObjectOfType<SegmentGenerator>();
            if (segmentGenerator == null)
            {
                Debug.LogWarning("GameManager: No SegmentGenerator found in scene!");
            }
        }

        if (playerMovement == null)
        {
            playerMovement = FindObjectOfType<PlayerMovement>();
            if (playerMovement == null)
            {
                Debug.LogWarning("GameManager: No PlayerMovement found in scene!");
            }
        }

        Debug.Log("GameManager: Components validated successfully");
    }
}
