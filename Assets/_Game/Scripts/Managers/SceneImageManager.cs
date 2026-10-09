using UnityEngine;
using UnityEngine.UI;

public class SceneImageManager : MonoBehaviour
{
    public static SceneImageManager Instance { get; private set; }

    [Header("Scene Image UI")]
    [SerializeField] private Image sceneImage;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        HideImage();
    }

    // SHOW IMAGE

    public void ShowImage(Sprite image)
    {
        if (sceneImage == null)
        {
            Debug.LogError(
                "SceneImageManager: Scene Image reference is missing!"
            );

            return;
        }

        sceneImage.sprite = image;
        sceneImage.gameObject.SetActive(true);

        Debug.Log(
            "Scene Image Shown: " +
            image.name
        );
    }


    // HIDE IMAGE

    public void HideImage()
    {
        if (sceneImage == null)
        {
            return;
        }

        sceneImage.sprite = null;
        sceneImage.gameObject.SetActive(false);

        Debug.Log("Scene Image Hidden");
    }
}
