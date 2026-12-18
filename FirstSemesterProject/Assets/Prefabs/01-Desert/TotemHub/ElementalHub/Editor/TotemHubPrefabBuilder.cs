using System.IO;
using UnityEditor;
using UnityEngine;

// Menu : Tools > Elemental Hub > Create TotemHub Prefab
// Règle les sprites (pivot, taille), construit toute la hiérarchie et enregistre le préfab.
public static class TotemHubPrefabBuilder
{
    private const string OutputFolder = "Assets/ElementalHub";
    private const string OutputName = "TotemHub.prefab";
    private const float PixelsPerUnit = 100f;   // ajuste si les totems sont trop grands/petits

    [MenuItem("Tools/Elemental Hub/Create TotemHub Prefab")]
    public static void Create()
    {
        Sprite earth = LoadSprite("totem_earth", true);
        Sprite water = LoadSprite("totem_water", true);
        Sprite fire  = LoadSprite("totem_fire", true);
        Sprite air   = LoadSprite("totem_air", true);
        Sprite key   = LoadSprite("key_fragment", false);

        var root = new GameObject("TotemHub");
        var hub = root.AddComponent<TotemHub>();

        // Positions de départ en croix autour du centre : à déplacer sur tes zones rouges
        var totems = new Totem[4];
        totems[0] = MakeTotem(root.transform, "Totem_Earth", Element.Earth, earth, new Vector3(0f, 3f, 0f));
        totems[1] = MakeTotem(root.transform, "Totem_Water", Element.Water, water, new Vector3(-3f, 0f, 0f));
        totems[2] = MakeTotem(root.transform, "Totem_Fire",  Element.Fire,  fire,  new Vector3(3f, 0f, 0f));
        totems[3] = MakeTotem(root.transform, "Totem_Air",   Element.Air,   air,   new Vector3(0f, -3f, 0f));

        // Fragment de clef (zone bleue = centre)
        var kf = new GameObject("KeyFragment");
        kf.transform.SetParent(root.transform, false);
        var ksr = kf.AddComponent<SpriteRenderer>();
        ksr.sprite = key;
        ksr.sortingOrder = 6;
        var circle = kf.AddComponent<CircleCollider2D>();   // avant KeyFragment (RequireComponent)
        circle.isTrigger = true;
        circle.radius = 0.45f;
        var frag = kf.AddComponent<KeyFragment>();
        frag.riseOffset = 0.5f;
        frag.shadowOffset = new Vector2(0f, -0.3f);

        // Cible suivie par la caméra de cinématique
        var target = new GameObject("CinematicTarget");
        target.transform.SetParent(root.transform, false);

        hub.totems = totems;
        hub.keyFragment = frag;
        hub.cinematicTarget = target.transform;

        if (!AssetDatabase.IsValidFolder(OutputFolder))
            AssetDatabase.CreateFolder("Assets", "ElementalHub");

        string path = OutputFolder + "/" + OutputName;
        PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        AssetDatabase.Refresh();

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        Selection.activeObject = prefab;
        EditorGUIUtility.PingObject(prefab);
        Debug.Log("TotemHub prefab créé : " + path + "\nIl reste à assigner Cinematic Camera et à brancher les onSolved des salles.");
    }

    private static Totem MakeTotem(Transform parent, string name, Element element, Sprite sprite, Vector3 localPos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 5;

        // Collider solide à la base (désactivé par le script tant que le totem n'est pas sorti)
        var box = go.AddComponent<BoxCollider2D>();
        float w = sprite != null ? sprite.bounds.size.x : 1.2f;
        box.size = new Vector2(w * 0.7f, 0.35f);
        box.offset = new Vector2(0f, 0.2f);

        var t = go.AddComponent<Totem>();
        t.element = element;
        return t;
    }

    private static Sprite LoadSprite(string fileName, bool bottomPivot)
    {
        foreach (string guid in AssetDatabase.FindAssets(fileName + " t:Texture2D"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(path) != fileName) continue;

            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.spritePixelsPerUnit = PixelsPerUnit;
                imp.mipmapEnabled = false;
                imp.alphaIsTransparency = true;
                imp.textureCompression = TextureImporterCompression.Uncompressed;

                var settings = new TextureImporterSettings();
                imp.ReadTextureSettings(settings);
                settings.spriteAlignment = (int)(bottomPivot ? SpriteAlignment.BottomCenter : SpriteAlignment.Center);
                settings.spritePivot = bottomPivot ? new Vector2(0.5f, 0f) : new Vector2(0.5f, 0.5f);
                imp.SetTextureSettings(settings);
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        Debug.LogWarning("Sprite introuvable : " + fileName + " (le préfab sera créé sans ce sprite)");
        return null;
    }
}
