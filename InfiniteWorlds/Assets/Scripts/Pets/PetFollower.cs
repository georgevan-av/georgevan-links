// Infinite Worlds - Pet que segue o jogador com flutuação suave.
// Visual por primitivas + evolução visual por estágio (tamanho/brilho).
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Combat;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Pets
{
    public class PetFollower : MonoBehaviour
    {
        public Transform owner;
        PetDef _def;
        float _assistTimer;
        float _bobPhase;

        public static PetFollower SpawnFor(Transform owner)
        {
            var def = PetSystem.Equipped;
            if (def == null) return null;

            var root = new GameObject("Pet_" + def.id);
            var pet = root.AddComponent<PetFollower>();
            pet.owner = owner;
            pet._def = def;
            pet.BuildBody();
            root.transform.position = owner.position + new Vector3(-0.8f, 1.2f, -0.8f);
            return pet;
        }

        void BuildBody()
        {
            var save = SaveSystem.Data.GetPet(_def.id);
            int stage = PetSystem.EvolutionStage(save);
            float scale = 0.35f + 0.08f * (stage - 1); // evolução visual: cresce por estágio

            var body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            body.name = "Corpo";
            Destroy(body.GetComponent<Collider>());
            body.transform.SetParent(transform, false);
            body.transform.localScale = Vector3.one * scale * 2f;
            body.GetComponent<Renderer>().material.color = _def.color;

            // Orelhas/asas simples
            foreach (float x in new[] { -0.6f, 0.6f })
            {
                var ear = GameObject.CreatePrimitive(PrimitiveType.Cube);
                ear.name = "Orelha";
                Destroy(ear.GetComponent<Collider>());
                ear.transform.SetParent(transform, false);
                ear.transform.localPosition = new Vector3(x * scale, scale * 0.9f, 0);
                ear.transform.localScale = new Vector3(0.25f, 0.5f, 0.15f) * scale * 2f;
                ear.GetComponent<Renderer>().material.color = _def.color * 0.8f;
            }

            // Olhinhos
            foreach (float x in new[] { -0.3f, 0.3f })
            {
                var eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Destroy(eye.GetComponent<Collider>());
                eye.transform.SetParent(transform, false);
                eye.transform.localPosition = new Vector3(x * scale, scale * 0.15f, scale * 0.8f);
                eye.transform.localScale = Vector3.one * scale * 0.35f;
                eye.GetComponent<Renderer>().material.color = Color.black;
            }

            // Estágio 3: aura dourada (evolução máxima)
            if (stage >= 3)
            {
                var aura = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                aura.name = "Aura";
                Destroy(aura.GetComponent<Collider>());
                aura.transform.SetParent(transform, false);
                aura.transform.localScale = Vector3.one * scale * 2.6f;
                var mat = aura.GetComponent<Renderer>().material;
                mat.color = new Color(1f, 0.9f, 0.4f, 0.3f);
            }
        }

        void Update()
        {
            if (owner == null) { Destroy(gameObject); return; }

            // Segue o jogador com suavidade + flutuação
            _bobPhase += Time.deltaTime * 3f;
            Vector3 targetPos = owner.position
                + owner.TransformDirection(new Vector3(-0.9f, 0, -0.9f))
                + Vector3.up * (1.3f + Mathf.Sin(_bobPhase) * 0.15f);
            transform.position = Vector3.Lerp(transform.position, targetPos, 5f * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, owner.rotation, 5f * Time.deltaTime);

            // Habilidade: ataque auxiliar (Dragão Bebê) — 1 dano a cada 5s no inimigo mais próximo
            if (PetPerks.AttackAssist)
            {
                _assistTimer += Time.deltaTime;
                if (_assistTimer >= 5f)
                {
                    _assistTimer = 0f;
                    TryAssistAttack();
                }
            }
        }

        void TryAssistAttack()
        {
            EnemyAI closest = null;
            float best = 8f; // alcance limitado para não quebrar o equilíbrio
            foreach (var e in FindObjectsOfType<EnemyAI>())
            {
                float dist = Vector3.Distance(transform.position, e.transform.position);
                if (dist < best) { best = dist; closest = e; }
            }
            if (closest != null)
            {
                closest.TakeHit(1, transform.position);
                Sfx.Hit();
            }
        }
    }
}
