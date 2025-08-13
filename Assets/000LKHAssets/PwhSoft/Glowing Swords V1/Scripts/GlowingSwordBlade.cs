using System;
using System.Linq;
using UnityEngine;

namespace PwhSoft.Glowing_Swords_V1.Scripts
{
    /// <summary>
    /// Used to animate the switching on and off of the blade or to change the color of the blade.
    /// </summary>
    public class GlowingSwordBlade : MonoBehaviour
    {
        #region Private Members

        private bool _animationRunning;
        private Color _color = Color.red;

        private Light _light;
        private bool _bladeActive;

        private float _extendDelta;
        private float _localXScale;
        private float _localZScale;
        private float _minScale;
        private float _maxScale;
        private float _scaleCurrent;

        private static readonly int ColorPropertyIndex = Shader.PropertyToID("_Color");

        #endregion

        #region Renderer Support (MeshRenderer or SkinnedMeshRenderer)

        private Renderer _renderer;

        private Renderer Renderer
        {
            get
            {
                if (_renderer == null)
                {
                    _renderer = gameObject.GetComponent<Renderer>();
                    if (_renderer == null)
                        Debug.LogError("No Renderer (MeshRenderer or SkinnedMeshRenderer) found on GlowingSwordBlade.");
                }

                return _renderer;
            }
        }

        #endregion

        #region Trail

        private SwordTrail _swordBladeTrail;

        #endregion

        #region Properties

        public bool BladeActive
        {
            get => _bladeActive;
            set
            {
                if (_bladeActive.Equals(value))
                    return;

                _bladeActive = value;
                _extendDelta = _bladeActive ? Mathf.Abs(_extendDelta) : -Mathf.Abs(_extendDelta);

                if (!Application.isPlaying && Application.isEditor)
                    ForceSetActive(_bladeActive);
                else
                    _animationRunning = true;
            }
        }

        public Color Color
        {
            get => _color;
            set
            {
                _color = value;

                UpdateLight();
                UpdateTrail();

                var materials = GetMaterials();
                if (materials.Length == 0 || materials[0] == null)
                {
                    Debug.LogError("No material found. Please assign a glowing sword blade material.");
                    return;
                }

                materials[0].SetColor(ColorPropertyIndex, _color);
            }
        }

        #endregion

        #region Setup

        public void Setup(float extendSpeed, bool active)
        {
            _swordBladeTrail = gameObject.GetComponentInChildren<SwordTrail>();

            var materials = GetMaterials();
            var material = materials.FirstOrDefault();
            if (material == null)
            {
                Debug.LogError("No material was set to glowing sword blade. Assign a blade material to the blade.");
                return;
            }

            materials[0] = new Material(material); // clone material

            _light = gameObject.GetComponentInChildren<Light>();
            _bladeActive = active;

            if (_light == null)
            {
                Debug.LogWarning(new NullReferenceException(nameof(_light) + " not found."));
            }

            var localScale = gameObject.transform.localScale;

            _localXScale = localScale.x;
            _localZScale = localScale.z;
            _minScale = 0f;
            _maxScale = localScale.y;

            _extendDelta = _maxScale / extendSpeed;
            _extendDelta = active ? Mathf.Abs(_extendDelta) : -Mathf.Abs(_extendDelta);

            ForceSetActive(active);
        }

        #endregion

        #region Updates

        private void ForceSetActive(bool active)
        {
            UpdateBladeScaleHeight(active ? 1f : 0f);
            gameObject.SetActive(active);
        }

        private void Update()
        {
            if (_animationRunning)
            {
                UpdateSaberSize();
            }
        }

        private void UpdateBladeScaleHeight(float deltaScale)
        {
            _scaleCurrent = deltaScale;
            gameObject.transform.localScale = new Vector3(_localXScale, _scaleCurrent, _localZScale);
        }

        private void UpdateLight()
        {
            if (_light == null)
                return;

            _light.color = _color;
        }

        private void UpdateTrail()
        {
            if (_swordBladeTrail == null)
                return;

            _swordBladeTrail.UpdateColor(_color);
        }

        private Func<bool> _funcTrailFeatureActivated;
        public void SetFuncTrailFeatureActivated(Func<bool> func) => _funcTrailFeatureActivated = func;

        public void UpdateSaberSize()
        {
            _scaleCurrent += _extendDelta * Time.deltaTime;
            _scaleCurrent = Mathf.Clamp(_scaleCurrent, _minScale, _maxScale);

            UpdateBladeScaleHeight(_scaleCurrent);
            _bladeActive = _scaleCurrent > 0;

            if (_bladeActive && !gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
            else if (!_bladeActive && gameObject.activeSelf)
            {
                gameObject.SetActive(false);
                _animationRunning = false;

                if (!_bladeActive)
                    ActivateTrail(false);
            }

            if (_animationRunning && _scaleCurrent >= 1f)
            {
                _animationRunning = false;
                OnAfterSaberActivated();
            }
        }

        private void OnAfterSaberActivated()
        {
            ActivateTrail(true);
        }

        public void ActivateTrail(bool activate)
        {
            if (activate && _funcTrailFeatureActivated != null && !_funcTrailFeatureActivated())
                return;

            if (_swordBladeTrail == null)
                return;

            if (activate)
                _swordBladeTrail.ActivateTrail();
            else
                _swordBladeTrail.DeactivateTrail();
        }

        public void UpdateLighting()
        {
            if (_light == null)
            {
                Debug.LogWarning($"{nameof(GlowingSword)}.{nameof(UpdateLighting)}");
                return;
            }

            _light.intensity = _scaleCurrent;
        }

        #endregion

        #region Helpers

        private Material[] GetMaterials()
        {
            return !Application.isPlaying && Application.isEditor
                ? Renderer.sharedMaterials
                : Renderer.materials;
        }

        #endregion
    }
}
