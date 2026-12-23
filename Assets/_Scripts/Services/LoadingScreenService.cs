using System;
using System.Threading;
using Abstractions.Interfaces;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace Services
{
    [RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
    public sealed class LoadingScreenService : MonoBehaviour, ILoadingScreenService
    {
        private static readonly int CoverageProperty = Shader.PropertyToID("_Coverage");

        [SerializeField, Min(0f)] private float _fadeIn = 0.55f;
        [SerializeField, Min(0f)] private float _fadeOut = 0.8f;

        private MeshRenderer _sphere;
        private MaterialPropertyBlock _properties;
        private float _coverage;

        private void Awake()
        {
            _sphere = GetComponent<MeshRenderer>();
            if (!_sphere.sharedMaterial || !_sphere.sharedMaterial.HasProperty(CoverageProperty))
                throw new InvalidOperationException($"{name} requires a sphere material with _Coverage.");

            _properties = new MaterialPropertyBlock();
            DontDestroyOnLoad(gameObject);
            SetCoverage(0f);
        }

        private void OnEnable()
        {
            RenderPipelineManager.beginCameraRendering += HandleCameraRendering;
        }

        private void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= HandleCameraRendering;
        }

        public UniTask Initialize()
        {
            SetCoverage(1f);
            return UniTask.CompletedTask;
        }

        public UniTask ShowAsync(CancellationToken cancellationToken)
        {
            return FadeAsync(1f, _fadeIn, cancellationToken);
        }

        public UniTask HideAsync(CancellationToken cancellationToken)
        {
            return FadeAsync(0f, _fadeOut, cancellationToken);
        }

        private async UniTask FadeAsync(float target, float duration, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (_coverage == target)
                return;

            var start = _coverage;
            var elapsed = 0f;
            while (elapsed < duration && float.IsFinite(duration))
            {
                await UniTask.NextFrame(cancellationToken);
                elapsed += Time.unscaledDeltaTime;
                SetCoverage(Mathf.SmoothStep(start, target, elapsed / duration));
            }

            SetCoverage(target);
        }

        private void SetCoverage(float coverage)
        {
            _coverage = coverage;
            _sphere.enabled = coverage > 0f;
            _properties.SetFloat(CoverageProperty, coverage);
            _sphere.SetPropertyBlock(_properties);
        }

        private void HandleCameraRendering(ScriptableRenderContext context, Camera camera)
        {
            // Keep the bounds inside the frustum. The shader centers the mesh per eye.
            if (_sphere.enabled && camera.cameraType == CameraType.Game)
                transform.position = camera.transform.position;
        }
    }
}
