// Sekai.Avatar.AvatarData
namespace Sekai.Avatar;

class AvatarData
{
    private AvatarData()
    {
        TailCall(System.Object..ctor);
    }

    public AvatarData(AvatarInfoData avatarInfo) // void Sekai_Avatar_AvatarData___ctor (Sekai_Avatar_AvatarData_o* __this, Sekai_Mysekai_Multi_AvatarInfoData_o* avatarInfo, const MethodInfo* method);
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Sekai.Avatar.AvatarData.Build);
    }

    public AvatarData(AvatarInfoData avatarInfo) // void Sekai_Avatar_AvatarData___ctor (Sekai_Avatar_AvatarData_o* __this, Sekai_SuperVirtualLive_AvatarInfoData_o* avatarInfo, const MethodInfo* method);
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Sekai.Avatar.AvatarData.Build);
    }

    public AvatarData(UserAvatar userAvatar, int penlightId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B29;
        MasterDataManager.GetMasterAvatarCostume(/* … */);
        goto B36;

    B35:

    B36:
        if (x19 == 0) goto B29;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B29;
        MasterDataManager.GetMasterAvatarAccessory(/* … */);
        goto B40;

    B15:

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B29;
        MasterDataManager.GetMasterAvatarSkinColor(/* … */);
        goto B43;

    B21:

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B47;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B29;
        MasterDataManager.GetMasterAvatarCoordinate(/* … */);
        goto B48;

    B47:

    B48:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterPenlight(/* … */);
        UnresolvedCall();
        return Result();

    B29:
        UnresolvedCall();
    }

    public AvatarData(VirtualLiveAvatarInfoData avatarInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterAvatarCostume(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterAvatarAccessory(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterAvatarSkinColor(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterAvatarCoordinate(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterPenlight(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public AvatarData(int avatarCostumeId, int avatarAccessoryId, int avatarSkinColorId, int avatarCoordinateId, int penlightId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterAvatarCostume(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterAvatarAccessory(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterAvatarSkinColor(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterAvatarCoordinate(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterPenlight(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void Build(AvatarInfoData avatarInfo) // void Sekai_Avatar_AvatarData__Build (Sekai_Avatar_AvatarData_o* __this, Sekai_Mysekai_Multi_AvatarInfoData_o* avatarInfo, const MethodInfo* method);
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if (w8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterAvatarCostume(/* … */);
        if (x19 != 0) goto B8;
        goto B18;

    B7:
        if (x19 == 0) goto B18;

    B8:
        UnresolvedCall();
        if (w8 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterAvatarAccessory(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B16;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterAvatarSkinColor(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B17;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterAvatarCoordinate(/* … */);
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B17:
        TailCall(Unresolved);

    B18:
        UnresolvedCall();
    }

    public void Build(AvatarInfoData avatarInfo) // void Sekai_Avatar_AvatarData__Build (Sekai_Avatar_AvatarData_o* __this, Sekai_SuperVirtualLive_AvatarInfoData_o* avatarInfo, const MethodInfo* method);
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        if (w8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterAvatarCostume(/* … */);
        if (x19 != 0) goto B8;
        goto B21;

    B7:
        if (x19 == 0) goto B21;

    B8:
        UnresolvedCall();
        if (w8 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterAvatarAccessory(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B18;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterAvatarSkinColor(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B19;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterAvatarCoordinate(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B20;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterPenlight(/* … */);
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B20:
        TailCall(Unresolved);

    B21:
        UnresolvedCall();
    }

    public bool CheckSameData(AvatarData target)
    {
        // cmp x0, x1
        if (ArmCondition.EQ) goto B22;
        if (x1 == 0) goto B24;
        // cmp x8, #0
        // cmp x9, #0
        // cmp w10, w11
        if (ArmCondition.EQ) goto B23;
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B24;
        // cmp w8, w9
        if (ArmCondition.NE) goto B23;

    B6:
        // cmp x8, #0
        // cmp x9, #0
        // cmp w10, w11
        if (ArmCondition.EQ) goto B23;
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B24;
        // cmp w8, w9
        if (ArmCondition.NE) goto B23;

    B10:
        // cmp x8, #0
        // cmp x9, #0
        // cmp w10, w11
        if (ArmCondition.EQ) goto B23;
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B24;
        // cmp w8, w9
        if (ArmCondition.NE) goto B23;

    B14:
        // cmp x8, #0
        // cmp x9, #0
        // cmp w10, w11
        if (ArmCondition.EQ) goto B23;
        if (x8 == 0) goto B18;
        if (x9 == 0) goto B24;
        // cmp w8, w9
        if (ArmCondition.NE) goto B23;

    B18:
        // cmp x8, #0
        // cmp x9, #0
        // cmp w10, w11
        if (ArmCondition.EQ) goto B23;
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B24;
        // cmp w8, w9
        if (ArmCondition.NE) goto B23;

    B22:
        return Result();

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    public static AvatarData CreateDefaultAvatar()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterPenlight(/* … */);
        if (x19 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public List<string> GetAssetBundleNames()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B14;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetVirtualLiveAvatarSkinBundleName(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B24;

    B25:
        AssetBundleNames.GetVirtualLiveAvatarDecorationBundleName(/* … */);
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleNames.GetVirtualLivePenlightBundleName(/* … */);
        UnresolvedCall();

    B13:
        return Result();

    B14:
        if (x8 == 0) goto B20;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleNames.GetVirtualLiveAvatarSkinBundleName(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        if (x8 != 0) goto B26;
        goto B9;

    B20:
        if (x20 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B26:
        if (w9 != 0) goto B25;
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();
    }

    public MasterAvatarAccessory get_MasterAvatarAccessory()
    {
        return Result();
    }

    public MasterAvatarCoordinate get_MasterAvatarCoordinate()
    {
        return Result();
    }

    public MasterAvatarCostume get_MasterAvatarCostume()
    {
        return Result();
    }

    public MasterAvatarSkinColor get_MasterAvatarSkinColor()
    {
        return Result();
    }

    public MasterPenlight get_MasterPenlight()
    {
        return Result();
    }

    public void set_MasterAvatarAccessory(MasterAvatarAccessory value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterAvatarCoordinate(MasterAvatarCoordinate value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterAvatarCostume(MasterAvatarCostume value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterAvatarSkinColor(MasterAvatarSkinColor value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterPenlight(MasterPenlight value)
    {
        TailCall(Unresolved);
    }

}
