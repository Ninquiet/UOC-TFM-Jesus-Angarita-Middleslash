using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
namespace Aberracion
{
    public enum OutlineCategory { Player, Prop, Enemy, KeyEnemy }
    [DisallowMultipleComponent]
    public sealed class ChaosOutline : MonoBehaviour
    {
        public OutlineCategory category;
        [Min(.1f)] public float interactionRange = 3;
        [Range(.5f, 6)] public float width = 1.5f;
        [Min(.2f)] public float colorTransitionSeconds = 1.2f;
        Chaos chaos;
        ChaosOutlineRegistry configuration;
        Transform player;
        Renderer[] sources;
        readonly List<MaskPart> parts=new List<MaskPart>();
        struct MaskPart { public Renderer source;public int submesh;public Texture texture;public float cutoff; }
        float seed;
        float colorPhase;
        float beforeWave;
        float orderedAt = -100;
        float displayedChaos;
        float agitation;
        public Color Color { get; private set; }
        public float Visibility { get; set; } = 1;
        public Color BaseColor => configuration ? configuration.BaseColor(category) : UnityEngine.Color.white;

        void Start()
        {
            if (!chaos)
            {
                var registry = FindFirstObjectByType<ChaosOutlineRegistry>();
                if (registry) registry.Register(this);
            }
        }
        public void Initialize(Chaos meter, Transform observer, ChaosOutlineRegistry settings = null)
        {
            if (chaos) return;
            chaos = meter;
            configuration = settings;
            player = observer;
            sources = GetComponentsInChildren<Renderer>(true);
            foreach(var source in sources)
            {
                if(source.TryGetComponent<OutlineExempt>(out _))continue;
                UnityEngine.Mesh mesh=null;
                if(source is SkinnedMeshRenderer skin)mesh=skin.sharedMesh;
                else if(source is MeshRenderer && source.TryGetComponent<MeshFilter>(out var filter))mesh=filter.sharedMesh;
                if(!mesh)continue;
                var materials=source.sharedMaterials;
                for(int i=0;i<mesh.subMeshCount;i++)
                {
                    var m=i<materials.Length?materials[i]:null;
                    bool clipped=m&&(m.IsKeywordEnabled("_ALPHATEST_ON")||m.shader.name=="MiddleSlash/PropVertexLit");
                    var texture=m&&m.HasProperty("_BaseMap")?m.GetTexture("_BaseMap"):null;
                    parts.Add(new MaskPart{source=source,submesh=i,texture=texture?texture:Texture2D.whiteTexture,
                        cutoff=clipped&&m.HasProperty("_Cutoff")?m.GetFloat("_Cutoff"):0});
                }
            }
            Color = BaseColor;
            seed = Mathf.Abs(GetInstanceID() % 997);
            chaos.Dissipated += RestoreOrder;
            chaos.Reset += Clear;
        }
        void Clear() { beforeWave = displayedChaos = agitation = 0; orderedAt = -100; Color = BaseColor; }
        void RestoreOrder()
        {
            beforeWave = displayedChaos;
            orderedAt = Time.time + Vector3.Distance(transform.position,player.position)/30;
        }
        void LateUpdate()
        {
            if (!chaos || !player) return;
            float desired = Mathf.Max(chaos.Progress * (1-chaos.calm.ChargeProgress),
                beforeWave * (1-Mathf.Clamp01((Time.time-orderedAt)/.2f)));
            agitation = Mathf.MoveTowards(agitation,desired,Time.deltaTime * 1.5f);
            displayedChaos = agitation;
            float amount = configuration ? configuration.ColorIntensity(displayedChaos) : displayedChaos;
            Color color = BaseColor;
            UnityEngine.Color.RGBToHSV(color,out float hue,out float saturation,out float value);
            colorPhase += Time.deltaTime * .16f * (configuration ? configuration.colorChangeSpeed : 1);
            float drift = Mathf.PerlinNoise(seed,colorPhase)*2-1;
            Color uncertain = UnityEngine.Color.HSVToRGB(Mathf.Repeat(hue+drift*.5f,1),Mathf.Max(.75f,saturation),value);
            color = UnityEngine.Color.Lerp(color,uncertain,amount);
            float near = Vector3.Distance(transform.position,player.position) <= interactionRange ? 1 : 0;
            color.a = category == OutlineCategory.Prop ? Mathf.Max(near,amount*.85f) : 1;
            Color = UnityEngine.Color.Lerp(Color,color,1-Mathf.Exp(-Time.deltaTime / colorTransitionSeconds));
        }
        public void DrawMask(CommandBuffer commands, Material material)
        {
            if (!isActiveAndEnabled || sources == null || Color.a <= .01f) return;
            Color visibleColor = Color;
            visibleColor.a *= Mathf.Clamp01(Visibility);
            if (visibleColor.a <= .01f) return;
            commands.SetGlobalColor("_OutlineColor",visibleColor);
            foreach (var part in parts)
            {
                var source=part.source;
                if (!source || !source.enabled || source.forceRenderingOff || !source.gameObject.activeInHierarchy) continue;
                commands.SetGlobalTexture("_OutlineBaseMap",part.texture);
                commands.SetGlobalFloat("_OutlineCutoff",part.cutoff);
                commands.DrawRenderer(source,material,part.submesh);
            }
        }
        void OnDestroy()
        {
            if (!chaos) return;
            chaos.Dissipated -= RestoreOrder;
            chaos.Reset -= Clear;
        }
    }
}
