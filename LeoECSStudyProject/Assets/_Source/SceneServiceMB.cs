using UnityEngine;

public class SceneServiceMB : MonoBehaviour
{
    [field: SerializeField] public CounterViewMB CounterView { get; private set; }

    [Header("Bouncing Balls")]
    [SerializeField] private BouncingBallViewMB viewPrefab;
    [field: SerializeField] public BouncingBallConfiguration Configuration { get; private set; }
    [field: SerializeField] public int SpawnCount { get; private set; }
    [field: SerializeField] public float SpawnInterval { get; private set; }

    public BouncingBallViewMB SpawnBall()
    {
        return Instantiate(viewPrefab, Vector3.zero, Quaternion.identity);
    }
}
