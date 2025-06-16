using UnityEngine;
using Meta.XR;

public class MetaHandRigFollower : MonoBehaviour
{
    [Header("Right Hand Bones")]
    public Transform thumb1, thumb2, thumb3;
    public Transform index1, index2, index3;
    public Transform middle1, middle2, middle3;
    public Transform ring1, ring2, ring3;
    public Transform pinky0, pinky1, pinky2, pinky3;

    void Update()
    {
        var hand = MetaHandTracking.RightHand;

        if (!hand.IsTracked)
            return;

        // 엄지
        thumb1.rotation = hand.GetJointPose(HandJoint.ThumbProximal).rotation;
        thumb2.rotation = hand.GetJointPose(HandJoint.ThumbIntermediate).rotation;
        thumb3.rotation = hand.GetJointPose(HandJoint.ThumbDistal).rotation;

        // 검지
        index1.rotation = hand.GetJointPose(HandJoint.IndexProximal).rotation;
        index2.rotation = hand.GetJointPose(HandJoint.IndexIntermediate).rotation;
        index3.rotation = hand.GetJointPose(HandJoint.IndexDistal).rotation;

        // 중지
        middle1.rotation = hand.GetJointPose(HandJoint.MiddleProximal).rotation;
        middle2.rotation = hand.GetJointPose(HandJoint.MiddleIntermediate).rotation;
        middle3.rotation = hand.GetJointPose(HandJoint.MiddleDistal).rotation;

        // 약지
        ring1.rotation = hand.GetJointPose(HandJoint.RingProximal).rotation;
        ring2.rotation = hand.GetJointPose(HandJoint.RingIntermediate).rotation;
        ring3.rotation = hand.GetJointPose(HandJoint.RingDistal).rotation;

        // 새끼
        pinky0.rotation = hand.GetJointPose(HandJoint.LittleMetacarpal).rotation;
        pinky1.rotation = hand.GetJointPose(HandJoint.LittleProximal).rotation;
        pinky2.rotation = hand.GetJointPose(HandJoint.LittleIntermediate).rotation;
        pinky3.rotation = hand.GetJointPose(HandJoint.LittleDistal).rotation;
    }
}