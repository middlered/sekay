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
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        Core.Live.SkillTextView.Execute(/* … */);
        return;

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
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

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;
        if ((w9 & (1UL << 0)) != 0) goto B142;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B143;

    B142:
        if ((w9 & (1UL << 0)) != 0) goto B143;

    B11:
        UnresolvedCall();

    B143:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B171;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B6;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B144;
        UnresolvedCall();

    B144:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x19 == 0) goto B59;
        AssetBundleNames.GetCardAssetBundleName(/* … */);
        if (x20 == 0) goto B63;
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
        if (x0 == 0) goto B58;
        Core.Live.SkillTextViewThumbnail.SetFrameColor(/* … */);
        if (x0 == 0) goto B58;
        Core.Live.SkillTextViewThumbnail.SetFrameColor(/* … */);
        if (x0 == 0) goto B58;
        Core.Live.SkillTextViewThumbnail.SetFrameColor(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B151;
        UnresolvedCall();

    B151:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B152;
        UnresolvedCall();

    B152:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B64;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B154;
        UnresolvedCall();

    B154:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x19 == 0) goto B65;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        AssetBundleNames.GetCardAssetBundleName(/* … */);
        if (x20 == 0) goto B66;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B157;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnityEngine.Debug.LogError(/* … */);
        goto B6;

    B157:
        if (x20 == 0) goto B68;
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.Sprite.Create(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B72;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B161;
        UnresolvedCall();

    B161:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x23 == 0) goto B71;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        AssetBundleNames.GetCardAssetBundleName(/* … */);
        if (x21 == 0) goto B69;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (w8 != 0) goto B165;
        UnresolvedCall();

    B165:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B168;
        UnresolvedCall();

    B168:
        UnityEngine.Debug.LogError(/* … */);
        goto B6;

    B40:
        if (x21 == 0) goto B73;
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

    B171:
        UnresolvedCall();
        goto B74;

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
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;

    B173:
        // cmp w1, #1
        if (ArmCondition.NE) goto B176;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B57;
        UnresolvedCall();

    B176:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(MultiLivePartyMember[] members, SkillData[] skillDatas, int eventId)
    {
        // Generated implementations: 1, 36 bytes total.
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
        if (x26 == 0) goto B18;
        if (ArmCondition.LT) goto B23;
        goto B8;

    B27:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B7:
        // cmp x22, x8
        if (ArmCondition.GE) goto B23;

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x22, x8
        if (ArmCondition.HS) goto B24;
        if (x24 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<MultiLivePartyMemberModel>(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x26 == 0) goto B17;
        _ = MultiLivePartyMemberModel.CardId;
        _ = MultiLivePartyMemberModel.Index;
        _ = MultiLivePartyMemberModel.IsTrainingImage;
        if (x27 == 0) goto B17;
        Core.Live.SkillTextView.Setup(/* … */);
        if (x0 != 0) goto B27;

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
