using UnityEngine;
using UnityEditor;
using Velinor.Utils;
using System.Linq;

namespace Velinor.Editor
{
    [CustomEditor(typeof(CharacterBoneController))]
    public class CharacterBoneControllerEditor : UnityEditor.Editor
    {
        private CharacterBoneController controller;
        private Vector2 scrollPosition;
        private string expandedGroup = "";
        private bool showGroupHeaders = true;
        private bool showResetButtons = true;

        private void OnEnable()
        {
            controller = (CharacterBoneController)target;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.LabelField("Character Bone Controller", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            // Top level controls
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Auto-Detect Bones", GUILayout.Height(30)))
            {
                controller.AutoDetectBones();
            }
            if (GUILayout.Button("Reset All", GUILayout.Height(30)))
            {
                controller.ResetAllBones();
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            // Apply rotations toggle
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Apply Rotations:", EditorStyles.boldLabel, GUILayout.Width(120));
            bool applyRotations = controller.GetApplyRotations();
            applyRotations = EditorGUILayout.Toggle(applyRotations);
            if (applyRotations != controller.GetApplyRotations())
            {
                controller.SetApplyRotations(applyRotations);
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            // Settings
            EditorGUILayout.LabelField("Settings", EditorStyles.boldLabel);
            showGroupHeaders = EditorGUILayout.Toggle("Show Group Headers", showGroupHeaders);
            showResetButtons = EditorGUILayout.Toggle("Show Reset Buttons", showResetButtons);

            EditorGUILayout.Space();
            EditorGUILayout.Separator();
            EditorGUILayout.Space();

            // Bone groups
            var groups = controller.GetBoneGroups();

            if (groups.Count == 0)
            {
                EditorGUILayout.HelpBox("No bones detected. Click 'Auto-Detect Bones' to populate the bone list.", MessageType.Info);
                return;
            }

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            foreach (var group in groups)
            {
                DrawBoneGroup(group);
            }

            EditorGUILayout.EndScrollView();

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawBoneGroup(CharacterBoneController.BoneGroup group)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            // Group header
            EditorGUILayout.BeginHorizontal();
            if (showGroupHeaders)
            {
                group.expanded = EditorGUILayout.Foldout(group.expanded, group.groupName, true, EditorStyles.foldout);
            }

            if (showResetButtons)
            {
                if (GUILayout.Button("Reset Group", GUILayout.Width(90)))
                {
                    controller.ResetBoneGroup(group.groupName);
                }
            }
            EditorGUILayout.EndHorizontal();

            if (group.expanded)
            {
                EditorGUI.indentLevel++;

                foreach (var bone in group.bones)
                {
                    if (bone.bone == null)
                        continue;

                    DrawBoneControl(bone);
                }

                EditorGUI.indentLevel--;
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space();
        }

        private void DrawBoneControl(CharacterBoneController.BoneControl bone)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            // Bone name
            EditorGUILayout.LabelField(bone.displayName, EditorStyles.miniBoldLabel);

            // Rotation sliders
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("X:", GUILayout.Width(30));
            bone.rotationOffset.x = EditorGUILayout.Slider(bone.rotationOffset.x, bone.minRotation.x, bone.maxRotation.x);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Y:", GUILayout.Width(30));
            bone.rotationOffset.y = EditorGUILayout.Slider(bone.rotationOffset.y, bone.minRotation.y, bone.maxRotation.y);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Z:", GUILayout.Width(30));
            bone.rotationOffset.z = EditorGUILayout.Slider(bone.rotationOffset.z, bone.minRotation.z, bone.maxRotation.z);
            EditorGUILayout.EndHorizontal();

            // Reset individual bone
            if (GUILayout.Button("Reset Bone", GUILayout.Height(20)))
            {
                bone.rotationOffset = Vector3.zero;
            }

            EditorGUILayout.EndVertical();
        }
    }
}
