using UnityEngine;

public class HimaAppContext : MonoBehaviour
{
    public static HimaAppContext Instance { get; private set; }

    public FarmService FarmService { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        InitializeServices();
    }

    private void InitializeServices()
    {
        IFarmRepository farmRepository =
            new InMemoryFarmRepository();

        FarmService =
            new FarmService(farmRepository);
    }
}