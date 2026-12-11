// Sekai.Core.Live.PraiseTextViewGroup
namespace Sekai.Core.Live;

class PraiseTextViewGroup
{
    public PraiseTextViewGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        Core.Live.SkillTextViewAnimation.Clear(/* … */);
        goto B5;

    B14:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x19 == 0) goto B7;
        TailCall(Sekai.AssetManager.Dispose);

    B7:
        UnresolvedCall();
    }

    public void Execute(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Core.Live.SkillTextViewAnimation.Execute(/* … */);
        return;

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void Load()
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

    B2:
        if (x0 == 0) goto B35;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B60:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B28;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B5;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x20 == 0) goto B30;
        System.String.op_Equality(/* … */);
        AssetBundleNames.GetCardAssetBundleName(/* … */);
        if (x22 == 0) goto B33;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.Sprite.Create(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x0 == 0) goto B29;
        Core.Live.SkillTextViewThumbnail.Initialize(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        goto B5;

    B26:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
        goto B34;

    B29:
        UnresolvedCall();
        goto B34;

    B30:
        UnresolvedCall();
        goto B34;

    B31:
        UnresolvedCall();
        goto B34;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(MultiLivePartyMember[] members)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B17;

    B5:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B6:
        // cmp x24, x8
        if (ArmCondition.GE) goto B14;

    B17:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        Core.Live.SkillTextViewAnimation.Initialize(/* … */);
        if (x0 != 0) goto B5;

    B13:
        UnresolvedCall();

    B14:
        return;
    }

}
