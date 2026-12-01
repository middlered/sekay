// Sekai.PlayerFrameModel
namespace Sekai;

class PlayerFrameModel
{
    public PlayerFrameModel(UserPlayerFrame userPlayerFrame)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.PlayerFrameModel.InitializeMasterData);
    }

    public PlayerFrameModel(int playerFrameId, PlayerFrameAttachStatus status, List<PlayerFramePartsLayoutItem> partsLayout)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<ApiData.UserPlayerFrame>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B5;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        ApiData.UserPlayerFrame.InitPlayerFrameAttachStatus(/* … */);
        PlayerFrameModel.InitializeMasterData(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public string GetAssetBundleName(PlayerFrameModel.PlayerFrameCellType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B5;
        if (x8 == 0) goto B6;

    B4:
        System.Int32.ToString(/* … */);
        goto B7;

    B5:
        if (x8 != 0) goto B4;

    B6:

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public string GetPartAssetBundleName(PlayerFrameModel.PlayerFrameCellType type, int gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetTargetCharacterMasterPlayerFramePart(/* … */);
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B11;

    B8:
        System.Int32.ToString(/* … */);
        goto B12;

    B9:
        return Result();

    B10:
        if (x8 != 0) goto B8;

    B11:

    B12:
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        return Result();

    B15:
        UnresolvedCall();
    }

    public string GetThumbnailAssetBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public string GetThumbnailAssetName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        System.Int32.ToString(/* … */);
        TailCall(System.String.Format);

    B4:
        UnresolvedCall();
    }

    private void InitializeMasterData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterPlayerFrame(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterPlayerFrameGroup(/* … */);
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B16;
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B16:
        return;

    B10:
        UnresolvedCall();
    }

    public PlayerFrameAttachStatus get_AttachStatus()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_CanEditColor()
    {
        _ = PlayerFrameModel.IsCombination;
        if (w0 == 0) goto B6;
        if (x8 == 0) goto B3;

    B3:
        if (x9 == 0) goto B5;

    B5:
        // cmp w8, w9

    B6:
        return Result();
    }

    public int get_EditCount()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_ExistPlayerFrame()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        // cmp x8, #0
        return Result();

    B3:
        return Result();
    }

    public string get_FrameDescription()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        return Result();

    B5:
        return Result();
    }

    public string get_FrameName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        return Result();

    B5:
        return Result();
    }

    public int get_GroupSeq()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_IsColorSettingCompleted()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w8, #0
        return Result();

    B5:
        return Result();
    }

    public bool get_IsCombination()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        // cmp w19, #1
        return Result();
    }

    public bool get_IsSetting()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        return Result();
    }

    public int get_MaxEditCount()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_PartsCount()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public List<PlayerFramePartsLayoutItem> get_PartsLayout()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_PlayerFrameGroupId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_PlayerFrameId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_PlayerFrameSeq()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

}
