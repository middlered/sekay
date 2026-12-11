// Sekai.Core.Streaming.StreamingLiveTargetAreaSet
namespace Sekai.Core.Streaming;

class StreamingLiveTargetAreaSet
{
    public StreamingLiveTargetAreaSet(List<StreamingLiveTargetArea> areas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B4;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private bool IsUsable(int index, bool checkFacing, Vector3 from, Vector3 forward, out Vector3 center, out Quaternion rotation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B11;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B16;

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B11:

    B12:
        return Result();

    B13:
        if (x8 == 0) goto B25;
        // cmp w9, w22
        if (ArmCondition.LS) goto B26;
        if (w8 != 0) goto B10;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B17:
        if (x22 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B12;
        Core.Streaming.StreamingLiveTargetArea.TryGetGeometry(/* … */);
        if (w0 == 0) goto B12;
        if (w20 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        // fcmp s0, s1
        goto B12;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    public void Refresh(Transform stageRoot, Transform fallbackTarget)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B32;
        if (w8 == 0) goto B32;
        if (x9 == 0) goto B33;
        // cmp w8, w9
        // cmp w22, #1
        if (ArmCondition.LT) goto B32;
        goto B12;

    B9:
        // cmp x27, x8
        if (ArmCondition.HS) goto B34;
        UnresolvedCall();

    B11:
        if (ArmCondition.EQ) goto B32;

    B12:
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B11;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x8 == 0) goto B33;
        // cmp x27, x9
        if (ArmCondition.HS) goto B34;
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B24;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B21:
        if (x21 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B24:
        _ = UnityEngine.Time.frameCount;
        if (x21 == 0) goto B33;
        // cmp x27, x8
        if (ArmCondition.HS) goto B34;
        // cmp w0, w8
        if (ArmCondition.LT) goto B11;
        _ = UnityEngine.Time.frameCount;
        // cmp x27, x8
        if (ArmCondition.HS) goto B34;
        Core.Streaming.StreamingLiveTargetArea.FindInStage(/* … */);
        if (x26 == 0) goto B33;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B32:
        return;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
    }

    public bool TrySample(out Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Streaming.StreamingLiveTargetAreaSet.TrySampleInternal);
    }

    public bool TrySampleFacing(Vector3 from, Vector3 forward, out Vector3 position)
    {
        TailCall(Sekai.Core.Streaming.StreamingLiveTargetAreaSet.TrySampleInternal);
    }

    private bool TrySampleInternal(bool checkFacing, Vector3 from, Vector3 forward, out Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B49;
        if (w8 == 0) goto B49;
        if (x9 == 0) goto B16;
        // cmp w8, w9
        // cmp w25, #1
        if (ArmCondition.LT) goto B49;
        goto B13;

    B11:
        // fcmp s0, #0.0

    B12:
        // cmp w25, w23
        if (ArmCondition.EQ) goto B17;

    B13:
        Core.Streaming.StreamingLiveTargetAreaSet.IsUsable(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B11;

    B16:
        UnresolvedCall();

    B17:
        if (w22 == 0) goto B49;
        // fcmp s15, #0.0
        if (ArmCondition.HI) goto B21;
        UnityEngine.Random.Range(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B21:
        UnityEngine.Random.Range(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        // fcmp s15, #0.0
        if (ArmCondition.HI) goto B33;
        goto B28;

    B27:
        // cmp w25, w23
        if (ArmCondition.EQ) goto B43;

    B28:
        Core.Streaming.StreamingLiveTargetAreaSet.IsUsable(/* … */);
        if (w0 == 0) goto B27;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        // fcmp s14, #0.0
        if (ArmCondition.LS) goto B41;
        goto B27;

    B33:
        goto B36;

    B34:

    B35:
        // cmp w25, w23
        if (ArmCondition.EQ) goto B43;

    B36:
        Core.Streaming.StreamingLiveTargetAreaSet.IsUsable(/* … */);
        if (w0 == 0) goto B35;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        // fcmp s0, #0.0
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B35;
        // fcmp s14, s0
        if (ArmCondition.PL) goto B34;

    B41:
        if (x0 == 0) goto B16;
        goto B46;

    B43:
        if ((w22 & (1UL << 31)) != 0) goto B49;
        if (x0 == 0) goto B16;

    B46:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        goto B52;

    B49:

    B50:
        return Result();

    B51:
        _ = UnityEngine.Random.insideUnitCircle;

    B52:
        goto B50;
    }

    public bool get_HasUsableArea()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B6:
        if (w8 == 0) goto B15;
        if (x9 == 0) goto B16;
        // cmp w8, w9
        if (ArmCondition.LT) goto B15;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        Core.Streaming.StreamingLiveTargetAreaSet.IsUsable(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        // cmp w22, w20
        if (ArmCondition.NE) goto B10;

    B14:
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    public bool get_IsEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w8, #0
        return Result();

    B4:
        return Result();
    }

}
