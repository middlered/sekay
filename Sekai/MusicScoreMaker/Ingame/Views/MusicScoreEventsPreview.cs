// Sekai.MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicScoreEventsPreview
{
    public MusicScoreEventsPreview()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ClearReverseLookupMaps()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B5;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B5:
        UnresolvedCall();
    }

    private void CreateFocusTicksBalloon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w9 == 0) goto B20;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B21;
        goto B23;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnityEngine.Object.set_name(/* … */);
        if (x21 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (x22 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnClickEvent>(/* … */);
        MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllAndAddListener(/* … */);

    B16:
        if (x0 == 0) goto B26;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        if (w9 != 0) goto B4;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B21:
        if (x0 == 0) goto B26;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B37;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x20 == 0) goto B36;
        if (x0 == 0) goto B18;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllListeners(/* … */);

    B18:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        goto B35;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;

    B29:
        if (x0 == 0) goto B37;
        if (x8 == 0) goto B32;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B37;

    B32:
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B35:
        return;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static float ExtractFloatFromChangeValue(object changeValue, float fallback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B6;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B8;

    B5:
        return Result();

    B6:
        // cmp x8, x9
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        return Result();

    B8:
        // cmp x8, x9
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    private static string ExtractTimeSignatureText(object changeValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B7;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B9;

    B5:
        // cmp x8, x1
        if (ArmCondition.EQ) goto B13;

    B6:
        return Result();

    B7:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B16;
        // cmp x8, x1
        if (ArmCondition.NE) goto B5;

    B9:
        // cmp x8, x9
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.FormatTimeSignatureText);

    B13:
        // cmp x8, x9
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        if (w8 == 0) goto B17;
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.FormatTimeSignatureText);

    B16:
        return Result();

    B17:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.FormatTimeSignatureText);

    B18:
        UnresolvedCall();
    }

    public RectTransform FindBalloonRectTransformFromId(int eventDataID)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B13;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B13;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B8:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B14;
        return Result();

    B13:
        return Result();

    B14:
        if (x0 == 0) goto B21;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    public RectTransform GetBalloonInstanceRectTransform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B18;
        if (x0 == 0) goto B56;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B56;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B50;

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x0 == 0) goto B49;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B49;
        if (x0 == 0) goto B56;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B22:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B55;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B52;
        goto B53;

    B48:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B49:

    B50:
        return Result();

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B53;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B57;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B50;

    B55:
        UnresolvedCall();
        goto B58;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();

    B58:
        goto B75;
        goto B75;
        goto B75;
        goto B70;
        goto B75;
        goto B75;
        goto B75;
        goto B70;
        goto B70;
        goto B75;
        goto B75;
        goto B75;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B73:
        UnresolvedCall();
        goto B79;
        goto B75;

    B75:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B49;
        UnresolvedCall();

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
    }

    private string GetCachedFloatString(float floatValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.Single.ToString(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private string GetMusicScoreEventDisplayValue(MusicScoreEventData eventData, MusicScoreMakerData MusicScoreMakerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x21 == 0) goto B8;
        if (x0 == 0) goto B8;
        // cmp w10, #3
        if (ArmCondition.NE) goto B9;
        // cmp x8, x9
        if (ArmCondition.NE) goto B9;
        return Result();

    B8:
        return Result();

    B9:
        // cmp x8, x1
        if (ArmCondition.EQ) goto B12;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B18;
        TailJumpIndirect(x2);

    B12:
        // cmp x8, x9
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        System.Single.ToString(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B17:
        return Result();

    B18:
        // cmp x8, x9
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        System.Single.ToString(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    private MusicEventBalloonPreview GetOrCreateBalloon(long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B8;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;
        goto B19;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B8:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if (x22 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnClickEvent>(/* … */);
        MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllAndAddListener(/* … */);

    B15:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private Vector2 GetParentSize()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.RectTransform.rect;
        return Result();

    B2:
        UnresolvedCall();
    }

    private Dictionary<long, List<MusicScoreEventData>> GroupEventsByTicksAndGetFocusEventValues(List<MusicScoreEventData> eventDataList, long focusTicks, out float bpm, out string timeSignatureText)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x23 == 0) goto B36;
        if (x0 == 0) goto B37;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B6:

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B38;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        // cmp w27, #1
        if (ArmCondition.LT) goto B35;

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B34;
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B25:
        if (x0 == 0) goto B37;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.GT) goto B34;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B32;
        if (w8 != 0) goto B34;
        // cmp x21, x20
        if (ArmCondition.LT) goto B34;
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.ExtractFloatFromChangeValue(/* … */);
        // cmp w27, w24
        if (ArmCondition.NE) goto B20;
        goto B35;

    B32:
        // cmp x21, x8
        if (ArmCondition.LT) goto B34;
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.ExtractTimeSignatureText(/* … */);
        UnresolvedCall();

    B34:
        // cmp w27, w24
        if (ArmCondition.NE) goto B20;

    B35:

    B36:
        return Result();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B18;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void HideFocusTicksBalloon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B30;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x20 == 0) goto B29;
        if (x0 == 0) goto B18;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllListeners(/* … */);

    B18:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B29:
        UnresolvedCall();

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
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x8 == 0) goto B4;

    B2:
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.CreateFocusTicksBalloon(/* … */);
        return;

    B3:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B4:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.CreateFocusTicksBalloon(/* … */);
        return;
    }

    private void UpdateBalloonEvents(MusicEventBalloonPreview musicEventBalloon, List<MusicScoreEventData> events, MusicScoreMakerData MusicScoreMakerData, long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x20 == 0) goto B11;
        // cmp w26, #1
        if (ArmCondition.LT) goto B10;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.GetMusicScoreEventDisplayValue(/* … */);
        if (x24 == 0) goto B11;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w26, w23
        if (ArmCondition.NE) goto B6;

    B10:
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.UpdateEventActiveState(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.UpdateEventActiveState(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.UpdateEventActiveState(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.UpdateTimeSignatureErrorState(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void UpdateBalloonForTicks(long ticks, List<MusicScoreEventData> events, long startTicks, long endTicks, Vector2 parentSize, MusicScoreMakerData MusicScoreMakerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.GetOrCreateBalloon(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.UpdateBalloonPosition(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.UpdateBalloonEvents(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void UpdateBalloonPosition(MusicEventBalloonPreview musicEventBalloon, long ticks, long startTicks, long endTicks, Vector2 parentSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x23 == 0) goto B19;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B7:
        if (w9 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B18;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B19;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void UpdateEventActiveState(MusicEventBalloonPreview musicEventBalloon, MusicScoreEventType eventType, Dictionary<MusicScoreEventType, ValueTuple<int, string>> eventDataMap)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x20 == 0) goto B8;
        MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview.SetEventActive(/* … */);
        return;

    B6:
        if (x20 == 0) goto B8;
        MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview.SetEventActive(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void UpdateFocusTicksBalloon(long focusTicks, float focusBpm, string focusTimeSignatureText, long startTicks, long endTicks, Vector2 parentSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp x21, x20
        if (ArmCondition.LT) goto B7;
        // cmp x21, x19
        if (ArmCondition.GT) goto B7;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B6:
        return;

    B7:
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.HideFocusTicksBalloon);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B9:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.GetCachedFloatString(/* … */);
        if (x24 == 0) goto B18;
        MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview.SetEventActive(/* … */);
        if (x24 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview.UpdateSeparatorVisibility(/* … */);
        if (x0 == 0) goto B18;
        MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview.SetEventActive(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.UpdateFocusTicksBalloonPosition);

    B18:
        UnresolvedCall();
    }

    private void UpdateFocusTicksBalloonPosition(long focusTicks, long startTicks, long endTicks, Vector2 parentSize)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B21;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        // cmp x8, x22
        if (ArmCondition.NE) goto B11;
        // cmp x8, x21
        if (ArmCondition.NE) goto B11;
        // cmp x8, x19
        if (ArmCondition.NE) goto B11;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B21;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreScale(/* … */);
        if (w8 == 0) goto B17;
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate;
        // fcmp d10, #0.0
        if (ArmCondition.GT) goto B18;

    B15:
        if (x0 != 0) goto B19;
        goto B22;

    B17:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate;
        // fcmp d10, #0.0
        if (ArmCondition.LE) goto B15;

    B18:
        if (x0 == 0) goto B22;

    B19:
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B22;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private void UpdateTimeSignatureErrorState(MusicEventBalloonPreview musicEventBalloon, List<MusicScoreEventData> events, MusicScoreMakerData MusicScoreMakerData, long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x21 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B14;
        // cmp w22, w8
        if (ArmCondition.LT) goto B7;

    B10:
        if (x19 == 0) goto B29;
        goto B28;

    B12:
        if (x19 == 0) goto B29;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview.SetTimeSignatureErrorActive);

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        if (x20 == 0) goto B29;
        // cmp w9, #1
        if (ArmCondition.LT) goto B25;
        goto B19;

    B18:
        // cmp w21, w8
        if (ArmCondition.GE) goto B25;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        // cmp w9, #5
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, w22
        if (ArmCondition.NE) goto B18;
        goto B26;

    B25:

    B26:
        if (x19 == 0) goto B29;

    B28:
        MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview.SetTimeSignatureErrorActive(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    public void UpdateView(MusicScoreMakerData MusicScoreMakerData, long startTicks, long endTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B34;
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B124;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B124;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.GroupEventsByTicksAndGetFocusEventValues(/* … */);
        if (x0 == 0) goto B124;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B124;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x24 == 0) goto B124;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B118;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B120;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B14;

    B34:
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.HideFocusTicksBalloon);

    B35:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B36:
        if (x19 == 0) goto B124;
        UnresolvedCall();
        if (w0 == 0) goto B40;
        // cmp w2, #1
        if (ArmCondition.LT) goto B41;
        System.Array.Clear(/* … */);
        goto B41;

    B40:

    B41:
        if (x0 == 0) goto B124;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B43:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B71;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B48;
        goto B49;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B49;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B53;
        goto B54;

    B52:
        if ((w9 & (1UL << 0)) != 0) goto B54;

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B58;
        goto B59;

    B57:
        if ((w9 & (1UL << 0)) != 0) goto B59;

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        if (x0 == 0) goto B122;
        UnresolvedCall();
        goto B43;

    B64:
        if (x0 == 0) goto B121;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        if (x25 == 0) goto B126;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B125;
        UnresolvedCall();
        goto B43;

    B71:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B72:
        if (x0 == 0) goto B124;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B74:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B83;
        if ((w9 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B79;
        goto B80;

    B78:
        if ((w9 & (1UL << 0)) != 0) goto B80;

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B116;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B117;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B74;

    B83:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B84:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B86;

    B85:
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.UpdateBalloonForTicks(/* … */);

    B86:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B114;
        if ((w9 & (1UL << 0)) != 0) goto B90;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B91;
        goto B92;

    B90:
        if ((w9 & (1UL << 0)) != 0) goto B92;

    B91:
        UnresolvedCall();

    B92:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B95;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B96;
        goto B97;

    B95:
        if ((w9 & (1UL << 0)) != 0) goto B97;

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B101;
        goto B102;

    B100:
        if ((w9 & (1UL << 0)) != 0) goto B102;

    B101:
        UnresolvedCall();

    B102:
        UnresolvedCall();
        UnresolvedCall();
        if (x2 == 0) goto B119;
        if (w8 == 0) goto B86;
        // cmp x24, x26
        if (ArmCondition.LT) goto B106;
        // cmp x24, x23
        if (ArmCondition.LE) goto B85;

    B106:
        if (x0 == 0) goto B123;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B86;
        if (w8 != 0) goto B110;
        UnresolvedCall();

    B110:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B86;
        if (x0 == 0) goto B128;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B127;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B86;

    B114:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B115:
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.UpdateFocusTicksBalloon(/* … */);
        return;

    B116:
        UnresolvedCall();
        goto B129;

    B117:
        UnresolvedCall();
        goto B129;

    B118:
        UnresolvedCall();
        goto B129;

    B119:
        UnresolvedCall();
        goto B129;

    B120:
        UnresolvedCall();
        goto B129;

    B121:
        UnresolvedCall();
        goto B129;

    B122:
        UnresolvedCall();
        goto B129;

    B123:
        UnresolvedCall();
        goto B129;

    B124:
        UnresolvedCall();

    B125:
        UnresolvedCall();
        goto B129;

    B126:
        UnresolvedCall();
        goto B129;

    B127:
        UnresolvedCall();
        goto B129;

    B128:
        UnresolvedCall();

    B129:
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B162;
        goto B162;
        goto B162;
        goto B168;
        goto B168;
        goto B168;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B173;
        goto B173;
        goto B162;
        goto B168;
        goto B173;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B162;
        goto B168;
        goto B173;
        goto B178;
        goto B173;
        goto B162;
        goto B162;

    B162:
        // cmp w1, #1
        if (ArmCondition.NE) goto B165;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x25 == 0) goto B72;
        goto B180;

    B165:
        UnresolvedCall();
        goto B182;
        goto B168;
        goto B168;

    B168:
        // cmp w1, #1
        if (ArmCondition.NE) goto B171;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B115;
        UnresolvedCall();

    B171:
        UnresolvedCall();
        goto B182;
        goto B173;

    B173:
        // cmp w1, #1
        if (ArmCondition.NE) goto B177;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x25 == 0) goto B36;
        goto B180;

    B177:
        UnresolvedCall();
        goto B182;

    B178:
        // cmp w1, #1
        if (ArmCondition.NE) goto B181;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x25 == 0) goto B84;

    B180:
        UnresolvedCall();

    B181:
        UnresolvedCall();

    B182:
        UnresolvedCall();
        UnresolvedCall();
    }

    public Dictionary<long, MusicEventBalloonPreview> get_BalloonDict()
    {
        return Result();
    }

    public RectTransform get_RectTransform()
    {
        return Result();
    }

}
