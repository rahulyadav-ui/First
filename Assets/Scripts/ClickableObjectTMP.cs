using UnityEngine;

public class ClickableObjectTMP : MonoBehaviour
{
    [HideInInspector] public bool onRectangleTable = false;
    [HideInInspector] public bool isMoving = false;

    private ObjectTableManagerTMP manager;
    private Camera mainCam;

    private void Start()
    {
        manager = FindObjectOfType<ObjectTableManagerTMP>();
        mainCam = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == transform && !isMoving && !onRectangleTable)
                {
                    manager.MoveObjectToRectangle(this);
                }
            }
        }
    }
}
