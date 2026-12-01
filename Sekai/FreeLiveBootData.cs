// Sekai.FreeLiveBootData
namespace Sekai;

class FreeLiveBootData
{
    public FreeLiveBootData(int musicId, string difficulty, int vocalId)
    {
        CallConstructor<LiveBootDataBase>(/* … */);
        return Result();
    }

    public FreeLiveBootData(int musicId, string difficulty, int vocalId, int deckId, LivePlayMode playMode, LiveMusicData.CollaborationModeState collaboModeState, MusicCategory category = (MusicCategory)4)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        CallConstructor<LiveBootDataBase>(/* … */);
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        LiveDeckData.AttachFormationInfo(/* … */);
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<LiveEventData>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public FreeLiveBootData(int musicId, string difficulty, int vocalId, int deckId, int[] formationIndexes, LiveMusicData.CollaborationModeState collaboModeState, bool isOriginalMember = false, LiveScoreMode liveScoreMode = (LiveScoreMode)0, LiveTournamentMode liveTournamentMode = (LiveTournamentMode)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        CallConstructor<LiveBootDataBase>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        LiveDeckData.AttachFormationInfo(/* … */);
        if (w20 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);
        goto B18;

    B17:
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);

    B18:
        UnresolvedCall();
        // cmp w22, #1
        if (ArmCondition.NE) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetActivePreliminaryTournament(/* … */);
        if (x0 == 0) goto B10;
        goto B11;

    B10:

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public string get_CustomMusicScoreAuthorName()
    {
        return Result();
    }

    public string get_CustomMusicScoreId()
    {
        return Result();
    }

    public string get_CustomMusicScorePath()
    {
        return Result();
    }

    public string get_CustomMusicScoreTitle()
    {
        return Result();
    }

    public int[] get_DeckFormationIndexes()
    {
        return Result();
    }

    public bool get_IsOfficialMusicScore()
    {
        return Result();
    }

    public Nullable<MenuScreenType> get_ReturnScreenType()
    {
        return Result();
    }

    public void set_CustomMusicScoreAuthorName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_CustomMusicScoreId(string value)
    {
        TailCall(Unresolved);
    }

    public void set_CustomMusicScorePath(string value)
    {
        TailCall(Unresolved);
    }

    public void set_CustomMusicScoreTitle(string value)
    {
        TailCall(Unresolved);
    }

    public void set_DeckFormationIndexes(int[] value)
    {
        TailCall(Unresolved);
    }

    public void set_IsOfficialMusicScore(bool value)
    {
        return;
    }

    public void set_ReturnScreenType(Nullable<MenuScreenType> value)
    {
        return;
    }

}
