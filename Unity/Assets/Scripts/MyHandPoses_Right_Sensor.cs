using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*  Contains hand bones position and rotation for poses [RIGHT HAND]:
    - Rest (rest position)
    - Rock hand (gives better visualization)
    - Hook
    - Spherical Grip
    - Tripod Pinch
    - Extension Grip
    - Cylindrical Grip
    - Diagonal Volar Grip
    - Lateral Pinch
    - Pulp Pinch
    - Index Pointing
    - Platform */

public class MyHandPoses_Right_Sensor : MonoBehaviour
{
    // INSPECTOR ------------------------------------------------------------
    [Header("References")]
    public OVRHand leftHand;   // Left Hand
    public OVRHand rightHand;  // Right Hand

    // Working modes
    public enum HandMode
    {
        Rest,
        Rock,
        Hook,
        SphericalGrip,
        TripodPinch,
        ExtensionGrip,
        CylindricalGrip,
        DiagonalVolarGrip,
        LateralPinch,
        PulpPinch,
        IndexPointing,
        Platform
    }
    public HandMode currentMode = HandMode.Rest;
    // ----------------------------------------------------------------------


    // Dictionary of hand bones (for mapping)
    private Dictionary<OVRSkeleton.BoneId, Transform> leftBones;
    private Dictionary<OVRSkeleton.BoneId, Transform> rightBones;

    // References to skeletons
    private OVRSkeleton leftSkeleton;
    private OVRSkeleton rightSkeleton;
    
    void Awake()
    {
        // Obtain skeletons
        leftSkeleton = leftHand.GetComponent<OVRSkeleton>();
        rightSkeleton = rightHand.GetComponent<OVRSkeleton>();

        // Initialize dictionaries (for bone storage)
        leftBones = new Dictionary<OVRSkeleton.BoneId, Transform>();
        rightBones = new Dictionary<OVRSkeleton.BoneId, Transform>();
        
    }

    void Start()
    {
        // Wait for the skeletons to initialize
        StartCoroutine(InitializeBones());
    }

    IEnumerator InitializeBones()
    {
        // Wait for skeletons to be ready
        while (!leftSkeleton.IsInitialized || !rightSkeleton.IsInitialized)
        {
            yield return null;
        }

        // Store bones
        foreach (var bone in leftSkeleton.Bones)
        {
            leftBones[bone.Id] = bone.Transform;
        }

        foreach (var bone in rightSkeleton.Bones)
        {
            rightBones[bone.Id] = bone.Transform;
        }
    }


    // POSES ----------------------------------------------------------------
    // Format (bone, rotation, position)
    
    // Rest
    public void RestPose()
    {
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Wrist, new Vector3(0.000000f, 0.000000f, 0.000000f), new Vector3(0.000000f, 0.000000f, 0.000000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexMetacarpal, new Vector3(5.676899f, 342.062900f, 7.561881f), new Vector3(-0.019090f, -0.002262f, 0.035000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexProximal, new Vector3(41.701260f, 15.097410f, 352.690200f), new Vector3(0.014533f, -0.001075f, 0.059612f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexIntermediate, new Vector3(20.678170f, 0.291484f, 356.838100f), new Vector3(0.000199f, -0.000001f, 0.037927f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexDistal, new Vector3(6.221528f, 1.959136f, 358.004300f), new Vector3(-0.000117f, 0.000000f, 0.024298f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexTip, new Vector3(0.000083f, 0.251509f, -0.000001f), new Vector3(0.000106f, 0.000000f, 0.011583f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleMetacarpal, new Vector3(5.368908f, 15.387120f, 336.581600f), new Vector3(0.022962f, -0.009370f, 0.034069f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleProximal, new Vector3(33.990760f, 8.672674f, 23.738580f), new Vector3(0.000050f, -0.000032f, 0.045668f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleIntermediate, new Vector3(15.389060f, 3.791205f, 355.463500f), new Vector3(0.000054f, -0.000001f, 0.030720f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleDistal, new Vector3(15.721410f, 354.398300f, 0.217101f), new Vector3(-0.000017f, 0.000002f, 0.020311f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleTip, new Vector3(-0.000005f, 359.915300f, 0.000000f), new Vector3(-0.000001f, 0.000000f, 0.011909f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleMetacarpal, new Vector3(1.732627f, 356.609600f, 359.865700f), new Vector3(-0.002950f, 0.005866f, 0.035528f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleProximal, new Vector3(44.118980f, 8.345720f, 358.765000f), new Vector3(0.004793f, -0.006582f, 0.060167f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleIntermediate, new Vector3(15.057540f, 0.173091f, 358.666900f), new Vector3(0.000079f, 0.000001f, 0.042928f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleDistal, new Vector3(6.600566f, 0.002637f, 355.966400f), new Vector3(0.000048f, 0.000001f, 0.027550f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleTip, new Vector3(0.000009f, 359.590100f, -0.000002f), new Vector3(-0.000047f, 0.000000f, 0.012203f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Palm, new Vector3(0.000000f, 2.195263f, -0.000001f), new Vector3(0.003114f, 0.000868f, 0.062735f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingMetacarpal, new Vector3(6.482523f, 14.634570f, 354.716900f), new Vector3(0.009935f, 0.001930f, 0.034241f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingProximal, new Vector3(35.165520f, 359.556000f, 0.000002f), new Vector3(-0.006232f, -0.002828f, 0.055194f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingIntermediate, new Vector3(24.644750f, 358.179300f, 355.759300f), new Vector3(-0.000215f, 0.000000f, 0.038994f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingDistal, new Vector3(12.173110f, 356.543300f, 359.684500f), new Vector3(0.000045f, 0.000002f, 0.026575f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingTip, new Vector3(-0.000072f, 0.108245f, 0.000002f), new Vector3(0.000025f, 0.000000f, 0.011939f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbMetacarpal, new Vector3(43.030100f, 335.166600f, 83.672260f), new Vector3(-0.028027f, -0.019158f, 0.035960f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbProximal, new Vector3(358.750200f, 21.628800f, 346.238500f), new Vector3(0.000041f, 0.000005f, 0.032511f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbDistal, new Vector3(19.618940f, 358.020100f, 12.830710f), new Vector3(0.000273f, 0.000006f, 0.033791f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbTip, new Vector3(0.000065f, 0.005618f, -0.000017f), new Vector3(0.000108f, 0.000000f, 0.014863f)); 
    }

    // Rock
    public void RockPose()
    {
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Wrist, new Vector3(0.000000f, 0.000000f, 0.000000f), new Vector3(0.000000f, 0.000000f, 0.000000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexMetacarpal, new Vector3(5.676899f, 342.062900f, 7.561881f), new Vector3(-0.019090f, -0.002262f, 0.035000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexProximal, new Vector3(2.140441f, 19.770640f, 354.545000f), new Vector3(0.014533f, -0.001075f, 0.059612f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexIntermediate, new Vector3(0.412658f, 1.387686f, 357.041900f), new Vector3(0.000199f, -0.000001f, 0.037927f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexDistal, new Vector3(351.774300f, 2.462411f, 357.995500f), new Vector3(-0.000117f, 0.000000f, 0.024298f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexTip, new Vector3(0.000083f, 0.251509f, -0.000001f), new Vector3(0.000106f, 0.000000f, 0.011583f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleMetacarpal, new Vector3(5.368908f, 15.387120f, 336.581600f), new Vector3(0.022962f, -0.009370f, 0.034069f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleProximal, new Vector3(3.269570f, 359.738000f, 10.449530f), new Vector3(0.000050f, -0.000032f, 0.045668f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleIntermediate, new Vector3(358.667400f, 5.099333f, 355.625300f), new Vector3(0.000054f, -0.000001f, 0.030720f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleDistal, new Vector3(357.254400f, 354.329400f, 0.209210f), new Vector3(-0.000017f, 0.000002f, 0.020311f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleTip, new Vector3(-0.000005f, 359.915300f, 0.000000f), new Vector3(-0.000001f, 0.000000f, 0.011909f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleMetacarpal, new Vector3(1.732627f, 356.609600f, 359.865700f), new Vector3(-0.002950f, 0.005866f, 0.035528f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleProximal, new Vector3(75.260280f, 5.833348f, 356.513300f), new Vector3(0.004793f, -0.006582f, 0.060167f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleIntermediate, new Vector3(65.571350f, 357.683700f, 356.885900f), new Vector3(0.000079f, 0.000001f, 0.042928f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleDistal, new Vector3(68.518650f, 350.214100f, 348.999700f), new Vector3(0.000048f, 0.000001f, 0.027550f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleTip, new Vector3(0.000009f, 359.590100f, -0.000002f), new Vector3(-0.000047f, 0.000000f, 0.012203f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Palm, new Vector3(0.000000f, 2.195263f, -0.000001f), new Vector3(0.003114f, 0.000868f, 0.062735f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingMetacarpal, new Vector3(6.482523f, 14.634570f, 354.716900f), new Vector3(0.009935f, 0.001930f, 0.034241f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingProximal, new Vector3(73.225540f, 359.556000f, -0.000002f), new Vector3(-0.006232f, -0.002828f, 0.055194f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingIntermediate, new Vector3(73.575960f, 346.740100f, 346.248700f), new Vector3(-0.000215f, 0.000000f, 0.038994f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingDistal, new Vector3(64.543180f, 355.962000f, 359.282500f), new Vector3(0.000045f, 0.000002f, 0.026575f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingTip, new Vector3(-0.000072f, 0.108245f, 0.000002f), new Vector3(0.000025f, 0.000000f, 0.011939f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbMetacarpal, new Vector3(30.604440f, 343.257200f, 85.552560f), new Vector3(-0.028027f, -0.019158f, 0.035960f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbProximal, new Vector3(22.904180f, 344.131200f, 341.120100f), new Vector3(0.000041f, 0.000005f, 0.032511f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbDistal, new Vector3(43.824770f, 2.428188f, 13.368970f), new Vector3(0.000273f, 0.000006f, 0.033791f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbTip, new Vector3(0.000065f, 0.005618f, -0.000017f), new Vector3(0.000108f, 0.000000f, 0.014863f));
    }

    // Hook
    public void HookPose()
    {
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Wrist, new Vector3(0.000000f, 0.000000f, 0.000000f), new Vector3(0.000000f, 0.000000f, 0.000000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexMetacarpal, new Vector3(5.676899f, 342.062900f, 7.561881f), new Vector3(-0.019090f, -0.002262f, 0.035000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexProximal, new Vector3(70.121470f, 4.671820f, 343.776800f), new Vector3(0.014533f, -0.001075f, 0.059612f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexIntermediate, new Vector3(82.547870f, 338.140000f, 336.554100f), new Vector3(0.000199f, -0.000001f, 0.037927f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexDistal, new Vector3(81.625160f, 348.566800f, 346.250200f), new Vector3(-0.000117f, 0.000000f, 0.024298f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexTip, new Vector3(0.000083f, 0.251509f, -0.000001f), new Vector3(0.000106f, 0.000000f, 0.011583f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleMetacarpal, new Vector3(5.368908f, 15.387120f, 336.581600f), new Vector3(0.022962f, -0.009370f, 0.034069f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleProximal, new Vector3(58.161580f, 29.625770f, 39.251260f), new Vector3(0.000050f, -0.000032f, 0.045668f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleIntermediate, new Vector3(83.779240f, 229.556500f, 224.728300f), new Vector3(0.000054f, -0.000001f, 0.030720f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleDistal, new Vector3(82.134550f, 355.852300f, 1.527208f), new Vector3(-0.000017f, 0.000002f, 0.020311f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleTip, new Vector3(-0.000005f, 359.915300f, 0.000000f), new Vector3(-0.000001f, 0.000000f, 0.011909f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleMetacarpal, new Vector3(1.732627f, 356.609600f, 359.865700f), new Vector3(-0.002950f, 0.005866f, 0.035528f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleProximal, new Vector3(70.333650f, 6.723820f, 357.364700f), new Vector3(0.004793f, -0.006582f, 0.060167f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleIntermediate, new Vector3(82.043050f, 189.771200f, 189.340100f), new Vector3(0.000079f, 0.000001f, 0.042928f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleDistal, new Vector3(52.841030f, 355.164200f, 353.357000f), new Vector3(0.000048f, 0.000001f, 0.027550f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleTip, new Vector3(0.000009f, 359.590100f, -0.000002f), new Vector3(-0.000047f, 0.000000f, 0.012203f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Palm, new Vector3(0.000000f, 2.195263f, -0.000001f), new Vector3(0.003114f, 0.000868f, 0.062735f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingMetacarpal, new Vector3(6.482523f, 14.634570f, 354.716900f), new Vector3(0.009935f, 0.001930f, 0.034241f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingProximal, new Vector3(69.237720f, 359.556000f, -0.000005f), new Vector3(-0.006232f, -0.002828f, 0.055194f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingIntermediate, new Vector3(83.083980f, 213.685200f, 213.928400f), new Vector3(-0.000215f, 0.000000f, 0.038994f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingDistal, new Vector3(75.725940f, 355.397600f, 358.749100f), new Vector3(0.000045f, 0.000002f, 0.026575f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingTip, new Vector3(-0.000072f, 0.108245f, 0.000002f), new Vector3(0.000025f, 0.000000f, 0.011939f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbMetacarpal, new Vector3(36.790680f, 339.481900f, 83.565240f), new Vector3(-0.028027f, -0.019158f, 0.035960f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbProximal, new Vector3(8.751219f, 11.584800f, 341.927500f), new Vector3(0.000041f, 0.000005f, 0.032511f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbDistal, new Vector3(46.382360f, 3.310164f, 13.993870f), new Vector3(0.000273f, 0.000006f, 0.033791f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbTip, new Vector3(0.000065f, 0.005618f, -0.000017f), new Vector3(0.000108f, 0.000000f, 0.014863f));
    }

    // Spherical Grip
    public void SphericalGripPose()
    {   
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Wrist, new Vector3(0.000000f, 0.000000f, 0.000000f), new Vector3(0.000000f, 0.000000f, 0.000000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexMetacarpal, new Vector3(5.676899f, 342.062900f, 7.561881f), new Vector3(-0.019090f, -0.002262f, 0.035000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexProximal, new Vector3(17.669990f, 18.232940f, 354.278100f), new Vector3(0.014533f, -0.001075f, 0.059612f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexIntermediate, new Vector3(41.723290f, 358.768100f, 356.035300f), new Vector3(0.000199f, -0.000001f, 0.037927f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexDistal, new Vector3(5.641418f, 1.979451f, 358.006500f), new Vector3(-0.000117f, 0.000000f, 0.024298f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexTip, new Vector3(0.000083f, 0.251509f, -0.000001f), new Vector3(0.000106f, 0.000000f, 0.011583f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleMetacarpal, new Vector3(5.368908f, 15.387120f, 336.581600f), new Vector3(0.022962f, -0.009370f, 0.034069f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleProximal, new Vector3(22.136820f, 3.430848f, 11.272990f), new Vector3(0.000050f, -0.000032f, 0.045668f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleIntermediate, new Vector3(22.908250f, 3.145296f, 355.251200f), new Vector3(0.000054f, -0.000001f, 0.030720f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleDistal, new Vector3(33.212360f, 354.476300f, 0.249769f), new Vector3(-0.000017f, 0.000002f, 0.020311f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleTip, new Vector3(-0.000005f, 359.915300f, 0.000000f), new Vector3(-0.000001f, 0.000000f, 0.011909f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleMetacarpal, new Vector3(1.732627f, 356.609600f, 359.865700f), new Vector3(-0.002950f, 0.005866f, 0.035528f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleProximal, new Vector3(9.991003f, 9.049372f, 359.099700f), new Vector3(0.004793f, -0.006582f, 0.060167f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleIntermediate, new Vector3(43.796900f, 359.284800f, 358.216300f), new Vector3(0.000079f, 0.000001f, 0.042928f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleDistal, new Vector3(11.782410f, 359.629900f, 355.906800f), new Vector3(0.000048f, 0.000001f, 0.027550f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleTip, new Vector3(0.000009f, 359.590100f, -0.000002f), new Vector3(-0.000047f, 0.000000f, 0.012203f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Palm, new Vector3(0.000000f, 2.195263f, -0.000001f), new Vector3(0.003114f, 0.000868f, 0.062735f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingMetacarpal, new Vector3(6.482523f, 14.634570f, 354.716900f), new Vector3(0.009935f, 0.001930f, 0.034241f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingProximal, new Vector3(12.523160f, 359.556000f, 0.000000f), new Vector3(-0.006232f, -0.002828f, 0.055194f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingIntermediate, new Vector3(38.861250f, 356.838800f, 355.048400f), new Vector3(-0.000215f, 0.000000f, 0.038994f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingDistal, new Vector3(32.371360f, 356.414300f, 359.634900f), new Vector3(0.000045f, 0.000002f, 0.026575f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingTip, new Vector3(-0.000072f, 0.108245f, 0.000002f), new Vector3(0.000025f, 0.000000f, 0.011939f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbMetacarpal, new Vector3(23.716700f, 323.274700f, 76.253220f), new Vector3(-0.028027f, -0.019158f, 0.035960f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbProximal, new Vector3(359.984300f, 13.918880f, 342.133300f), new Vector3(0.000041f, 0.000005f, 0.032511f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbDistal, new Vector3(27.427600f, 358.120000f, 10.832730f), new Vector3(0.000273f, 0.000006f, 0.033791f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbTip, new Vector3(0.000065f, 0.005618f, -0.000017f), new Vector3(0.000108f, 0.000000f, 0.014863f));
    }

    // Tripod Pinch
    public void TripodPinchPose()
    {
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Wrist, new Vector3(0.000000f, 0.000000f, 0.000000f), new Vector3(0.000000f, 0.000000f, 0.000000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexMetacarpal, new Vector3(5.676899f, 342.062900f, 7.561881f), new Vector3(-0.019090f, -0.002262f, 0.035000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexProximal, new Vector3(17.669990f, 18.232940f, 354.278100f), new Vector3(0.014533f, -0.001075f, 0.059612f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexIntermediate, new Vector3(41.723290f, 358.768100f, 356.035300f), new Vector3(0.000199f, -0.000001f, 0.037927f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexDistal, new Vector3(5.641418f, 1.979451f, 358.006500f), new Vector3(-0.000117f, 0.000000f, 0.024298f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexTip, new Vector3(0.000083f, 0.251509f, -0.000001f), new Vector3(0.000106f, 0.000000f, 0.011583f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleMetacarpal, new Vector3(5.368908f, 15.387120f, 336.581600f), new Vector3(0.022962f, -0.009370f, 0.034069f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleProximal, new Vector3(58.797670f, 30.635220f, 40.111790f), new Vector3(0.000050f, -0.000032f, 0.045668f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleIntermediate, new Vector3(22.908250f, 3.145296f, 355.251200f), new Vector3(0.000054f, -0.000001f, 0.030720f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleDistal, new Vector3(33.212360f, 354.476300f, 0.249769f), new Vector3(-0.000017f, 0.000002f, 0.020311f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleTip, new Vector3(-0.000005f, 359.915300f, 0.000000f), new Vector3(-0.000001f, 0.000000f, 0.011909f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleMetacarpal, new Vector3(1.732627f, 356.609600f, 359.865700f), new Vector3(-0.002950f, 0.005866f, 0.035528f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleProximal, new Vector3(46.454150f, 8.272666f, 358.713000f), new Vector3(0.004793f, -0.006582f, 0.060167f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleIntermediate, new Vector3(48.886060f, 359.044100f, 358.042000f), new Vector3(0.000079f, 0.000001f, 0.042928f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleDistal, new Vector3(26.831740f, 358.436500f, 355.508800f), new Vector3(0.000048f, 0.000001f, 0.027550f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleTip, new Vector3(0.000009f, 359.590100f, -0.000002f), new Vector3(-0.000047f, 0.000000f, 0.012203f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Palm, new Vector3(0.000000f, 2.195263f, -0.000001f), new Vector3(0.003114f, 0.000868f, 0.062735f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingMetacarpal, new Vector3(6.482523f, 14.634570f, 354.716900f), new Vector3(0.009935f, 0.001930f, 0.034241f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingProximal, new Vector3(55.125520f, 359.556000f, -0.000001f), new Vector3(-0.006232f, -0.002828f, 0.055194f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingIntermediate, new Vector3(38.861250f, 356.838800f, 355.048400f), new Vector3(-0.000215f, 0.000000f, 0.038994f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingDistal, new Vector3(32.371360f, 356.414300f, 359.634900f), new Vector3(0.000045f, 0.000002f, 0.026575f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingTip, new Vector3(-0.000072f, 0.108245f, 0.000002f), new Vector3(0.000025f, 0.000000f, 0.011939f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbMetacarpal, new Vector3(24.313370f, 326.063700f, 77.388470f), new Vector3(-0.028027f, -0.019158f, 0.035960f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbProximal, new Vector3(1.393450f, 13.978110f, 342.139600f), new Vector3(0.000041f, 0.000005f, 0.032511f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbDistal, new Vector3(23.420640f, 357.285600f, 10.474270f), new Vector3(0.000273f, 0.000006f, 0.033791f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbTip, new Vector3(0.000065f, 0.005618f, -0.000017f), new Vector3(0.000108f, 0.000000f, 0.014863f));
    }

    // Extension Grip
    public void ExtensionGripPose()
    {
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Wrist, new Vector3(0.000000f, 0.000000f, 0.000000f), new Vector3(0.000000f, 0.000000f, 0.000000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexMetacarpal, new Vector3(5.676899f, 342.062900f, 7.561881f), new Vector3(-0.019090f, -0.002262f, 0.035000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexProximal, new Vector3(47.306640f, 14.037780f, 351.946500f), new Vector3(0.014533f, -0.001075f, 0.059612f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexIntermediate, new Vector3(6.324162f, 1.080882f, 357.023800f), new Vector3(0.000199f, -0.000001f, 0.037927f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexDistal, new Vector3(358.017800f, 2.244185f, 358.014900f), new Vector3(-0.000117f, 0.000000f, 0.024298f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexTip, new Vector3(0.000083f, 0.251509f, -0.000001f), new Vector3(0.000106f, 0.000000f, 0.011583f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleMetacarpal, new Vector3(5.368908f, 15.387120f, 336.581600f), new Vector3(0.022962f, -0.009370f, 0.034069f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleProximal, new Vector3(33.147460f, 8.230169f, 23.493900f), new Vector3(0.000050f, -0.000032f, 0.045668f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleIntermediate, new Vector3(5.987818f, 4.537769f, 355.602500f), new Vector3(0.000054f, -0.000001f, 0.030720f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleDistal, new Vector3(8.801464f, 354.371800f, 0.211458f), new Vector3(-0.000017f, 0.000002f, 0.020311f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleTip, new Vector3(-0.000005f, 359.915300f, 0.000000f), new Vector3(-0.000001f, 0.000000f, 0.011909f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleMetacarpal, new Vector3(1.732627f, 356.609600f, 359.865700f), new Vector3(-0.002950f, 0.005866f, 0.035528f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleProximal, new Vector3(54.739510f, 7.951342f, 358.464100f), new Vector3(0.004793f, -0.006582f, 0.060167f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleIntermediate, new Vector3(1.299548f, 0.490270f, 358.712300f), new Vector3(0.000079f, 0.000001f, 0.042928f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleDistal, new Vector3(3.125492f, 0.247901f, 355.987200f), new Vector3(0.000048f, 0.000001f, 0.027550f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleTip, new Vector3(0.000009f, 359.590100f, -0.000002f), new Vector3(-0.000047f, 0.000000f, 0.012203f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Palm, new Vector3(0.000000f, 2.195263f, -0.000001f), new Vector3(0.003114f, 0.000868f, 0.062735f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingMetacarpal, new Vector3(6.482523f, 14.634570f, 354.716900f), new Vector3(0.009935f, 0.001930f, 0.034241f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingProximal, new Vector3(42.488920f, 359.556000f, -0.000001f), new Vector3(-0.006232f, -0.002828f, 0.055194f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingIntermediate, new Vector3(6.812606f, 359.489200f, 356.118800f), new Vector3(-0.000215f, 0.000000f, 0.038994f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingDistal, new Vector3(359.236600f, 356.613900f, 359.691600f), new Vector3(0.000045f, 0.000002f, 0.026575f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingTip, new Vector3(-0.000072f, 0.108245f, 0.000002f), new Vector3(0.000025f, 0.000000f, 0.011939f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbMetacarpal, new Vector3(62.833490f, 355.029500f, 97.742020f), new Vector3(-0.028027f, -0.019158f, 0.035960f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbProximal, new Vector3(358.950600f, 21.579700f, 346.239400f), new Vector3(0.000041f, 0.000005f, 0.032511f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbDistal, new Vector3(3.156421f, 354.323000f, 12.092880f), new Vector3(0.000273f, 0.000006f, 0.033791f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbTip, new Vector3(0.000065f, 0.005618f, -0.000017f), new Vector3(0.000108f, 0.000000f, 0.014863f));
    }

    // Cylindrical Grip
    public void CylindricalGripPose()
    {
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Wrist, new Vector3(0.000000f, 0.000000f, 0.000000f), new Vector3(0.000000f, 0.000000f, 0.000000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexMetacarpal, new Vector3(5.676899f, 342.062900f, 7.561881f), new Vector3(-0.019090f, -0.002262f, 0.035000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexProximal, new Vector3(47.306640f, 14.037780f, 351.946500f), new Vector3(0.014533f, -0.001075f, 0.059612f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexIntermediate, new Vector3(30.458760f, 359.667600f, 356.567800f), new Vector3(0.000199f, -0.000001f, 0.037927f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexDistal, new Vector3(35.675910f, 0.750474f, 357.557500f), new Vector3(-0.000117f, 0.000000f, 0.024298f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexTip, new Vector3(0.000083f, 0.251509f, -0.000001f), new Vector3(0.000106f, 0.000000f, 0.011583f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleMetacarpal, new Vector3(5.368908f, 15.387120f, 336.581600f), new Vector3(0.022962f, -0.009370f, 0.034069f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleProximal, new Vector3(29.380730f, 6.359418f, 22.522420f), new Vector3(0.000050f, -0.000032f, 0.045668f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleIntermediate, new Vector3(50.332530f, 359.705600f, 353.138800f), new Vector3(0.000054f, -0.000001f, 0.030720f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleDistal, new Vector3(33.471900f, 354.477600f, 0.250512f), new Vector3(-0.000017f, 0.000002f, 0.020311f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleTip, new Vector3(-0.000005f, 359.915300f, 0.000000f), new Vector3(-0.000001f, 0.000000f, 0.011909f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleMetacarpal, new Vector3(1.732627f, 356.609600f, 359.865700f), new Vector3(-0.002950f, 0.005866f, 0.035528f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleProximal, new Vector3(48.643670f, 8.198237f, 358.658100f), new Vector3(0.004793f, -0.006582f, 0.060167f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleIntermediate, new Vector3(48.910800f, 359.042800f, 358.041100f), new Vector3(0.000079f, 0.000001f, 0.042928f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleDistal, new Vector3(20.829990f, 358.939900f, 355.712400f), new Vector3(0.000048f, 0.000001f, 0.027550f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleTip, new Vector3(0.000009f, 359.590100f, -0.000002f), new Vector3(-0.000047f, 0.000000f, 0.012203f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Palm, new Vector3(0.000000f, 2.195263f, -0.000001f), new Vector3(0.003114f, 0.000868f, 0.062735f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingMetacarpal, new Vector3(6.482523f, 14.634570f, 354.716900f), new Vector3(0.009935f, 0.001930f, 0.034241f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingProximal, new Vector3(38.118690f, 359.556000f, -0.000002f), new Vector3(-0.006232f, -0.002828f, 0.055194f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingIntermediate, new Vector3(53.747000f, 354.679600f, 353.473900f), new Vector3(-0.000215f, 0.000000f, 0.038994f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingDistal, new Vector3(32.726130f, 356.411600f, 359.633400f), new Vector3(0.000045f, 0.000002f, 0.026575f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingTip, new Vector3(-0.000072f, 0.108245f, 0.000002f), new Vector3(0.000025f, 0.000000f, 0.011939f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbMetacarpal, new Vector3(67.852440f, 301.993200f, 59.822830f), new Vector3(-0.028027f, -0.019158f, 0.035960f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbProximal, new Vector3(31.552300f, 12.675390f, 343.794400f), new Vector3(0.000041f, 0.000005f, 0.032511f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbDistal, new Vector3(32.355030f, 359.235800f, 11.389350f), new Vector3(0.000273f, 0.000006f, 0.033791f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbTip, new Vector3(0.000065f, 0.005618f, -0.000017f), new Vector3(0.000108f, 0.000000f, 0.014863f));

    }

    // Diagonal Volar Grip
    public void DiagonalVolarGripPose()
    {
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Wrist, new Vector3(0.000000f, 0.000000f, 0.000000f), new Vector3(0.000000f, 0.000000f, 0.000000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexMetacarpal, new Vector3(5.676899f, 342.062900f, 7.561881f), new Vector3(-0.019090f, -0.002262f, 0.035000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexProximal, new Vector3(70.121470f, 4.671820f, 343.776800f), new Vector3(0.014533f, -0.001075f, 0.059612f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexIntermediate, new Vector3(82.547870f, 338.140000f, 336.554100f), new Vector3(0.000199f, -0.000001f, 0.037927f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexDistal, new Vector3(81.625160f, 348.566800f, 346.250200f), new Vector3(-0.000117f, 0.000000f, 0.024298f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexTip, new Vector3(0.000083f, 0.251509f, -0.000001f), new Vector3(0.000106f, 0.000000f, 0.011583f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleMetacarpal, new Vector3(5.368908f, 15.387120f, 336.581600f), new Vector3(0.022962f, -0.009370f, 0.034069f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleProximal, new Vector3(58.161580f, 29.625770f, 39.251260f), new Vector3(0.000050f, -0.000032f, 0.045668f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleIntermediate, new Vector3(83.779240f, 229.556500f, 224.728300f), new Vector3(0.000054f, -0.000001f, 0.030720f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleDistal, new Vector3(82.134550f, 355.852300f, 1.527208f), new Vector3(-0.000017f, 0.000002f, 0.020311f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleTip, new Vector3(-0.000005f, 359.915300f, 0.000000f), new Vector3(-0.000001f, 0.000000f, 0.011909f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleMetacarpal, new Vector3(1.732627f, 356.609600f, 359.865700f), new Vector3(-0.002950f, 0.005866f, 0.035528f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleProximal, new Vector3(70.333650f, 6.723820f, 357.364700f), new Vector3(0.004793f, -0.006582f, 0.060167f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleIntermediate, new Vector3(82.043050f, 189.771200f, 189.340100f), new Vector3(0.000079f, 0.000001f, 0.042928f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleDistal, new Vector3(52.841030f, 355.164200f, 353.357000f), new Vector3(0.000048f, 0.000001f, 0.027550f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleTip, new Vector3(0.000009f, 359.590100f, -0.000002f), new Vector3(-0.000047f, 0.000000f, 0.012203f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Palm, new Vector3(0.000000f, 2.195263f, -0.000001f), new Vector3(0.003114f, 0.000868f, 0.062735f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingMetacarpal, new Vector3(6.482523f, 14.634570f, 354.716900f), new Vector3(0.009935f, 0.001930f, 0.034241f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingProximal, new Vector3(69.237720f, 359.556000f, -0.000005f), new Vector3(-0.006232f, -0.002828f, 0.055194f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingIntermediate, new Vector3(83.083980f, 213.685200f, 213.928400f), new Vector3(-0.000215f, 0.000000f, 0.038994f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingDistal, new Vector3(75.725940f, 355.397600f, 358.749100f), new Vector3(0.000045f, 0.000002f, 0.026575f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingTip, new Vector3(-0.000072f, 0.108245f, 0.000002f), new Vector3(0.000025f, 0.000000f, 0.011939f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbMetacarpal, new Vector3(34.782570f, 326.030700f, 75.674320f), new Vector3(-0.028027f, -0.019158f, 0.035960f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbProximal, new Vector3(357.814100f, 15.131530f, 342.131600f), new Vector3(0.000041f, 0.000005f, 0.032511f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbDistal, new Vector3(358.825800f, 352.884100f, 9.604812f), new Vector3(0.000273f, 0.000006f, 0.033791f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbTip, new Vector3(0.000065f, 0.005618f, -0.000017f), new Vector3(0.000108f, 0.000000f, 0.014863f));
        
    }

    // Lateral Pinch
    public void LateralPinchPose()
    {
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Wrist, new Vector3(0.000000f, 0.000000f, 0.000000f), new Vector3(0.000000f, 0.000000f, 0.000000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexMetacarpal, new Vector3(5.676899f, 342.062900f, 7.561881f), new Vector3(-0.019090f, -0.002262f, 0.035000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexProximal, new Vector3(54.842530f, 12.187950f, 350.504200f), new Vector3(0.014533f, -0.001075f, 0.059612f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexIntermediate, new Vector3(58.293100f, 356.611000f, 354.365200f), new Vector3(0.000199f, -0.000001f, 0.037927f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexDistal, new Vector3(16.734280f, 1.578752f, 357.928300f), new Vector3(-0.000117f, 0.000000f, 0.024298f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexTip, new Vector3(0.000083f, 0.251509f, -0.000001f), new Vector3(0.000106f, 0.000000f, 0.011583f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleMetacarpal, new Vector3(5.368908f, 15.387120f, 336.581600f), new Vector3(0.022962f, -0.009370f, 0.034069f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleProximal, new Vector3(43.931410f, 14.804830f, 27.611220f), new Vector3(0.000050f, -0.000032f, 0.045668f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleIntermediate, new Vector3(61.415740f, 356.928300f, 350.828800f), new Vector3(0.000054f, -0.000001f, 0.030720f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleDistal, new Vector3(38.695800f, 354.506900f, 0.267747f), new Vector3(-0.000017f, 0.000002f, 0.020311f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleTip, new Vector3(-0.000005f, 359.915300f, 0.000000f), new Vector3(-0.000001f, 0.000000f, 0.011909f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleMetacarpal, new Vector3(1.732627f, 356.609600f, 359.865700f), new Vector3(-0.002950f, 0.005866f, 0.035528f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleProximal, new Vector3(67.797760f, 7.032565f, 357.653200f), new Vector3(0.004793f, -0.006582f, 0.060167f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleIntermediate, new Vector3(50.773350f, 358.942100f, 357.964100f), new Vector3(0.000079f, 0.000001f, 0.042928f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleDistal, new Vector3(30.651830f, 358.088000f, 355.341000f), new Vector3(0.000048f, 0.000001f, 0.027550f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleTip, new Vector3(0.000009f, 359.590100f, -0.000002f), new Vector3(-0.000047f, 0.000000f, 0.012203f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Palm, new Vector3(0.000000f, 2.195263f, -0.000001f), new Vector3(0.003114f, 0.000868f, 0.062735f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingMetacarpal, new Vector3(6.482523f, 14.634570f, 354.716900f), new Vector3(0.009935f, 0.001930f, 0.034241f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingProximal, new Vector3(55.055830f, 359.556000f, -0.000004f), new Vector3(-0.006232f, -0.002828f, 0.055194f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingIntermediate, new Vector3(62.300520f, 352.578400f, 351.686500f), new Vector3(-0.000215f, 0.000000f, 0.038994f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingDistal, new Vector3(33.542940f, 356.405300f, 359.630000f), new Vector3(0.000045f, 0.000002f, 0.026575f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingTip, new Vector3(-0.000072f, 0.108245f, 0.000002f), new Vector3(0.000025f, 0.000000f, 0.011939f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbMetacarpal, new Vector3(37.284940f, 321.353700f, 75.920430f), new Vector3(-0.028027f, -0.019158f, 0.035960f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbProximal, new Vector3(31.552300f, 12.675390f, 343.794400f), new Vector3(0.000041f, 0.000005f, 0.032511f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbDistal, new Vector3(8.028181f, 354.450200f, 9.698746f), new Vector3(0.000273f, 0.000006f, 0.033791f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbTip, new Vector3(0.000065f, 0.005618f, -0.000017f), new Vector3(0.000108f, 0.000000f, 0.014863f));
    }

    // Pulp Pinch
    public void PulpPinchPose()
    {
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Wrist, new Vector3(0.000000f, 0.000000f, 0.000000f), new Vector3(0.000000f, 0.000000f, 0.000000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexMetacarpal, new Vector3(5.676899f, 342.062900f, 7.561881f), new Vector3(-0.019090f, -0.002262f, 0.035000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexProximal, new Vector3(41.701260f, 15.097410f, 352.690200f), new Vector3(0.014533f, -0.001075f, 0.059612f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexIntermediate, new Vector3(11.665340f, 0.797744f, 356.979500f), new Vector3(0.000199f, -0.000001f, 0.037927f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexDistal, new Vector3(353.473600f, 2.402550f, 358.003200f), new Vector3(-0.000117f, 0.000000f, 0.024298f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexTip, new Vector3(0.000083f, 0.251509f, -0.000001f), new Vector3(0.000106f, 0.000000f, 0.011583f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleMetacarpal, new Vector3(5.368908f, 15.387120f, 336.581600f), new Vector3(0.022962f, -0.009370f, 0.034069f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleProximal, new Vector3(70.401070f, 90.905420f, 95.697590f), new Vector3(0.000050f, -0.000032f, 0.045668f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleIntermediate, new Vector3(85.268030f, 297.487900f, 292.421400f), new Vector3(0.000054f, -0.000001f, 0.030720f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleDistal, new Vector3(72.782470f, 173.665100f, 179.294000f), new Vector3(-0.000017f, 0.000002f, 0.020311f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleTip, new Vector3(-0.000005f, 359.915300f, 0.000000f), new Vector3(-0.000001f, 0.000000f, 0.011909f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleMetacarpal, new Vector3(1.732627f, 356.609600f, 359.865700f), new Vector3(-0.002950f, 0.005866f, 0.035528f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleProximal, new Vector3(85.229520f, 358.519000f, 349.277200f), new Vector3(0.004793f, -0.006582f, 0.060167f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleIntermediate, new Vector3(79.213220f, 353.745700f, 353.105500f), new Vector3(0.000079f, 0.000001f, 0.042928f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleDistal, new Vector3(60.682480f, 353.301700f, 351.795500f), new Vector3(0.000048f, 0.000001f, 0.027550f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleTip, new Vector3(0.000009f, 359.590100f, -0.000002f), new Vector3(-0.000047f, 0.000000f, 0.012203f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Palm, new Vector3(0.000000f, 2.195263f, -0.000001f), new Vector3(0.003114f, 0.000868f, 0.062735f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingMetacarpal, new Vector3(6.482523f, 14.634570f, 354.716900f), new Vector3(0.009935f, 0.001930f, 0.034241f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingProximal, new Vector3(85.238770f, 359.555900f, -0.000016f), new Vector3(-0.006232f, -0.002828f, 0.055194f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingIntermediate, new Vector3(69.293500f, 349.684900f, 349.042300f), new Vector3(-0.000215f, 0.000000f, 0.038994f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingDistal, new Vector3(64.322720f, 355.968400f, 359.288300f), new Vector3(0.000045f, 0.000002f, 0.026575f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingTip, new Vector3(-0.000072f, 0.108245f, 0.000002f), new Vector3(0.000025f, 0.000000f, 0.011939f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbMetacarpal, new Vector3(35.958150f, 12.163890f, 107.559100f), new Vector3(-0.028027f, -0.019158f, 0.035960f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbProximal, new Vector3(358.950600f, 21.579700f, 346.239400f), new Vector3(0.000041f, 0.000005f, 0.032511f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbDistal, new Vector3(3.156421f, 354.323000f, 12.092880f), new Vector3(0.000273f, 0.000006f, 0.033791f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbTip, new Vector3(0.000065f, 0.005618f, -0.000017f), new Vector3(0.000108f, 0.000000f, 0.014863f));
    }

    // Index Pointing
    public void IndexPointingPose()
    {
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Wrist, new Vector3(0.000000f, 0.000000f, 0.000000f), new Vector3(0.000000f, 0.000000f, 0.000000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexMetacarpal, new Vector3(5.676899f, 342.062900f, 7.561881f), new Vector3(-0.019090f, -0.002262f, 0.035000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexProximal, new Vector3(3.160675f, 19.673070f, 354.540500f), new Vector3(0.014533f, -0.001075f, 0.059612f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexIntermediate, new Vector3(5.224306f, 1.138303f, 357.029600f), new Vector3(0.000199f, -0.000001f, 0.037927f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexDistal, new Vector3(353.351400f, 2.406841f, 358.002700f), new Vector3(-0.000117f, 0.000000f, 0.024298f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexTip, new Vector3(0.000083f, 0.251509f, -0.000001f), new Vector3(0.000106f, 0.000000f, 0.011583f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleMetacarpal, new Vector3(5.368908f, 15.387120f, 336.581600f), new Vector3(0.022962f, -0.009370f, 0.034069f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleProximal, new Vector3(48.780000f, 11.267530f, 15.949550f), new Vector3(0.000050f, -0.000032f, 0.045668f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleIntermediate, new Vector3(69.481380f, 353.205700f, 347.434200f), new Vector3(0.000054f, -0.000001f, 0.030720f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleDistal, new Vector3(62.602950f, 354.742700f, 0.454137f), new Vector3(-0.000017f, 0.000002f, 0.020311f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleTip, new Vector3(-0.000005f, 359.915300f, 0.000000f), new Vector3(-0.000001f, 0.000000f, 0.011909f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleMetacarpal, new Vector3(1.732627f, 356.609600f, 359.865700f), new Vector3(-0.002950f, 0.005866f, 0.035528f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleProximal, new Vector3(55.219310f, 7.928792f, 358.445600f), new Vector3(0.004793f, -0.006582f, 0.060167f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleIntermediate, new Vector3(57.716460f, 358.481000f, 357.589200f), new Vector3(0.000079f, 0.000001f, 0.042928f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleDistal, new Vector3(11.782410f, 359.629900f, 355.906800f), new Vector3(0.000048f, 0.000001f, 0.027550f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleTip, new Vector3(0.000009f, 359.590100f, -0.000002f), new Vector3(-0.000047f, 0.000000f, 0.012203f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Palm, new Vector3(0.000000f, 2.195263f, -0.000001f), new Vector3(0.003114f, 0.000868f, 0.062735f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingMetacarpal, new Vector3(6.482523f, 14.634570f, 354.716900f), new Vector3(0.009935f, 0.001930f, 0.034241f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingProximal, new Vector3(40.104760f, 359.556000f, -0.000001f), new Vector3(-0.006232f, -0.002828f, 0.055194f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingIntermediate, new Vector3(68.576610f, 350.064600f, 349.396700f), new Vector3(-0.000215f, 0.000000f, 0.038994f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingDistal, new Vector3(48.063350f, 356.266500f, 359.538500f), new Vector3(0.000045f, 0.000002f, 0.026575f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingTip, new Vector3(-0.000072f, 0.108245f, 0.000002f), new Vector3(0.000025f, 0.000000f, 0.011939f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbMetacarpal, new Vector3(27.892400f, 324.143300f, 76.144560f), new Vector3(-0.028027f, -0.019158f, 0.035960f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbProximal, new Vector3(45.310180f, 334.607600f, 335.641200f), new Vector3(0.000041f, 0.000005f, 0.032511f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbDistal, new Vector3(7.185427f, 354.305000f, 9.679540f), new Vector3(0.000273f, 0.000006f, 0.033791f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbTip, new Vector3(0.000065f, 0.005618f, -0.000017f), new Vector3(0.000108f, 0.000000f, 0.014863f));
    }

    // Platform
    public void PlatformPose()
    {
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Wrist, new Vector3(0.000000f, 0.000000f, 0.000000f), new Vector3(0.000000f, 0.000000f, 0.000000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexMetacarpal, new Vector3(5.676899f, 342.062900f, 7.561881f), new Vector3(-0.019090f, -0.002262f, 0.035000f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexProximal, new Vector3(2.140441f, 19.770640f, 354.545000f), new Vector3(0.014533f, -0.001075f, 0.059612f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexIntermediate, new Vector3(0.412658f, 1.387686f, 357.041900f), new Vector3(0.000199f, -0.000001f, 0.037927f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexDistal, new Vector3(351.774300f, 2.462411f, 357.995500f), new Vector3(-0.000117f, 0.000000f, 0.024298f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_IndexTip, new Vector3(0.000083f, 0.251509f, -0.000001f), new Vector3(0.000106f, 0.000000f, 0.011583f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleMetacarpal, new Vector3(5.368908f, 15.387120f, 336.581600f), new Vector3(0.022962f, -0.009370f, 0.034069f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleProximal, new Vector3(3.269570f, 359.738000f, 10.449530f), new Vector3(0.000050f, -0.000032f, 0.045668f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleIntermediate, new Vector3(358.667400f, 5.099333f, 355.625300f), new Vector3(0.000054f, -0.000001f, 0.030720f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleDistal, new Vector3(357.254400f, 354.329400f, 0.209210f), new Vector3(-0.000017f, 0.000002f, 0.020311f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_LittleTip, new Vector3(-0.000005f, 359.915300f, 0.000000f), new Vector3(-0.000001f, 0.000000f, 0.011909f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleMetacarpal, new Vector3(1.732627f, 356.609600f, 359.865700f), new Vector3(-0.002950f, 0.005866f, 0.035528f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleProximal, new Vector3(4.254850f, 9.139606f, 359.110900f), new Vector3(0.004793f, -0.006582f, 0.060167f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleIntermediate, new Vector3(359.777000f, 0.524492f, 358.712600f), new Vector3(0.000079f, 0.000001f, 0.042928f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleDistal, new Vector3(349.367500f, 1.220514f, 355.923000f), new Vector3(0.000048f, 0.000001f, 0.027550f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_MiddleTip, new Vector3(0.000009f, 359.590100f, -0.000002f), new Vector3(-0.000047f, 0.000000f, 0.012203f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_Palm, new Vector3(0.000000f, 2.195263f, -0.000001f), new Vector3(0.003114f, 0.000868f, 0.062735f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingMetacarpal, new Vector3(6.482523f, 14.634570f, 354.716900f), new Vector3(0.009935f, 0.001930f, 0.034241f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingProximal, new Vector3(-0.000004f, 359.556000f, -0.000002f), new Vector3(-0.006232f, -0.002828f, 0.055194f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingIntermediate, new Vector3(0.655198f, 359.906200f, 356.146000f), new Vector3(-0.000215f, 0.000000f, 0.038994f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingDistal, new Vector3(357.120600f, 356.625300f, 359.691200f), new Vector3(0.000045f, 0.000002f, 0.026575f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_RingTip, new Vector3(-0.000072f, 0.108245f, 0.000002f), new Vector3(0.000025f, 0.000000f, 0.011939f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbMetacarpal, new Vector3(27.847160f, 323.936600f, 76.047940f), new Vector3(-0.028027f, -0.019158f, 0.035960f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbProximal, new Vector3(351.104400f, 9.311426f, 350.200300f), new Vector3(0.000041f, 0.000005f, 0.032511f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbDistal, new Vector3(353.968000f, 352.058400f, 9.656765f), new Vector3(0.000273f, 0.000006f, 0.033791f));
        ApplyBoneTransform(OVRSkeleton.BoneId.XRHand_ThumbTip, new Vector3(0.000065f, 0.005618f, -0.000017f), new Vector3(0.000108f, 0.000000f, 0.014863f));
    }

    private void ApplyBoneTransform(OVRSkeleton.BoneId boneId, Vector3 rotation, Vector3 position)
    {
        // Transform bones rotation and position
        foreach (var bone in rightSkeleton.Bones)
        {
            if (bone.Id == boneId)
            {
                bone.Transform.localEulerAngles = rotation;
                bone.Transform.localPosition = position;
                break; 
            }
        }
    }
    // ----------------------------------------------------------------------

    void LateUpdate()
    {
        rightHand.enabled = (currentMode == HandMode.Rest);

        // Perfomance by mode
        switch (currentMode)
        {
            case HandMode.Rest:  // Rest
                RestPose();
                break;

            case HandMode.Rock:  // Rock
                RockPose();
                break;
            
            case HandMode.Hook:  // Hook
                HookPose();
                break;

            case HandMode.SphericalGrip:  // Spherical Grip
                SphericalGripPose();
                break;

            case HandMode.TripodPinch:  // Tripod Pinch
                TripodPinchPose();
                break;

            case HandMode.ExtensionGrip:  // Extension Grip
                ExtensionGripPose();
                break;
            
            case HandMode.CylindricalGrip:  // Cylindrical Grip
                CylindricalGripPose();
                break;

            case HandMode.DiagonalVolarGrip:  // Diagonal Volar Grip
                DiagonalVolarGripPose();
                break;

            case HandMode.LateralPinch:  // Lateral Pinch
                LateralPinchPose();
                break;

            case HandMode.PulpPinch:  // Pulp Pinch
                PulpPinchPose();
                break;

            case HandMode.IndexPointing:  // Index Pointing
                IndexPointingPose();
                break;

            case HandMode.Platform:  // Platform
                PlatformPose();
                break;
        }
    }
    
    // Set working mode (when gesture changes)
    public void SetRestMode()
    {
        currentMode = HandMode.Rest;
    }

    public void SetRockMode()
    {
        currentMode = HandMode.Rock;
    }

    public void SetHookMode()
    {
        currentMode = HandMode.Hook;
    }

    public void SetSphericalGripMode()
    {
        currentMode = HandMode.SphericalGrip;
    }

    public void SetTripodPinchMode()
    {
        currentMode = HandMode.TripodPinch;
    }

    public void SetExtensionGripMode()
    {
        currentMode = HandMode.ExtensionGrip;
    }

    public void SetCylindricalGripMode()
    {
        currentMode = HandMode.CylindricalGrip;
    }

    public void SetDiagonalVolarGripMode()
    {
        currentMode = HandMode.DiagonalVolarGrip;
    }

    public void SetLateralPinchMode()
    {
        currentMode = HandMode.LateralPinch;
    }

    public void SetPulpPinchMode()
    {
        currentMode = HandMode.PulpPinch;
    }

    public void SetIndexPointingMode()
    {
        currentMode = HandMode.IndexPointing;
    }

    public void SetPlatformMode()
    {
        currentMode = HandMode.Platform;
    }

    // Dynamic: sets mode when gesture changes
    public void ActivateGestureByNumber(int numberReceived)
    {
        switch(numberReceived)
        {
            case 0: SetRestMode(); break;
            case 1: SetCylindricalGripMode(); break;
            case 2: SetPulpPinchMode(); break;
            case 3: SetIndexPointingMode(); break;
        }
    }

}