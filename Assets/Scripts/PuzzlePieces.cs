using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class PuzzlePiece : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Puzzle Configuration")]
    [SerializeField] private Vector2 correctPosition;
    [SerializeField] private float snapDistance = 50f;

    [Header("Visual Feedback")]
    [SerializeField] private bool showSnapZone = true;
    [SerializeField] private Color snapZoneColor = Color.green;
    [SerializeField] private float snapZoneAlpha = 0.3f;
    [SerializeField] private Color highlightColor = Color.yellow;

    [Header("Drag Behavior")]
    [SerializeField] private float dragTransparency = 0.8f;
    [SerializeField] private bool bringToFrontOnDrag = true;

    [Header("Manager Reference")]
    [SerializeField] private PuzzleManager puzzleManager;

    // Core components
    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private Camera uiCamera;

    // State tracking
    private Vector2 originalPosition;
    private bool isSnapped = false;
    private bool isDragging = false;

    // Visual feedback
    private GameObject snapZoneIndicator;
    private Image snapZoneImage;

    // Sibling index
    private int originalSiblingIndex = -1;

    // Drag offset
    private Vector2 dragOffset;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        SetupCanvasGroup();
    }

    void Start()
    {
        InitializePuzzlePiece();
    }

    private void InitializePuzzlePiece()
    {
        Debug.Log($"PuzzlePiece: Initializing {gameObject.name}");

        FindRequiredComponents();

        if (puzzleManager == null)
        {
            puzzleManager = FindPuzzleManager();
        }

        StoreInitialState();
        CreateSnapZoneIndicator();

        Debug.Log($"PuzzlePiece: {gameObject.name} initialized successfully");
    }

    private void FindRequiredComponents()
    {
        canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError($"PuzzlePiece {gameObject.name}: No Canvas found in scene!");
                return;
            }
            else
            {
                Debug.Log($"PuzzlePiece {gameObject.name}: Canvas found in scene");
            }
        }

        uiCamera = canvas.renderMode == RenderMode.ScreenSpaceCamera ? canvas.worldCamera : null;
    }

    private PuzzleManager FindPuzzleManager()
    {
        PuzzleManager manager = GetComponentInParent<PuzzleManager>();

        if (manager == null)
        {
            manager = FindObjectOfType<PuzzleManager>();
            if (manager == null)
            {
                Debug.LogError($"PuzzlePiece {gameObject.name}: No PuzzleManager found!");
            }
            else
            {
                Debug.Log($"PuzzlePiece {gameObject.name}: PuzzleManager found in scene");
            }
        }

        return manager;
    }

    public void SetPuzzleManager(PuzzleManager pm)
    {
        puzzleManager = pm;
    }

    private void SetupCanvasGroup()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 1.0f;
    }

    private void StoreInitialState()
    {
        if (rectTransform != null)
        {
            originalPosition = rectTransform.anchoredPosition;
            originalSiblingIndex = transform.GetSiblingIndex();
            Debug.Log($"PuzzlePiece {gameObject.name}: Stored original position {originalPosition}");
        }
    }

    private void CreateSnapZoneIndicator()
    {
        if (!showSnapZone || transform.parent == null || rectTransform == null) return;

        GameObject indicator = new GameObject($"SnapZone_{gameObject.name}");
        indicator.transform.SetParent(transform.parent, false);

        RectTransform indicatorRect = indicator.AddComponent<RectTransform>();
        indicatorRect.anchorMin = rectTransform.anchorMin;
        indicatorRect.anchorMax = rectTransform.anchorMax;
        indicatorRect.pivot = rectTransform.pivot;
        indicatorRect.sizeDelta = rectTransform.sizeDelta;
        indicatorRect.anchoredPosition = correctPosition;

        snapZoneImage = indicator.AddComponent<Image>();
        Color zoneColor = snapZoneColor;
        zoneColor.a = snapZoneAlpha;
        snapZoneImage.color = zoneColor;
        snapZoneImage.raycastTarget = false;

        indicator.transform.SetSiblingIndex(0);

        snapZoneIndicator = indicator;
        snapZoneIndicator.SetActive(false);
    }

    // ---- Drag Handlers ----
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isSnapped)
        {
            Debug.Log($"PuzzlePiece {gameObject.name}: Cannot drag - piece is snapped");
            return;
        }

        isDragging = true;

        ApplyDragVisualFeedback();
        ShowSnapZone(true);

        // Calculate offset so piece doesn't jump under the cursor
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)rectTransform.parent,
                eventData.position,
                uiCamera,
                out localPoint))
        {
            dragOffset = rectTransform.anchoredPosition - localPoint;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isSnapped || !isDragging || canvas == null || rectTransform == null) return;

        MoveToPointer(eventData);
        UpdateProximityFeedback();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isSnapped || !isDragging) return;

        isDragging = false;

        RestoreNormalVisualFeedback();
        ShowSnapZone(false);

        CheckForSnap();
    }

    private void MoveToPointer(PointerEventData eventData)
    {
        if (rectTransform == null || canvas == null) return;

        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)rectTransform.parent,
                eventData.position,
                uiCamera,
                out localPoint))
        {
            rectTransform.anchoredPosition = localPoint + dragOffset;
        }
    }

    private void ApplyDragVisualFeedback()
    {
        if (bringToFrontOnDrag) transform.SetAsLastSibling();
        if (canvasGroup != null) canvasGroup.alpha = dragTransparency;
    }

    private void RestoreNormalVisualFeedback()
    {
        if (bringToFrontOnDrag && originalSiblingIndex >= 0)
        {
            transform.SetSiblingIndex(originalSiblingIndex);
        }
        if (canvasGroup != null) canvasGroup.alpha = 1.0f;
    }

    private void ShowSnapZone(bool show)
    {
        if (snapZoneIndicator != null) snapZoneIndicator.SetActive(show);
    }

    private void UpdateProximityFeedback()
    {
        if (snapZoneImage == null || rectTransform == null) return;

        float distance = Vector2.Distance(rectTransform.anchoredPosition, correctPosition);

        if (distance <= snapDistance)
        {
            Color highlight = highlightColor;
            highlight.a = Mathf.Clamp01(snapZoneAlpha + 0.2f);
            snapZoneImage.color = highlight;
        }
        else
        {
            Color normal = snapZoneColor;
            normal.a = snapZoneAlpha;
            snapZoneImage.color = normal;
        }
    }

    private void CheckForSnap()
    {
        if (rectTransform == null) return;

        float distance = Vector2.Distance(rectTransform.anchoredPosition, correctPosition);
        Debug.Log($"PuzzlePiece {gameObject.name}: Distance to target: {distance} (snap threshold: {snapDistance})");

        if (distance <= snapDistance)
        {
            SnapToPosition();
        }
    }

    private void SnapToPosition()
    {
        if (rectTransform == null) return;

        Debug.Log($"PuzzlePiece {gameObject.name}: Snapping to correct position");

        rectTransform.anchoredPosition = correctPosition;
        isSnapped = true;
        isDragging = false;

        StartCoroutine(PlaySnapEffect());
        NotifyPuzzleManager();

        if (snapZoneIndicator != null) snapZoneIndicator.SetActive(false);
    }

    private IEnumerator PlaySnapEffect()
    {
        if (transform == null) yield break;

        Vector3 originalScale = transform.localScale;
        Vector3 targetScale = originalScale * 1.08f;

        float duration = 0.08f;
        float t = 0f;
        while (t < duration)
        {
            transform.localScale = Vector3.Lerp(originalScale, targetScale, t / duration);
            t += Time.deltaTime;
            yield return null;
        }

        t = 0f;
        while (t < duration)
        {
            transform.localScale = Vector3.Lerp(targetScale, originalScale, t / duration);
            t += Time.deltaTime;
            yield return null;
        }

        transform.localScale = originalScale;
    }

    private void NotifyPuzzleManager()
    {
        if (puzzleManager != null)
        {
            Debug.Log($"PuzzlePiece {gameObject.name}: Notifying PuzzleManager of snap");
            puzzleManager.OnPieceSnapped();
        }
        else
        {
            Debug.LogError($"PuzzlePiece {gameObject.name}: Cannot notify PuzzleManager - reference is null!");
        }
    }

    // ---- Public Methods ----
    public void ResetPiece()
    {
        Debug.Log($"PuzzlePiece {gameObject.name}: Resetting piece");

        isSnapped = false;
        isDragging = false;

        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = originalPosition;
        }

        if (canvasGroup != null) canvasGroup.alpha = 1.0f;

        if (originalSiblingIndex >= 0) transform.SetSiblingIndex(originalSiblingIndex);

        ShowSnapZone(false);
    }

    public bool IsSnapped() => isSnapped;
    public bool IsDragging() => isDragging;

    public float GetDistanceToTarget()
    {
        if (rectTransform == null) return float.MaxValue;
        return Vector2.Distance(rectTransform.anchoredPosition, correctPosition);
    }

    void OnDestroy()
{
#if UNITY_EDITOR
    // In edit mode (not playing), Destroy() queues until next update and can leave orphans.
    // Only use DestroyImmediate in the editor when not playing.
    if (!Application.isPlaying)
    {
        if (snapZoneIndicator != null)
        {
            UnityEngine.Object.DestroyImmediate(snapZoneIndicator);
            snapZoneIndicator = null;
        }
        return;
    }
#endif

    // At runtime, always queue destruction (safe during scene unload)
    if (snapZoneIndicator != null)
    {
        UnityEngine.Object.Destroy(snapZoneIndicator);
        snapZoneIndicator = null;
    }
}


#if UNITY_EDITOR
    [Space(10)]
    [Header("Debug Info (Read Only)")]
    [SerializeField] private float debugDistanceToTarget = 0f;
    [SerializeField] private bool debugIsSnapped = false;
    [SerializeField] private bool debugIsDragging = false;

    void OnValidate()
    {
        if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            debugDistanceToTarget = GetDistanceToTarget();
        }
        debugIsSnapped = isSnapped;
        debugIsDragging = isDragging;
    }

    [ContextMenu("Set current position as Correct Position")]
    private void Editor_SetCorrectAsCurrent()
    {
        if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            correctPosition = rectTransform.anchoredPosition;
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
            Debug.Log($"[{name}] correctPosition set to {correctPosition}");
        }
    }

    void OnDrawGizmosSelected()
    {
        if (rectTransform == null || transform.parent == null) return;

        Vector3 worldPos = transform.TransformPoint(Vector3.zero);
        Vector3 targetWorldPos = transform.parent.TransformPoint(new Vector3(correctPosition.x, correctPosition.y, 0));

        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(worldPos, Vector3.one * 20f);

        Gizmos.color = isSnapped ? Color.green : Color.red;
        Gizmos.DrawWireCube(targetWorldPos, Vector3.one * 20f);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(worldPos, targetWorldPos);

        Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
        Gizmos.DrawWireSphere(targetWorldPos, snapDistance);
    }
#endif
}
