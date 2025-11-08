using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

public class BouncingBallsSystem : IEcsInitSystem, IEcsRunSystem
{
    private EcsPoolInject<BouncingBallComponent> _ballsPool;
    private EcsFilterInject<Inc<BouncingBallComponent>> _ballsFilter;
    private EcsCustomInject<SceneServiceMB> _sceneService;

    private BouncingBallConfiguration _configuration;

    public void Init(IEcsSystems systems)
    {
        _configuration = _sceneService.Value.Configuration;
    }

    public void Run(IEcsSystems systems)
    {
        foreach (var entity in _ballsFilter.Value)
        {
            ref var component = ref _ballsPool.Value.Get(entity);

            float forwardTranslation = _configuration.ForwardSpeed * Time.deltaTime;
            float sidewaysTranslation = _configuration.SidewaysSpeed * Time.deltaTime;
            sidewaysTranslation = component.IsMovingRight ? sidewaysTranslation : -sidewaysTranslation;
            component.X += sidewaysTranslation;
            if (component.X > _configuration.Amplitude || component.X < -_configuration.Amplitude)
            {
                if (component.X > _configuration.Amplitude)
                {
                    component.X -= _configuration.Amplitude;
                }
                else if (component.X < -_configuration.Amplitude)
                {
                    component.X += _configuration.Amplitude;
                }

                sidewaysTranslation = component.X;
                component.IsMovingRight = !component.IsMovingRight;
            }

            var translation = new Vector3(sidewaysTranslation, 0.0f, forwardTranslation);

            var view = component.View;
            view.Move(translation);
        }
    }
}
