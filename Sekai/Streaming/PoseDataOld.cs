// Sekai.Streaming.PoseDataOld
namespace Sekai.Streaming;

class PoseDataOld
{
    public PoseDataOld()
    {
        TailCall(System.Object..ctor);
    }

    public PoseDataOld(PoseData src)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Sekai.Streaming.PoseDataOld.SetPoseData);
    }

    public PoseData CreatePose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Streaming.PoseData>(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x0 == 0) goto B7;
        Streaming.BoneDatas.Copy(/* … */);
        if (x0 == 0) goto B7;
        Streaming.ShapeDatas.Copy(/* … */);
        if (x0 == 0) goto B7;
        Streaming.MusicItemPropBoneDatas.Copy(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public void SetPoseData(PoseData src)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B42;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x22 == 0) goto B5;
        _ = Streaming.PoseData.BoneCount;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B6;

    B5:
        _ = Streaming.PoseData.BoneCount;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        _ = Streaming.PoseData.BoneCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B15;
        goto B9;

    B43:

    B8:
        _ = Streaming.PoseData.BoneCount;
        // cmp x22, w0, sxtw
        if (ArmCondition.GE) goto B15;

    B9:
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        if (x26 == 0) goto B42;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        // cmp x22, x8
        if (ArmCondition.LO) goto B43;

    B44:
        UnresolvedCall();

    B15:
        if (x22 == 0) goto B17;
        _ = Streaming.PoseData.ShapeCount;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B18;

    B17:
        _ = Streaming.PoseData.ShapeCount;
        UnresolvedCall();
        UnresolvedCall();

    B18:
        _ = Streaming.PoseData.ShapeCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B26;

    B20:
        if (x24 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B42;
        // cmp x22, x9
        if (ArmCondition.HS) goto B44;
        _ = Streaming.PoseData.ShapeCount;
        // cmp x22, w0, sxtw
        if (ArmCondition.LT) goto B20;

    B26:
        if (x22 == 0) goto B28;
        _ = Streaming.PoseData.PropBoneCount;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B29;

    B28:
        _ = Streaming.PoseData.PropBoneCount;
        UnresolvedCall();
        UnresolvedCall();

    B29:
        _ = Streaming.PoseData.PropBoneCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B41;
        goto B33;

    B32:
        _ = Streaming.PoseData.PropBoneCount;
        // cmp x22, w0, sxtw
        if (ArmCondition.GE) goto B41;

    B33:
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        if (x9 == 0) goto B42;
        // cmp x22, x10
        if (ArmCondition.HS) goto B44;
        if (x26 == 0) goto B42;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        // cmp x22, x8
        if (ArmCondition.HS) goto B44;
        goto B32;

    B41:
        return;

    B42:
        UnresolvedCall();
    }

}
