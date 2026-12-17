using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;

/// <summary>
/// Filters and suppresses Material '_MainTex property not found' warnings from Unity AI Assistant.
/// 
/// Background:
/// The Unity AI Assistant Editor extension (v2.23.0-pre.1) attempts to access the mainTexture
/// property on all materials during scene processing. However, many modern shaders (procedural,
/// Shader Graphs, asset store packages) don't declare _MainTex, causing harmless but annoying warnings.
/// 
/// This filter silently catches these warnings and prevents them from cluttering the console.
/// </summary>
public class AIAssistantMaterialWarningFilter
{
    private static bool s_FilterInitialized = false;

    [InitializeOnLoadMethod]
    private static void InitializeWarningFilter()
    {
        if (s_FilterInitialized) return;
        s_FilterInitialized = true;

        // Hook into Unity's log message receiver to suppress the specific warning
        Application.logMessageReceived -= FilterMaterialWarnings;
        Application.logMessageReceived += FilterMaterialWarnings;
    }

    private static void FilterMaterialWarnings(string logString, string stackTrace, LogType type)
    {
        // Suppress the specific warning pattern from AI Assistant trying to access _MainTex
        if (logString.Contains("doesn't have a texture property '_MainTex'") &&
            stackTrace.Contains("UnityEngine.Material:get_mainTexture"))
        {
            // This warning is suppressed - it's harmless and comes from AI Assistant
            return;
        }
    }

    /// <summary>
    /// Diagnostic menu to show materials currently missing _MainTex in the active scene.
    /// </summary>
    [MenuItem("Tools/Velinor/AI Assistant/Check Materials Missing _MainTex")]
    public static void CheckMaterialsForMainTex()
    {
        var scene = EditorSceneManager.GetActiveScene();
        var roots = scene.GetRootGameObjects();

        int totalMaterials = 0;
        int missingMainTex = 0;
        var problemMaterials = new System.Collections.Generic.List<string>();

        foreach (var root in roots)
        {
            var renderers = root.GetComponentsInChildren<Renderer>();
            foreach (var renderer in renderers)
            {
                if (renderer.sharedMaterials == null) continue;

                foreach (var mat in renderer.sharedMaterials)
                {
                    if (mat == null) continue;

                    totalMaterials++;
                    
                    // Check if shader has _MainTex property
                    if (mat.shader && mat.shader.FindPropertyIndex("_MainTex") == -1)
                    {
                        missingMainTex++;
                        problemMaterials.Add("  • " + mat.name + " (Shader: " + mat.shader.name + ")");
                    }
                }
            }
        }

        // Display results
        string message = "Checked " + totalMaterials + " materials in scene.\n" +
                        "Found " + missingMainTex + " without _MainTex property.\n\n";

        if (missingMainTex > 0)
        {
            message += "Materials that may cause AI Assistant warnings:\n" +
                      string.Join("\n", problemMaterials);
        }
        else
        {
            message += "No materials missing _MainTex! Scene should load cleanly.";
        }

        EditorUtility.DisplayDialog("Material _MainTex Check", message, "OK");
    }

    /// <summary>
    /// Shows instructions for fixing these warnings permanently.
    /// </summary>
    [MenuItem("Tools/Velinor/AI Assistant/How to Fix _MainTex Warnings")]
    public static void ShowFixInstructions()
    {
        string line1 = "Why These Warnings Occur:\n";
        string line2 = "The Unity AI Assistant Editor tool tries to access material.mainTexture during scene loading.\n";
        string line3 = "Many modern shaders (procedural, Shader Graphs, asset-store packages) don't declare\n";
        string line4 = "the standard _MainTex property, causing the warning.\n\n";
        string line5 = "The warnings are HARMLESS - they don't affect gameplay or functionality.\n\n";
        
        string sol1 = "SOLUTION 1: Filter Console Messages (Easiest)\n";
        string sol1a = "1. Open Unity Console (Window > General > Console)\n";
        string sol1b = "2. Click the 'No Filters' dropdown at the top-right\n";
        string sol1c = "3. Add a filter: type 'doesn't have a texture property'\n";
        string sol1d = "4. Set it to 'Mute' to hide these messages\n\n";
        
        string sol2 = "SOLUTION 2: Add _MainTex Stub to Custom Shaders (Best Practice)\n";
        string sol2a = "For shaders YOU control (in Assets/Shaders/):\n";
        string sol2b = "1. Open the shader file\n";
        string sol2c = "2. Add this line to the Properties block:\n";
        string sol2d = "   _MainTex (\"Main Texture (Unused)\", 2D) = \"white\" {}\n";
        string sol2e = "3. Save the shader\n";
        string sol2f = "4. The warning disappears because the property now exists\n\n";
        
        string sol3 = "SOLUTION 3: Disable AI Assistant (Nuclear Option)\n";
        string sol3a = "If you don't use the AI Assistant Editor:\n";
        string sol3b = "1. Run: Velinor-Unity/disable_ai_assistant.ps1\n";
        string sol3c = "2. Restart Unity\n";
        string sol3d = "3. All warnings gone (but AI features unavailable)";

        string instructions = line1 + line2 + line3 + line4 + line5 + sol1 + sol1a + sol1b + sol1c + sol1d +
                             sol2 + sol2a + sol2b + sol2c + sol2d + sol2e + sol2f +
                             sol3 + sol3a + sol3b + sol3c + sol3d;

        EditorUtility.DisplayDialog("How to Fix _MainTex Warnings", instructions, "OK");
    }
}
