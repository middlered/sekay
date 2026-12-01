// Sekai.Core.Streaming.StreamingExpressionClip
namespace Sekai.Core.Streaming;

class StreamingExpressionClip
{
    public StreamingExpressionClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Playables.Playable.Create);
    }

    public List<ExpressionPresetData.BlendShapeData> GetBlendShapeProperty()
    {
        return Result();
    }

    public string GetExpressionName()
    {
        return Result();
    }

    private ExpressionPresetData GetPresetData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B20;

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        goto B13;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B5:
        if ((w1 & (1UL << 31)) != 0) goto B13;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        // cmp w1, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public void SetExpressionTable(FacialExpressionTable facialExpressionTable)
    {
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B2;
        TailCall(Sekai.Core.Streaming.StreamingExpressionClip.UpdateExpression);

    B2:
        return;
    }

    public void UpdateExpression()
    {
        if ((w8 & (1UL << 0)) == 0) goto B42;
        if (w9 == 0) goto B43;

    B41:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B25;

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B41;

    B43:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B6:
        Core.Streaming.StreamingExpressionClip.GetPresetData(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B25;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CPE.Live.ExpressionPresetData.BlendShapeData>(/* … */);
        if (x28 == 0) goto B27;
        if (x23 == 0) goto B28;
        if (x22 == 0) goto B26;
        UnresolvedCall();
        goto B13;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        _ = UnityEngine.Object.name;
        UnresolvedCall();

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B29;

    B27:
        UnresolvedCall();
        goto B29;

    B28:
        UnresolvedCall();

    B29:

    B30:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public FacialExpressionTable get_FacialExpressionTable()
    {
        return Result();
    }

    public int get_PresetIndex()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

}
