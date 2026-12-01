// Sekai.Core.Live.SoloSkillTextViewGroup
namespace Sekai.Core.Live;

class SoloSkillTextViewGroup
{
    public SoloSkillTextViewGroup()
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
        goto B26;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B10:
        UnresolvedCall();

    B26:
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

    public void Execute(int index, LiveScore score, bool isEncore = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        Core.Live.SkillTextView.Execute(/* … */);
        return;

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B8:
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
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B53;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B53;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B108:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B125;

    B109:
        if ((w9 & (1UL << 0)) != 0) goto B125;

    B10:
        UnresolvedCall();

    B125:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B40;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B126;
        UnresolvedCall();

    B126:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x19 == 0) goto B140;
        AssetBundleNames.GetCardAssetBundleName(/* … */);
        if (x20 == 0) goto B39;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x0 == 0) goto B139;
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.Sprite.Create(/* … */);
        if (x0 == 0) goto B42;
        Core.Live.SkillTextViewThumbnail.Initialize(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B115;
        UnresolvedCall();

    B115:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B108;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B46;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B131;
        UnresolvedCall();

    B131:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x19 == 0) goto B47;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        AssetBundleNames.GetCardAssetBundleName(/* … */);
        if (x20 == 0) goto B45;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x0 == 0) goto B44;
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.Sprite.Create(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B49;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x23 == 0) goto B50;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        AssetBundleNames.GetCardAssetBundleName(/* … */);
        if (x21 == 0) goto B51;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x0 == 0) goto B48;
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.Sprite.Create(/* … */);
        if (x0 == 0) goto B43;
        Core.Live.SkillTextViewThumbnail.Initialize(/* … */);
        if (x0 == 0) goto B43;
        Core.Live.SkillTextViewThumbnail.Initialize(/* … */);
        goto B108;

    B35:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B36:
        return;

    B139:
        UnresolvedCall();
        goto B52;

    B140:
        UnresolvedCall();
        goto B52;

    B39:
        UnresolvedCall();
        goto B52;

    B40:
        UnresolvedCall();
        goto B52;

    B41:
        UnresolvedCall();
        goto B52;

    B42:
        UnresolvedCall();
        goto B52;

    B43:
        UnresolvedCall();
        goto B52;

    B44:
        UnresolvedCall();
        goto B52;

    B45:
        UnresolvedCall();
        goto B52;

    B46:
        UnresolvedCall();
        goto B52;

    B47:
        UnresolvedCall();
        goto B52;

    B48:
        UnresolvedCall();
        goto B52;

    B49:
        UnresolvedCall();
        goto B52;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:

    B53:
        UnresolvedCall();
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;

    B103:
        // cmp w1, #1
        if (ArmCondition.NE) goto B106;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B36;
        UnresolvedCall();

    B106:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(LiveDeckMember[] members, SkillData[] skillDatas, int eventId)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
        if (x9 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B34;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B28:
        // cmp x20, x8
        if (ArmCondition.GE) goto B24;

    B34:
        UnresolvedCall();
        CallConstructor<Core.Live.SoloSkillTextViewGroup.<>c__DisplayClass3_0>(/* … */);
        // cmp x20, x8
        if (ArmCondition.HS) goto B25;
        if (x24 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x8 == 0) goto B18;
        if (x9 == 0) goto B18;
        System.Int64.ToString(/* … */);
        if (x25 == 0) goto B18;
        Core.Live.SkillTextView.Setup(/* … */);
        if (x8 == 0) goto B18;
        if (x0 != 0) goto B6;

    B18:
        UnresolvedCall();

    B19:
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B36:
        UnresolvedCall();
        CallConstructor<Core.Live.SoloSkillTextViewGroup.<>c__DisplayClass3_0>(/* … */);
        // cmp x22, x8
        if (ArmCondition.HS) goto B25;
        if (x20 == 0) goto B18;
        UnresolvedCall();
        // cmp x22, x8
        if (ArmCondition.LT) goto B36;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

}
