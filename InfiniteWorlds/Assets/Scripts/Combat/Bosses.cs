// Infinite Worlds - Os 3 chefes de bioma.
// Guardião Raiz (Floresta), Escorpião Colossal (Deserto), Rei Cristalino (Gelo).
using System.Collections;
using UnityEngine;
using InfiniteWorlds.Core;

namespace InfiniteWorlds.Combat
{
    /// <summary>Chefe da Floresta: lento e pesado, invoca inimigos.</summary>
    public class BossGuardiaoRaiz : BossBase
    {
        protected override void Start()
        {
            bossId = "boss_floresta";
            displayName = "Guardião Raiz";
            maxHP = 40;
            moveSpeed = 1.5f;
            BossColor = Palette.ForestDark;
            BuildBody();
            base.Start();
        }

        void BuildBody()
        {
            BossBodyBuilder.Build(transform, BossColor, Palette.Forest, 2.6f, crown: false);
        }

        protected override void Recolor() => BossBodyBuilder.Recolor(transform, BossColor, Palette.Forest);

        // Padrão 1: pancada no chão em volta do jogador
        protected override IEnumerator Pattern1()
        {
            var p = Player;
            if (p != null) yield return SlamArea(p.position, 3f, 2, Enraged ? 0.8f : 1.3f);
        }

        // Padrão 2: leque de sementes
        protected override IEnumerator Pattern2()
        {
            FireFan(Enraged ? 7 : 4, 60f, 7f, 1);
            yield return new WaitForSeconds(0.5f);
        }

        // Padrão 3: invoca 2 inimigos da floresta
        protected override IEnumerator Pattern3()
        {
            for (int i = 0; i < (Enraged ? 3 : 2); i++)
            {
                Vector2 rnd = Random.insideUnitCircle * 4f;
                EnemyAI.Spawn(transform.position + new Vector3(rnd.x, 0.2f, rnd.y), Palette.Forest);
                yield return new WaitForSeconds(0.3f);
            }
        }
    }

    /// <summary>Chefe do Deserto: rápido, investidas ferozes.</summary>
    public class BossEscorpiaoColossal : BossBase
    {
        protected override void Start()
        {
            bossId = "boss_deserto";
            displayName = "Escorpião Colossal";
            maxHP = 55;
            moveSpeed = 2.5f;
            BossColor = Palette.DesertDark;
            BossBodyBuilder.Build(transform, BossColor, Palette.Desert, 2.2f, crown: false);
            base.Start();
        }

        protected override void Recolor() => BossBodyBuilder.Recolor(transform, BossColor, Palette.Desert);

        // Padrão 1: investida dupla
        protected override IEnumerator Pattern1()
        {
            yield return Charge(Enraged ? 14f : 10f, 2, 0.8f);
            yield return new WaitForSeconds(0.4f);
            if (Enraged) yield return Charge(14f, 2, 0.8f);
        }

        // Padrão 2: ferroadas em área (3 áreas seguidas)
        protected override IEnumerator Pattern2()
        {
            for (int i = 0; i < 3; i++)
            {
                var p = Player;
                if (p != null) StartCoroutine(SlamArea(p.position, 2.2f, 1, 1f));
                yield return new WaitForSeconds(0.5f);
            }
            yield return new WaitForSeconds(1f);
        }

        // Padrão 3: espinhos em leque largo
        protected override IEnumerator Pattern3()
        {
            FireFan(Enraged ? 9 : 6, 120f, 9f, 1);
            yield return new WaitForSeconds(0.5f);
        }
    }

    /// <summary>Chefe do Gelo: mestre dos projéteis de cristal.</summary>
    public class BossReiCristalino : BossBase
    {
        protected override void Start()
        {
            bossId = "boss_gelo";
            displayName = "Rei Cristalino";
            maxHP = 70;
            moveSpeed = 1.8f;
            BossColor = Palette.IceDark;
            BossBodyBuilder.Build(transform, BossColor, Palette.Ice, 2.4f, crown: true);
            base.Start();
        }

        protected override void Recolor() => BossBodyBuilder.Recolor(transform, BossColor, Palette.Ice);

        // Padrão 1: anel de cristais em todas as direções
        protected override IEnumerator Pattern1()
        {
            int count = Enraged ? 16 : 10;
            Vector3 origin = transform.position + Vector3.up * 1.5f;
            for (int i = 0; i < count; i++)
            {
                Vector3 dir = Quaternion.Euler(0, 360f * i / count, 0) * Vector3.forward;
                Projectile.Spawn(origin, dir, 6f, 1, BossColor);
            }
            yield return new WaitForSeconds(0.5f);
        }

        // Padrão 2: rajada focada no jogador
        protected override IEnumerator Pattern2()
        {
            for (int i = 0; i < (Enraged ? 5 : 3); i++)
            {
                FireFan(1, 0f, 12f, 1);
                yield return new WaitForSeconds(0.35f);
            }
        }

        // Padrão 3: nevasca — grande área congelante
        protected override IEnumerator Pattern3()
        {
            var p = Player;
            if (p != null) yield return SlamArea(p.position, 4f, 2, Enraged ? 1f : 1.6f);
        }
    }

    /// <summary>Monta o corpo dos chefes com primitivas grandes e imponentes.</summary>
    public static class BossBodyBuilder
    {
        public static void Build(Transform t, Color main, Color accent, float scale, bool crown)
        {
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Corpo";
            body.transform.SetParent(t, false);
            body.transform.localPosition = new Vector3(0, scale * 0.7f, 0);
            body.transform.localScale = new Vector3(scale, scale * 0.75f, scale);

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Cabeca";
            Object.Destroy(head.GetComponent<Collider>());
            head.transform.SetParent(t, false);
            head.transform.localPosition = new Vector3(0, scale * 1.6f, 0);
            head.transform.localScale = Vector3.one * scale * 0.6f;

            // Olhos brilhantes
            foreach (float x in new[] { -0.22f, 0.22f })
            {
                var eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                eye.name = "Olho";
                Object.Destroy(eye.GetComponent<Collider>());
                eye.transform.SetParent(t, false);
                eye.transform.localPosition = new Vector3(x * scale, scale * 1.65f, scale * 0.26f);
                eye.transform.localScale = Vector3.one * scale * 0.12f;
                eye.GetComponent<Renderer>().material.color = Color.yellow;
            }

            // Ombreiras
            foreach (float x in new[] { -1f, 1f })
            {
                var shoulder = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                shoulder.name = "Ombro";
                Object.Destroy(shoulder.GetComponent<Collider>());
                shoulder.transform.SetParent(t, false);
                shoulder.transform.localPosition = new Vector3(x * scale * 0.6f, scale * 1.1f, 0);
                shoulder.transform.localScale = Vector3.one * scale * 0.45f;
            }

            if (crown)
            {
                for (int i = 0; i < 5; i++)
                {
                    var spike = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    spike.name = "Coroa";
                    Object.Destroy(spike.GetComponent<Collider>());
                    spike.transform.SetParent(t, false);
                    float ang = 360f * i / 5f;
                    Vector3 offset = Quaternion.Euler(0, ang, 0) * Vector3.forward * scale * 0.25f;
                    spike.transform.localPosition = new Vector3(offset.x, scale * 1.95f, offset.z);
                    spike.transform.localScale = new Vector3(0.1f, 0.4f, 0.1f) * scale;
                }
            }

            Recolor(t, main, accent);
        }

        public static void Recolor(Transform t, Color main, Color accent)
        {
            foreach (var r in t.GetComponentsInChildren<Renderer>())
            {
                if (r.name == "Olho") { r.material.color = Color.yellow; continue; }
                if (r.name == "Coroa" || r.name == "Ombro") { r.material.color = accent; continue; }
                r.material.color = main;
            }
        }
    }
}
