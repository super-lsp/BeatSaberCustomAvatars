using System;
using Unity.Collections;
using UnityEngine;

namespace UnityEngine.XR.Hands
{
    public enum XRHandJointID
    {
        Invalid = 0,
        BeginMarker,
        Wrist,
        Palm,
        ThumbMetacarpal,
        ThumbProximal,
        ThumbDistal,
        ThumbTip,
        IndexMetacarpal,
        IndexProximal,
        IndexIntermediate,
        IndexDistal,
        IndexTip,
        MiddleMetacarpal,
        MiddleProximal,
        MiddleIntermediate,
        MiddleDistal,
        MiddleTip,
        RingMetacarpal,
        RingProximal,
        RingIntermediate,
        RingDistal,
        RingTip,
        LittleMetacarpal,
        LittleProximal,
        LittleIntermediate,
        LittleDistal,
        LittleTip,
        EndMarker
    }

    public enum XRHandFingerID
    {
        Thumb = 0,
        Index = 1,
        Middle = 2,
        Ring = 3,
        Little = 4
    }

    public static class XRHandExtensions
    {
        public static int ToIndex(this XRHandJointID jointID) => (int)jointID - 1;
        public static XRHandJointID GetFrontJointID(this XRHandFingerID fingerID) => XRHandJointID.Wrist;
        public static XRHandJointID GetBackJointID(this XRHandFingerID fingerID) => XRHandJointID.Wrist;
    }

    public struct XRHandJoint
    {
        public bool TryGetPose(out Pose pose)
        {
            pose = default;
            return false;
        }
    }

    public struct XRHand
    {
        public NativeArray<XRHandJoint> m_Joints;
    }

    public class XRHandSubsystem : ISubsystem
    {
        [Flags]
        public enum UpdateSuccessFlags
        {
            None = 0,
            LeftHandJoints = 1,
            RightHandJoints = 2,
            All = 3
        }

        public enum UpdateType
        {
            Dynamic,
            BeforeRender
        }

        public bool running { get; private set; }

        public XRHand leftHand;
        public XRHand rightHand;

        public event Action<XRHandSubsystem, UpdateSuccessFlags, UpdateType> updatedHands;

        public void Start()
        {
            running = true;
        }

        public void Stop()
        {
            running = false;
        }

        public void Destroy()
        {
            running = false;
        }
    }
}
