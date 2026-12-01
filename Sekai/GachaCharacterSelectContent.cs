// Sekai.GachaCharacterSelectContent
namespace Sekai;

class GachaCharacterSelectContent
{
    public GachaCharacterSelectContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterGacha master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B25;
        if ((w9 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B13;

    B7:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B11:
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        UserDataManager.GetUserGachaSelectCharacterByGachaId(/* … */);
        if (x0 == 0) goto B19;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B20;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B17:
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.GameObject.SetActive);

    B19:

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        GachaCharacterSelectContent.ShowSelectedState(/* … */);
        return;

    B24:
        GachaCharacterSelectContent.ShowUnselectedState(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    private void ShowSelectedState(int gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B16;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B6:
        if (w9 == 0) goto B15;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B8:
        _ = MasterGameCharacter.FullName;
        if (x19 == 0) goto B17;
        TailJumpIndirect(x3);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B11:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        UIPartsCharacterIcon.Setup(/* … */);
        if (w9 != 0) goto B7;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void ShowUnselectedState()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B10;
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
