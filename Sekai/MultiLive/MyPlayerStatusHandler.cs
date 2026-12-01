// Sekai.MultiLive.MyPlayerStatusHandler
namespace Sekai.MultiLive;

class MyPlayerStatusHandler
{
    public MyPlayerStatusHandler(Player myPlayer, Action<bool> playerPropertySender)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public PlayerStatus ResendPlayerStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B11;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B7:
        if (w8 == 0) goto B12;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.WriteLog(/* … */);
        MultiLive.MyPlayerStatusHandler.SetPlayerStatus(/* … */);
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetPlayerStatus(PlayerStatus status, bool immediate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SetPlayerStatusToCustomScore(MusicDifficulty musicDifficulty, string customScoreId = "")
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x8 == 0) goto B11;
        System.Enum.ToString(/* … */);
        if (x22 == 0) goto B11;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void SetPlayerStatusToFixedMusic(int musicId, EntrustStatus entrustStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x8 == 0) goto B12;
        CallIndirect(x9);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SetPlayerStatusToInGameLiveReady()
    {
        TailCall(Sekai.MultiLive.MyPlayerStatusHandler.SetPlayerStatus);
    }

    public void SetPlayerStatusToLive()
    {
        TailCall(Sekai.MultiLive.MyPlayerStatusHandler.SetPlayerStatus);
    }

    public void SetPlayerStatusToLoadComplete()
    {
        TailCall(Sekai.MultiLive.MyPlayerStatusHandler.SetPlayerStatus);
    }

    public void SetPlayerStatusToLoading()
    {
        TailCall(Sekai.MultiLive.MyPlayerStatusHandler.SetPlayerStatus);
    }

    public void SetPlayerStatusToMatching()
    {
        TailCall(Sekai.MultiLive.MyPlayerStatusHandler.SetPlayerStatus);
    }

    public void SetPlayerStatusToPrepareAPIFinished()
    {
        TailCall(Sekai.MultiLive.MyPlayerStatusHandler.SetPlayerStatus);
    }

    public void SetPlayerStatusToReadyToLive(MusicDifficulty musicDifficulty, string customScoreId = "")
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.ClearSendData(/* … */);
        if (x8 == 0) goto B11;
        System.Enum.ToString(/* … */);
        if (x22 == 0) goto B11;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        CP.Realtime.SyncProperty.AddSendData(/* … */);
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void SetPlayerStatusToResult()
    {
        TailCall(Sekai.MultiLive.MyPlayerStatusHandler.SetPlayerStatus);
    }

    public void SetPlayerStatusToSelectDifficulty()
    {
        TailCall(Sekai.MultiLive.MyPlayerStatusHandler.SetPlayerStatus);
    }

    public void SetPlayerStatusToSelectMusic()
    {
        TailCall(Sekai.MultiLive.MyPlayerStatusHandler.SetPlayerStatus);
    }

    public void SetPlayerStatusToWaitResult()
    {
        TailCall(Sekai.MultiLive.MyPlayerStatusHandler.SetPlayerStatus);
    }

    public Player get_MyPlayer()
    {
        return Result();
    }

    private void set_MyPlayer(Player value)
    {
        TailCall(Unresolved);
    }

}
