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
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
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
        if (x20 == 0) goto B64;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x9 == 0) goto B50;
        if (x8 == 0) goto B64;
        // cmp w10, w9
        if (ArmCondition.NE) goto B51;
        goto B52;

    B50:
        if (x8 == 0) goto B64;

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B64;

    B52:
        goto B54;

    B53:
        if (x8 == 0) goto B64;

    B54:
        // cmp x22, x9
        if (ArmCondition.GE) goto B55;
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B53;
        if (x26 == 0) goto B64;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        // cmp x22, x8
        if (ArmCondition.HS) goto B42;
        goto B53;

    B55:
        if (x9 == 0) goto B59;
        if (x8 == 0) goto B64;
        // cmp w10, w9
        if (ArmCondition.NE) goto B60;
        goto B61;

    B59:
        if (x8 == 0) goto B64;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B64;

    B61:

    B62:
        // cmp x22, x9
        if (ArmCondition.GE) goto B65;
        if (x24 == 0) goto B64;
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B64;
        // cmp x22, x9
        if (ArmCondition.HS) goto B42;
        if (x8 != 0) goto B62;

    B64:
        UnresolvedCall();

    B65:
        if (x9 == 0) goto B69;
        if (x8 == 0) goto B64;
        // cmp w10, w9
        if (ArmCondition.NE) goto B70;
        goto B71;

    B69:
        if (x8 == 0) goto B64;

    B70:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B64;

    B71:
        goto B74;

    B72:

    B73:
        if (x8 == 0) goto B64;

    B74:
        // cmp x22, x9
        if (ArmCondition.GE) goto B75;
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B73;
        if (x9 == 0) goto B64;
        // cmp x22, x10
        if (ArmCondition.HS) goto B42;
        if (x26 == 0) goto B64;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        // cmp x22, x8
        if (ArmCondition.LO) goto B72;

    B42:
        UnresolvedCall();

    B75:
        return;
    }

}
