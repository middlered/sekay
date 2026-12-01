// Sekai.PutUserGachaSelectedCardAPI
namespace Sekai;

class PutUserGachaSelectedCardAPI
{
    public PutUserGachaSelectedCardAPI(UserGachaRequest request, int selectedCardId, bool isPaidJewelFirst, Action onExecute)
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
        TailCall(Unresolved);
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B44:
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterGacha(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = MasterGacha.ExistAnyGachaBonus;
        if ((w0 & (1UL << 0)) == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B26;
        UserDataManager.GetGachaBonusPoint(/* … */);
        if (x21 == 0) goto B27;
        UserDataManager.AddTemporaryCache(/* … */);

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;

    B20:
        if (x8 == 0) goto B38;
        if (x20 == 0) goto B38;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        if (x9 == 0) goto B48;
        CallIndirect(x10);

    B48:
        return Result();

    B25:
        UnresolvedCall();
        goto B40;

    B26:
        UnresolvedCall();
        goto B40;

    B27:
        UnresolvedCall();
        goto B40;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.LogUtility.LogException(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B20;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected virtual string GetRequestURL()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        if (x19 == 0) goto B23;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B6:
        if (w8 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B14:
        // cmp w8, #2
        if (ArmCondition.LS) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B17:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B20:
        // cmp w8, #4
        if (ArmCondition.LS) goto B22;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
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
