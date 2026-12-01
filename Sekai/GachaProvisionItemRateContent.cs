// Sekai.GachaProvisionItemRateContent
namespace Sekai;

class GachaProvisionItemRateContent
{
    public GachaProvisionItemRateContent()
    {
        TailCall(Sekai.GachaContentBase..ctor);
    }

    public override UniTask Setup(MasterGacha master)
    {
        // Async MoveNext: 1352 bytes, 78 blocks, 32 conditional branches.
        // Async call: Sekai.GachaRateContent.CreateCells x1
        // Async call: Sekai.GachaRateContent.CreateWordCell x1
        // Async call: Sekai.MasterGachaModel..ctor x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate x1
        // Generated implementations: 2, 1364 bytes total.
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
