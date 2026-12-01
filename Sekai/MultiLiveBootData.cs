// Sekai.MultiLiveBootData
namespace Sekai;

class MultiLiveBootData
{
    public MultiLiveBootData(MultiLivePartyInfo partyInfo, int musicId, string difficulty, int vocalId, int deckId, MultiLiveFormationData[] formationDataArray, LiveType liveType, LiveMusicData.CollaborationModeState collaboModeState, bool isOriginalMember = false, string randomSeed, bool isTournamentScoreCalculate = false, bool isHiddenPlayerInfo = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        CallConstructor<LiveBootDataBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w28 == 0) goto B4;
        CallConstructor<LiveModelData>(/* … */);
        goto B5;

    B4:
        CallConstructor<LiveModelData>(/* … */);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterMusicAll(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<MultiLiveScoreData>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x21 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<LiveEventData>(/* … */);
        UnresolvedCall();
        return Result();

    B9:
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

    public bool get_IsHiddenPlayerInfo()
    {
        return Result();
    }

    public bool get_IsOfficialMusicScore()
    {
        return Result();
    }

    public bool get_IsTournamentScoreCalculate()
    {
        return Result();
    }

    public MultiLiveFormationData[] get_MultiLiveFormationDataArray()
    {
        return Result();
    }

    public MultiLivePartyInfo get_MultiLivePartyInfo()
    {
        return Result();
    }

    public MultiLiveScoreData get_MultiLiveScoreData()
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

    public void set_IsHiddenPlayerInfo(bool value)
    {
        return;
    }

    public void set_IsOfficialMusicScore(bool value)
    {
        return;
    }

    public void set_IsTournamentScoreCalculate(bool value)
    {
        return;
    }

    public void set_MultiLiveFormationDataArray(MultiLiveFormationData[] value)
    {
        TailCall(Unresolved);
    }

    public void set_MultiLivePartyInfo(MultiLivePartyInfo value)
    {
        TailCall(Unresolved);
    }

    public void set_MultiLiveScoreData(MultiLiveScoreData value)
    {
        TailCall(Unresolved);
    }

}
