// Sekai.Mysekai.Service.MysekaiCraftService
namespace Sekai.Mysekai.Service;

class MysekaiCraftService
{
    public MysekaiCraftService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask Execute(int blueprintId, Nullable<int> quantity, Nullable<int> textureId, Nullable<int> cardId, Nullable<bool> isSpecialTraining, Nullable<int> mysekaiBlueprintTermId, Action onSuccess)
    {
        // Async MoveNext: 2168 bytes, 123 blocks, 45 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: Sekai.APIExecutor.get_Instance x2
        // Async call: Sekai.Api.PostUserMysekaiCraftApi..ctor x1
        // Async call: Sekai.Api.PostUserMysekaiTutorialCraftApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiCraftRequest..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 2200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnFinishAPI(APICore<UserMysekaiCraftRequest, SuiteUser> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B9;
        TailJumpIndirect(x2);

    B6:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

}
