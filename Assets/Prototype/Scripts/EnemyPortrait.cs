using System;
using UnityEngine;

namespace Aberracion
{
    internal sealed class EnemyPortrait : IDisposable
    {
        public RenderTexture Texture { get; private set; }

        public void Capture(DamageableActor enemy)
        {
            Dispose();
            var renderers = enemy.GetComponentsInChildren<Renderer>();
            var objects = new System.Collections.Generic.Dictionary<GameObject, int>();
            foreach (var renderer in renderers)
                objects.TryAdd(renderer.gameObject, renderer.gameObject.layer);
            var cameraObject = new GameObject("Fallen enemy portrait");
            try
            {
                foreach (var item in objects) item.Key.layer = 31;
                Bounds bounds = enemy.GetComponent<Collider>().bounds;
                var camera = cameraObject.AddComponent<Camera>();
                Texture = new RenderTexture(256, 256, 16);
                camera.targetTexture = Texture;
                camera.cullingMask = 1 << 31;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.06f, .06f, .09f);
                camera.orthographic = true;
                camera.orthographicSize = Mathf.Max(1, bounds.size.y * .7f);
                camera.transform.position = bounds.center + enemy.transform.forward * 4 + Vector3.up;
                camera.transform.LookAt(bounds.center);
                camera.Render();
            }
            finally
            {
                foreach (var item in objects) if (item.Key) item.Key.layer = item.Value;
                UnityEngine.Object.Destroy(cameraObject);
            }
        }

        public void Dispose()
        {
            if (!Texture) return;
            Texture.Release();
            UnityEngine.Object.Destroy(Texture);
            Texture = null;
        }
    }
}
