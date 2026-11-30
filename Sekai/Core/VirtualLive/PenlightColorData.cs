// Sekai.Core.VirtualLive.PenlightColorData
namespace Sekai.Core.VirtualLive;

class PenlightColorData
{
    static PenlightColorData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MasterPenlightColorModel.CreateDummyModel(/* … */);
        UnresolvedCall();
        MasterSubGameCharacterPenlightColorModel.CreateDummyModel(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        MasterPenlightColorModel.CreateDummyModel(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public PenlightColorData(MasterPenlightColorModel masterPenlightColor, MasterSubGameCharacterPenlightColorModel subGameCharacterPenlightColor)
    {
        // Generated implementations: 1, 92 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B10;
        _ = MasterPenlightColorModel.IsExist;
        if (w0 == 0) goto B10;
        _ = MasterPenlightColorModel.Id;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        // cmn w8, #1
        UnresolvedCall();
        CallConstructor<MasterSubGameCharacterPenlightColorModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B54;
        _ = MasterPenlightColorModel.CharacterId;
        // cmp w0, #0
        UnityEngine.Resources.Load<object>(/* … */);
        goto B25;

    B10:
        if (x0 == 0) goto B22;
        _ = MasterSubGameCharacterPenlightColorModel.IsExist;
        if (w0 == 0) goto B22;
        if (x0 == 0) goto B54;
        _ = MasterSubGameCharacterPenlightColorModel.Id;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        // cmn w8, #1
        UnresolvedCall();
        CallConstructor<MasterPenlightColorModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B54;
        UnresolvedCall();
        if (x8 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        _ = MasterSubGameCharacterPenlightColorModel.Character2dId;
        if (w0 == 0) goto B29;
        if (x0 == 0) goto B54;
        _ = MasterSubGameCharacterPenlightColorModel.Character2dId;
        goto B32;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<MasterPenlightColorModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterSubGameCharacterPenlightColorModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.U2D.SpriteAtlas>(/* … */);

    B25:
        TailCall(Unresolved);

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        AssetBundleUtility.LoadAsset<object>(/* … */);
        goto B25;

    B29:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterSubGameCharacterPenlightColors(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B54;

    B32:
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        if (x22 == 0) goto B54;
        _ = Character2DModel.Exist;
        if ((w0 & (1UL << 0)) == 0) goto B39;
        _ = Character2DModel.CharacterIconAssetBundleName;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        AssetBundleNames.GetUIPartsCharacterIconAssetBundleName(/* … */);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        AssetBundleUtility.LoadAsset<object>(/* … */);
        goto B49;

    B39:
        if (x8 == 0) goto B50;
        if ((w8 & (1UL << 0)) == 0) goto B51;

    B41:
        if (w8 == 0) goto B52;

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<MasterPenlightColorModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterSubGameCharacterPenlightColorModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.U2D.SpriteAtlas>(/* … */);

    B49:
        UnresolvedCall();
        return Result();

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B51:
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B54:
        UnresolvedCall();
    }

    public void Build(int penlightColorId, int subGameCharacterPenlightColorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #0
        if (ArmCondition.GT) goto B7;
        // cmp w20, #1
        if (ArmCondition.GE) goto B7;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        return;

    B7:
        if (w21 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterPenlightColor(/* … */);
        if (w20 != 0) goto B14;
        if (x21 != 0) goto B16;
        goto B4;

    B12:
        if (w20 == 0) goto B4;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetSubGameCharacterPenlightColor(/* … */);
        if (x21 == 0) goto B19;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<MasterPenlightColorModel>(/* … */);
        UnresolvedCall();
        goto B23;

    B19:
        if (x0 == 0) goto B4;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterSubGameCharacterPenlightColorModel>(/* … */);

    B23:
        UnresolvedCall();
        return;

    B24:
        UnresolvedCall();
    }

    public static PenlightColorData GetRandom(UnitType unitType = (UnitType)1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetRandomMasterPenlightColor(/* … */);
        UnresolvedCall();
        CallConstructor<MasterPenlightColorModel>(/* … */);
        TailCall(Sekai.Core.VirtualLive.PenlightColorData..ctor);

    B4:
        UnresolvedCall();
    }

    public bool get_ExistMasterPenlightColor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x0 == 0) goto B8;

    B3:
        if (w9 != 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B9;

    B5:
        TailCall(Sekai.MasterPenlightColorModel.get_IsExist);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public bool get_ExistSubGameCharacterPenlightColor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x0 == 0) goto B8;

    B3:
        if (w9 != 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B9;

    B5:
        TailCall(Sekai.MasterSubGameCharacterPenlightColorModel.get_IsExist);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public string get_IconImageName()
    {
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public bool get_IsOff()
    {
        return Result();
    }

    public MasterPenlightColorModel get_MasterPenlightColor()
    {
        return Result();
    }

    public string get_PenlightIconImageName()
    {
        return Result();
    }

    public MasterSubGameCharacterPenlightColorModel get_SubGameCharacterPenlightColor()
    {
        return Result();
    }

    private void set_Id(int value)
    {
        return;
    }

    private void set_IsOff(bool value)
    {
        return;
    }

    private void set_MasterPenlightColor(MasterPenlightColorModel value)
    {
        TailCall(Unresolved);
    }

    private void set_SubGameCharacterPenlightColor(MasterSubGameCharacterPenlightColorModel value)
    {
        TailCall(Unresolved);
    }

}
