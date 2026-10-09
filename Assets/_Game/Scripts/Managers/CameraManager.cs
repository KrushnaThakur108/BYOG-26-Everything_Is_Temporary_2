using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance;

    [Header("Location Cameras")]
    public Camera cameraVillage;
    public Camera cameraBank;
    public Camera cameraChiefHouse;
    public Camera cameraActressHouse;
    public Camera cameraLawyerHouse;
    public Camera cameraAthleteHouse;
    public Camera cameraShrine;

    private void Awake()
    {
        Instance = this;        
    }

    private void Start()
    {
        // Start the game with the Village camera.
        ShowVillage();

    }

    // CAMERA SWITCHING
    public void SwitchCamera(Camera targetCamera)
    {
        // Disable ALL location cameras.
        // Turn OFF every camera.
        SetCameraActive(cameraVillage, false);
        SetCameraActive(cameraBank, false);
        SetCameraActive(cameraChiefHouse, false);
        SetCameraActive(cameraActressHouse, false);
        SetCameraActive(cameraLawyerHouse, false);
        SetCameraActive(cameraAthleteHouse, false);
        SetCameraActive(cameraShrine, false);

        // Enable ONLY the requested camera.
        SetCameraActive(targetCamera, true);

    }

    private void SetCameraActive(Camera camera, bool active)
    {
        if (camera != null)
        {
            camera.gameObject.SetActive(active);
        }
    }

    //location methods for the story managers

    public void ShowVillage()
    {
        SwitchCamera(cameraVillage);
    }


    public void ShowBank()
    {
        SwitchCamera(cameraBank);
    }


    public void ShowChiefHouse()
    {
        SwitchCamera(cameraChiefHouse);
    }


    public void ShowActressHouse()
    {
        SwitchCamera(cameraActressHouse);
    }


    public void ShowLawyerHouse()
    {
        SwitchCamera(cameraLawyerHouse);
    }


    public void ShowAthleteHouse()
    {
        SwitchCamera(cameraAthleteHouse);
    }


    public void ShowShrine()
    {
        SwitchCamera(cameraShrine);
    }

}
