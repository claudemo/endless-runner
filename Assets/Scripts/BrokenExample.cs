// ORIGINAL PROBLEMATIC CODE (What went wrong)
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SegmentGenerator_BROKEN : MonoBehaviour
{
    public GameObject[] segment;
    [SerializeField] int zPos = 50;
    [SerializeField] bool creatingSegment = false;
    [SerializeField] int segmentNum;

    void Update() // ❌ PROBLEM #1: Wrong place to start coroutines
    {
        if (creatingSegment == false)
        {
            creatingSegment = true;
            StartCoroutine(SegmentGen()); // ❌ PROBLEM #2: Creates new coroutine every frame
        }
    }

    IEnumerator SegmentGen()
    {
        segmentNum = Random.Range(0, 3); // ❌ PROBLEM #3: Hardcoded array size
        Instantiate(segment[segmentNum], new Vector3(0, 0, zPos), Quaternion.identity);
        zPos += 50;
        yield return new WaitForSeconds(3);
        creatingSegment = false;
    }
}
