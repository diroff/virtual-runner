using DG.Tweening;
using Gameplay.Mechanics.Collectables;
using Gameplay.Models;
using Reflex.Attributes;
using Services;
using UnityEngine;

namespace Gameplay.Components.Animations
{
    public sealed class CoinLossBurst : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject[] _prefabs;
        [SerializeField] private Transform _playerRoot;
        [SerializeField] private Camera _camera;

        [Header("Settings")]
        [SerializeField, Min(1)] private int _maxCoins = 12;
        [SerializeField] private Vector3 _offset = new(0f, -0.4f, 1.2f);
        [SerializeField, Min(0f)] private float _radius = 0.85f;
        [SerializeField, Min(0f)] private float _height = 0.55f;
        [SerializeField, Min(0.1f)] private float _duration = 0.8f;
        [SerializeField] private float _spin = 720f;

        [Inject] private PoolService _pool;
        [Inject] private CoinCollectionHandler _coins;

        private Wallet _wallet;

        private void Start()
        {
            if (_prefabs.Length == 0)
                return;

            int count = Mathf.CeilToInt((float)_maxCoins / _prefabs.Length);
            foreach (var prefab in _prefabs)
                _pool.Preload(prefab, count);
        }

        private void OnEnable()
        {
            _coins.OnWalletInitialized += Bind;
            Bind(_coins.SessionWallet);
        }

        private void OnDisable()
        {
            _coins.OnWalletInitialized -= Bind;
            Bind(null);
            DOTween.Kill(this);
        }

        private void Bind(Wallet wallet)
        {
            if (_wallet != null)
                _wallet.OnMoneyRemoved -= Play;

            _wallet = wallet;
            if (_wallet != null)
                _wallet.OnMoneyRemoved += Play;
        }

        private void Play(long amount)
        {
            if (_prefabs.Length == 0)
                return;

            int count = (int)System.Math.Min(amount, _maxCoins);
            int first = Random.Range(0, _prefabs.Length);
            float phase = Random.Range(0f, 360f);
            var position = _camera.transform.TransformPoint(_offset);
            var rotation = Quaternion.Euler(0f, _camera.transform.eulerAngles.y, 0f);

            for (int i = 0; i < count; i++)
            {
                var prefab = _prefabs[(first + i) % _prefabs.Length];
                float angle = phase + 360f * i / count;
                var direction = rotation * Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                var destination = position + direction * (_radius * Random.Range(0.7f, 1f));
                destination.y -= _height;
                var coin = _pool.Get(prefab, instance =>
                {
                    var item = instance.transform;
                    item.SetParent(_playerRoot, false);
                    item.SetPositionAndRotation(position, rotation * prefab.transform.localRotation);
                    item.localScale = prefab.transform.localScale;
                });

                Animate(coin.transform, _playerRoot.InverseTransformPoint(destination));
            }
        }

        private void Animate(Transform coin, Vector3 destination)
        {
            float height = _height * Random.Range(0.65f, 1.3f);
            var sequence = DOTween.Sequence().SetTarget(this).SetAutoKill(true);
            sequence.Append(coin.DOLocalJump(destination, height, 1, _duration).SetEase(Ease.Linear));
            sequence.Join(coin.DOLocalRotate(Vector3.up * _spin, _duration, RotateMode.LocalAxisAdd)
                .SetEase(Ease.Linear));
            sequence.Insert(_duration * 0.7f, coin.DOScale(0f, _duration * 0.3f).SetEase(Ease.InQuad));
            sequence.OnKill(() => Release(coin));
            sequence.Play();
        }

        private void Release(Transform coin)
        {
            if (coin == null || _pool == null)
                return;

            coin.SetParent(_pool.transform, false);
            _pool.Return(coin);
        }
    }
}
