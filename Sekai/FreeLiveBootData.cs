// Sekai.FreeLiveBootData
namespace Sekai;

class FreeLiveBootData
{
    public FreeLiveBootData(int musicId, string difficulty, int vocalId, int deckId, LivePlayMode playMode, LiveMusicData.CollaborationModeState collaboModeState, MusicCategory category = (MusicCategory)4)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<LiveBootDataBase>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        LiveDeckData.AttachFormationInfo(/* … */);
        if (w20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);
        UnresolvedCall();
        // cmp w22, #1
        if (ArmCondition.EQ) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);
        UnresolvedCall();
        // cmp w22, #1
        if (ArmCondition.NE) goto B11;

    B7:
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

    public int[] get_DeckFormationIndexes()
    {
        return Result();
    }

    public void set_DeckFormationIndexes(int[] value)
    {
        TailCall(Unresolved);
    }

}
