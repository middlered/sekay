// Sekai.StreamingLive.Utility.CharacterAssetBundleNameBuilderSekai
namespace Sekai.StreamingLive.Utility;

class CharacterAssetBundleNameBuilderSekai
{
    public CharacterAssetBundleNameBuilderSekai()
    {
        TailCall(System.Object..ctor);
    }

    public void AddAssetBundleNames(StreamingLiveData.CharacterCostumeData costumeData, HashSet<string> datas)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B36;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B23;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetLiveCharacterFaceModelName(/* … */);
        if (x19 == 0) goto B36;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetLiveCharacterBodyModelName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        AssetBundleNames.GetLiveCharacterColorTextureName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B12:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        AssetBundleNames.GetLiveHeadOptionalModelName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        AssetBundleNames.GetLiveHeadOptionalColorTextureName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B19:
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        UnresolvedCall();
        System.String.Format(/* … */);
        // cmp w10, #1
        if (ArmCondition.NE) goto B53;
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        AssetBundleNames.GetStreamingLiveMusicItemModelName(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;
        goto B31;

    B23:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B25:
        if (w8 == 0) goto B34;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        CP.LogUtility.LogError(/* … */);
        goto B31;

    B53:
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        AssetBundleNames.GetLiveMusicItemModelName(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B56:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B36:
        UnresolvedCall();
    }

}
