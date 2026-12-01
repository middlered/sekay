// Sekai.DeleteBillingTransactionBulkAPI
namespace Sekai;

class DeleteBillingTransactionBulkAPI
{
    public DeleteBillingTransactionBulkAPI(string[] billingProductIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if (x1 == 0) goto B9;
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 != 0) goto B8;

    B6:
        UnresolvedCall();

    B7:

    B8:
        UnresolvedCall();

    B9:
        System.String.Join(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        System.Int64.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<EmptyRequest, DeleteUserBillingBulkAPIResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B22;
        if (x8 == 0) goto B22;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x1 != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        System.String.Join(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.WriteLog(/* … */);
        if (x8 == 0) goto B17;
        TailJumpIndirect(x3);

    B17:
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B22:
        UnresolvedCall();
    }

}
