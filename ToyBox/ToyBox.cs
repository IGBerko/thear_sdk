using System.Collections.Generic;
using ThearPPG;
using UnityEngine;

namespace ToyBox
{
    public class Mod
    {
        public void Initialize(ModContext context)
        {
            context.Host.AddComponent<Toys>().Context = context;
            context.Log("F6 - мяч, F7 - взрывная волна, F8 - убрать мячи");
        }
    }

    public class Toys : MonoBehaviour
    {
        internal ModContext Context;
        private readonly List<GameObject> balls = new List<GameObject>();
        private Sprite sprite;

        private void OnGUI()
        {
            var e = Event.current;
            if (e.type != EventType.KeyDown) return;
            if (e.keyCode != KeyCode.F6 && e.keyCode != KeyCode.F7 && e.keyCode != KeyCode.F8) return;

            if (e.keyCode == KeyCode.F8)
            {
                foreach (var ball in balls) Destroy(ball);
                balls.Clear();
                return;
            }

            var camera = Camera.main != null ? Camera.main : FindObjectOfType<Camera>();
            if (camera == null) { Context.Log("Камера не найдена"); return; }
            var mouse = GUIUtility.GUIToScreenPoint(e.mousePosition);
            Vector2 point = camera.ScreenToWorldPoint(new Vector3(mouse.x, Screen.height - mouse.y, -camera.transform.position.z));

            if (e.keyCode == KeyCode.F6) Spawn(point);
            else Blast(point);
        }

        private void Spawn(Vector2 point)
        {
            if (sprite == null) sprite = MakeCircle(64);
            var ball = new GameObject("ToyBox ball");
            ball.transform.position = point;
            var renderer = ball.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = Color.HSVToRGB(Random.value, 0.7f, 1f);
            renderer.sortingOrder = 100;
            var collider = ball.AddComponent<CircleCollider2D>();
            collider.radius = 0.5f;
            collider.sharedMaterial = new PhysicsMaterial2D { bounciness = 0.8f, friction = 0.4f };
            ball.AddComponent<Rigidbody2D>().mass = 1f;
            balls.Add(ball);
        }

        private static void Blast(Vector2 point)
        {
            const float radius = 8f, force = 25f;
            var done = new HashSet<Rigidbody2D>();
            foreach (var hit in Physics2D.OverlapCircleAll(point, radius))
            {
                var body = hit.attachedRigidbody;
                if (body == null || body.bodyType != RigidbodyType2D.Dynamic || !done.Add(body)) continue;
                var away = body.worldCenterOfMass - point;
                float power = force * Mathf.Clamp01(1f - away.magnitude / radius);
                body.AddForce(away.normalized * power * body.mass, ForceMode2D.Impulse);
            }
        }

        private static Sprite MakeCircle(int size)
        {
            var texture = new Texture2D(size, size);
            float half = size / 2f;
            for (int x = 0; x < size; x++)
                for (int y = 0; y < size; y++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half));
                    texture.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(half - d)));
                }
            texture.Apply();
            // pixelsPerUnit = size: диаметр мяча ровно 1 единица
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
