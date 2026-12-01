// Sekai.GachaProvisionRateContent
namespace Sekai;

class GachaProvisionRateContent
{
    public GachaProvisionRateContent()
    {
        TailCall(Sekai.GachaContentBase..ctor);
    }

    private Nullable<int> GetSelectedGameCharacterId(int gachaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UserDataManager.GetUserGachaSelectCharacterByGachaId(/* … */);
        if (x0 == 0) goto B5;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public override UniTask Setup(MasterGacha master)
    {
        // Async MoveNext: 2700 bytes, 212 blocks, 84 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.GachaCharacterSelectContent.Setup x1
        // Async call: Sekai.GachaCharacterSelectMemberContent.Setup x1
        // Async call: Sekai.GachaMemberContent.Setup x1
        // Async call: Sekai.GachaProvisionRateContent.GetSelectedGameCharacterId x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x2
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.Object.op_Inequality x6
        // Generated implementations: 2, 2712 bytes total.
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
