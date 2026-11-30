
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIRaycastDebugger : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("===== UI RAYCAST DEBUG =====");

            Debug.Log("Cursor Visible: " + Cursor.visible);
            Debug.Log("Cursor Lock: " + Cursor.lockState);

            if (EventSystem.current == null)
            {
                Debug.LogError("EventSystem is NULL!");
                return;
            }

            PointerEventData pointerData =
                new PointerEventData(EventSystem.current);

            pointerData.position = Input.mousePosition;

            List<RaycastResult> results =
                new List<RaycastResult>();

            EventSystem.current.RaycastAll(pointerData, results);

            if (results.Count == 0)
            {
                Debug.LogWarning("NO UI OBJECT DETECTED!");
            }

            foreach (RaycastResult result in results)
            {
                Debug.Log(
                    "UI Hit: " + result.gameObject.name +
                    " | Depth: " + result.depth
                );
            }
        }
    }
}
