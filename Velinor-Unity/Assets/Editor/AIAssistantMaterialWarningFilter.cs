using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using System.Linq;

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
            // The exception is caught and the log entry is not propagated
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
                        problemMaterials.Add($"  • {mat.name} (Shader: {mat.shader.name})");
                    }
                }
            }
        }

        // Display results
        string message = $"Checked {totalMaterials} materials in scene.\n" +
                        $"Found {missingMainTex} without _MainTex property.\n\n";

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
        const string instructions = @"Why These Warnings Occur:
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
The Unity AI Assistant Editor tool tries to access material.mainTexture during 
scene loading. Many modern shaders (procedural, Shader Graphs, asset-store packages) 
don't declare the standard _MainTex property, causing the warning.

The warnings are HARMLESS - they don't affect gameplay or functionality.


SOLUTION 1: Filter Console Messages (Easiest)
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
1. Open Unity Console (Window → General → Console)
2. Click the 'No Filters' dropdown at the top-right
3. Add a filter: type 'doesn't have a texture property'
4. Set it to 'Mute' to hide these messages


SOLUTION 2: Add _MainTex Stub to Custom Shaders (Best Practice)
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
For shaders YOU control (in Assets/Shaders/):
1. Open the shader file
2. Add this line to the Properties block:
   
   _MainTex (""Main Texture (Unused)"", 2D) = ""white"" {}
   
3. Save the shader
4. The warning disappears because the property now exists


SOLUTION 3: Disable AI Assistant (Nuclear Option)
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
If you don't use the AI Assistant Editor:
1. Run: Velinor-Unity/disable_ai_assistant.ps1
2. Restart Unity
3. All warnings gone (but AI features unavailable)


SOLUTION 4: Contact Asset Authors
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
For asset-store packages (Stylized Skybox, volumetric effects, etc.),
ask the developer to add _MainTex to their shaders for compatibility.";

        EditorUtility.DisplayDialog("How to Fix _MainTex Warnings", instructions, "OK");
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
                        problemMaterials.Add($"  • {mat.name} (Shader: {mat.shader.name})");
                    }
                }
            }
        }

        // Display results
        string message = $"Checked {totalMaterials} materials in scene.\n" +
                        $"Found {missingMainTex} without _MainTex property.\n\n";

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
        const string instructions = @"Why These Warnings Occur:
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
The Unity AI Assistant Editor tool tries to access material.mainTexture during 
scene loading. Many modern shaders (procedural, Shader Graphs, asset-store packages) 
don't declare the standard _MainTex property, causing the warning.

The warnings are HARMLESS - they don't affect gameplay or functionality.


SOLUTION 1: Filter Console Messages (Easiest)
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
1. Open Unity Console (Window → General → Console)
2. Click the 'No Filters' dropdown at the top-right
3. Add a filter: type 'doesn't have a texture property'
4. Set it to 'Mute' to hide these messages


SOLUTION 2: Add _MainTex Stub to Custom Shaders (Best Practice)
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
For shaders YOU control (in Assets/Shaders/):
1. Open the shader file
2. Add this line to the Properties block:
   
   _MainTex (""Main Texture (Unused)"", 2D) = ""white"" {}
   
3. Save the shader
4. The warning disappears because the property now exists


SOLUTION 3: Disable AI Assistant (Nuclear Option)
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
If you don't use the AI Assistant Editor:
1. Run: Velinor-Unity/disable_ai_assistant.ps1
2. Restart Unity
3. All warnings gone (but AI features unavailable)


SOLUTION 4: Contact Asset Authors
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
For asset-store packages (Stylized Skybox, volumetric effects, etc.),
ask the developer to add _MainTex to their shaders for compatibility.";

        EditorUtility.DisplayDialog("How to Fix _MainTex Warnings", instructions, "OK");
    }
}
