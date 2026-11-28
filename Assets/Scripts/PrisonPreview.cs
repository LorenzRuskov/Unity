using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace PrisonMobile
{
    public sealed class PrisonPreview : MonoBehaviour
    {
        private readonly PrisonerLife prisoner = new PrisonerLife();
        private readonly CellCache cache = new CellCache(0);
        private readonly Vector3 cachePosition = new Vector3(-4.7f, 0.45f, -4.2f);
        private readonly Vector3 jobPosition = new Vector3(5.3f, 0.65f, 4.2f);
        private const float DoorWidth = 2.05f;
        private const float DoorHeight = 2.55f;
        private const float FrontZ = -2.5f;
        private const float WallHalfWidth = 8f;
        private static readonly Vector3 DoorPosition = new Vector3(-3.2f, DoorHeight * 0.5f, FrontZ);
        private readonly Dictionary<PrisonSurface, Texture2D> textures = new Dictionary<PrisonSurface, Texture2D>();
        private GameObject cellDoor;
        private BoxCollider doorBlocker;
        private float doorProgress;
        private bool doorOpened;
        private Camera view;
        private Light avatarPreviewLight;
        private static readonly Vector3 CellSpawn = new Vector3(DoorPosition.x, 1, -5);
        private GameObject avatar;
        private PrisonAvatar avatarModel;
        private CharacterController controller;
        private string alias = "Détenu";
        private int skinTone = 1;
        private int haircut = 1;
        private int hairColor;
        private int uniform;
        private int build = 1;
        private float previewAngle;
        private bool portraitView = true;
        private bool admitted;
        private float nextShift;
        private string status = "Approche de la grille et appuie sur E pour ouvrir.";

        private void Start()
        {
            Application.targetFrameRate = 60;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.14f, 0.17f, 0.22f);
            GameObject sun = new GameObject("Lumière d’appoint froide");
            Light lamp = sun.AddComponent<Light>();
            lamp.type = LightType.Directional;
            lamp.color = new Color(0.67f, 0.77f, 1f);
            lamp.intensity = 0.27f;
            lamp.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(52, -32, 0);

            Color concrete = new Color(0.43f, 0.47f, 0.50f);
            Color steel = new Color(0.22f, 0.29f, 0.34f);
            Box("Dalle", new Vector3(0, -0.2f, 0), new Vector3(16, 0.4f, 14), concrete, PrisonSurface.Tile);
            Box("Mur gauche", new Vector3(-8, 1.3f, 0), new Vector3(0.25f, 2.6f, 14), concrete);
            Box("Mur droit", new Vector3(8, 1.3f, 0), new Vector3(0.25f, 2.6f, 14), concrete);
            Box("Mur du fond", new Vector3(0, 1.3f, 7), new Vector3(16, 2.6f, 0.25f), concrete);
            Box("Mur arrière des cellules", new Vector3(0, 0.75f, -7), new Vector3(16, 1.5f, 0.25f), concrete);
            Box("Séparation des cellules", new Vector3(0, 1.1f, -4.75f), new Vector3(0.2f, 2.2f, 4.5f), concrete);
            for (int cell = 0; cell < 2; cell++)
            {
                int side = cell == 0 ? -1 : 1;
                float center = side * Mathf.Abs(DoorPosition.x);
                AddBarredFront(cell == 0 ? -WallHalfWidth : 0, center - DoorWidth * 0.5f, steel);
                AddBarredFront(center + DoorWidth * 0.5f, cell == 0 ? 0 : WallHalfWidth, steel);
                Box("Traverse de façade", new Vector3(side * 4, DoorHeight + 0.06f, FrontZ), new Vector3(8, 0.12f, 0.12f), steel, PrisonSurface.Metal);
                BuildBunk(side * 1.25f, steel);
            }
            BuildDoor(steel);
            BuildSanitaryCorner(steel);
            BuildLighting();
            Box("Cachette de la cellule", cachePosition, new Vector3(0.8f, 0.9f, 0.65f), new Color(0.32f, 0.49f, 0.33f), PrisonSurface.Metal);
            Box("Poste de buanderie", jobPosition, new Vector3(2.1f, 1.3f, 1.1f), new Color(0.24f, 0.53f, 0.69f), PrisonSurface.Metal);
            Box("Plan de travail", jobPosition + Vector3.up * 0.7f, new Vector3(2.2f, 0.1f, 1.2f), steel, PrisonSurface.Metal);

            avatar = new GameObject("Avatar");
            avatar.transform.position = CellSpawn;
            controller = avatar.AddComponent<CharacterController>();
            controller.height = 2;
            controller.radius = 0.36f;
            avatarModel = new PrisonAvatar(avatar.transform);
            avatarModel.ApplyAppearance(skinTone, haircut, hairColor, uniform, build);
            view = new GameObject("Caméra").AddComponent<Camera>();
            view.backgroundColor = new Color(0.10f, 0.12f, 0.15f);
            view.clearFlags = CameraClearFlags.SolidColor;
            avatarPreviewLight = new GameObject("Éclairage de l’avatar").AddComponent<Light>();
            avatarPreviewLight.transform.SetParent(view.transform, false);
            avatarPreviewLight.type = LightType.Spot;
            avatarPreviewLight.color = new Color(0.92f, 0.96f, 1f);
            avatarPreviewLight.range = 4;
            avatarPreviewLight.spotAngle = 68;
            avatarPreviewLight.intensity = 1.25f;
            Follow();
        }

        private void Update()
        {
            if (!admitted) return;
            if (doorOpened && doorProgress < 1f)
            {
                doorProgress = Mathf.MoveTowards(doorProgress, 1f, Time.deltaTime * 2f);
                cellDoor.transform.position = DoorPosition + Vector3.left * (DoorWidth * doorProgress);
                if (doorProgress >= 1f)
                {
                    doorBlocker.enabled = false;
                    status = "Grille ouverte. Avance dans le couloir vers la buanderie.";
                }
            }
            float x = Axis(KeyCode.A, KeyCode.Q, KeyCode.LeftArrow, KeyCode.D, KeyCode.RightArrow);
            float z = Axis(KeyCode.S, KeyCode.DownArrow, KeyCode.None, KeyCode.W, KeyCode.Z, KeyCode.UpArrow);
            Vector3 motion = Vector3.ClampMagnitude(new Vector3(x, 0, z), 1) * 4f;
            controller.SimpleMove(motion);
            if (motion.sqrMagnitude > 0.01f) avatarModel.Face(Quaternion.LookRotation(motion));
            Vector3 actualVelocity = controller.velocity;
            actualVelocity.y = 0;
            avatarModel.UpdateGait(actualVelocity.magnitude, Time.deltaTime);
            Follow();

            if (Input.GetKeyDown(KeyCode.E))
            {
                if (!doorOpened && Near(DoorPosition)) OpenDoor();
                else if (Near(jobPosition)) Work();
            }
        }

        private void OnGUI()
        {
            if (avatarModel == null) return;
            float width = Mathf.Min(admitted ? 390f : 340f, Screen.width * 0.44f);
            GUILayout.BeginArea(new Rect(16, 16, width, admitted ? 265 : 330), GUI.skin.box);
            if (!admitted)
            {
                GUILayout.Label("CRÉER TON AVATAR");
                GUILayout.Label("Nom du détenu");
                alias = GUILayout.TextField(alias, 24);
                bool changed = Choice("Peau", PrisonAvatar.SkinNames, ref skinTone);
                changed |= Choice("Coupe", PrisonAvatar.HairNames, ref haircut);
                bool guiEnabled = GUI.enabled;
                GUI.enabled = guiEnabled && haircut != 0;
                changed |= Choice("Cheveux", PrisonAvatar.HairColorNames, ref hairColor);
                GUI.enabled = guiEnabled;
                changed |= Choice("Tenue", PrisonAvatar.UniformNames, ref uniform);
                changed |= Choice("Silhouette", PrisonAvatar.BuildNames, ref build);
                if (changed) avatarModel.ApplyAppearance(skinTone, haircut, hairColor, uniform, build);
                GUILayout.Label("Tourner l’avatar");
                previewAngle = GUILayout.HorizontalSlider(previewAngle, -180f, 180f);
                avatarModel.Face(Quaternion.Euler(0, previewAngle, 0));
                portraitView = GUILayout.Toggle(portraitView, " Vue rapprochée");
                Follow();
                GUI.enabled = guiEnabled && !string.IsNullOrWhiteSpace(alias);
                if (GUILayout.Button("Entrer dans la cellule"))
                {
                    admitted = true;
                    avatarPreviewLight.enabled = false;
                    avatarModel.Face(Quaternion.identity);
                    Follow();
                }
                GUI.enabled = guiEnabled;
            }
            else
            {
                GUILayout.Label(alias.Trim() + "  |  Cellule 01  |  Jetons portés : " + prisoner.Carried.Cash);
                GUILayout.Label("Flèches ou WASD / ZQSD · E pour interagir");
                GUILayout.Label(status);
                if (!doorOpened && Near(DoorPosition) && GUILayout.Button("Ouvrir la grille")) OpenDoor();
                if (Near(cachePosition))
                {
                    GUILayout.Label("Cachette : " + cache.Contents.Cash + " jeton(s)");
                    if (GUILayout.Button("Déposer 5 jetons"))
                        status = prisoner.Carried.TryMoveCashTo(cache.Contents, 5) ? "5 jetons déposés." : "Il te faut 5 jetons.";
                    if (GUILayout.Button("Retirer 5 jetons"))
                        status = cache.Contents.TryMoveCashTo(prisoner.Carried, 5) ? "5 jetons retirés." : "La cachette contient moins de 5 jetons.";
                }
                if (Near(jobPosition) && GUILayout.Button("Travailler à la buanderie")) Work();
            }
            GUILayout.EndArea();
        }

        private static bool Choice(string label, string[] options, ref int index)
        {
            int previous = index;
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, GUILayout.Width(69));
            if (GUILayout.Button("‹", GUILayout.Width(26))) index = (index + options.Length - 1) % options.Length;
            GUILayout.Label(options[index], GUILayout.MinWidth(68));
            if (GUILayout.Button("›", GUILayout.Width(26))) index = (index + 1) % options.Length;
            GUILayout.EndHorizontal();
            return previous != index;
        }

        private void BuildBunk(float x, Color steel)
        {
            const float z = -5.4f;
            foreach (float cornerX in new[] { -0.48f, 0.48f })
            foreach (float cornerZ in new[] { -0.99f, 0.99f })
                Box("Montant du lit superposé", new Vector3(x + cornerX, 0.9f, z + cornerZ), new Vector3(0.075f, 1.8f, 0.075f), steel, PrisonSurface.Metal);

            foreach (float height in new[] { 0.39f, 1.34f })
            {
                Box("Sommier", new Vector3(x, height, z), new Vector3(1, 0.13f, 2.1f), steel, PrisonSurface.Metal);
                Box("Matelas", new Vector3(x, height + 0.12f, z), new Vector3(0.91f, 0.13f, 1.98f), new Color(0.81f, 0.78f, 0.66f), PrisonSurface.Fabric);
                Box("Couverture", new Vector3(x, height + 0.20f, z + 0.24f), new Vector3(0.92f, 0.055f, 1.36f), new Color(0.29f, 0.42f, 0.46f), PrisonSurface.Fabric);
                Box("Oreiller", new Vector3(x, height + 0.22f, z - 0.71f), new Vector3(0.68f, 0.13f, 0.36f), new Color(0.8f, 0.79f, 0.72f), PrisonSurface.Fabric);
            }

            foreach (float offset in new[] { -0.48f, 0.48f })
                Box("Garde-corps", new Vector3(x + offset, 1.72f, z), new Vector3(0.055f, 0.06f, 2), steel, PrisonSurface.Metal);
            foreach (float offset in new[] { -0.22f, 0.22f })
                Box("Montant d’échelle", new Vector3(x + offset, 0.77f, z + 1.08f), new Vector3(0.055f, 1.54f, 0.06f), steel, PrisonSurface.Metal);
            for (int rung = 1; rung <= 5; rung++)
                Box("Barreau d’échelle", new Vector3(x, rung * 0.25f, z + 1.08f), new Vector3(0.45f, 0.045f, 0.065f), steel, PrisonSurface.Metal);
        }

        private void OpenDoor()
        {
            doorOpened = true;
            status = "La grille s’ouvre…";
        }

        private void BuildDoor(Color steel)
        {
            cellDoor = new GameObject("Grille coulissante — cellule 01");
            cellDoor.transform.SetParent(transform);
            cellDoor.transform.position = DoorPosition;
            doorBlocker = AddBarrier(DoorPosition, new Vector3(DoorWidth, DoorHeight, 0.18f));
            for (int bar = 0; bar < 8; bar++)
                DoorPart("Barreau de grille", new Vector3((bar - 3.5f) * DoorWidth / 8f, 0, 0), new Vector3(0.09f, DoorHeight, 0.1f), steel);
            DoorPart("Traverse haute", Vector3.up * (DoorHeight * 0.5f - 0.06f), new Vector3(DoorWidth, 0.12f, 0.13f), steel);
            DoorPart("Traverse basse", Vector3.down * (DoorHeight * 0.5f - 0.06f), new Vector3(DoorWidth, 0.12f, 0.13f), steel);
            DoorPart("Plaque de fermeture", new Vector3(0.61f, 0.06f, 0), new Vector3(0.34f, 0.34f, 0.19f), new Color(0.56f, 0.48f, 0.29f));
        }

        private void DoorPart(string name, Vector3 offset, Vector3 size, Color color)
        {
            GameObject part = Box(name, DoorPosition + offset, size, color, PrisonSurface.Metal);
            part.transform.SetParent(cellDoor.transform, true);
            part.GetComponent<Collider>().enabled = false;
        }

        private void BuildSanitaryCorner(Color steel)
        {
            Color enamel = new Color(0.78f, 0.81f, 0.78f);
            Box("Patère sanitaire", new Vector3(-7.86f, 1.03f, -4.1f), new Vector3(0.12f, 1.5f, 1.85f), enamel, PrisonSurface.Tile);
            Box("Lavabo", new Vector3(-7.34f, 0.88f, -3.7f), new Vector3(0.72f, 0.25f, 0.66f), enamel, PrisonSurface.Tile);
            Box("Cuve du lavabo", new Vector3(-7.3f, 1.01f, -3.7f), new Vector3(0.43f, 0.02f, 0.4f), steel, PrisonSurface.Metal);
            Box("Robinet", new Vector3(-7.64f, 1.03f, -3.7f), new Vector3(0.07f, 0.17f, 0.07f), steel, PrisonSurface.Metal);
            Box("WC", new Vector3(-7.19f, 0.38f, -4.72f), new Vector3(0.65f, 0.75f, 0.62f), enamel, PrisonSurface.Tile);
            Box("Assise", new Vector3(-7.13f, 0.78f, -4.72f), new Vector3(0.47f, 0.05f, 0.46f), steel, PrisonSurface.Metal);
        }

        private void BuildLighting()
        {
            Color cold = new Color(0.63f, 0.80f, 1f);
            Color warm = new Color(1f, 0.79f, 0.56f);
            BuildFixture("Néon cellule 01", new Vector3(-3.9f, 2.42f, -4.6f), cold, 2.3f, 5.2f, 31);
            BuildFixture("Néon cellule 02", new Vector3(3.9f, 2.42f, -4.6f), cold, 1.3f, 4.4f, 48);
            BuildFixture("Néon du couloir", new Vector3(-3.2f, 2.68f, -0.55f), cold, 2.2f, 6f, 72);
            BuildFixture("Néon du couloir", new Vector3(3.1f, 2.68f, 0.9f), cold, 1.7f, 5.5f, 95);
            BuildFixture("Éclairage buanderie", new Vector3(5.3f, 2.68f, 4.6f), warm, 2.45f, 6.1f);
        }

        private void BuildFixture(string name, Vector3 position, Color color, float intensity, float range, int flickerSeed = 0)
        {
            GameObject fixture = Box(name, position, new Vector3(1.3f, 0.12f, 0.29f),
                new Color(0.19f, 0.22f, 0.26f), PrisonSurface.Metal);
            fixture.GetComponent<Collider>().enabled = false;

            GameObject diffuser = Box("Diffuseur", position + Vector3.down * 0.075f,
                new Vector3(1.13f, 0.05f, 0.19f), color, PrisonSurface.Metal);
            diffuser.transform.SetParent(fixture.transform, true);
            diffuser.GetComponent<Collider>().enabled = false;
            Material glowMaterial = diffuser.GetComponent<Renderer>().material;
            glowMaterial.EnableKeyword("_EMISSION");
            glowMaterial.SetColor("_EmissionColor", color * 0.9f);

            var light = new GameObject("Lumière du luminaire").AddComponent<Light>();
            light.transform.SetParent(transform, false);
            light.transform.position = position + Vector3.down * 0.18f;
            light.transform.rotation = Quaternion.Euler(90, 0, 0);
            light.type = LightType.Spot;
            light.renderMode = LightRenderMode.ForcePixel;
            light.color = color;
            light.range = range;
            light.spotAngle = 111f;
            light.intensity = intensity;
            if (flickerSeed != 0)
                light.gameObject.AddComponent<PrisonLightFlicker>().Configure(light, glowMaterial, color, flickerSeed);
        }

        private void Work()
        {
            if (Time.time < nextShift)
            {
                status = "Le prochain panier arrive dans quelques secondes.";
                return;
            }

            prisoner.Carried.TryAddCash(10);
            nextShift = Time.time + 5f;
            status = "Travail terminé. Tu gagnes 10 jetons.";
        }

        private bool Near(Vector3 location)
        {
            return avatar != null && (avatar.transform.position - location).sqrMagnitude < 5.8f;
        }

        private void Follow()
        {
            Vector3 center = avatar.transform.position;
            if (admitted)
            {
                view.orthographic = false;
                view.fieldOfView = 55;
                view.transform.position = center + new Vector3(0, 5.4f, -3.8f);
                view.transform.LookAt(center + Vector3.forward * 0.65f);
            }
            else
            {
                view.orthographic = false;
                view.fieldOfView = portraitView ? 43 : 54;
                float distance = portraitView ? 1.35f : 2.28f;
                float horizontalShift = distance * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad) * view.aspect * 0.43f;
                Vector3 framing = center + new Vector3(horizontalShift, portraitView ? 0.39f : 0f, 0);
                view.transform.position = framing + new Vector3(0, portraitView ? 0.16f : 0.30f, distance);
                view.transform.LookAt(framing);
            }
        }

        private static float Axis(KeyCode negativeA, KeyCode negativeB, KeyCode negativeC, KeyCode positiveA, KeyCode positiveB, KeyCode positiveC = KeyCode.None)
        {
            bool negative = Held(negativeA) || Held(negativeB) || Held(negativeC);
            bool positive = Held(positiveA) || Held(positiveB) || Held(positiveC);
            return (positive ? 1 : 0) - (negative ? 1 : 0);
        }

        private static bool Held(KeyCode key)
        {
            return key != KeyCode.None && Input.GetKey(key);
        }

        private void AddBarredFront(float left, float right, Color steel)
        {
            float width = right - left;
            AddBarrier(new Vector3((left + right) * 0.5f, DoorHeight * 0.5f, FrontZ), new Vector3(width, DoorHeight, 0.16f));
            int count = Mathf.CeilToInt(width / 0.65f);
            for (int bar = 0; bar < count; bar++)
            {
                float x = left + (bar + 0.5f) * width / count;
                Box("Barreau", new Vector3(x, DoorHeight * 0.5f, FrontZ), new Vector3(0.09f, DoorHeight, 0.1f), steel, PrisonSurface.Metal)
                    .GetComponent<Collider>().enabled = false;
            }
        }

        private BoxCollider AddBarrier(Vector3 position, Vector3 size)
        {
            var barrier = new GameObject("Collision des barreaux");
            barrier.transform.SetParent(transform);
            barrier.transform.position = position;
            BoxCollider collider = barrier.AddComponent<BoxCollider>();
            collider.size = size;
            return collider;
        }

        private GameObject Box(string label, Vector3 position, Vector3 scale, Color color, PrisonSurface surface = PrisonSurface.Concrete)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = label;
            box.transform.SetParent(transform);
            box.transform.position = position;
            box.transform.localScale = scale;
            Texture2D texture;
            if (!textures.TryGetValue(surface, out texture))
            {
                texture = PrisonMaterials.Create(surface);
                textures.Add(surface, texture);
            }

            Material material = box.GetComponent<Renderer>().material;
            material.color = color;
            material.mainTexture = texture;
            float width = Mathf.Max(scale.x, scale.z);
            float height = scale.y < 0.5f ? Mathf.Min(scale.x, scale.z) : scale.y;
            material.mainTextureScale = new Vector2(Mathf.Max(1f, width), Mathf.Max(1f, height));
            material.SetFloat("_Glossiness", surface == PrisonSurface.Metal ? 0.48f : 0.09f);
            return box;
        }
    }
}
