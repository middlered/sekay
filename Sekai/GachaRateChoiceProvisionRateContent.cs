// Sekai.GachaRateChoiceProvisionRateContent
namespace Sekai;

class GachaRateChoiceProvisionRateContent
{
    public GachaRateChoiceProvisionRateContent()
    {
        TailCall(Sekai.GachaContentBase..ctor);
    }

    public override UniTask Setup(MasterGacha master)
    {
        // Async MoveNext: 1864 bytes, 123 blocks, 50 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.GachaRarityContent.Setup x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x2
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 1876 bytes total.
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
