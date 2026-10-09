using UnityEngine;
using System.Collections;

public class CameraShiftManager : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Camera targetCamera;

    [Header("Zoom")]
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float zoomAmount = 3f;

    private float originalFOV;
    private float originalOrthoSize;

    private void Start()
    {
        if (targetCamera == null)
            targetCamera = GetComponent<Camera>();

        if (targetCamera == null)
        {
            Debug.LogError("CameraShiftManager: No Camera assigned!");
            return;
        }

        originalFOV = targetCamera.fieldOfView;
        originalOrthoSize = targetCamera.orthographicSize;

        Debug.Log("CameraShiftManager ready on: " + targetCamera.name);
    }

    private void Update()
    {
        if (targetCamera == null)
            return;

        // Press Z to zoom in.
        if (Input.GetKey(KeyCode.Z))
        {
            ZoomIn();
        }

        // Press X to return to normal.
        if (Input.GetKey(KeyCode.X))
        {
            ZoomOut();
        }
    }

    private void ZoomIn()
    {
        if (targetCamera.orthographic)
        {
            targetCamera.orthographicSize =
                Mathf.Lerp(
                    targetCamera.orthographicSize,
                    originalOrthoSize - zoomAmount,
                    Time.deltaTime * zoomSpeed
                );
        }
        else
        {
            targetCamera.fieldOfView =
                Mathf.Lerp(
                    targetCamera.fieldOfView,
                    originalFOV - zoomAmount,
                    Time.deltaTime * zoomSpeed
                );
        }
    }

    private void ZoomOut()
    {
        if (targetCamera.orthographic)
        {
            targetCamera.orthographicSize =
                Mathf.Lerp(
                    targetCamera.orthographicSize,
                    originalOrthoSize,
                    Time.deltaTime * zoomSpeed
                );
        }
        else
        {
            targetCamera.fieldOfView =
                Mathf.Lerp(
                    targetCamera.fieldOfView,
                    originalFOV,
                    Time.deltaTime * zoomSpeed
                );
        }
    }
}
