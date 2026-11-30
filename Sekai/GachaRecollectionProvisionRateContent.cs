// Sekai.GachaRecollectionProvisionRateContent
namespace Sekai;

class GachaRecollectionProvisionRateContent
{
    public GachaRecollectionProvisionRateContent()
    {
        TailCall(Sekai.GachaContentBase..ctor);
    }

    public void SetGachaBonusRewardGroupMaster(MasterGachaBonusItemReceivableRewardGroup master)
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public override UniTask Setup(MasterGacha master)
    {
        // Async MoveNext: 1932 bytes, 128 blocks, 55 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x2
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 1944 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
