// Infinite Worlds - Plataforma móvel (vai e volta entre dois pontos).
// O PlayerController "gruda" nela pela tag MovingPlatform.
using UnityEngine;

namespace InfiniteWorlds.Levels
{
    public class MovingPlatform : MonoBehaviour
    {
        public Vector3 pointA;
        public Vector3 pointB;
        public float speed = 2f;

        void Update()
        {
            float t = Mathf.PingPong(Time.time * speed / Vector3.Distance(pointA, pointB), 1f);
            transform.position = Vector3.Lerp(pointA, pointB, t);
        }

        public static MovingPlatform Create(Vector3 a, Vector3 b, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "PlataformaMovel";
            go.tag = "MovingPlatform";
            go.transform.position = a;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().material.color = color;
            var mp = go.AddComponent<MovingPlatform>();
            mp.pointA = a;
            mp.pointB = b;
            return mp;
        }
    }
}
