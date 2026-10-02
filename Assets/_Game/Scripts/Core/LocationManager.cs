using UnityEngine;


public enum LocationType
{
    Village,
    Bank,
    ChiefHouse,
    ActressHouse,
    LawyerHouse,
    AthleteHouse,
    Shrine
}


public class LocationManager : MonoBehaviour
{
    [Header("Location Cameras")]
    public Camera villageCamera;
    public Camera bankCamera;
    public Camera chiefHouseCamera;
    public Camera actressHouseCamera;
    public Camera lawyerHouseCamera;
    public Camera athleteHouseCamera;
    public Camera shrineCamera;


    public void GoTo(LocationType location)
    {
        DisableAllCameras();

        Camera targetCamera = GetCamera(location);

        if (targetCamera == null)
        {
            Debug.LogError("No camera assigned for location: " + location);
            return;
        }

        targetCamera.gameObject.SetActive(true);

        Debug.Log("Moved to location: " + location);
    }


    private Camera GetCamera(LocationType location)
    {
        switch (location)
        {
            case LocationType.Village:
                return villageCamera;

            case LocationType.Bank:
                return bankCamera;

            case LocationType.ChiefHouse:
                return chiefHouseCamera;

            case LocationType.ActressHouse:
                return actressHouseCamera;

            case LocationType.LawyerHouse:
                return lawyerHouseCamera;

            case LocationType.AthleteHouse:
                return athleteHouseCamera;

            case LocationType.Shrine:
                return shrineCamera;

            default:
                return null;
        }
    }


    private void DisableAllCameras()
    {
        if (villageCamera != null)
            villageCamera.gameObject.SetActive(false);

        if (bankCamera != null)
            bankCamera.gameObject.SetActive(false);

        if (chiefHouseCamera != null)
            chiefHouseCamera.gameObject.SetActive(false);

        if (actressHouseCamera != null)
            actressHouseCamera.gameObject.SetActive(false);

        if (lawyerHouseCamera != null)
            lawyerHouseCamera.gameObject.SetActive(false);

        if (athleteHouseCamera != null)
            athleteHouseCamera.gameObject.SetActive(false);

        if (shrineCamera != null)
            shrineCamera.gameObject.SetActive(false);
    }


    //private void Start()
    //{
    //    GoTo(LocationType.Village);

    //    Invoke(nameof(TestBank), 2f);
    //}

    //private void TestBank()
    //{
    //    GoTo(LocationType.Bank);
    //}

}
