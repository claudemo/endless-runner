using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SegmentGenerator : MonoBehaviour
{
    [Header("Segment Generation Settings")]
    public GameObject[] segment;
    [SerializeField] private float zPos = 50f;
    [SerializeField] private float segmentSpacing = 50f;
    [SerializeField] private float generationInterval = 3f;

    [Header("Debug Info")]
    [SerializeField] private bool isGenerating = false;
    [SerializeField] private int lastSegmentIndex = -1;

    private Coroutine generationCoroutine;

    void Awake()
    {
        ValidateSegments();
    }

    void Start()
    {
        // Start the generation process on the main thread
        if (segment != null && segment.Length > 0)
        {
            StartSegmentGeneration();
        }
    }

    void ValidateSegments()
    {
        if (segment == null || segment.Length == 0)
        {
            Debug.LogError("SegmentGenerator: No segments assigned! Please assign segment prefabs in the Inspector.");
            return;
        }

        // Check if all segments are valid
        for (int i = 0; i < segment.Length; i++)
        {
            if (segment[i] == null)
            {
                Debug.LogError($"SegmentGenerator: Segment at index {i} is null!");
            }
        }
    }

    void StartSegmentGeneration()
    {
        if (generationCoroutine != null)
        {
            StopCoroutine(generationCoroutine);
        }

        generationCoroutine = StartCoroutine(GenerateSegments());
    }

    IEnumerator GenerateSegments()
    {
        while (true)
        {
            if (!isGenerating)
            {
                yield return GenerateNextSegment();
            }

            yield return new WaitForSeconds(generationInterval);
        }
    }

    IEnumerator GenerateNextSegment()
    {
        isGenerating = true;

        // Ensure we're on the main thread for Unity operations
        yield return null;

        if (segment != null && segment.Length > 0)
        {
            // Select random segment
            lastSegmentIndex = Random.Range(0, segment.Length);

            if (segment[lastSegmentIndex] != null)
            {
                // Create the segment at the specified position
                Vector3 spawnPosition = new Vector3(0, 0, zPos);
                GameObject newSegment = Instantiate(segment[lastSegmentIndex], spawnPosition, Quaternion.identity);

                // Optional: Parent the segment for organization
                newSegment.transform.SetParent(this.transform);

                // Move to next position
                zPos += segmentSpacing;

                Debug.Log($"Generated segment {lastSegmentIndex} at position Z: {spawnPosition.z}");
            }
            else
            {
                Debug.LogWarning($"Segment at index {lastSegmentIndex} is null!");
            }
        }

        isGenerating = false;
    }

    void OnDisable()
    {
        // Clean up coroutine when object is disabled
        if (generationCoroutine != null)
        {
            StopCoroutine(generationCoroutine);
            generationCoroutine = null;
        }
    }

    // Public method to manually trigger segment generation (useful for testing)
    [ContextMenu("Generate Segment Now")]
    public void GenerateSegmentNow()
    {
        if (!isGenerating && segment != null && segment.Length > 0)
        {
            StartCoroutine(GenerateNextSegment());
        }
    }
}
