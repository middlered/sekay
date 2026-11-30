// Sekai.LiveBootDataBase
namespace Sekai;

class LiveBootDataBase
{
    public LiveBootDataBase(int musicId, string difficulty, int vocalId, LiveType liveType, LiveMusicData.CollaborationModeState collaboModeState)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<LiveMusicData>(/* … */);
        UnresolvedCall();
        LiveSettingData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public LiveBootDataBase(int musicId, string difficulty, int vocalId, int deckId, LiveType liveType, LiveMusicData.CollaborationModeState collaboModeState, bool is6MemberMv = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<LiveDeckData>(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<LiveMusicData>(/* … */);
        UnresolvedCall();
        LiveSettingData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        _ = EventUtility.CheckPlayableInSession;
        if (w0 == 0) goto B7;
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B7;
        goto B8;

    B7:

    B8:
        return Result();
    }

    public void SetLiveMode(LiveSettingData.LiveModeType liveMode)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #4
        if (ArmCondition.HI) goto B18;
        TailJumpIndirect(x10);
        goto B17;
        goto B17;
        goto B17;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = MasterMusic.Categories;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #0
        goto B17;

    B17:

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public LiveBundleBuildData get_BundleBuildData()
    {
        return Result();
    }

    public LiveDeckData get_DeckData()
    {
        return Result();
    }

    public bool get_IsAuto()
    {
        return Result();
    }

    public bool get_IsEventPlayed()
    {
        return Result();
    }

    public LiveEventData get_LiveEventData()
    {
        return Result();
    }

    public LiveModelData get_LiveModelData()
    {
        return Result();
    }

    public LivePlayMode get_LivePlayMode()
    {
        return Result();
    }

    public LiveScoreMode get_LiveScoreMode()
    {
        return Result();
    }

    public LiveSettingData get_LiveSettingData()
    {
        return Result();
    }

    public LiveTournamentMode get_LiveTournamentMode()
    {
        return Result();
    }

    public LiveType get_LiveType()
    {
        return Result();
    }

    public MVQualityType get_MVQualityType()
    {
        return Result();
    }

    public MusicCategory get_MusicCategory()
    {
        return Result();
    }

    public LiveMusicData get_MusicData()
    {
        return Result();
    }

    public int get_PlayEventId()
    {
        return Result();
    }

    public string get_UserLiveId()
    {
        return Result();
    }

    public bool get_canSkipDisplayMusicInfo()
    {
        return Result();
    }

    private void set_BundleBuildData(LiveBundleBuildData value)
    {
        TailCall(Unresolved);
    }

    public void set_DeckData(LiveDeckData value)
    {
        TailCall(Unresolved);
    }

    public void set_IsAuto(bool value)
    {
        return;
    }

    protected void set_IsEventPlayed(bool value)
    {
        return;
    }

    public void set_LiveEventData(LiveEventData value)
    {
        TailCall(Unresolved);
    }

    public void set_LiveModelData(LiveModelData value)
    {
        TailCall(Unresolved);
    }

    public void set_LivePlayMode(LivePlayMode value)
    {
        return;
    }

    public void set_LiveScoreMode(LiveScoreMode value)
    {
        return;
    }

    public void set_LiveSettingData(LiveSettingData value)
    {
        TailCall(Unresolved);
    }

    public void set_LiveTournamentMode(LiveTournamentMode value)
    {
        return;
    }

    public void set_MVQualityType(MVQualityType value)
    {
        return;
    }

    public void set_MusicCategory(MusicCategory value)
    {
        return;
    }

    public void set_MusicData(LiveMusicData value)
    {
        TailCall(Unresolved);
    }

    protected void set_PlayEventId(int value)
    {
        return;
    }

    public void set_UserLiveId(string value)
    {
        TailCall(Unresolved);
    }

    public void set_canSkipDisplayMusicInfo(bool value)
    {
        return;
    }

}
