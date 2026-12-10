using System;
using UnityEngine;

public class GfxMenu : MonoBehaviour
{
    private static bool _created = false;
    private bool showMenu = false;
    private Rect windowRect = new Rect(20, 90, 440, 500);

    private int nativeW;
    private int nativeH;
    private float resScale = 1.0f;
    private int aaIndex = 2;
    private int qualLevel = 0;
    private float shadowDist = 80f;
    private float deltaTime = 0.0f;

    public static void Init()
    {
        if (_created) return;
        _created = true;
        GameObject obj = new GameObject("GfxModMenu");
        obj.AddComponent(typeof(GfxMenu));
        DontDestroyOnLoad(obj);
    }

    void Start()
    {
        nativeW = Screen.width;
        nativeH = Screen.height;
        qualLevel = QualitySettings.GetQualityLevel();
        shadowDist = QualitySettings.shadowDistance;
    }

    void Update()
    {
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
    }

    void OnGUI()
    {
        GUI.skin.button.fontSize = 24;
        GUI.skin.label.fontSize = 22;
        GUI.skin.box.fontSize = 24;

        if (GUI.Button(new Rect(20, 20, 160, 55), showMenu ? "Tutup GFX" : "Menu GFX"))
        {
            showMenu = !showMenu;
        }

        if (showMenu)
        {
            windowRect = GUI.Window(9981, windowRect, DrawWindow, "Pengaturan Grafik");
        }
    }

    void DrawWindow(int id)
    {
        float fps = 1.0f / Mathf.Max(deltaTime, 0.0001f);
        GUILayout.Label(string.Format("FPS: {0:0.} | Layar: {1}x{2}", fps, Screen.width, Screen.height));
        GUILayout.Space(12);

        GUILayout.Label(string.Format("Skala Resolusi: {0}%", Mathf.RoundToInt(resScale * 100)));
        float newScale = GUILayout.HorizontalSlider(resScale, 0.5f, 1.5f);
        if (Mathf.Abs(newScale - resScale) > 0.02f)
        {
            resScale = newScale;
            int w = Mathf.RoundToInt(nativeW * resScale);
            int h = Mathf.RoundToInt(nativeH * resScale);
            Screen.SetResolution(w, h, true);
        }

        GUILayout.Space(12);

        int[] aaVals = new int[] { 0, 2, 4, 8 };
        GUILayout.Label("Anti-Aliasing: " + aaVals[aaIndex] + "x");
        int newAa = Mathf.RoundToInt(GUILayout.HorizontalSlider(aaIndex, 0, 3));
        if (newAa != aaIndex)
        {
            aaIndex = newAa;
            QualitySettings.antiAliasing = aaVals[aaIndex];
        }

        GUILayout.Space(12);

        string[] qNames = QualitySettings.names;
        int maxQ = Mathf.Max(0, qNames.Length - 1);
        string curName = (qualLevel < qNames.Length) ? qNames[qualLevel] : qualLevel.ToString();
        GUILayout.Label("Profil Grafis: " + curName);
        int newQual = Mathf.RoundToInt(GUILayout.HorizontalSlider(qualLevel, 0, maxQ));
        if (newQual != qualLevel)
        {
            qualLevel = newQual;
            QualitySettings.SetQualityLevel(qualLevel, true);
            QualitySettings.antiAliasing = aaVals[aaIndex];
        }

        GUILayout.Space(12);

        GUILayout.Label("Jarak Bayangan: " + Mathf.RoundToInt(shadowDist));
        float newDist = GUILayout.HorizontalSlider(shadowDist, 10f, 200f);
        if (Mathf.Abs(newDist - shadowDist) > 1f)
        {
            shadowDist = newDist;
            QualitySettings.shadowDistance = shadowDist;
        }

        GUI.DragWindow();
    }
}
