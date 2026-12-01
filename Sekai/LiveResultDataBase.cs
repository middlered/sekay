// Sekai.LiveResultDataBase
namespace Sekai;

class LiveResultDataBase
{
    public LiveResultDataBase(int totalScore, int perfectCount, int greatCount, int goodCount, int badCount, int missCount, int maxCombo, int fastCount, int lateCount, int flickCount, int life, int tapCount, int technicalScore = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public LivePersonalResultData get_myResult()
    {
        return Result();
    }

    public void set_myResult(LivePersonalResultData value)
    {
        TailCall(Unresolved);
    }

}
