using System.Collections;
using UnityEngine;

public class DragDrop : MonoBehaviour
{
    private PlayerControl playerControls;
    private Camera cam;
    private Rigidbody rb;
    private Collider col;

    private Vector2 screenPos;

    private bool isDragging = false;
    public bool IsDragging => isDragging;

    private bool autoStartDrag = false;

    private void Awake()
    {
        cam = Camera.main;
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        playerControls = new PlayerControl();
    }

    private void OnEnable()
    {
        playerControls.Player.Enable();

        playerControls.Player.ScrPosition.performed +=
            ctx => screenPos = ctx.ReadValue<Vector2>();

        playerControls.Player.Press.performed += _ =>
        {
            if (ClickedOnObject() && !isDragging)
                StartCoroutine(Drag());
        };

        playerControls.Player.Press.canceled += _ =>
        {
            isDragging = false;
        };

        if (autoStartDrag)
        {
            autoStartDrag = false;
            StartCoroutine(Drag());
        }
    }

    private void OnDisable()
    {
        playerControls.Player.Disable();
    }

    public void BeginDragImmediately()
    {
        autoStartDrag = true;
    }

    private bool ClickedOnObject()
    {
        Ray ray = cam.ScreenPointToRay(screenPos);
        if (Physics.Raycast(ray, out RaycastHit hit))
            return hit.transform == transform;

        return false;
    }

    
    private Vector3 GetDragPosition()
    {
        Ray ray = cam.ScreenPointToRay(screenPos);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, ~0))
        {
            Vector3 pos = hit.point;
            pos.y += 1f; 
            return pos;
        }

      
        return transform.position;
    }

    private IEnumerator Drag()
    {
        isDragging = true;

        
        rb.isKinematic = true;
        rb.useGravity = false;

        
        if (col != null) col.enabled = false;

        while (isDragging)
        {
            transform.position = GetDragPosition();
            yield return null;
        }
        rb.isKinematic = false;
        rb.useGravity = true;

        if (col != null) col.enabled = true;
    }
    
}
