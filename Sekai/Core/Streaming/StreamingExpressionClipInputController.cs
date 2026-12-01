// Sekai.Core.Streaming.StreamingExpressionClipInputController
namespace Sekai.Core.Streaming;

class StreamingExpressionClipInputController
{
    public StreamingExpressionClipInputController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetBlendShapeController(BlendShapeController blendShapeController, ExpressionLipSyncExcludeShape lipSyncExcludeShape)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        _ = Streaming.BlendShapeController.BlendShapeCount;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        _ = Streaming.BlendShapeController.BlendShapeCount;
        UnresolvedCall();
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void SetExpressionProperty(List<ExpressionPresetData.BlendShapeData> blendShapeProperty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp x8, x20
        if (ArmCondition.EQ) goto B19;
        if (x8 == 0) goto B24;
        // cmp w9, #1
        if (ArmCondition.LT) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if (x9 == 0) goto B22;
        // cmp w10, w11
        if (ArmCondition.HS) goto B20;
        goto B8;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
        goto B23;

    B21:
        UnresolvedCall();
        goto B23;

    B22:
        UnresolvedCall();

    B23:

    B24:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        goto B20;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B22:
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if (x8 == 0) goto B14;

    B9:
        // cmp x20, x9
        if (ArmCondition.GE) goto B23;
        if (x9 == 0) goto B14;
        // cmp x20, x10
        if (ArmCondition.HS) goto B21;
        if (x0 == 0) goto B14;
        Streaming.BlendShapeController.SetBlendShapeWeight(/* … */);
        if (x8 != 0) goto B9;

    B14:
        UnresolvedCall();

    B23:
        if (w9 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B17:
        if (x0 == 0) goto B14;
        TailCall(CPE.Live.ExpressionLipSyncExcludeShape.UpdateExclude);

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

}
