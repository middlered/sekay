// Sekai.Core.CameraAdjustment
namespace Sekai.Core;

class CameraAdjustment
{
    public CameraAdjustment()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static int GetCharacterIndex(CameraAdjustment.Target t)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Live.Model.MusicVideoModel.IsExistInstance;
        if (w0 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x9 == 0) goto B11;
        if (x10 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        if (x9 == 0) goto B11;

    B6:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B18;
        // cmp w8, #0

    B18:
        return Result();

    B11:
        UnresolvedCall();
    }

    private float GetHeightOffset(CameraAdjustment.Target t)
    {
        // cmn w1, #1
        if (ArmCondition.EQ) goto B12;
        Core.CameraAdjustment.GetCharacterIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B12;
        if (x8 == 0) goto B13;
        // cmp w0, w9
        if (ArmCondition.GE) goto B12;
        // cmp w9, w20
        if (ArmCondition.NE) goto B6;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B7;

    B6:

    B7:
        if (x9 == 0) goto B13;
        // cmp w0, w10
        if (ArmCondition.HS) goto B14;
        if (x10 == 0) goto B13;
        // cmp w0, w11
        if (ArmCondition.HS) goto B14;

    B12:
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.localPosition;
        Core.CameraAdjustment.GetHeightOffset(/* … */);
        Core.CameraAdjustment.GetHeightOffset(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        // fcmp s12, s1
        // fcmp s12, #0.0
        // fcmp s1, #0.0
        TailCall(UnityEngine.Transform.set_localPosition);

    B3:
        UnresolvedCall();
    }

    public void SetCharacterHeight(float[] heightArray, float[] heightOffsets, float[] defaultHeightOffsets)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

}
