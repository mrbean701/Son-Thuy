using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Dựng nhân vật 3D low-poly Sơn Tinh từ tỉ lệ concept art (turnaround sheet).
/// Mesh là tham số (tube/loft) và được lưu thành asset để prefab giữ được tham chiếu.
/// </summary>
public static class SonTinhBuilder
{
    const string MaterialDir = "Assets/Materials/Char";
    const string MeshDir = "Assets/Meshes/Char";
    const string PrefabPath = "Assets/Prefabs/Char_SonTinh_3D.prefab";
    const string RenderPath = "Assets/Screenshots/sontinh3d_turnaround.png";

    // ---------- helpers ----------

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int slash = path.LastIndexOf('/');
        string parent = path.Substring(0, slash);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, path.Substring(slash + 1));
    }

    static Material MakeMaterial(string name, Color color, float smoothness)
    {
        EnsureFolder(MaterialDir);
        string path = MaterialDir + "/" + name + ".mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var mat = new Material(shader);
        mat.name = name;
        mat.color = color;
        mat.SetFloat("_Smoothness", smoothness);
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static Mesh BuildTube(string name, Vector3[] spine, float[] radiusX, float[] radiusZ, int sides)
    {
        EnsureFolder(MeshDir);
        var verts = new List<Vector3>();
        var tris = new List<int>();
        int rings = spine.Length;

        for (int i = 0; i < rings; i++)
        {
            for (int s = 0; s < sides; s++)
            {
                float a = (float)(Math.PI * 2.0 * s / sides);
                verts.Add(new Vector3(
                    spine[i].x + (float)Math.Cos(a) * radiusX[i],
                    spine[i].y,
                    spine[i].z + (float)Math.Sin(a) * radiusZ[i]));
            }
        }

        for (int i = 0; i < rings - 1; i++)
        {
            for (int s = 0; s < sides; s++)
            {
                int a0 = i * sides + s;
                int a1 = i * sides + (s + 1) % sides;
                int b0 = (i + 1) * sides + s;
                int b1 = (i + 1) * sides + (s + 1) % sides;
                tris.Add(a0); tris.Add(b0); tris.Add(a1);
                tris.Add(a1); tris.Add(b0); tris.Add(b1);
            }
        }

        int bottomCenter = verts.Count;
        verts.Add(spine[0]);
        for (int s = 0; s < sides; s++) { tris.Add(bottomCenter); tris.Add(s); tris.Add((s + 1) % sides); }

        int topCenter = verts.Count;
        verts.Add(spine[rings - 1]);
        int topStart = (rings - 1) * sides;
        for (int s = 0; s < sides; s++) { tris.Add(topCenter); tris.Add(topStart + (s + 1) % sides); tris.Add(topStart + s); }

        var mesh = new Mesh { name = name };
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        string path = MeshDir + "/" + name + ".asset";
        var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null)
        {
            existing.Clear();
            existing.name = name;
            existing.SetVertices(verts);
            existing.SetTriangles(tris, 0);
            existing.RecalculateNormals();
            existing.RecalculateBounds();
            EditorUtility.SetDirty(existing);
            return existing;
        }
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    static GameObject AddMeshPart(Transform parent, string name, Mesh mesh, Material mat, Vector3 localPos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        return go;
    }

    static GameObject Primitive(Transform parent, PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material mat)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        var col = go.GetComponent<Collider>();
        if (col != null) UnityEngine.Object.DestroyImmediate(col);
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        return go;
    }

    // ---------- build ----------

    public static string BuildAll()
    {
        var skin = MakeMaterial("ST_Skin", new Color(0.788f, 0.545f, 0.384f), 0.12f);
        var hair = MakeMaterial("ST_Hair", new Color(0.106f, 0.102f, 0.133f), 0.10f);
        var teal = MakeMaterial("ST_Teal", new Color(0.184f, 0.561f, 0.525f), 0.20f);
        var bronze = MakeMaterial("ST_Bronze", new Color(0.725f, 0.541f, 0.294f), 0.45f);
        var cloth = MakeMaterial("ST_Cloth", new Color(0.420f, 0.353f, 0.282f), 0.08f);
        var jade = MakeMaterial("ST_Jade", new Color(0.435f, 0.663f, 0.561f), 0.55f);

        var root = new GameObject("Char_SonTinh_3D");
        var t = root.transform;

        // thân + cổ
        AddMeshPart(t, "Torso", BuildTube("ST_Torso",
            new[] { new Vector3(0, 1.05f, 0), new Vector3(0, 1.25f, 0), new Vector3(0, 1.52f, 0), new Vector3(0, 1.68f, 0), new Vector3(0, 1.78f, 0) },
            new[] { 0.190f, 0.170f, 0.210f, 0.250f, 0.230f },
            new[] { 0.130f, 0.120f, 0.150f, 0.170f, 0.150f }, 14), skin, Vector3.zero);

        AddMeshPart(t, "Neck", BuildTube("ST_Neck",
            new[] { new Vector3(0, 1.74f, 0), new Vector3(0, 1.87f, 0) },
            new[] { 0.075f, 0.070f }, new[] { 0.075f, 0.070f }, 10), skin, Vector3.zero);

        // váy vảy teal + đai đồng
        AddMeshPart(t, "Skirt", BuildTube("ST_Skirt",
            new[] { new Vector3(0, 1.12f, 0), new Vector3(0, 0.90f, 0), new Vector3(0, 0.64f, 0) },
            new[] { 0.205f, 0.260f, 0.300f }, new[] { 0.150f, 0.200f, 0.240f }, 14), teal, Vector3.zero);

        AddMeshPart(t, "Sash", BuildTube("ST_Sash",
            new[] { new Vector3(0, 1.19f, 0), new Vector3(0, 1.10f, 0) },
            new[] { 0.218f, 0.218f }, new[] { 0.163f, 0.163f }, 14), bronze, Vector3.zero);

        // đầu, tóc, búi tóc
        Primitive(t, PrimitiveType.Sphere, "Head", new Vector3(0, 1.99f, 0), new Vector3(0.190f, 0.235f, 0.200f), skin);
        Primitive(t, PrimitiveType.Sphere, "Hair", new Vector3(0, 2.03f, -0.012f), new Vector3(0.202f, 0.243f, 0.212f), hair);
        AddMeshPart(t, "HairBun", BuildTube("ST_HairBun",
            new[] { new Vector3(0, 2.13f, -0.03f), new Vector3(0, 2.25f, -0.06f) },
            new[] { 0.078f, 0.050f }, new[] { 0.078f, 0.050f }, 10), hair, Vector3.zero);

        // tay
        AddMeshPart(t, "Arm_L", BuildTube("ST_Arm_L", new[] { new Vector3(-0.27f, 1.74f, 0), new Vector3(-0.335f, 1.57f, 0), new Vector3(-0.40f, 1.40f, 0) },
            new[] { 0.082f, 0.076f, 0.066f }, new[] { 0.082f, 0.076f, 0.066f }, 10), skin, Vector3.zero);
        AddMeshPart(t, "Forearm_L", BuildTube("ST_Forearm_L", new[] { new Vector3(-0.40f, 1.40f, 0), new Vector3(-0.425f, 1.26f, 0), new Vector3(-0.45f, 1.12f, 0) },
            new[] { 0.072f, 0.066f, 0.052f }, new[] { 0.072f, 0.066f, 0.052f }, 10), skin, Vector3.zero);
        AddMeshPart(t, "Arm_R", BuildTube("ST_Arm_R", new[] { new Vector3(0.27f, 1.74f, 0), new Vector3(0.335f, 1.57f, 0), new Vector3(0.40f, 1.40f, 0) },
            new[] { 0.082f, 0.076f, 0.066f }, new[] { 0.082f, 0.076f, 0.066f }, 10), skin, Vector3.zero);
        AddMeshPart(t, "Forearm_R", BuildTube("ST_Forearm_R", new[] { new Vector3(0.40f, 1.40f, 0), new Vector3(0.425f, 1.26f, 0), new Vector3(0.45f, 1.12f, 0) },
            new[] { 0.072f, 0.066f, 0.052f }, new[] { 0.072f, 0.066f, 0.052f }, 10), skin, Vector3.zero);

        // chân
        AddMeshPart(t, "Thigh_L", BuildTube("ST_Thigh_L", new[] { new Vector3(-0.13f, 1.05f, 0), new Vector3(-0.14f, 0.80f, 0), new Vector3(-0.15f, 0.56f, 0) },
            new[] { 0.105f, 0.098f, 0.085f }, new[] { 0.105f, 0.098f, 0.085f }, 10), skin, Vector3.zero);
        AddMeshPart(t, "Shin_L", BuildTube("ST_Shin_L", new[] { new Vector3(-0.15f, 0.56f, 0), new Vector3(-0.15f, 0.32f, 0), new Vector3(-0.15f, 0.08f, 0) },
            new[] { 0.085f, 0.072f, 0.058f }, new[] { 0.085f, 0.072f, 0.058f }, 10), skin, Vector3.zero);
        AddMeshPart(t, "Thigh_R", BuildTube("ST_Thigh_R", new[] { new Vector3(0.13f, 1.05f, 0), new Vector3(0.14f, 0.80f, 0), new Vector3(0.15f, 0.56f, 0) },
            new[] { 0.105f, 0.098f, 0.085f }, new[] { 0.105f, 0.098f, 0.085f }, 10), skin, Vector3.zero);
        AddMeshPart(t, "Shin_R", BuildTube("ST_Shin_R", new[] { new Vector3(0.15f, 0.56f, 0), new Vector3(0.15f, 0.32f, 0), new Vector3(0.15f, 0.08f, 0) },
            new[] { 0.085f, 0.072f, 0.058f }, new[] { 0.085f, 0.072f, 0.058f }, 10), skin, Vector3.zero);

        // pauldron vai trái (canon Sơn Tinh)
        Primitive(t, PrimitiveType.Sphere, "Pauldron_L", new Vector3(-0.305f, 1.755f, 0), new Vector3(0.170f, 0.130f, 0.160f), bronze);

        // bàn chân
        Primitive(t, PrimitiveType.Cube, "Foot_L", new Vector3(-0.15f, 0.04f, 0.05f), new Vector3(0.110f, 0.080f, 0.240f), cloth);
        Primitive(t, PrimitiveType.Cube, "Foot_R", new Vector3(0.15f, 0.04f, 0.05f), new Vector3(0.110f, 0.080f, 0.240f), cloth);

        // giáo
        var spear = new GameObject("Spear");
        spear.transform.SetParent(t, false);
        spear.transform.localPosition = new Vector3(0.47f, 0, 0.02f);
        spear.transform.localRotation = Quaternion.Euler(0, 0, 4f);
        AddMeshPart(spear.transform, "Shaft", BuildTube("ST_SpearShaft",
            new[] { new Vector3(0, 0.05f, 0), new Vector3(0, 1.45f, 0), new Vector3(0, 2.16f, 0) },
            new[] { 0.022f, 0.024f, 0.020f }, new[] { 0.022f, 0.024f, 0.020f }, 8), bronze, Vector3.zero);
        AddMeshPart(spear.transform, "Blade", BuildTube("ST_SpearBlade",
            new[] { new Vector3(0, 2.12f, 0), new Vector3(0, 2.30f, 0), new Vector3(0, 2.62f, 0) },
            new[] { 0.032f, 0.075f, 0.004f }, new[] { 0.012f, 0.022f, 0.004f }, 8), jade, Vector3.zero);

        EnsureFolder("Assets/Prefabs");
        AssetDatabase.Refresh();
        var saved = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        int meshes = 0, verts = 0;
        foreach (var mf in root.GetComponentsInChildren<MeshFilter>())
        {
            if (mf.sharedMesh == null) continue;
            meshes++;
            verts += mf.sharedMesh.vertexCount;
        }
        UnityEngine.Object.DestroyImmediate(root);
        return "prefab=" + (saved != null) + " meshes=" + meshes + " verts=" + verts;
    }

    // ---------- preview render ----------

    public static string RenderTurnaround()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null) return "prefab missing";
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        inst.transform.position = new Vector3(100f, 0f, 0f);

        var keyGo = new GameObject("TmpKey");
        var key = keyGo.AddComponent<Light>();
        key.type = LightType.Directional; key.intensity = 1.7f; key.color = new Color(1f, 0.96f, 0.9f);
        keyGo.transform.rotation = Quaternion.Euler(42f, -35f, 0f);

        var fillGo = new GameObject("TmpFill");
        var fill = fillGo.AddComponent<Light>();
        fill.type = LightType.Directional; fill.intensity = 0.65f; fill.color = new Color(0.65f, 0.8f, 0.95f);
        fillGo.transform.rotation = Quaternion.Euler(12f, 140f, 0f);

        var rimGo = new GameObject("TmpRim");
        var rim = rimGo.AddComponent<Light>();
        rim.type = LightType.Directional; rim.intensity = 1.2f; rim.color = new Color(0.55f, 0.85f, 0.9f);
        rimGo.transform.rotation = Quaternion.Euler(8f, 190f, 0f);

        var camGo = new GameObject("TmpCam");
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 1.45f;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 50f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.07f, 0.09f, 0.10f, 1f);

        const int W = 460, H = 780;
        var sheet = new Texture2D(W * 3, H, TextureFormat.RGBA32, false);
        var look = new Vector3(100f, 1.24f, 0f);
        var views = new[]
        {
            new Vector3(100f, 1.24f, -5.6f),
            new Vector3(105.6f, 1.24f, 0f),
            new Vector3(100f, 1.24f, 5.6f)
        };

        for (int i = 0; i < views.Length; i++)
        {
            camGo.transform.position = views[i];
            camGo.transform.rotation = Quaternion.LookRotation(look - views[i], Vector3.up);
            var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tmp = new Texture2D(W, H, TextureFormat.RGBA32, false);
            tmp.ReadPixels(new Rect(0, 0, W, H), 0, 0);
            tmp.Apply();
            sheet.SetPixels(i * W, 0, W, H, tmp.GetPixels());
            RenderTexture.active = null;
            cam.targetTexture = null;
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
            UnityEngine.Object.DestroyImmediate(tmp);
        }

        sheet.Apply();
        File.WriteAllBytes(RenderPath, sheet.EncodeToPNG());
        AssetDatabase.Refresh();

        UnityEngine.Object.DestroyImmediate(camGo);
        UnityEngine.Object.DestroyImmediate(keyGo);
        UnityEngine.Object.DestroyImmediate(fillGo);
        UnityEngine.Object.DestroyImmediate(rimGo);
        UnityEngine.Object.DestroyImmediate(inst);
        UnityEngine.Object.DestroyImmediate(sheet);
        return "wrote " + RenderPath + " " + (W * 3) + "x" + H;
    }
}
