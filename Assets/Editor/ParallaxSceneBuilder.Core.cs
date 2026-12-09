using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using ParallaxGame;

// ParallaxSceneBuilder (part 1: helpers, textures, materials, props)
// -----------------------------------------------------------------------------
// An EDITOR script that builds the "Parallax_ThreeRooms" scene. Run it from the
// menu:  Parallax > Build Three Rooms Scene
//
// It only ever works on the scene at ScenePath, and refuses to run on any other
// scene, so it can never change your other scenes. It creates new assets only
// (textures and materials under Assets/Art/ThreeRooms).
public static partial class ParallaxSceneBuilder
{
    const string ScenePath = "Assets/Scenes/Testing/Parallax_ThreeRooms.unity";
    const string ArtDir = "Assets/Art/ThreeRooms";
    const string MatDir = "Assets/Art/ThreeRooms/Materials";
    const string TexDir = "Assets/Art/ThreeRooms/Textures";
    const string ProfDir = "Assets/Art/ThreeRooms/Profiles";

    static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
    static PhysicsMaterial slideMat;
    static Texture2D softDotTex;
    static Transform worldRoot;

    // =========================================================================
    // Serialized-field helpers (the runtime scripts keep their settings private)
    // =========================================================================
    static SerializedProperty Prop(Object target, SerializedObject so, string field)
    {
        SerializedProperty p = so.FindProperty(field);
        if (p == null) Debug.LogError("Builder: field '" + field + "' not found on " + target.GetType().Name);
        return p;
    }

    static void SetObj(Object target, string field, Object value)
    {
        var so = new SerializedObject(target); var p = Prop(target, so, field);
        if (p != null) { p.objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
    }
    static void SetFloat(Object target, string field, float value)
    {
        var so = new SerializedObject(target); var p = Prop(target, so, field);
        if (p != null) { p.floatValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
    }
    static void SetInt(Object target, string field, int value)
    {
        var so = new SerializedObject(target); var p = Prop(target, so, field);
        if (p != null) { p.intValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
    }
    static void SetBool(Object target, string field, bool value)
    {
        var so = new SerializedObject(target); var p = Prop(target, so, field);
        if (p != null) { p.boolValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
    }
    static void SetStr(Object target, string field, string value)
    {
        var so = new SerializedObject(target); var p = Prop(target, so, field);
        if (p != null) { p.stringValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
    }
    static void SetVec3(Object target, string field, Vector3 value)
    {
        var so = new SerializedObject(target); var p = Prop(target, so, field);
        if (p != null) { p.vector3Value = value; so.ApplyModifiedPropertiesWithoutUndo(); }
    }
    static void SetColor(Object target, string field, Color value)
    {
        var so = new SerializedObject(target); var p = Prop(target, so, field);
        if (p != null) { p.colorValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
    }
    static void SetObjArray(Object target, string field, Object[] values)
    {
        var so = new SerializedObject(target); var p = Prop(target, so, field);
        if (p == null) return;
        p.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }
    static void SetFloatArray(Object target, string field, float[] values)
    {
        var so = new SerializedObject(target); var p = Prop(target, so, field);
        if (p == null) return;
        p.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).floatValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }
    static void SetStrArray(Object target, string field, string[] values)
    {
        var so = new SerializedObject(target); var p = Prop(target, so, field);
        if (p == null) return;
        p.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).stringValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // =========================================================================
    // Procedural textures (saved as PNG files, created only once)
    // =========================================================================
    static float Hash(float x, float y)
    {
        float h = Mathf.Sin(x * 127.1f + y * 311.7f) * 43758.5453f;
        return h - Mathf.Floor(h);
    }

    static float Fbm(float x, float y)
    {
        return Mathf.PerlinNoise(x, y) * 0.6f
             + Mathf.PerlinNoise(x * 2.1f + 7.3f, y * 2.1f + 3.1f) * 0.3f
             + Mathf.PerlinNoise(x * 4.3f + 1.7f, y * 4.3f + 9.2f) * 0.1f;
    }

    static Texture2D Tex(string texName, int size, System.Func<float, float, Color> pixel)
    {
        string path = TexDir + "/" + texName + ".png";
        Texture2D existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (existing != null) return existing;

        Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color32[] px = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Color c = pixel((x + 0.5f) / size, (y + 0.5f) / size);
                c.a = c.a > 0f ? c.a : 1f;
                px[y * size + x] = c;
            }
        }
        t.SetPixels32(px);
        string full = Path.GetFullPath(Path.Combine(Application.dataPath, "..", path));
        File.WriteAllBytes(full, t.EncodeToPNG());
        Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(path);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + child)) AssetDatabase.CreateFolder(parent, child);
    }

    static void EnsureFolders()
    {
        EnsureFolder("Assets", "Art");
        EnsureFolder("Assets/Art", "ThreeRooms");
        EnsureFolder(ArtDir, "Materials");
        EnsureFolder(ArtDir, "Textures");
        EnsureFolder(ArtDir, "Profiles");
        EnsureFolder(ArtDir, "Physics");
    }

    // =========================================================================
    // Materials
    // =========================================================================
    static Material Mat(string matName, Color color, Texture2D tex = null, float smooth = 0.2f,
                        float metal = 0f, Color? emission = null)
    {
        string path = MatDir + "/" + matName + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetColor("_BaseColor", color);
        m.SetTexture("_BaseMap", tex);
        m.SetFloat("_Smoothness", smooth);
        m.SetFloat("_Metallic", metal);
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", emission ?? Color.black);
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        EditorUtility.SetDirty(m);
        mats[matName] = m;
        return m;
    }

    static Material M(string matName)
    {
        Material m;
        if (!mats.TryGetValue(matName, out m))
        {
            Debug.LogError("Builder: missing material " + matName);
            return null;
        }
        return m;
    }

    // A copy of a textured material with its texture repeated tx x ty times.
    static Material Tiled(string baseName, float tx, float ty)
    {
        Material b = M(baseName);
        string n = baseName + "_" + Mathf.RoundToInt(tx * 10f) + "x" + Mathf.RoundToInt(ty * 10f);
        Material m;
        if (mats.TryGetValue(n, out m)) return m;

        string path = MatDir + "/" + n + ".mat";
        m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(b);
            AssetDatabase.CreateAsset(m, path);
        }
        m.CopyPropertiesFromMaterial(b);
        m.SetTextureScale("_BaseMap", new Vector2(tx, ty));
        EditorUtility.SetDirty(m);
        mats[n] = m;
        return m;
    }

    static void BuildMaterials()
    {
        Texture2D wood = Tex("tx_wood", 256, (u, v) =>
        {
            float lane = Mathf.Floor(v * 8f); float lv = v * 8f - lane;
            float joint = Hash(lane, 3.7f);
            float shade = 0.78f + 0.3f * Hash(lane, 9.1f);
            float grain = Mathf.PerlinNoise(u * 3f + lane * 11.3f, lv * 30f);
            float c = shade * (0.8f + 0.35f * grain);
            if (lv < 0.05f || lv > 0.97f || Mathf.Abs(u - joint) < 0.006f) c *= 0.35f;
            return new Color(0.50f * c, 0.33f * c, 0.19f * c, 1f);
        });

        Texture2D tile = Tex("tx_tile", 256, (u, v) =>
        {
            float tu = u * 4f, tv = v * 4f;
            int cu = Mathf.FloorToInt(tu), cv = Mathf.FloorToInt(tv);
            float fu = tu - cu, fv = tv - cv;
            float n = Fbm(u * 20f, v * 20f);
            float b = (((cu + cv) & 1) == 0 ? 0.46f : 0.36f) * (0.85f + 0.3f * n);
            if (fu < 0.03f || fu > 0.97f || fv < 0.03f || fv > 0.97f) b = 0.12f;
            return new Color(b * 0.95f, b, b * 1.1f, 1f);
        });

        Texture2D brick = Tex("tx_brick", 256, (u, v) =>
        {
            float rows = 8f; float row = Mathf.Floor(v * rows); float rv = v * rows - row;
            float uu = u * 4f + (((int)row & 1) == 0 ? 0f : 0.5f);
            float col = Mathf.Floor(uu); float cu = uu - col;
            float n = Fbm(u * 15f, v * 15f);
            if (rv < 0.12f || cu < 0.06f) { float m = 0.28f * (0.8f + 0.4f * n); return new Color(m, m * 0.97f, m * 0.9f, 1f); }
            float b = (0.8f + 0.35f * Hash(row, col)) * (0.8f + 0.4f * n);
            return new Color(0.46f * b, 0.2f * b, 0.15f * b, 1f);
        });

        Texture2D plaster = Tex("tx_plaster_v2", 256, (u, v) =>
        {
            float c = 0.60f + 0.14f * Fbm(u * 8f, v * 8f) + 0.05f * Fbm(u * 40f + 3f, v * 40f + 7f);
            return new Color(c, c * 0.95f, c * 0.86f, 1f);
        });

        Texture2D grate = Tex("tx_grate", 256, (u, v) =>
        {
            float gu = u * 8f, gv = v * 8f;
            float fu = gu - Mathf.Floor(gu), fv = gv - Mathf.Floor(gv);
            if (fu < 0.22f || fv < 0.22f) { float b = 0.30f + 0.12f * Fbm(u * 30f, v * 30f); return new Color(b, b * 1.02f, b * 1.08f, 1f); }
            return new Color(0.02f, 0.02f, 0.03f, 1f);
        });

        Texture2D rug = Tex("tx_rug", 256, (u, v) =>
        {
            float d = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
            float n = Fbm(u * 40f, v * 40f) * 0.2f;
            Color c;
            if (d < 0.04f) c = new Color(0.75f, 0.58f, 0.2f);
            else if (d < 0.09f) c = new Color(0.35f, 0.06f, 0.08f);
            else if (d < 0.16f) c = ((Mathf.FloorToInt(u * 32f) + Mathf.FloorToInt(v * 32f)) & 1) == 0 ? new Color(0.82f, 0.72f, 0.5f) : new Color(0.4f, 0.08f, 0.1f);
            else
            {
                float dia = Mathf.Abs(Mathf.Repeat(u * 6f, 1f) - 0.5f) + Mathf.Abs(Mathf.Repeat(v * 6f, 1f) - 0.5f);
                c = dia < 0.28f ? new Color(0.78f, 0.62f, 0.28f) : new Color(0.5f, 0.1f, 0.12f);
            }
            c = c * (0.85f + n); c.a = 1f; return c;
        });

        Texture2D stone = Tex("tx_stone", 256, (u, v) =>
        {
            float c = 0.28f + 0.22f * Fbm(u * 8f, v * 8f) + 0.08f * Fbm(u * 32f + 5f, v * 32f + 2f);
            return new Color(c, c * 1.02f, c * 1.08f, 1f);
        });

        Texture2D crate = Tex("tx_crate", 256, (u, v) =>
        {
            float edge = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
            float lane = Mathf.Floor(v * 6f);
            float c = 0.8f + 0.3f * Mathf.PerlinNoise(u * 3f + lane * 7f, (v * 6f - lane) * 30f);
            Color col = new Color(0.55f * c, 0.37f * c, 0.2f * c, 1f);
            bool frame = edge < 0.09f;
            bool brace = Mathf.Abs(u - v) < 0.05f || Mathf.Abs(u - (1f - v)) < 0.05f;
            if (frame || brace) col = new Color(0.34f * c, 0.21f * c, 0.11f * c, 1f);
            if (edge < 0.012f) col = col * 0.5f;
            col.a = 1f; return col;
        });

        Texture2D metal = Tex("tx_metal", 256, (u, v) =>
        {
            float c = 0.28f + 0.14f * Fbm(u * 10f, v * 10f);
            float pu = u * 2f, pv = v * 2f;
            float fu = pu - Mathf.Floor(pu), fv = pv - Mathf.Floor(pv);
            if (fu < 0.015f || fv < 0.015f) c *= 0.45f;
            float ru = Mathf.Repeat(u * 8f, 1f) - 0.5f, rv = Mathf.Repeat(v * 8f, 1f) - 0.5f;
            if (ru * ru + rv * rv < 0.006f && (fu < 0.12f || fu > 0.88f || fv < 0.12f || fv > 0.88f)) c += 0.18f;
            return new Color(c * 0.95f, c, c * 1.08f, 1f);
        });

        softDotTex = Tex("tx_softdot", 64, (u, v) =>
        {
            float d = Mathf.Sqrt((u - 0.5f) * (u - 0.5f) + (v - 0.5f) * (v - 0.5f)) * 2f;
            float a = Mathf.Clamp01(1f - d); a = a * a * (3f - 2f * a);
            return new Color(1f, 1f, 1f, Mathf.Max(a, 0.0001f));
        });

        // --- surfaces ---
        Mat("floorWood", Color.white, wood, 0.25f);
        Mat("floorTile", Color.white, tile, 0.45f);
        Mat("floorGrate", Color.white, grate, 0.5f, 0.6f);
        Mat("wallPlaster", new Color(0.8f, 0.76f, 0.7f), plaster, 0.1f);
        Mat("wallBrick", Color.white, brick, 0.1f);
        Mat("stone", Color.white, stone, 0.15f);
        Mat("stoneDark", new Color(0.45f, 0.45f, 0.5f), stone, 0.1f);
        Mat("rug", Color.white, rug, 0.05f);
        Mat("crate", Color.white, crate, 0.15f);
        Mat("plank", new Color(1.1f, 0.95f, 0.8f), wood, 0.2f);
        Mat("metalPanel", Color.white, metal, 0.5f, 0.8f);

        // --- plain colours ---
        Mat("woodDark", new Color(0.22f, 0.13f, 0.08f), null, 0.3f);
        Mat("woodLight", new Color(0.5f, 0.34f, 0.2f), null, 0.3f);
        Mat("trim", new Color(0.3f, 0.19f, 0.11f), null, 0.3f);
        Mat("iron", new Color(0.18f, 0.18f, 0.21f), null, 0.55f, 0.9f);
        Mat("ironLight", new Color(0.34f, 0.35f, 0.4f), null, 0.5f, 0.9f);
        Mat("brass", new Color(0.75f, 0.58f, 0.22f), null, 0.65f, 1f);
        Mat("copper", new Color(0.72f, 0.4f, 0.22f), null, 0.6f, 1f);
        Mat("rust", new Color(0.4f, 0.2f, 0.1f), null, 0.2f, 0.5f);
        Mat("cloth", new Color(0.5f, 0.08f, 0.1f), null, 0.05f);
        Mat("clothBlue", new Color(0.12f, 0.16f, 0.4f), null, 0.05f);
        Mat("leather", new Color(0.3f, 0.12f, 0.08f), null, 0.3f);
        Mat("candle", new Color(0.9f, 0.86f, 0.72f), null, 0.2f);
        Mat("void", new Color(0.015f, 0.015f, 0.025f), null, 0f);
        Mat("water", new Color(0.03f, 0.17f, 0.21f), null, 0.92f, 0.25f, new Color(0.02f, 0.14f, 0.18f));
        Mat("hazard", new Color(0.85f, 0.65f, 0.05f), null, 0.3f);
        Mat("black", new Color(0.03f, 0.03f, 0.035f), null, 0.3f);
        Mat("book1", new Color(0.45f, 0.1f, 0.1f), null, 0.3f);
        Mat("book2", new Color(0.12f, 0.25f, 0.4f), null, 0.3f);
        Mat("book3", new Color(0.15f, 0.35f, 0.2f), null, 0.3f);
        Mat("book4", new Color(0.55f, 0.4f, 0.15f), null, 0.3f);
        Mat("book5", new Color(0.3f, 0.15f, 0.35f), null, 0.3f);
        Mat("book6", new Color(0.6f, 0.55f, 0.45f), null, 0.3f);

        // --- glowing materials ---
        Mat("glowWarm", new Color(0.3f, 0.22f, 0.1f), null, 0.2f, 0f, new Color(2.4f, 1.5f, 0.6f));
        Mat("glowFire", new Color(0.4f, 0.12f, 0.02f), null, 0.1f, 0f, new Color(3.2f, 1.1f, 0.2f));
        Mat("glowMoon", new Color(0.2f, 0.28f, 0.4f), null, 0.4f, 0f, new Color(0.5f, 0.8f, 1.6f));
        Mat("glowCyan", new Color(0.1f, 0.3f, 0.35f), null, 0.3f, 0f, new Color(0.3f, 2.2f, 2.6f));
        Mat("glowAnchor", new Color(0.7f, 0.82f, 0.9f), null, 0.4f, 0f, new Color(1.5f, 2.3f, 3.0f));
        Mat("glowViolet", new Color(0.25f, 0.12f, 0.4f), null, 0.3f, 0f, new Color(1.5f, 0.7f, 3f));
        Mat("glowGreen", new Color(0.1f, 0.4f, 0.15f), null, 0.3f, 0f, new Color(0.3f, 2.6f, 0.6f));
        Mat("glowRed", new Color(0.4f, 0.08f, 0.06f), null, 0.3f, 0f, new Color(2.6f, 0.25f, 0.18f));
        Mat("glowRedDim", new Color(0.2f, 0.05f, 0.04f), null, 0.3f, 0f, new Color(0.9f, 0.1f, 0.08f));
        Mat("glowDay", new Color(1f, 1f, 0.95f), null, 0f, 0f, new Color(4f, 3.8f, 3.2f));
        Mat("cableOff", new Color(0.08f, 0.08f, 0.1f), null, 0.3f, 0f, new Color(0.05f, 0.08f, 0.14f));
        Mat("cableOn", new Color(0.1f, 0.3f, 0.35f), null, 0.3f, 0f, new Color(0.4f, 2.4f, 3f));

        // --- effects materials (unlit sprites) ---
        Material particle = new Material(Shader.Find("Sprites/Default"));
        string pp = MatDir + "/fxParticle.mat";
        Material existingP = AssetDatabase.LoadAssetAtPath<Material>(pp);
        if (existingP == null) { AssetDatabase.CreateAsset(particle, pp); existingP = particle; }
        existingP.SetTexture("_MainTex", softDotTex);
        mats["fxParticle"] = existingP;

        string lp = MatDir + "/fxLine.mat";
        Material existingL = AssetDatabase.LoadAssetAtPath<Material>(lp);
        if (existingL == null) { existingL = new Material(Shader.Find("Sprites/Default")); AssetDatabase.CreateAsset(existingL, lp); }
        mats["fxLine"] = existingL;

        // --- physics material for pushable things ---
        string sp = ArtDir + "/Physics/CrateFriction.asset";
        slideMat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(sp);
        if (slideMat == null)
        {
            slideMat = new PhysicsMaterial("CrateFriction");
            AssetDatabase.CreateAsset(slideMat, sp);
        }
        slideMat.dynamicFriction = 0.55f; slideMat.staticFriction = 0.7f; slideMat.bounciness = 0f;
        EditorUtility.SetDirty(slideMat);

        AssetDatabase.SaveAssets();
    }

    // =========================================================================
    // Primitive helpers
    // =========================================================================
    static Transform Group(Transform parent, string groupName)
    {
        GameObject g = new GameObject(groupName);
        g.transform.SetParent(parent, false);
        return g.transform;
    }

    static GameObject Prim(PrimitiveType type, Transform parent, string primName, Vector3 pos, Vector3 scale,
                           Material mat, Vector3 euler, bool collider)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        g.name = primName;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localEulerAngles = euler;
        g.transform.localScale = scale;
        if (mat != null) g.GetComponent<Renderer>().sharedMaterial = mat;
        if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
        return g;
    }

    // Cube centred at (x,y,z) with size (sx,sy,sz).
    static GameObject Box(Transform p, string n, float x, float y, float z, float sx, float sy, float sz, Material m, bool col = true)
    {
        return Prim(PrimitiveType.Cube, p, n, new Vector3(x, y, z), new Vector3(sx, sy, sz), m, Vector3.zero, col);
    }

    static GameObject BoxR(Transform p, string n, float x, float y, float z, float sx, float sy, float sz, Material m, float rx, float ry, float rz, bool col = true)
    {
        return Prim(PrimitiveType.Cube, p, n, new Vector3(x, y, z), new Vector3(sx, sy, sz), m, new Vector3(rx, ry, rz), col);
    }

    // Cylinder with its axis along local Y (diameter d, height h).
    static GameObject Cyl(Transform p, string n, float x, float y, float z, float d, float h, Material m, float rx = 0, float ry = 0, float rz = 0, bool col = true)
    {
        return Prim(PrimitiveType.Cylinder, p, n, new Vector3(x, y, z), new Vector3(d, h * 0.5f, d), m, new Vector3(rx, ry, rz), col);
    }

    static GameObject Sph(Transform p, string n, float x, float y, float z, float d, Material m, bool col = false)
    {
        return Prim(PrimitiveType.Sphere, p, n, new Vector3(x, y, z), new Vector3(d, d, d), m, Vector3.zero, col);
    }

    static Light Lamp(Transform p, string n, Vector3 pos, Color color, float intensity, float range, bool flicker = false)
    {
        GameObject g = new GameObject(n);
        g.transform.SetParent(p, false);
        g.transform.localPosition = pos;
        Light l = g.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.intensity = intensity;
        l.range = range;
        l.shadows = LightShadows.None;
        if (flicker) g.AddComponent<FlickerDecor>();
        return l;
    }

    // =========================================================================
    // Particle helpers (ambient effects that live in the scene)
    // =========================================================================
    static ParticleSystem Particles(Transform parent, string n, Vector3 pos, Vector3 area, Color color,
                                    float size, float lifetime, float rate, Vector3 velocity)
    {
        GameObject go = new GameObject(n);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = true;
        main.playOnAwake = true;
        main.startLifetime = lifetime;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
        main.startColor = color;
        main.maxParticles = 400;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = rate;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = area;

        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = velocity.x; vel.y = velocity.y; vel.z = velocity.z;

        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
        var col = ps.colorOverLifetime; col.enabled = true; col.color = g;

        var rend = go.GetComponent<ParticleSystemRenderer>();
        rend.sharedMaterial = M("fxParticle");
        rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        ps.Play();
        return ps;
    }

    static void Dust(Transform p, Vector3 pos, Vector3 area)
    {
        Particles(p, "Dust", pos, area, new Color(0.9f, 0.85f, 0.75f, 0.35f), 0.08f, 6f, 6f, new Vector3(0.03f, 0.05f, 0.02f));
    }
    static void Embers(Transform p, Vector3 pos, Vector3 area)
    {
        Particles(p, "Embers", pos, area, new Color(1f, 0.55f, 0.15f, 0.95f), 0.07f, 1.6f, 9f, new Vector3(0f, 0.9f, 0f));
    }
    static void Steam(Transform p, Vector3 pos)
    {
        Particles(p, "Steam", pos, new Vector3(0.3f, 0.1f, 0.3f), new Color(0.85f, 0.9f, 0.95f, 0.35f), 0.55f, 1.8f, 7f, new Vector3(0f, 1.6f, 0f));
    }
    static void Mist(Transform p, Vector3 pos, Vector3 area)
    {
        Particles(p, "Mist", pos, area, new Color(0.55f, 0.35f, 1f, 0.35f), 0.9f, 4f, 7f, new Vector3(0f, 0.8f, 0f));
    }

    // =========================================================================
    // Physics props
    // =========================================================================
    static GameObject Crate(Transform p, string n, Vector3 pos, float fallY)
    {
        GameObject g = Box(p, n, pos.x, pos.y, pos.z, 1f, 1f, 1f, M("crate"));
        Rigidbody rb = g.AddComponent<Rigidbody>();
        rb.mass = 6f;
        rb.linearDamping = 2.5f;
        rb.angularDamping = 2f;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        g.GetComponent<BoxCollider>().sharedMaterial = slideMat;

        RewindBody rw = g.AddComponent<RewindBody>();
        SetBool(rw, "respawnWhenFallen", true);
        SetFloat(rw, "fallY", fallY);
        return g;
    }

    // Decorative (non-moving) crate.
    static void StaticCrate(Transform p, float x, float y, float z, float yaw = 0f, float size = 1f)
    {
        BoxR(p, "Crate", x, y, z, size, size, size, M("crate"), 0, yaw, 0);
    }

    static void Barrel(Transform p, float x, float z, float height = 1.1f)
    {
        Transform t = Group(p, "Barrel"); t.localPosition = new Vector3(x, 0f, z);
        Cyl(t, "Body", 0, height * 0.5f, 0, 0.8f, height, M("woodLight"));
        Cyl(t, "BandLow", 0, height * 0.22f, 0, 0.84f, 0.08f, M("iron"), 0, 0, 0, false);
        Cyl(t, "BandHigh", 0, height * 0.78f, 0, 0.84f, 0.08f, M("iron"), 0, 0, 0, false);
    }

    // =========================================================================
    // Furniture and set dressing
    // =========================================================================
    static void Bookshelf(Transform p, float x, float z, float yaw, float width = 3f, float height = 3.4f)
    {
        Transform t = Group(p, "Bookshelf"); t.localPosition = new Vector3(x, 0f, z); t.localEulerAngles = new Vector3(0f, yaw, 0f);
        float depth = 0.7f;
        Box(t, "Back", 0, height / 2, -depth / 2 + 0.03f, width, height, 0.06f, M("woodDark"));
        Box(t, "SideL", -width / 2 + 0.05f, height / 2, 0, 0.1f, height, depth, M("trim"));
        Box(t, "SideR", width / 2 - 0.05f, height / 2, 0, 0.1f, height, depth, M("trim"));
        Box(t, "Top", 0, height - 0.04f, 0, width, 0.1f, depth + 0.1f, M("trim"));
        int shelves = 5;
        for (int s = 0; s < shelves; s++)
        {
            float y = 0.12f + s * ((height - 0.3f) / (shelves - 1));
            Box(t, "Shelf" + s, 0, y, 0, width - 0.1f, 0.06f, depth - 0.05f, M("trim"));
            if (s == shelves - 1) continue;

            // Books fill most of each shelf.
            float cx = -width / 2 + 0.2f;
            int bi = 0;
            while (cx < width / 2 - 0.3f)
            {
                float bw = 0.07f + Hash(s * 13 + bi, x + z) * 0.1f;
                float bh = 0.34f + Hash(bi * 3 + s, z) * 0.18f;
                if (Hash(bi, s + x) < 0.1f) { cx += 0.3f; bi++; continue; }   // gaps
                string mat = "book" + (1 + Mathf.FloorToInt(Hash(bi + s * 7, x) * 6f) % 6);
                Box(t, "Book", cx + bw / 2, y + 0.03f + bh / 2, 0.02f, bw, bh, 0.42f, M(mat), false);
                cx += bw + 0.012f;
                bi++;
            }
        }
    }

    static void Desk(Transform p, float x, float z, float yaw)
    {
        Transform t = Group(p, "Desk"); t.localPosition = new Vector3(x, 0, z); t.localEulerAngles = new Vector3(0, yaw, 0);
        Box(t, "Top", 0, 0.82f, 0, 2.4f, 0.1f, 1.1f, M("woodLight"));
        Box(t, "Drawer", 0.7f, 0.58f, 0, 0.9f, 0.34f, 1.0f, M("trim"));
        Box(t, "LegA", -1.1f, 0.39f, 0.45f, 0.12f, 0.78f, 0.12f, M("trim"));
        Box(t, "LegB", -1.1f, 0.39f, -0.45f, 0.12f, 0.78f, 0.12f, M("trim"));
        Box(t, "Panel", -0.2f, 0.39f, -0.5f, 1.8f, 0.7f, 0.05f, M("trim"));
        // Lamp, papers, book.
        Cyl(t, "LampBase", -0.7f, 0.9f, 0.1f, 0.22f, 0.05f, M("brass"), 0, 0, 0, false);
        Cyl(t, "LampPole", -0.7f, 1.12f, 0.1f, 0.05f, 0.42f, M("brass"), 0, 0, 0, false);
        Sph(t, "LampBulb", -0.7f, 1.38f, 0.1f, 0.26f, M("glowWarm"));
        Lamp(t, "LampLight", new Vector3(-0.7f, 1.4f, 0.1f), new Color(1f, 0.75f, 0.45f), 2.2f, 6f, true);
        BoxR(t, "Paper", 0.2f, 0.875f, 0.15f, 0.5f, 0.01f, 0.36f, M("candle"), 0, 14, 0, false);
        BoxR(t, "Paper2", 0.35f, 0.88f, -0.2f, 0.5f, 0.01f, 0.36f, M("candle"), 0, -8, 0, false);
        BoxR(t, "Book", 0.8f, 0.9f, 0.25f, 0.3f, 0.06f, 0.22f, M("book1"), 0, 25, 0, false);
    }

    static void Chair(Transform p, float x, float z, float yaw)
    {
        Transform t = Group(p, "Chair"); t.localPosition = new Vector3(x, 0, z); t.localEulerAngles = new Vector3(0, yaw, 0);
        Box(t, "Seat", 0, 0.5f, 0, 0.6f, 0.08f, 0.6f, M("leather"));
        Box(t, "Back", 0, 0.95f, -0.28f, 0.6f, 0.85f, 0.07f, M("leather"));
        for (int i = 0; i < 4; i++)
        {
            float lx = (i % 2 == 0 ? -1 : 1) * 0.26f, lz = (i < 2 ? -1 : 1) * 0.26f;
            Box(t, "Leg", lx, 0.25f, lz, 0.07f, 0.5f, 0.07f, M("trim"));
        }
    }

    static void Armchair(Transform p, float x, float z, float yaw)
    {
        Transform t = Group(p, "Armchair"); t.localPosition = new Vector3(x, 0, z); t.localEulerAngles = new Vector3(0, yaw, 0);
        Box(t, "Base", 0, 0.3f, 0, 1.3f, 0.5f, 1.2f, M("cloth"));
        Box(t, "Back", 0, 0.95f, -0.5f, 1.3f, 1.1f, 0.3f, M("cloth"));
        Box(t, "ArmL", -0.6f, 0.65f, 0, 0.22f, 0.5f, 1.1f, M("cloth"));
        Box(t, "ArmR", 0.6f, 0.65f, 0, 0.22f, 0.5f, 1.1f, M("cloth"));
        Box(t, "Cushion", 0, 0.62f, 0.05f, 0.9f, 0.14f, 0.85f, M("clothBlue"), false);
    }

    static void Candle(Transform p, float x, float y, float z, float intensity = 1.6f)
    {
        Cyl(p, "Candle", x, y + 0.12f, z, 0.07f, 0.24f, M("candle"), 0, 0, 0, false);
        Sph(p, "Flame", x, y + 0.29f, z, 0.08f, M("glowFire"));
        Lamp(p, "CandleLight", new Vector3(x, y + 0.4f, z), new Color(1f, 0.7f, 0.35f), intensity, 4.5f, true);
    }

    static void Chandelier(Transform p, float x, float y, float z, float radius = 1f)
    {
        Transform t = Group(p, "Chandelier"); t.localPosition = new Vector3(x, y, z);
        Cyl(t, "Ring", 0, 0, 0, radius * 2f, 0.08f, M("brass"), 0, 0, 0, false);
        Cyl(t, "Hub", 0, 0.15f, 0, 0.25f, 0.4f, M("brass"), 0, 0, 0, false);
        Cyl(t, "Chain", 0, 1.0f, 0, 0.04f, 1.6f, M("iron"), 0, 0, 0, false);
        for (int i = 0; i < 6; i++)
        {
            float a = i / 6f * Mathf.PI * 2f;
            float cx = Mathf.Cos(a) * radius, cz = Mathf.Sin(a) * radius;
            Cyl(t, "Candle", cx, 0.16f, cz, 0.07f, 0.24f, M("candle"), 0, 0, 0, false);
            Sph(t, "Flame", cx, 0.34f, cz, 0.08f, M("glowFire"));
        }
        Lamp(t, "ChandelierLight", new Vector3(0, -0.3f, 0), new Color(1f, 0.75f, 0.45f), 4f, 11f, true);
    }

    static void Pillar(Transform p, float x, float z, float height = 3.6f, float d = 0.9f, bool broken = false)
    {
        Transform t = Group(p, "Pillar"); t.localPosition = new Vector3(x, 0, z);
        Cyl(t, "Base", 0, 0.15f, 0, d * 1.35f, 0.3f, M("stoneDark"));
        Cyl(t, "Shaft", 0, 0.3f + (height - 0.6f) / 2f, 0, d, height - 0.6f, M("stone"));
        if (!broken)
        {
            Cyl(t, "Cap", 0, height - 0.15f, 0, d * 1.35f, 0.3f, M("stoneDark"));
        }
        else
        {
            BoxR(t, "Chunk", 0.6f, 0.2f, 0.4f, 0.5f, 0.4f, 0.5f, M("stone"), 12, 30, 8);
        }
    }

    static void Brazier(Transform p, float x, float z)
    {
        Transform t = Group(p, "Brazier"); t.localPosition = new Vector3(x, 0, z);
        Cyl(t, "Stand", 0, 0.5f, 0, 0.12f, 1.0f, M("iron"), 0, 0, 0, false);
        Cyl(t, "Bowl", 0, 1.05f, 0, 0.7f, 0.22f, M("iron"), 0, 0, 0, false);
        Box(t, "Fire", 0, 1.22f, 0, 0.5f, 0.2f, 0.5f, M("glowFire"), false);
        Lamp(t, "FireLight", new Vector3(0, 1.6f, 0), new Color(1f, 0.55f, 0.2f), 3.2f, 8f, true);
        Embers(t, new Vector3(0, 1.3f, 0), new Vector3(0.4f, 0.1f, 0.4f));
    }

    static void Gear(Transform p, string n, float x, float y, float z, float diameter, float rx, float ry, float rz,
                     float speed, Material mat, int teeth = 12)
    {
        Transform t = Group(p, n); t.localPosition = new Vector3(x, y, z); t.localEulerAngles = new Vector3(rx, ry, rz);
        Cyl(t, "Disc", 0, 0, 0, diameter, 0.35f, mat, 0, 0, 0, false);
        Cyl(t, "Hub", 0, 0, 0, diameter * 0.3f, 0.5f, M("brass"), 0, 0, 0, false);
        for (int i = 0; i < teeth; i++)
        {
            float a = i / (float)teeth * 360f;
            Transform tooth = Prim(PrimitiveType.Cube, t, "Tooth", Vector3.zero, new Vector3(diameter * 0.16f, 0.35f, diameter * 0.16f), mat, Vector3.zero, false).transform;
            tooth.localPosition = Quaternion.Euler(0, a, 0) * new Vector3(0, 0, diameter * 0.5f);
            tooth.localRotation = Quaternion.Euler(0, a, 0);
        }
        // spokes
        for (int i = 0; i < 4; i++)
        {
            Prim(PrimitiveType.Cube, t, "Spoke", Vector3.zero, new Vector3(diameter * 0.9f, 0.4f, diameter * 0.07f), M("ironLight"), new Vector3(0, i * 45f, 0), false);
        }
        SpinDecor s = t.gameObject.AddComponent<SpinDecor>();
        SetVec3(s, "axis", Vector3.up);
        SetFloat(s, "degreesPerSecond", speed);
    }

    // A horizontal or vertical pipe between two points.
    static void Pipe(Transform p, Vector3 a, Vector3 b, float diameter, Material mat)
    {
        Vector3 mid = (a + b) / 2f;
        Vector3 dir = b - a;
        GameObject g = Prim(PrimitiveType.Cylinder, p, "Pipe", mid, new Vector3(diameter, dir.magnitude / 2f, diameter), mat, Vector3.zero, false);
        g.transform.rotation = Quaternion.FromToRotation(Vector3.up, dir.normalized);
        Sph(p, "Joint", a.x, a.y, a.z, diameter * 1.25f, mat);
        Sph(p, "Joint", b.x, b.y, b.z, diameter * 1.25f, mat);
    }
}
