// Sekai.FreeLiveResultData
namespace Sekai;

class FreeLiveResultData
{
    public FreeLiveResultData(int totalScore, int perfectCount, int greatCount, int goodCount, int badCount, int missCount, int autoCount, int maxCombo, int fastCount, int lateCount, int flickCount, int life, int tapCount, bool auto, IReadOnlyList<MasterInGameCutInCharactersModel> playedCutIns)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public int get_AutoCount()
    {
        return Result();
    }

    public int get_ContinueCount()
    {
        return Result();
    }

    public bool get_IsAuto()
    {
        return Result();
    }

    public IReadOnlyList<MasterInGameCutInCharactersModel> get_PlayedCutIns()
    {
        return Result();
    }

    public void set_AutoCount(int value)
    {
        return;
    }

    public void set_ContinueCount(int value)
    {
        return;
    }

    public void set_IsAuto(bool value)
    {
        return;
    }

}
