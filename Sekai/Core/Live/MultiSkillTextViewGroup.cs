// Sekai.Core.Live.MultiSkillTextViewGroup
namespace Sekai.Core.Live;

class MultiSkillTextViewGroup
{
    public MultiSkillTextViewGroup()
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
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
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

    public void Execute(int index, LiveScore score, bool isEncore = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B10;
        Core.Live.SkillTextView.Execute(/* … */);
        return;

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B10:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B67;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B67;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        UnityEngine.Debug.LogError(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;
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
        if (x19 == 0) goto B58;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B6;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x20 == 0) goto B59;
        // cmp w8, #0
        AssetBundleNames.GetCardAssetBundleName(/* … */);
        if (x21 == 0) goto B63;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x0 == 0) goto B61;
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.Sprite.Create(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x0 == 0) goto B60;
        Core.Live.SkillTextViewThumbnail.Initialize(/* … */);
        Core.Live.SkillTextView.SetThumbnailFrameColor(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        if (w8 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        if (w8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B64;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x20 == 0) goto B65;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, #0
        AssetBundleNames.GetCardAssetBundleName(/* … */);
        if (x21 == 0) goto B66;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B40:
        if (x21 == 0) goto B71;
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.Sprite.Create(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B68;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x24 == 0) goto B69;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, #0
        AssetBundleNames.GetCardAssetBundleName(/* … */);
        if (x22 == 0) goto B72;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnityEngine.Debug.LogError(/* … */);
        goto B6;

    B52:
        if (x22 == 0) goto B73;
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.Sprite.Create(/* … */);
        if (x0 == 0) goto B70;
        Core.Live.SkillTextViewThumbnail.Initialize(/* … */);
        if (x0 == 0) goto B70;
        Core.Live.SkillTextViewThumbnail.Initialize(/* … */);
        goto B6;

    B56:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B57:
        return;

    B58:
        UnresolvedCall();
        goto B74;

    B59:
        UnresolvedCall();
        goto B74;

    B60:
        UnresolvedCall();
        goto B74;

    B61:
        UnresolvedCall();
        goto B74;

    B62:
        UnresolvedCall();
        goto B74;

    B63:
        UnresolvedCall();
        goto B74;

    B64:
        UnresolvedCall();
        goto B74;

    B65:
        UnresolvedCall();
        goto B74;

    B66:
        UnresolvedCall();
        goto B74;

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        goto B74;

    B69:
        UnresolvedCall();
        goto B74;

    B70:
        UnresolvedCall();
        goto B74;

    B71:
        UnresolvedCall();
        goto B74;

    B72:
        UnresolvedCall();
        goto B74;

    B73:
        UnresolvedCall();

    B74:
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;

    B137:
        // cmp w1, #1
        if (ArmCondition.NE) goto B140;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B57;
        UnresolvedCall();

    B140:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(MultiLivePartyMember[] members, SkillData[] skillDatas, int eventId)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        // cmp w8, #1
        if (x21 == 0) goto B18;
        if (ArmCondition.LT) goto B23;
        goto B8;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B7:
        // cmp x22, x8
        if (ArmCondition.GE) goto B23;

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x22, x8
        if (ArmCondition.HS) goto B24;
        if (x25 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<MultiLivePartyMemberModel>(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x27 == 0) goto B17;
        _ = MultiLivePartyMemberModel.CardId;
        _ = MultiLivePartyMemberModel.Index;
        _ = MultiLivePartyMemberModel.IsTrainingImage;
        if (x28 == 0) goto B17;
        Core.Live.SkillTextView.Setup(/* … */);
        if (x0 != 0) goto B6;

    B17:
        UnresolvedCall();

    B18:
        if (ArmCondition.LT) goto B23;

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x22, x8
        if (ArmCondition.HS) goto B24;
        if (x21 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B20;

    B23:
        return;

    B24:
        UnresolvedCall();
    }

}
