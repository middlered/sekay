// Sekai.CheerfulCarnivalLiveResultData
namespace Sekai;

class CheerfulCarnivalLiveResultData
{
    public CheerfulCarnivalLiveResultData(LiveScore ownResult, int tapCount, bool isSuperFever, CheerfulCarnivalLiveResultData.UserScoreInfo[] otherScores, IReadOnlyList<MasterInGameCutInCharactersModel> playedCutIns)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public bool get_IsSuperFever()
    {
        return Result();
    }

    public CheerfulCarnivalLiveResultData.UserScoreInfo[] get_OtherScores()
    {
        return Result();
    }

    public LiveResultDataBase get_OwnScore()
    {
        return Result();
    }

    public IReadOnlyList<MasterInGameCutInCharactersModel> get_PlayedCutIns()
    {
        return Result();
    }

}
