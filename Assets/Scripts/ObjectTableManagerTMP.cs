using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class ObjectTableManagerTMP : MonoBehaviour
{
    [Header("References")]
    public List<Transform> rectangleSlots; // Fixed slots on rectangle table
    public TMP_Text mainTableCounterText;
    public TMP_Text rectangleTableCounterText;

    [Header("Animation Settings")]
    public float moveDuration = 1.0f;
    public float tableSurfaceY = 0.5f; // Height of rectangle table's surface
    public float liftHeight = 0.5f;    // How high the object lifts during movement

    [HideInInspector] public int mainTableCount;
    [HideInInspector] public int rectangleTableCount;

    private List<bool> slotOccupied;

    private void Start()
    {
        mainTableCount = FindObjectsOfType<ClickableObjectTMP>().Length;
        rectangleTableCount = 0;

        slotOccupied = new List<bool>();
        for (int i = 0; i < rectangleSlots.Count; i++)
            slotOccupied.Add(false);

        UpdateCounters();
    }

    public void MoveObjectToRectangle(ClickableObjectTMP obj)
    {
        if (obj.isMoving || obj.onRectangleTable) return;

        int slotIndex = slotOccupied.FindIndex(s => s == false);
        if (slotIndex == -1) return;

        obj.isMoving = true;
        mainTableCount--;
        rectangleTableCount++;
        slotOccupied[slotIndex] = true;

        UpdateCounters();
        StartCoroutine(MoveObjectArc(obj, rectangleSlots[slotIndex]));
    }

    private IEnumerator MoveObjectArc(ClickableObjectTMP obj, Transform targetSlot)
    {
        Vector3 startPos = obj.transform.position;
        Vector3 targetPos = targetSlot.position;

        // ?? Adjust Y position so the bottom of object sits on the table surface
        float objectHeight = GetObjectHeight(obj.transform);
        targetPos.y = tableSurfaceY + (objectHeight / 2f);

        float time = 0;
        while (time < moveDuration)
        {
            time += Time.deltaTime;
            float t = time / moveDuration;

            // Linear X and Z movement
            float x = Mathf.Lerp(startPos.x, targetPos.x, t);
            float z = Mathf.Lerp(startPos.z, targetPos.z, t);

            // Y-axis: gentle arc using a sine wave (mini jump)
            float baseY = Mathf.Lerp(startPos.y, targetPos.y, t);
            float arcY = Mathf.Sin(Mathf.PI * t) * liftHeight; // creates an up-then-down curve

            obj.transform.position = new Vector3(x, baseY + arcY, z);
            yield return null;
        }

        obj.transform.position = targetPos;
        obj.isMoving = false;
        obj.onRectangleTable = true;
    }

    private float GetObjectHeight(Transform obj)
    {
        Renderer renderer = obj.GetComponentInChildren<Renderer>();
        if (renderer != null)
            return renderer.bounds.size.y;

        return 1f; // fallback height if no renderer found
    }

    private void UpdateCounters()
    {
        mainTableCounterText.text = "Main Table: " + mainTableCount;
        rectangleTableCounterText.text = "Rectangle Table: " + rectangleTableCount;
    }
}
