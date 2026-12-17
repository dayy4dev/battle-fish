using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class PixelArtWaterMesh : MonoBehaviour
{
    [Header("Ukuran & Resolusi Permukaan")]
    public int gridSize = 40;         // Jumlah segmen (semakin besar, semakin halus gelombangnya)
    public float cellSize = 0.5f;     // Ukuran lebar tiap segmen

    [Header("Pengaturan Ombak (Noise)")]
    public float waveSpeed = 1.2f;
    public float noiseScale = 0.12f;
    public float waveHeight = 0.8f;

    [Header("4 Variasi Warna Pixel Art (Lembah ke Puncak)")]
    public Color darkestWaterColor = new Color(0.05f, 0.15f, 0.45f, 1f); // 1. Air paling gelap
    public Color shadowWaterColor  = new Color(0.10f, 0.35f, 0.70f, 1f); // 2. Bayangan air
    public Color baseWaterColor    = new Color(0.20f, 0.60f, 0.90f, 1f); // 3. Base air
    public Color highlightColor    = new Color(0.75f, 0.95f, 1.00f, 1f); // 4. Cahaya air

    [Header("Batas Warna Tegas (0.0 - 1.0)")]
    [Range(0f, 1f)] public float shadowThreshold = 0.30f;
    [Range(0f, 1f)] public float baseThreshold = 0.50f;
    [Range(0f, 1f)] public float highlightThreshold = 0.72f;

    private Mesh mesh;
    private Vector3[] vertices;
    private Color[] colors;
    private int[] triangles;

    void Start()
    {
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;
        CreateWaterGrid();
    }

    void CreateWaterGrid()
    {
        int vertCount = (gridSize + 1) * (gridSize + 1);
        vertices = new Vector3[vertCount];
        colors = new Color[vertCount];
        triangles = new int[gridSize * gridSize * 6];

        // Membuat titik-titik permukaan datar yang menyambung
        for (int i = 0, z = 0; z <= gridSize; z++)
        {
            for (int x = 0; x <= gridSize; x++, i++)
            {
                vertices[i] = new Vector3(x * cellSize, 0, z * cellSize);
                colors[i] = baseWaterColor;
            }
        }

        // Menyambungkan titik-titik menjadi jaring segitiga (Mesh)
        int vert = 0;
        int tris = 0;
        for (int z = 0; z < gridSize; z++)
        {
            for (int x = 0; x < gridSize; x++)
            {
                triangles[tris + 0] = vert + 0;
                triangles[tris + 1] = vert + gridSize + 1;
                triangles[tris + 2] = vert + 1;
                triangles[tris + 3] = vert + 1;
                triangles[tris + 4] = vert + gridSize + 1;
                triangles[tris + 5] = vert + gridSize + 2;

                vert++;
                tris += 6;
            }
            vert++;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.colors = colors;
        mesh.RecalculateNormals();
    }

    void Update()
    {
        float offset = Time.time * waveSpeed;

        for (int i = 0, z = 0; z <= gridSize; z++)
        {
            for (int x = 0; x <= gridSize; x++, i++)
            {
                // Menggabungkan 2 lapisan Perlin Noise agar gerakan ombak lebih organik seperti air asli
                float sampleX = (x * cellSize * noiseScale) + offset;
                float sampleZ = (z * cellSize * noiseScale) + offset;
                float wave1 = Mathf.PerlinNoise(sampleX, sampleZ);
                float wave2 = Mathf.PerlinNoise((sampleX * 1.5f) - offset * 0.7f, (sampleZ * 1.5f) + offset * 0.5f);
                
                float combinedNoise = (wave1 + wave2) * 0.5f;

                // Menggerakkan ketinggian permukaan air secara halus (tidak ngotak)
                vertices[i].y = combinedNoise * waveHeight;

                // Memberi warna tajam bertingkat (gaya pixel art) berdasarkan tinggi ombak
                if (combinedNoise >= highlightThreshold)
                    colors[i] = highlightColor;
                else if (combinedNoise >= baseThreshold)
                    colors[i] = baseWaterColor;
                else if (combinedNoise >= shadowThreshold)
                    colors[i] = shadowWaterColor;
                else
                    colors[i] = darkestWaterColor;
            }
        }

        mesh.vertices = vertices;
        mesh.colors = colors;
        mesh.RecalculateNormals();
    }
}
