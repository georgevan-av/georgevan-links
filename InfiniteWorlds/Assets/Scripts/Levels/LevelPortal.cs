// Infinite Worlds - Portal final da fase (objetivo principal).
using UnityEngine;
using InfiniteWorlds.Core;

namespace InfiniteWorlds.Levels
{
    public class LevelPortal : MonoBehaviour
    {
        GameObject _ring;

        public static LevelPortal Create(Vector3 pos, Color color)
        {
            var root = new GameObject("PortalFinal");
            root.transform.position = pos;

            var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "Anel";
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(root.transform, false);
            ring.transform.localPosition = new Vector3(0, 1.6f, 0);
            ring.transform.localRotation = Quaternion.Euler(90, 0, 0);
            ring.transform.localScale = new Vector3(2.4f, 0.15f, 2.4f);
            ring.GetComponent<Renderer>().material.color = color;

            var center = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            center.name = "Centro";
            Object.Destroy(center.GetComponent<Collider>());
            center.transform.SetParent(root.transform, false);
            center.transform.localPosition = new Vector3(0, 1.6f, 0);
            center.transform.localScale = Vector3.one * 1.6f;
            var mat = center.GetComponent<Renderer>().material;
            mat.color = new Color(color.r, color.g, color.b, 0.6f);

            var trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(2.5f, 3.5f, 1.5f);
            trigger.center = new Vector3(0, 1.6f, 0);

            var portal = root.AddComponent<LevelPortal>();
            portal._ring = ring;
            return portal;
        }

        void Update()
        {
            if (_ring != null) _ring.transform.Rotate(0, 60f * Time.deltaTime, 0, Space.Self);
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            var lm = LevelManager.I;
            if (lm != null) lm.OnPortalReached();
        }
    }
}
