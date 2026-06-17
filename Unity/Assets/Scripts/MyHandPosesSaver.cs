using UnityEngine;
using System.Collections.Generic;
using System.Text;

// INSPECTOR
[System.Serializable]  // Elements list
public class BoneData
{
    public Transform bone;
    public Quaternion rotation;
    public Vector3 position;
}

public class MyHandPosesSaver : MonoBehaviour
{
    public List<BoneData> pose = new List<BoneData>();  // List of poses

    // SAVE POSE ---------------
    [ContextMenu("Save Pose")]  // Execute from inspector
    public void SavePose()
    {
        // Clear poses
        pose.Clear();

        // Obtain hand children (to obtain bones)
        Transform[] bones = GetComponentsInChildren<Transform>();

        foreach (var b in bones)
        {
            if (b.name.Contains("XRHand"))  // Get just the bones
            {
                BoneData data = new BoneData();
                data.bone = b;  // Bone
                data.rotation = b.localRotation;  // Rotacion
                data.position = b.localPosition;  // Posicion
                pose.Add(data);
            }
        }

    }

    // GENERATE TEXT ---------------
    // Generate text to copy directly the values of rotation and position
    [ContextMenu("Generate code to copy")]
    public void ExportCode()
    {
        StringBuilder sb = new StringBuilder();
        var culture = System.Globalization.CultureInfo.InvariantCulture;  // Force use of . as the decimal separator

        foreach (var data in pose)
        {
            if (data.bone == null) continue;

            // Extract rotation and position
            Vector3 rot = data.bone.localEulerAngles;
            Vector3 pos = data.bone.localPosition;

            // Text to copy
            sb.Append($"ApplyBoneTransform(OVRSkeleton.BoneId.{data.bone.name}, ");
            sb.Append($"new Vector3({rot.x.ToString("F6", culture)}f, {rot.y.ToString("F6", culture)}f, {rot.z.ToString("F6", culture)}f), ");
            sb.Append($"new Vector3({pos.x.ToString("F6", culture)}f, {pos.y.ToString("F6", culture)}f, {pos.z.ToString("F6", culture)}f));\n");
        }

        // Copies automatically to clipboard
        GUIUtility.systemCopyBuffer = sb.ToString();
    }
}