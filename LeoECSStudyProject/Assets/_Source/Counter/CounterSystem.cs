using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

public sealed class CounterSystem : IEcsInitSystem, IEcsRunSystem
{
    private EcsCustomInject<SceneServiceMB> _sceneService;

    private CounterViewMB _counterView;

    private int _count;

    public void Init(IEcsSystems systems)
    {
        _counterView = _sceneService.Value.CounterView;
        _counterView.DisplayCount(0);
    }

    public void Run(IEcsSystems systems)
    {
        _count++;
        _counterView.DisplayCount(_count);
    }
}
