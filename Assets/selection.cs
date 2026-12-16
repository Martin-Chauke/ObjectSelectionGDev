using UnityEngine;

// TP5 - Exercise 1: Selecting objects in the scene
public class selection : MonoBehaviour
{
    [SerializeField] private string selectabletag;
    [SerializeField] private Material highlightmaterial;

    private Transform _selection;
    private Renderer _selectionRenderer;
    private Material[] _originalMaterials;

    void Start()
    {
    }

    void Update()
    {
        // DESELECTION
        if (_selection != null)
        {
            if (_selectionRenderer != null)
            {
                _selectionRenderer.sharedMaterials = _originalMaterials;
            }

            _selection = null;
            _selectionRenderer = null;
            _originalMaterials = null;
        }

        // SELECTION
        Vector3 mousePos = Input.mousePosition;

        // Skip when the mouse is outside the Game view (Unity reports infinity there)
        if (float.IsInfinity(mousePos.x) || float.IsInfinity(mousePos.y) ||
            mousePos.x < 0 || mousePos.y < 0 ||
            mousePos.x > Screen.width || mousePos.y > Screen.height)
        {
            return;
        }

        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out hit))
        {
            Debug.Log(hit.transform.name + " | tag: " + hit.transform.tag);
            Transform selection = hit.transform;

            // Check whether the object has the selectable tag
            if (selection.CompareTag(selectabletag))
            {
                // Find the Renderer on the object or its children
                Renderer selectionRender =
                    selection.GetComponent<Renderer>();

                if (selectionRender == null)
                {
                    selectionRender =
                        selection.GetComponentInChildren<Renderer>();
                }

                if (selectionRender != null)
                {
                    // Save original materials
                    _originalMaterials = selectionRender.sharedMaterials;

                    // Apply highlight material
                    Material[] highlightedMaterials =
                        new Material[_originalMaterials.Length];

                    for (int i = 0; i < highlightedMaterials.Length; i++)
                    {
                        highlightedMaterials[i] = highlightmaterial;
                    }

                    selectionRender.sharedMaterials = highlightedMaterials;

                    // Remember selected object
                    _selection = selection;
                    _selectionRenderer = selectionRender;
                }
            }
        }
    }
}