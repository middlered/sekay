// Sekai.MultiLivePlayerCellBase
namespace Sekai;

class MultiLivePlayerCellBase
{
    protected MultiLivePlayerCellBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.PlayerFrameCell.Dispose);

    B2:
        UnresolvedCall();
    }

    public void HideReady()
    {
        if (x0 == 0) goto B7;
        TailCall(Sekai.UIPartsDifficultyReadyInfo.Hide);

    B7:
        UnresolvedCall();
    }

    public void HideSelectDifficulty()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsMultiLiveDifficulty.Hide);

    B5:
        UnresolvedCall();
    }

    protected void OnDestroy()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.PlayerFrameCell.Dispose);

    B5:
        UnresolvedCall();
    }

    public void RefreshPlayerFrame(int playerFrameId, List<PlayerFramePartsLayoutItem> partsLayout)
    {
        TailCall(Sekai.MultiLivePlayerCellBase.SetupFrame);
    }

    protected void SetupFrame(int playerFrameId, List<PlayerFramePartsLayoutItem> partsLayout, PlayerFrameModel.PlayerFrameCellType type = (PlayerFrameModel.PlayerFrameCellType)1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        if (x21 == 0) goto B9;
        _ = PlayerFrameModel.ExistPlayerFrame;
        if (w8 == 0) goto B7;
        if (x0 == 0) goto B9;
        PlayerFrameCell.Show(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.PlayerFrameCell.Setup);

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.PlayerFrameCell.Hide);

    B9:
        UnresolvedCall();
    }

    protected void SetupFrame(int playerFrameId, PlayerFrameModel.PlayerFrameCellType type = (PlayerFrameModel.PlayerFrameCellType)1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        if (x21 == 0) goto B9;
        _ = PlayerFrameModel.ExistPlayerFrame;
        if (w8 == 0) goto B7;
        if (x0 == 0) goto B9;
        PlayerFrameCell.Show(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.PlayerFrameCell.Setup);

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.PlayerFrameCell.Hide);

    B9:
        UnresolvedCall();
    }

    protected void SetupPlayerInfo(PlayerInfo data)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public string get_UserId()
    {
        return Result();
    }

    protected void set_UserId(string value)
    {
        TailCall(Unresolved);
    }

}
