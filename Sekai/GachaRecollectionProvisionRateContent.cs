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
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public override UniTask Setup(MasterGacha master)
    {
        // Async MoveNext: 1728 bytes, 121 blocks, 49 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.GachaMemberContent.Setup x1
        // Async call: Sekai.GachaRarityContent.Setup x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x2
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 1740 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
