using UnityEngine;

public class GenerateGrid : MonoBehaviour
{
    public int rows = 10;
    public int columns = 10;
    public float cellSize = 1f;

    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private Transform cam;

    [SerializeField] private Material BoardMat1;
    [SerializeField] private Material BoardMat2;
    [SerializeField] private Material HighlightMat;
    [SerializeField] public GameObject HighlightPrefab;

    private GameObject PlayerCamp1;
    private GameObject PlayerCamp2;

    private GameObject lastTile = null;
    public enum PlacementState
{
    Player1Placing,
    Player2Placing,
    Done
}

public PlacementState state = PlacementState.Player1Placing;

    void Start()
    {
        GenGrid();
        CenterCamera();
    }

    void GenGrid()
    {
        if (cellPrefab == null) return;

        for (int x = 0; x < rows; x++)
        {
            for (int z = 0; z < columns; z++)
            {
                Vector3 pos = new Vector3(x * cellSize, 0, z * cellSize);
                GameObject tile = Instantiate(cellPrefab, pos, Quaternion.identity, transform);
                tile.name = $"Tile_{x}_{z}";
                tile.tag = "Tile";

                Renderer rend = tile.GetComponent<Renderer>();
                if (rend != null)
                    rend.material = ((x + z) % 2 == 0) ? BoardMat1 : BoardMat2;

                // Optional: add collider for selection
                if (tile.GetComponent<Collider>() == null)
                    tile.AddComponent<BoxCollider>();
            }
        }
    }

    void CenterCamera()
    {
        if (cam == null) return;

        float centerX = (rows - 1) * cellSize * 0.5f;
        float centerZ = (columns - 1) * cellSize * 0.5f;

        cam.position = new Vector3(centerX, cam.position.y, centerZ - 4.5f);
    }

    void Update()
    {
        HandleMouseHover();
        HandlePlacement();
    }

    void HandleMouseHover()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.CompareTag("Tile"))
            {
                GameObject tile = hit.collider.gameObject;

                if (lastTile != null && lastTile != tile)
                {
                    // Reset last tile material
                    Renderer lastRend = lastTile.GetComponent<Renderer>();
                    int x = (int)lastTile.transform.position.x;
                    int z = (int)lastTile.transform.position.z;
                    lastRend.material = ((x + z) % 2 == 0) ? BoardMat1 : BoardMat2;
                }

                Renderer rend = tile.GetComponent<Renderer>();
                if (rend != null)
                    rend.material = HighlightMat;

                lastTile = tile;
            }
        }
    }void HandlePlacement()
{
    if (state == PlacementState.Done) return;
    if (lastTile == null) return;

    if (Input.GetMouseButtonDown(0))
    {
        Vector3 pos = lastTile.transform.position;
        int x = (int)pos.x;
        int z = (int)pos.z;

        // ------------------------------
        // PLAYER 1 VALID REGION
        // ------------------------------
        // Tiles: (0,0) → (11,0)
        if (state == PlacementState.Player1Placing)
        {
            if (z == 0 && x >= 0 && x <= 11)
            {
                PlayerCamp1 = Instantiate(HighlightPrefab, pos + Vector3.up * 0.5f, Quaternion.identity);
                state = PlacementState.Player2Placing;
                Debug.Log("Player 1 HQ placed at " + x + "," + z);
            }
            else
            {
                Debug.Log(" Invalid P1 HQ placement. Allowed = X:0-11, Z:0");
            }
        }

        // ------------------------------
        // PLAYER 2 VALID REGION
        // ------------------------------
        // Tiles: (0,11) → (11,11)
        else if (state == PlacementState.Player2Placing)
        {
            if (z == 11 && x >= 0 && x <= 11)
            {
                PlayerCamp2 = Instantiate(HighlightPrefab, pos + Vector3.up * 0.5f, Quaternion.identity);
                state = PlacementState.Done;
                Debug.Log("Player 2 HQ placed at " + x + "," + z);
            }
            else
            {
                Debug.Log(" Invalid P2 HQ placement. Allowed = X:0-11, Z:11");
            }
        }
    }
}

}


