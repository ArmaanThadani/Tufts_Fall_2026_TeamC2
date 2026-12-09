
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class VirtualCursor : MonoBehaviour
{
    [Header("Cursor Settings")]
    public RectTransform cursor;
    public Canvas canvas;
    public float cursorSpeed = 600f;
    public int controllerSlot = 1;

    private GraphicRaycaster raycaster;
    private EventSystem eventSystem;

    public TMP_Text playerChoosingText;

    void Awake()
    {
        if (canvas != null)
            raycaster = canvas.GetComponent<GraphicRaycaster>();

        eventSystem = EventSystem.current;
    }

    void Update()
    {
        if (cursor == null || canvas == null)
            return;

        float x = Input.GetAxis("Horizontal_P" + controllerSlot);
        float y = Input.GetAxis("Vertical_P" + controllerSlot);


        int buttonIndex = 16; 
        #if !(UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX)
                y = -y;
                buttonIndex = 0;
        #endif

        cursor.anchoredPosition += new Vector2(x, y)
            * cursorSpeed * Time.unscaledDeltaTime;

        RectTransform canvasRect =
            canvas.GetComponent<RectTransform>();

        cursor.anchoredPosition = new Vector2(
            Mathf.Clamp(cursor.anchoredPosition.x,
                canvasRect.rect.xMin, canvasRect.rect.xMax),
            Mathf.Clamp(cursor.anchoredPosition.y,
                canvasRect.rect.yMin, canvasRect.rect.yMax)
        );

        KeyCode aButton = (KeyCode)(
            (int)KeyCode.Joystick1Button0
            + (controllerSlot - 1) * 20
            + buttonIndex
        );

        if (Input.GetKeyDown(aButton)) {
            Debug.Log("A is clicked!\n");
            Debug.Log("Button Index: " + buttonIndex);

            ClickUI();
        }
    }

    void ClickUI()
    {
        if (raycaster == null || eventSystem == null)
        {
            Debug.LogWarning(
                "VirtualCursor: Missing GraphicRaycaster or EventSystem."
            );
            return;
        }

        PointerEventData pointer = new PointerEventData(eventSystem);
        pointer.position = RectTransformUtility.WorldToScreenPoint(
            canvas.worldCamera, cursor.position
        );

        var results = new System.Collections.Generic.List<RaycastResult>();
        raycaster.Raycast(pointer, results);

        foreach (RaycastResult result in results)
        {
            Button button = result.gameObject.GetComponentInParent<Button>();

            if (button != null && button.interactable)
            {
                button.onClick.Invoke();
                Debug.Log("Virtual cursor clicked: " + button.name);
                return;
            }
        }

        Debug.Log("Virtual cursor: No button found under cursor.");
    }

    public void NextPlayer()
    {
        if (controllerSlot < GameSession.JoinedControllerSlots.Count) {
            controllerSlot++;
            
            if (playerChoosingText != null) {
                playerChoosingText.text = "Player Choosing: " + controllerSlot;
            }
        } else {
            FindFirstObjectByType<ScenesManager>().NextLevel();
        }
    }
}
