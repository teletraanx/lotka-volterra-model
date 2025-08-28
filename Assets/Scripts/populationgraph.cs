using UnityEngine;
using UnityEngine.UI;

public class populationgraph : MonoBehaviour
{
    [Header("Data source")]
    public lvcontroller lv;                 

    [Header("Graph")]
    public int width = 512;
    public int height = 256;
    public float samplePeriod = 0.10f;      // seconds between samples (real time)
    public int capacity = 512;              // number of samples shown (scroll window)

    [Header("Colors")]
    public Color background = new Color(0, 0, 0, 0.7f);
    public Color gridColor = new Color(1, 1, 1, 0.08f);
    public Color chickensColor = new Color(0.2f, 0.95f, 0.2f, 1f);
    public Color wolvesColor = new Color(1f, 0.35f, 0.35f, 1f);

    [Header("Grid")]
    public int gridX = 64;   // px between vertical grid lines
    public int gridY = 64;   // px between horizontal grid lines

    RawImage raw;
    Texture2D tex;
    Color32[] pixels;

    // ring buffers
    float[] preyBuf;
    float[] predBuf;
    int head = 0;
    int count = 0;

    float tAccum = 0f;

    void Awake()
    {
        raw = GetComponent<RawImage>();
        tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        pixels = new Color32[width * height];
        raw.texture = tex;

        preyBuf = new float[capacity];
        predBuf = new float[capacity];
        ClearTexture();
        tex.Apply();
    }

    void Update()
    {
        if (lv == null) return;

        tAccum += Time.deltaTime;
        if (tAccum >= samplePeriod)
        {
            AddSample(lv.chickens.Count, lv.wolves.Count);
            tAccum = 0f;
            Redraw();
        }
    }

    void AddSample(float prey, float pred)
    {
        preyBuf[head] = prey;
        predBuf[head] = pred;
        head = (head + 1) % capacity;
        if (count < capacity) count++;
    }

    int StartIndex()
    {
        // index of oldest sample
        return (head - count + capacity) % capacity;
    }

    void Redraw()
    {
        ClearTexture();
        DrawGrid();

        if (count < 2) { tex.SetPixels32(pixels); tex.Apply(); return; }

        // find max in window for autoscale
        float maxVal = 1f;
        int start = StartIndex();
        for (int i = 0; i < count; i++)
        {
            int idx = (start + i) % capacity;
            if (preyBuf[idx] > maxVal) maxVal = preyBuf[idx];
            if (predBuf[idx] > maxVal) maxVal = predBuf[idx];
        }
        maxVal *= 1.10f; // 10% headroom

        // draw polylines
        DrawSeries(preyBuf, chickensColor, maxVal);
        DrawSeries(predBuf, wolvesColor, maxVal);

        tex.SetPixels32(pixels);
        tex.Apply();
    }

    void DrawSeries(float[] buf, Color col, float maxVal)
    {
        int start = StartIndex();
        // map sample i -> x coordinate across [0, width-1]
        for (int i = 1; i < count; i++)
        {
            int i0 = (start + i - 1) % capacity;
            int i1 = (start + i) % capacity;

            int x0 = (i - 1) * (width - 1) / Mathf.Max(1, capacity - 1);
            int x1 = i * (width - 1) / Mathf.Max(1, capacity - 1);

            int y0 = Mathf.RoundToInt((buf[i0] / maxVal) * (height - 1));
            int y1 = Mathf.RoundToInt((buf[i1] / maxVal) * (height - 1));

            // Texture origin is bottom-left; values already in 0..height-1
            DrawLine(x0, y0, x1, y1, col);
        }
    }

    void ClearTexture()
    {
        var bg = (Color32)background;
        for (int i = 0; i < pixels.Length; i++) pixels[i] = bg;
    }

    void DrawGrid()
    {
        var gc = (Color32)gridColor;
        // verticals
        for (int x = 0; x < width; x += Mathf.Max(1, gridX))
            DrawLine(x, 0, x, height - 1, gc);
        // horizontals
        for (int y = 0; y < height; y += Mathf.Max(1, gridY))
            DrawLine(0, y, width - 1, y, gc);
    }

    // Bresenham-ish line draw into 'pixels'
    void DrawLine(int x0, int y0, int x1, int y1, Color col)
    {
        Color32 c = (Color32)col;

        int dx = Mathf.Abs(x1 - x0);
        int dy = Mathf.Abs(y1 - y0);
        int sx = (x0 < x1) ? 1 : -1;
        int sy = (y0 < y1) ? 1 : -1;
        int err = dx - dy;

        while (true)
        {
            PutPixel(x0, y0, c);
            if (x0 == x1 && y0 == y1) break;
            int e2 = 2 * err;
            if (e2 > -dy) { err -= dy; x0 += sx; }
            if (e2 < dx) { err += dx; y0 += sy; }
        }
    }

    void PutPixel(int x, int y, Color32 c)
    {
        if ((uint)x >= (uint)width || (uint)y >= (uint)height) return;
        pixels[y * width + x] = c;
    }
}
