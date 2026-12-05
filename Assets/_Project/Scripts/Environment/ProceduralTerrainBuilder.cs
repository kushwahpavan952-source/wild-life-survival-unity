using UnityEngine;

namespace WildLife.Environment
{
    /// <summary>
    /// Builds a real Unity Terrain (TerrainData heightmap + splat layers) and populates
    /// clearly-labeled procedural placeholder trees, boulders, and a river/lake water plane.
    /// Replace tree/rock prefabs with real artist-made FBX prefabs in Phase 2.
    /// </summary>
    public class ProceduralTerrainBuilder : MonoBehaviour
    {
        public float WorldSize = 256f;
        public float MaxHeight = 28f;
        public float WaterLevel = 4.2f;

        public Terrain BuildWorld()
        {
            int res = 129; // Mobile-friendly heightmap resolution (129x129)
            TerrainData data = new TerrainData
            {
                heightmapResolution = res,
                size = new Vector3(WorldSize, MaxHeight, WorldSize)
            };

            float[,] heights = new float[res, res];
            for (int z = 0; z < res; z++)
            {
                for (int x = 0; x < res; x++)
                {
                    float nx = (float)x / (res - 1);
                    float nz = (float)z / (res - 1);

                    // Multi-octave Perlin terrain + northern mountain ridge + central valley meadow
                    float h = Mathf.PerlinNoise(nx * 3.5f + 1.2f, nz * 3.5f + 2.4f) * 0.42f
                            + Mathf.PerlinNoise(nx * 9.0f + 5.1f, nz * 9.0f + 3.7f) * 0.14f;

                    // Northern mountains
                    float northMask = Mathf.Clamp01((nz - 0.62f) / 0.35f);
                    h += northMask * northMask * 0.55f;

                    // River depression running diagonally
                    float riverCenter = 0.5f + Mathf.Sin(nz * Mathf.PI * 2.2f) * 0.14f - 0.12f;
                    float riverDist = Mathf.Abs(nx - riverCenter);
                    if (riverDist < 0.075f)
                    {
                        float t = 1f - riverDist / 0.075f;
                        h -= t * t * 0.28f;
                    }

                    // Gentle meadow near spawn (0.5, 0.5)
                    float spawnDist = Vector2.Distance(new Vector2(nx, nz), new Vector2(0.5f, 0.5f));
                    if (spawnDist < 0.10f)
                    {
                        float t = 1f - spawnDist / 0.10f;
                        h = Mathf.Lerp(h, 0.26f, t * 0.75f);
                    }

                    heights[z, x] = Mathf.Clamp01(h);
                }
            }
            data.SetHeights(0, 0, heights);

            // Procedural placeholder terrain texture layer (replace with PBR TerrainLayers in Unity Editor)
            TerrainLayer grassLayer = new TerrainLayer
            {
                diffuseTexture = CreateGrassPlaceholderTexture(),
                tileSize = new Vector2(12f, 12f)
            };
            data.terrainLayers = new[] { grassLayer };

            GameObject terrainObj = Terrain.CreateTerrainGameObject(data);
            terrainObj.name = "WildernessTerrain";
            terrainObj.transform.SetParent(transform);
            Terrain terrain = terrainObj.GetComponent<Terrain>();
            terrain.heightmapPixelError = 8f; // Mobile optimization

            BuildWaterPlane();
            PopulatePlaceholderForest(terrain);
            return terrain;
        }

        private void BuildWaterPlane()
        {
            GameObject water = GameObject.CreatePrimitive(PrimitiveType.Plane);
            water.name = "PlaceholderWaterPlane";
            water.transform.SetParent(transform);
            water.transform.position = new Vector3(WorldSize * 0.5f, WaterLevel, WorldSize * 0.5f);
            water.transform.localScale = new Vector3(WorldSize * 0.1f, 1f, WorldSize * 0.1f);
            Destroy(water.GetComponent<Collider>());

            var mat = CreateUrpCompatibleMaterial(new Color(0.11f, 0.42f, 0.62f, 0.85f), 0.75f);
            water.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private void PopulatePlaceholderForest(Terrain terrain)
        {
            var forestRoot = new GameObject("PlaceholderForest");
            forestRoot.transform.SetParent(transform);

            Material trunkMat = CreateUrpCompatibleMaterial(new Color(0.36f, 0.24f, 0.14f), 0.15f);
            Material pineMat  = CreateUrpCompatibleMaterial(new Color(0.13f, 0.34f, 0.18f), 0.2f);
            Material rockMat  = CreateUrpCompatibleMaterial(new Color(0.45f, 0.47f, 0.50f), 0.25f);

            System.Random rng = new System.Random(2026);
            float center = WorldSize * 0.5f;

            // 160 Placeholder Trees
            for (int i = 0; i < 160; i++)
            {
                float x = (float)rng.NextDouble() * (WorldSize - 16f) + 8f;
                float z = (float)rng.NextDouble() * (WorldSize - 16f) + 8f;
                if (Vector2.Distance(new Vector2(x, z), new Vector2(center, center)) < 9f) continue;

                float y = terrain.SampleHeight(new Vector3(x, 0f, z));
                if (y < WaterLevel + 0.6f || y > MaxHeight * 0.68f) continue;

                GameObject tree = new GameObject($"PlaceholderTree_{i}");
                tree.transform.SetParent(forestRoot.transform);
                tree.transform.position = new Vector3(x, y, z);
                float scale = 0.85f + (float)rng.NextDouble() * 0.55f;
                tree.transform.localScale = Vector3.one * scale;

                GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.transform.SetParent(tree.transform, false);
                trunk.transform.localScale = new Vector3(0.42f, 2.2f, 0.42f);
                trunk.transform.localPosition = new Vector3(0f, 2.2f, 0f);
                trunk.GetComponent<Renderer>().sharedMaterial = trunkMat;

                GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.transform.SetParent(tree.transform, false);
                crown.transform.localScale = new Vector3(2.8f, 3.6f, 2.8f);
                crown.transform.localPosition = new Vector3(0f, 5.2f, 0f);
                Destroy(crown.GetComponent<Collider>());
                crown.GetComponent<Renderer>().sharedMaterial = pineMat;
            }

            // 45 Placeholder Rocks
            for (int i = 0; i < 45; i++)
            {
                float x = (float)rng.NextDouble() * (WorldSize - 16f) + 8f;
                float z = (float)rng.NextDouble() * (WorldSize - 16f) + 8f;
                float y = terrain.SampleHeight(new Vector3(x, 0f, z));
                if (y < WaterLevel + 0.2f) continue;

                GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                rock.name = $"PlaceholderBoulder_{i}";
                rock.transform.SetParent(forestRoot.transform);
                rock.transform.position = new Vector3(x, y + 0.35f, z);
                rock.transform.localScale = new Vector3(
                    1.0f + (float)rng.NextDouble() * 1.6f,
                    0.7f + (float)rng.NextDouble() * 0.9f,
                    1.0f + (float)rng.NextDouble() * 1.6f);
                rock.GetComponent<Renderer>().sharedMaterial = rockMat;
            }
        }

        private Texture2D CreateGrassPlaceholderTexture()
        {
            var tex = new Texture2D(64, 64, TextureFormat.RGB24, true);
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.18f, y * 0.18f);
                    tex.SetPixel(x, y, new Color(0.20f + n * 0.10f, 0.36f + n * 0.16f, 0.14f + n * 0.06f));
                }
            }
            tex.Apply();
            return tex;
        }

        public static Material CreateUrpCompatibleMaterial(Color color, float smoothness)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material mat = new Material(shader);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
            return mat;
        }
    }
}
