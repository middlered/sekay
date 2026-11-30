// Sekai.AnotherCutIn.MultiLiveAnotherCutInCollectResultCollection
namespace Sekai.AnotherCutIn;

class MultiLiveAnotherCutInCollectResultCollection
{
    public MultiLiveAnotherCutInCollectResultCollection(AnotherCutInCollectResult[] results)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public AnotherCutInCollectResult GetResult(int formationIndex)
    {
        if (x8 == 0) goto B3;
        // cmp w9, w1
        if (ArmCondition.LS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

}
