using UnityEngine;


public class SceneImageTest : MonoBehaviour
{
    [SerializeField] public Sprite testImage;

    
    void Start()
    {
        SceneImageManager.Instance.ShowImage(testImage);
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("Q KEY DETECTED");

            if (SceneImageManager.Instance != null)
            {
                SceneImageManager.Instance.ShowImage(testImage);
            }
            else
            {
                Debug.LogError("SceneImageManager.Instance is NULL!");
            }
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            Debug.Log("W KEY DETECTED");

            if (SceneImageManager.Instance != null)
            {
                SceneImageManager.Instance.HideImage();
            }
        }
    }   
}
