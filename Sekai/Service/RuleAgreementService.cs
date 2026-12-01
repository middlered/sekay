// Sekai.Service.RuleAgreementService
namespace Sekai.Service;

class RuleAgreementService
{
    public RuleAgreementService()
    {
        TailCall(System.Object..ctor);
    }

    public UniTask<APICore<UserAuth, PostUserRuleAgreementResponse>> GetUserRuleAgreementsAsync()
    {
        // Generated implementations: 2, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserAuth>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x22 == 0) goto B12;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = UserAccountManager.DeviceId;
        UnresolvedCall();
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<PostUserRuleAgreementAPI>(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B12;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>.get_Task);

    B12:
        UnresolvedCall();
    }

    public UniTask<APICore<RuleAgreementRequest, SuiteUserCommonResponse>> PutUserRuleAgreementsAsync(AgreementRuleType[] ruleTypes, Action onFailedAPI)
    {
        // Generated implementations: 3, 324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<RuleAgreementRequest>(/* … */);
        UnresolvedCall();
        CallConstructor<UserAuth>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x24 == 0) goto B20;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        _ = UserAccountManager.DeviceId;
        UnresolvedCall();
        if (x23 == 0) goto B20;
        UnresolvedCall();
        if (w8 == 0) goto B12;
        goto B21;

    B12:
        UnresolvedCall();

    B21:
        if (x1 != 0) goto B23;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PutUserRuleAgreementAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B20;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        TailCall(Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>.get_Task);

    B20:
        UnresolvedCall();
    }

}
