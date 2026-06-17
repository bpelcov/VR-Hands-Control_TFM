using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/* Copy movements of one hand to the other one.
   Grab and release objects. */

public class HandMirrorAndGrab : MonoBehaviour
{
    // INSPECTOR ------------------------------------------------------------
    [Header("References")]
    public OVRHand leftHand;   // Left Hand
    public OVRHand rightHand;  // Right Hand

    [Header("Interaction configuration")]
    // Default values
    public float pinchThreshold = 0.7f; // Threshold for pinch detection [0,1]
    public float grabDistance = 0.07f;  // Max. distance to take objects
    public LayerMask grabbableLayer;    // Layer of grabbalbe objects

    [Header("Control mode")]
    public GameObject interactPanel_HandControl;  // Initial interactable panel with buttons

    // Usage modes
    public enum HandMode
    {
        Normal,
        LeftHandAsSource,
        RightHandAsSource
    }
    public HandMode currentMode = HandMode.Normal;
    // ----------------------------------------------------------------------

    // Dictionary of hand bones (for mapping)
    private Dictionary<OVRSkeleton.BoneId, Transform> leftBones;
    private Dictionary<OVRSkeleton.BoneId, Transform> rightBones;

    // References to skeletons
    private OVRSkeleton leftSkeleton;
    private OVRSkeleton rightSkeleton;

    // Grab state
    private bool isLeftPinching = false;
    private bool isRightPinching = false;
    private GameObject leftGrabbedObject;
    private GameObject rightGrabbedObject;
    private Vector3 leftGrabOffset;  // Position offset when grabbing
    private Vector3 rightGrabOffset;
    private Quaternion leftGrabRotationOffset;  // Rotation offset when grabbing
    private Quaternion rightGrabRotationOffset;

    // Positions of index and thumb tips (to compute pinch)
    private Transform leftThumbTip;
    private Transform leftIndexTip;
    private Transform rightThumbTip;
    private Transform rightIndexTip;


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
            
        // Obtain references to fingertips 
        leftThumbTip = leftBones[OVRSkeleton.BoneId.Hand_ThumbTip];
        leftIndexTip = leftBones[OVRSkeleton.BoneId.Hand_IndexTip];

        rightThumbTip = rightBones[OVRSkeleton.BoneId.Hand_ThumbTip];
        rightIndexTip = rightBones[OVRSkeleton.BoneId.Hand_IndexTip];
    }
        

    // MIRROR HAND ---------------------------------------------------------
    // Mirror rotation
    Quaternion MirrorRotation(Quaternion q)
    {
        return new Quaternion(-q.x, q.y, q.z, -q.w);  // X-axis invertion
    }

    // Mirror bones
    void MirrorHand(Dictionary<OVRSkeleton.BoneId, Transform> srcBones, Dictionary<OVRSkeleton.BoneId, Transform> dstBones)
    {
        foreach (var boneId in srcBones.Keys)
        {
            if (!dstBones.ContainsKey(boneId))
                continue;

            Transform src = srcBones[boneId];
            Transform dst = dstBones[boneId];

            dst.rotation = MirrorRotation(src.rotation);
        }
    }
    // ----------------------------------------------------------------------


    // GRAB AND RELEASE OBJECTS (PINCH) -------------------------------------
    // Obtain pinch strength
    float GetPinchStrength(OVRHand hand)
    {
        // Built-in function of OVRHand (value between 0=no pinch and 1=max pinch)
        return hand.GetFingerPinchStrength(OVRHand.HandFinger.Index);
    }

    // Obtain pinch position
    Vector3 GetPinchPosition(Transform thumbTip, Transform indexTip)
    {
        // Middle point between thumb and index
        return (thumbTip.position + indexTip.position) / 2f;
    }

    // Call grab
    void HandlePinchInteraction()
    {
        // Left Hand
        HandleHandPinch(rightHand, leftThumbTip, leftIndexTip, ref isLeftPinching, ref leftGrabbedObject, ref leftGrabOffset, ref leftGrabRotationOffset);
        // Right Hand
        HandleHandPinch(leftHand, rightThumbTip, rightIndexTip, ref isRightPinching, ref rightGrabbedObject, ref rightGrabOffset, ref rightGrabRotationOffset);
    }

    // Grab object
    void HandleHandPinch(OVRHand hand, Transform thumbTip, Transform indexTip, ref bool isPinching, ref GameObject grabbedObject, ref Vector3 grabOffset, ref Quaternion grabRotationOffset)
    {
        float pinchStrength = GetPinchStrength(hand);
        Vector3 pinchPosition = GetPinchPosition(thumbTip, indexTip);
        
        // Spot the signs of a pinch
        if (!isPinching && pinchStrength > pinchThreshold)
        {
            // Search for objects near pinch position
            Collider[] nearbyObjects = Physics.OverlapSphere(pinchPosition, grabDistance, grabbableLayer);
            
            if (nearbyObjects.Length > 0)
            {
                // Grab nearest object
                GameObject closestObject = null;
                float closestDistance = float.MaxValue;
                
                foreach (var collider in nearbyObjects)
                {
                    float distance = Vector3.Distance(pinchPosition, collider.transform.position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestObject = collider.gameObject;
                    }
                }
                
                if (closestObject != null)
                {
                    // Initiate grab
                    isPinching = true;
                    grabbedObject = closestObject;
                    grabOffset = grabbedObject.transform.position - pinchPosition;
                    grabRotationOffset = Quaternion.Inverse(hand.transform.rotation) * grabbedObject.transform.rotation;
                    
                    // Disable object's physics whilst grabbing
                    Rigidbody rb = grabbedObject.GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        rb.isKinematic = true;
                    }
                }
            }
        }

        // If pinching and release
        else if (isPinching && pinchStrength < pinchThreshold)
        {
            if (grabbedObject != null)
            {
                // Activate again object's physics
                Rigidbody rb = grabbedObject.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = false;
                }
                
                grabbedObject = null;
            }
            isPinching = false;
        }
        
        // Update position of grabbed object
        if (isPinching && grabbedObject != null)
        {
            grabbedObject.transform.position = pinchPosition + grabOffset;
            grabbedObject.transform.rotation = hand.transform.rotation * grabRotationOffset;
        }
    }
    // --------------------------------------------------------------------


    void LateUpdate()
    {
        // Perfomance by mode
        switch (currentMode)
        {
            case HandMode.Normal:  // Normal hand
                break;

            case HandMode.LeftHandAsSource:  // Left hand as source
                MirrorHand(leftBones, rightBones);       
                break;

            case HandMode.RightHandAsSource:  // Right hand as source
                MirrorHand(rightBones, leftBones);
                break;
        }

        HandlePinchInteraction();
    }

    // Set mode (called from buttons)
    public void SetLeftHand()
    {
        currentMode = HandMode.LeftHandAsSource;
        interactPanel_HandControl.SetActive(false);  // Hide interactable panel
    }

    public void SetRightHand()
    {
        currentMode = HandMode.RightHandAsSource;
        interactPanel_HandControl.SetActive(false);  // Hide interactable panel
    }
} 