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

    public PlayerFrameModel(int playerFrameId, PlayerFrameAttachStatus status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<ApiData.UserPlayerFrame>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B5;
        System.Enum.ToString(/* … */);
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

    B2:
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterPlayerFrame(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterPlayerFrameGroup(/* … */);
        TailCall(Unresolved);

    B9:
        return;

    B10:
        UnresolvedCall();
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

    public bool get_IsSetting()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #0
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

}
