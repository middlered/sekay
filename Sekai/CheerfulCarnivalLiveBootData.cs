// Sekai.CheerfulCarnivalLiveBootData
namespace Sekai;

class CheerfulCarnivalLiveBootData
{
    public CheerfulCarnivalLiveBootData(MultiLivePartyInfo ownPartyInfo, MultiLivePartyInfo opponentPartyInfo, int musicId, string difficulty, int vocalId, int deckId, MultiLiveFormationData[] formationDataArray, LiveType liveType, PartyRoomMeta ownRoomMeta, PartyRoomMeta opponentRoomMeta, LiveMusicData.CollaborationModeState collaboModeState, bool isOriginalMember = false, string randomSeed)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<MultiLiveBootData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x23 == 0) goto B6;
        if (x22 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<LiveEventData>(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public MultiLivePartyInfo get_OpponentPartyInfo()
    {
        return Result();
    }

    public string get_OpponentPartyName()
    {
        return Result();
    }

    public int get_OpponentPartyWinCount()
    {
        return Result();
    }

    public string get_OwnPartyName()
    {
        return Result();
    }

    public int get_OwnPartyWinCount()
    {
        return Result();
    }

}
