using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

public class SpawnSystem : IEcsInitSystem, IEcsRunSystem
{
    private EcsWorldInject _world;
    private EcsPoolInject<BouncingBallComponent> _ballsPool;
    private EcsCustomInject<SceneServiceMB> _sceneService;

    private int _spawnCount;
    private float _spawnInterval;

    public void Init(IEcsSystems systems)
    {
        _spawnCount = _sceneService.Value.SpawnCount;
        _spawnInterval = _sceneService.Value.SpawnInterval;
    }

    public void Run(IEcsSystems systems)
    {
        Spawn();
    }

    private void Spawn()
    {
        if (_spawnCount == 0) return;
        
        _spawnInterval -= Time.deltaTime;
        if (_spawnInterval > 0) return;
        _spawnInterval = _sceneService.Value.SpawnInterval;

        var view = _sceneService.Value.SpawnBall();
        var entity = _world.Value.NewEntity();
        ref var component = ref _ballsPool.Value.Add(entity);
        component.View = view;

        _spawnCount--;
        Debug.Log(_spawnCount);
    }
}
