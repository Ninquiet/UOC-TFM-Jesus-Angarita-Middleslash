using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace Aberracion
{
    public sealed class ChaosOutlineRegistry : MonoBehaviour
    {
        public Chaos chaos;
        public Transform player;
        public Camera viewCamera;
        [Range(.5f,4)] public float width = 1.5f;
        [Range(.1f, 1)] public float fullColorChaosAt = .7f;
        [Range(0, 5)] public float colorChangeSpeed = 1;
        public Color playerColor = Color.white;
        public Color enemyColor = new Color(1, .3f, .25f);
        public Color propColor = new Color(.45f, 1, .55f);
        public Color BaseColor(OutlineCategory category) => category == OutlineCategory.Player ? playerColor :
            category == OutlineCategory.Prop ? propColor : enemyColor;
        public float ColorIntensity(float progress) => Mathf.Clamp01(progress / Mathf.Max(.1f, fullColorChaosAt));
        readonly List<ChaosOutline> outlines = new List<ChaosOutline>();
        Material maskMaterial;
        Material edgeMaterial;
        RenderTexture mask;
        CommandBuffer commands;
        int preparedFrame=-1;
        void Awake()
        {
            if (!viewCamera) viewCamera = Camera.main;
            viewCamera.GetUniversalAdditionalCameraData().requiresDepthTexture = true;
            maskMaterial = new Material(Resources.Load<Shader>("ChaosSilhouetteMask"));
            edgeMaterial = new Material(Resources.Load<Shader>("ChaosSilhouetteEdge"));
            commands = new CommandBuffer { name = "Character silhouettes" };
        }
        void Start()
        {
            foreach (var outline in FindObjectsByType<ChaosOutline>(FindObjectsInactive.Include,FindObjectsSortMode.None))
                Register(outline);
        }
        public void Register(ChaosOutline outline)
        {
            if (!outlines.Contains(outline)) outlines.Add(outline);
            outline.Initialize(chaos,player,this);
        }
        public void PrepareMask()
        {
            if (!viewCamera || preparedFrame==Time.frameCount) return;
            if (chaos.progression && chaos.progression.IsTransitioning) return;
            preparedFrame=Time.frameCount;
            if (!mask || mask.width != Screen.width || mask.height != Screen.height)
            {
                if (mask) { mask.Release(); Destroy(mask); }
                mask = new RenderTexture(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
                mask.filterMode = FilterMode.Bilinear;
                mask.Create();
            }
            commands.Clear();
            commands.SetRenderTarget(mask);
            commands.ClearRenderTarget(true,true,Color.clear);
            commands.SetViewProjectionMatrices(viewCamera.worldToCameraMatrix,
                GL.GetGPUProjectionMatrix(viewCamera.projectionMatrix,false));
            foreach (var outline in outlines) if (outline) outline.DrawMask(commands,maskMaterial);
            var previous = RenderTexture.active;
            Graphics.ExecuteCommandBuffer(commands);
            RenderTexture.active = previous;
        }
        public void RenderOverlay()
        {
            if(Event.current.type!=EventType.Repaint || !viewCamera) return;
            if(chaos.progression && chaos.progression.IsTransitioning) return;
            PrepareMask();
            edgeMaterial.SetTexture("_MainTex",mask);
            edgeMaterial.SetFloat("_Width",width);
            GL.PushMatrix();
            GL.LoadOrtho();
            if (edgeMaterial.SetPass(0))
            {
                GL.Begin(GL.QUADS);
                GL.TexCoord2(0,0);GL.Vertex3(0,0,0);
                GL.TexCoord2(1,0);GL.Vertex3(1,0,0);
                GL.TexCoord2(1,1);GL.Vertex3(1,1,0);
                GL.TexCoord2(0,1);GL.Vertex3(0,1,0);
                GL.End();
            }
            GL.PopMatrix();
        }
        void OnDestroy()
        {
            commands?.Release();
            if (mask) { mask.Release(); Destroy(mask); }
            if (maskMaterial) Destroy(maskMaterial);
            if (edgeMaterial) Destroy(edgeMaterial);
        }
    }
}

