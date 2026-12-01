// Sekai.PutUserGachaSpecifySpinCountAPI
namespace Sekai;

class PutUserGachaSpecifySpinCountAPI
{
    public PutUserGachaSpecifySpinCountAPI(UserGachaRequest request, int executeCount, bool isPaidJewelFirst)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B80;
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

    B80:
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
        if (x8 != 0) goto B19;
        if (x8 == 0) goto B51;
        if ((w8 & (1UL << 0)) == 0) goto B52;

    B12:
        if (w8 == 0) goto B53;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<UserGachaRequest>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B74;

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B58;
        MasterDataManager.GetMasterGacha(/* … */);
        if (x0 == 0) goto B28;
        _ = MasterGacha.ExistAnyGachaBonus;
        if ((w0 & (1UL << 0)) == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        UserDataManager.GetGachaBonusPoint(/* … */);
        if (x22 == 0) goto B60;
        UserDataManager.AddTemporaryCache(/* … */);

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;

    B29:
        if (x8 == 0) goto B74;
        if (x21 == 0) goto B74;
        UnresolvedCall();
        if (x8 == 0) goto B74;
        UnresolvedCall();
        if (x21 == 0) goto B74;
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B35:
        if (w8 == 0) goto B55;
        UnresolvedCall();
        if (x8 == 0) goto B74;
        UnresolvedCall();
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B39:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B55;
        UnresolvedCall();
        if (x8 == 0) goto B74;
        UnresolvedCall();
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B43:
        // cmp w8, #2
        if (ArmCondition.LS) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B46:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B49:
        // cmp w8, #4
        if (ArmCondition.LS) goto B55;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        return Result();

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B52:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();

    B57:
        UnresolvedCall();
        goto B76;

    B58:
        UnresolvedCall();
        goto B76;

    B59:
        UnresolvedCall();
        goto B76;

    B60:
        UnresolvedCall();
        goto B76;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        CP.LogUtility.LogException(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B29;

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnCallBack(APICore<UserGachaRequest, UserGachaResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x21 == 0) goto B12;
        UserDataManager.UpdateAll(/* … */);

    B9:
        if (x8 == 0) goto B11;
        TailJumpIndirect(x3);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

}
