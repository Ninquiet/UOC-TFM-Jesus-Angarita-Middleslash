using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Aberracion
{
    public sealed class ChaosPresentation : MonoBehaviour
    {
        public Chaos chaos;
        public Camera viewCamera;
        public Transform player;
        [Min(.1f)] public float waveDuration = 1.4f;
        [Range(0, 1)] public float crackOpacity = .45f;
        [Range(0, 1)] public float chromaticStrength = .35f;
        [Min(.1f)] public float restorationDuration = 1.8f;
        [Range(0, 40)] public float fractureDisplacementPixels = 18;
        [Range(0, 1)] public float shardOpacity = .78f;
        [Range(0, 1)] public float fracturesStartAt = .5f;
        [Range(0, 1)] public float fisheyeStartAt = .4f;
        [Range(0, .7f)] public float maximumLensDistortion = .48f;
        [Range(0, 8)] public float fractureDepthPixels = 2.5f;
        [Range(0, 1)] public float fractureReflection = .45f;
        [Range(0, 1)] public float fractureEdgeGlow = .4f;
        public float DisplayedChaos { get; private set; }
        public float FractureProgress => Mathf.SmoothStep(0,1,Mathf.InverseLerp(fracturesStartAt,1,DisplayedChaos));
        public float LensIntensity => lens == null ? 0 : lens.intensity.value;
        Material overlay;
        Volume volume;
        ChromaticAberration chromatic;
        LensDistortion lens;
        VolumeProfile profile;
        float waveAge = 100;
        Vector2 waveOrigin;
        float restoringFrom;

        void Awake()
        {
            overlay = new Material(Resources.Load<Shader>("ChaosScreen"));
            overlay.SetTexture("_Cracks", Resources.Load<Texture2D>("ChaosGlass"));
            overlay.SetTexture("_FractureField", Resources.Load<Texture2D>("ChaosFractureField"));
            Shader.SetGlobalTexture("_ChaosFractureField", Resources.Load<Texture2D>("ChaosFractureField"));
            volume = gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 20;
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            volume.sharedProfile = profile;
            chromatic = profile.Add<ChromaticAberration>(true);
            lens = profile.Add<LensDistortion>(true);
            var cameraData = viewCamera.GetUniversalAdditionalCameraData();
            cameraData.renderPostProcessing = true;
            cameraData.requiresColorTexture = true;
            cameraData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            cameraData.antialiasingQuality = AntialiasingQuality.High;
        }
        void OnEnable() { chaos.Dissipated += RestoreOrder; chaos.Reset += Clear; }
        void OnDisable() { chaos.Dissipated -= RestoreOrder; chaos.Reset -= Clear; }
        void Clear()
        {
            restoringFrom = DisplayedChaos = 0;
            waveAge = 100;
            if (chromatic) chromatic.intensity.Override(0);
            if (lens) lens.intensity.Override(0);
            Shader.SetGlobalVector("_ChaosLens",Vector4.zero);
            Shader.SetGlobalVector("_ChaosFractureState",Vector4.zero);
        }
        void RestoreOrder()
        {
            waveAge = 0;
            restoringFrom = DisplayedChaos;
            Vector3 point = viewCamera.WorldToViewportPoint(player.position + Vector3.up);
            waveOrigin = new Vector2(point.x, point.y);
        }
        void Update() => Tick(Time.deltaTime);
        public void Tick(float deltaTime)
        {
            waveAge += deltaTime;
            float restoration = Mathf.SmoothStep(0, 1, waveAge / restorationDuration);
            DisplayedChaos = Mathf.Max(chaos.Progress, restoringFrom * (1 - restoration));
            chromatic.intensity.Override(DisplayedChaos * chromaticStrength);
            float targetLens = maximumLensDistortion * Mathf.SmoothStep(0,1,
                Mathf.InverseLerp(fisheyeStartAt,1,DisplayedChaos));
            lens.intensity.Override(Mathf.MoveTowards(lens.intensity.value,targetLens,deltaTime*.18f));
            float theta = Mathf.Deg2Rad*Mathf.Min(160,1.6f*Mathf.Max(lens.intensity.value*100,1));
            Shader.SetGlobalVector("_ChaosLens",new Vector4(theta,2*Mathf.Tan(theta*.5f),1,lens.intensity.value));
            Shader.SetGlobalVector("_ChaosFractureState",new Vector4(FractureProgress,fractureDisplacementPixels,shardOpacity,0));
            Shader.SetGlobalVector("_ChaosFractureWave",new Vector4(waveOrigin.x,waveOrigin.y,
                Mathf.Clamp01(waveAge/waveDuration)*1.8f,waveAge<restorationDuration?1:0));
        }
        public void RenderOverlay()
        {
            if (Event.current.type != EventType.Repaint) return;
            float wave = Mathf.Clamp01(waveAge / waveDuration);
            overlay.SetFloat("_Chaos", FractureProgress);
            overlay.SetFloat("_Opacity", crackOpacity);
            overlay.SetFloat("_Displacement", fractureDisplacementPixels);
            overlay.SetFloat("_ShardOpacity", shardOpacity);
            overlay.SetFloat("_DepthPixels", fractureDepthPixels);
            overlay.SetFloat("_Reflection", fractureReflection);
            overlay.SetFloat("_EdgeGlow", fractureEdgeGlow);
            overlay.SetFloat("_Restoring", waveAge < restorationDuration ? 1 : 0);
            overlay.SetVector("_Wave", new Vector4(waveOrigin.x, waveOrigin.y, wave * 1.8f, wave < 1 ? 1 - wave : 0));
            GL.PushMatrix();
            GL.LoadOrtho();
            if (overlay.SetPass(0))
            {
                GL.Begin(GL.QUADS);
                GL.TexCoord2(0, 0); GL.Vertex3(0, 0, 0);
                GL.TexCoord2(1, 0); GL.Vertex3(1, 0, 0);
                GL.TexCoord2(1, 1); GL.Vertex3(1, 1, 0);
                GL.TexCoord2(0, 1); GL.Vertex3(0, 1, 0);
                GL.End();
            }
            GL.PopMatrix();
        }
        void OnDestroy()
        {
            Shader.SetGlobalVector("_ChaosLens",Vector4.zero);
            Shader.SetGlobalVector("_ChaosFractureState",Vector4.zero);
            if (overlay) Destroy(overlay);
            if (volume) Destroy(volume);
            if (profile) Destroy(profile);
        }
    }
}

