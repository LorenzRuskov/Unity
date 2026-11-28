using System.Collections.Generic;
using UnityEngine;

namespace PrisonMobile
{
    internal sealed class PrisonAvatar
    {
        internal static readonly string[] SkinNames = { "Claire", "Dorée", "Mate", "Brune", "Foncée" };
        internal static readonly string[] HairNames = { "Rasé", "Court", "Crête" };
        internal static readonly string[] HairColorNames = { "Noir", "Brun", "Châtain", "Blond", "Gris" };
        internal static readonly string[] UniformNames = { "Orange", "Bleue", "Verte" };
        internal static readonly string[] BuildNames = { "Mince", "Standard", "Large" };

        private static readonly Color[] SkinColors = { new Color(0.88f, 0.68f, 0.54f), new Color(0.74f, 0.49f, 0.32f), new Color(0.56f, 0.36f, 0.25f), new Color(0.40f, 0.25f, 0.18f), new Color(0.25f, 0.16f, 0.13f) };
        private static readonly Color[] HairColors = { new Color(0.08f, 0.07f, 0.06f), new Color(0.2f, 0.13f, 0.08f), new Color(0.43f, 0.24f, 0.12f), new Color(0.73f, 0.57f, 0.31f), new Color(0.57f, 0.57f, 0.53f) };
        private static readonly Color[] UniformColors = { new Color(0.85f, 0.35f, 0.12f), new Color(0.25f, 0.48f, 0.72f), new Color(0.32f, 0.58f, 0.38f) };

        private readonly Transform visual;
        private readonly List<Renderer> skin = new List<Renderer>();
        private readonly List<Renderer> uniform = new List<Renderer>();
        private readonly List<Renderer> trim = new List<Renderer>();
        private readonly List<Renderer> eyebrows = new List<Renderer>();
        private readonly Transform[] shoulders = new Transform[2];
        private readonly Transform[] hips = new Transform[2];
        private readonly Renderer shortHair;
        private readonly Renderer crest;
        private float gait;
        private float stride;

        internal PrisonAvatar(Transform player)
        {
            visual = new GameObject("Modèle du détenu").transform;
            visual.SetParent(player, false);
            uniform.Add(Profile("Veste", new[] {
                new Vector3(-0.19f, 0.18f, 0.126f), new Vector3(-0.13f, 0.23f, 0.145f),
                new Vector3(0.15f, 0.21f, 0.147f), new Vector3(0.34f, 0.275f, 0.163f),
                new Vector3(0.43f, 0.22f, 0.121f), new Vector3(0.47f, 0.09f, 0.087f) }));
            skin.Add(Part("Cou", PrimitiveType.Capsule, new Vector3(0, 0.48f, 0), new Vector3(0.14f, 0.12f, 0.14f)));
            skin.Add(Profile("Visage", new[] {
                new Vector3(0.505f, 0.068f, 0.088f), new Vector3(0.54f, 0.112f, 0.117f),
                new Vector3(0.62f, 0.143f, 0.151f), new Vector3(0.71f, 0.155f, 0.149f),
                new Vector3(0.79f, 0.14f, 0.142f), new Vector3(0.825f, 0.09f, 0.104f) }));
            skin.Add(Part("Nez", PrimitiveType.Sphere, new Vector3(0, 0.656f, 0.153f), new Vector3(0.049f, 0.085f, 0.069f)));
            Part("Lèvres", PrimitiveType.Sphere, new Vector3(0, 0.587f, 0.139f), new Vector3(0.069f, 0.016f, 0.016f)).material.color = new Color(0.31f, 0.17f, 0.15f);
            shortHair = Profile("Cheveux courts", new[] {
                new Vector3(0.746f, 0.149f, 0.15f), new Vector3(0.79f, 0.148f, 0.15f),
                new Vector3(0.833f, 0.121f, 0.128f), new Vector3(0.858f, 0.075f, 0.105f) });
            crest = Part("Crête", PrimitiveType.Capsule, new Vector3(0, 0.84f, -0.016f), new Vector3(0.075f, 0.095f, 0.27f));
            trim.Add(Part("Fermeture", PrimitiveType.Cube, new Vector3(0, 0.125f, 0.148f), new Vector3(0.017f, 0.46f, 0.022f)));
            trim.Add(Part("Poche", PrimitiveType.Cube, new Vector3(0.128f, 0.235f, 0.153f), new Vector3(0.118f, 0.036f, 0.024f)));
            Part("Écusson", PrimitiveType.Cube, new Vector3(-0.124f, 0.25f, 0.153f), new Vector3(0.096f, 0.048f, 0.021f)).material.color = new Color(0.73f, 0.72f, 0.62f);

            for (int i = 0; i < 2; i++)
            {
                int side = i == 0 ? -1 : 1;
                shoulders[i] = Joint("Épaule", new Vector3(side * 0.258f, 0.315f, 0));
                hips[i] = Joint("Hanche", new Vector3(side * 0.132f, -0.12f, 0));
                uniform.Add(Part("Manche", PrimitiveType.Capsule, new Vector3(side * 0.032f, -0.229f, 0), new Vector3(0.166f, 0.28f, 0.176f), shoulders[i]));
                trim.Add(Part("Poignet", PrimitiveType.Capsule, new Vector3(side * 0.045f, -0.465f, 0), new Vector3(0.137f, 0.045f, 0.144f), shoulders[i]));
                skin.Add(Part("Main", PrimitiveType.Sphere, new Vector3(side * 0.045f, -0.55f, 0), new Vector3(0.117f, 0.155f, 0.112f), shoulders[i]));
                uniform.Add(Part("Pantalon", PrimitiveType.Capsule, new Vector3(0, -0.37f, 0), new Vector3(0.242f, 0.395f, 0.24f), hips[i]));
                Part("Bottine", PrimitiveType.Capsule, new Vector3(0, -0.75f, 0.047f), new Vector3(0.21f, 0.105f, 0.325f), hips[i]).material.color = new Color(0.11f, 0.12f, 0.14f);
                skin.Add(Part("Oreille", PrimitiveType.Sphere, new Vector3(side * 0.152f, 0.664f, -0.014f), new Vector3(0.057f, 0.093f, 0.056f)));
                Part("Œil", PrimitiveType.Sphere, new Vector3(side * 0.065f, 0.703f, 0.137f), new Vector3(0.051f, 0.028f, 0.026f)).material.color = new Color(0.82f, 0.79f, 0.73f);
                Part("Iris", PrimitiveType.Sphere, new Vector3(side * 0.063f, 0.703f, 0.15f), new Vector3(0.022f, 0.024f, 0.008f)).material.color = new Color(0.15f, 0.22f, 0.20f);
                Renderer brow = Part("Sourcil", PrimitiveType.Sphere, new Vector3(side * 0.068f, 0.738f, 0.136f), new Vector3(0.064f, 0.014f, 0.021f));
                brow.transform.localRotation = Quaternion.Euler(0, side * 13f, side * 8f);
                eyebrows.Add(brow);
            }
        }

        internal void ApplyAppearance(int tone, int haircut, int hairColor, int outfit, int build)
        {
            foreach (Renderer part in skin) part.material.color = SkinColors[tone];
            foreach (Renderer part in uniform) part.material.color = UniformColors[outfit];
            foreach (Renderer part in trim) part.material.color = UniformColors[outfit] * 0.58f;
            foreach (Renderer part in eyebrows) part.material.color = HairColors[hairColor] * 0.65f;
            shortHair.enabled = haircut == 1;
            crest.enabled = haircut == 2;
            shortHair.material.color = HairColors[hairColor];
            crest.material.color = HairColors[hairColor];
            visual.localScale = new Vector3(build == 0 ? 0.83f : build == 2 ? 1.15f : 1f, 1f, 1f);
        }

        internal void Face(Quaternion rotation) => visual.rotation = rotation;

        internal void UpdateGait(float speed, float deltaTime)
        {
            gait += speed * deltaTime * 3.1f;
            stride = Mathf.MoveTowards(stride, Mathf.Clamp01(speed / 4f), deltaTime * 8f);
            float swing = Mathf.Sin(gait) * 22f * stride;
            for (int i = 0; i < 2; i++)
            {
                float step = i == 0 ? swing : -swing;
                hips[i].localRotation = Quaternion.Euler(step, 0, 0);
                shoulders[i].localRotation = Quaternion.Euler(-step * 0.65f, 0, i == 0 ? -4 : 4);
            }
        }

        private Transform Joint(string name, Vector3 position)
        {
            Transform joint = new GameObject(name).transform;
            joint.SetParent(visual, false);
            joint.localPosition = position;
            return joint;
        }

        private Renderer Profile(string name, Vector3[] rings)
        {
            const int sides = 16;
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            foreach (Vector3 ring in rings)
            for (int side = 0; side < sides; side++)
            {
                float angle = side * Mathf.PI * 2 / sides;
                vertices.Add(new Vector3(Mathf.Sin(angle) * ring.y, ring.x, Mathf.Cos(angle) * ring.z));
            }

            for (int row = 0; row < rings.Length - 1; row++)
            for (int side = 0; side < sides; side++)
            {
                int first = row * sides + side;
                int next = row * sides + (side + 1) % sides;
                triangles.AddRange(new[] { first, next, first + sides, next, next + sides, first + sides });
            }

            int bottom = vertices.Count;
            int top = bottom + 1;
            int last = (rings.Length - 1) * sides;
            vertices.Add(Vector3.up * rings[0].x);
            vertices.Add(Vector3.up * rings[rings.Length - 1].x);
            for (int side = 0; side < sides; side++)
            {
                int next = (side + 1) % sides;
                triangles.AddRange(new[] { bottom, next, side, top, last + side, last + next });
            }

            var mesh = new Mesh { name = name };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            Renderer renderer = Part(name, PrimitiveType.Cube, Vector3.zero, Vector3.one);
            renderer.GetComponent<MeshFilter>().sharedMesh = mesh;
            return renderer;
        }

        private Renderer Part(string name, PrimitiveType type, Vector3 position, Vector3 scale, Transform parent = null)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent == null ? visual : parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.GetComponent<Collider>().enabled = false;
            return part.GetComponent<Renderer>();
        }
    }
}
