using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState State { get; private set; }

    public ResourceManager Resources { get; private set; }

    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Create initial game state
        State = new GameState();

        // Get ResourceManager
        Resources = GetComponent<ResourceManager>();

        if (Resources == null)
        {
            Resources = gameObject.AddComponent<ResourceManager>();
        }

        Resources.Initialize(State);

    }

}
