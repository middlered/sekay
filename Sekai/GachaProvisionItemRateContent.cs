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
        // Async MoveNext: 1252 bytes, 76 blocks, 31 conditional branches.
        // Async call: Sekai.GachaRateContent.Setup x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate x1
        // Generated implementations: 2, 1264 bytes total.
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
