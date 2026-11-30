// Sekai.ChallengeLiveBootData
namespace Sekai;

class ChallengeLiveBootData
{
    public ChallengeLiveBootData(int musicId, string difficulty, int vocalId, int characterId, int[] deckCardIds, LiveMusicData.CollaborationModeState collaboModeState)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        CallConstructor<LiveBootDataBase>(/* … */);
        UnresolvedCall();
        CallConstructor<LiveDeckData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        LiveDeckData.AttachFormationInfo(/* … */);
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);
        UnresolvedCall();
        _ = EventUtility.CheckPlayableInSession;
        if (w0 == 0) goto B6;
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B6;
        goto B7;

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public int get_CharacterId()
    {
        return Result();
    }

    public int[] get_DeckFormationIndexes()
    {
        return Result();
    }

    private void set_CharacterId(int value)
    {
        return;
    }

    public void set_DeckFormationIndexes(int[] value)
    {
        TailCall(Unresolved);
    }

}
