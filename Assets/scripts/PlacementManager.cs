using UnityEngine;

public class PlacementManager : MonoBehaviour
{
    private GameObject previewObject;
    private Camera cam;

    public bool IsPlacing => previewObject != null;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (previewObject == null) return;

        // Convert mouse to world position
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = 10f;   // distance from camera
        Vector3 worldPos = cam.ScreenToWorldPoint(mousePos);

        previewObject.transform.position = worldPos;

        // LEFT CLICK = place the object
        if (Input.GetMouseButtonDown(0))
        {
            PlaceObject();
        }

        // RIGHT CLICK = cancel placement
        if (Input.GetMouseButtonDown(1))
        {
            CancelPlacement();
        }
    }

    public void BeginPlacement(GameObject prefab)
    {
        if (IsPlacing)
            Destroy(previewObject);

        previewObject = Instantiate(prefab);
        var drag = previewObject.GetComponent<DragDrop>();
        if (drag != null){
            drag.BeginDragImmediately();
            }
    }

    void PlaceObject()
    {
        previewObject = null; 
    }

    void CancelPlacement()
    {
        Destroy(previewObject);
        previewObject = null;
    }
}
