// Sekai.UseJewelConfirmDialog
namespace Sekai;

class UseJewelConfirmDialog
{
    static UseJewelConfirmDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        return Result();
    }

    public UseJewelConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void AdjustSize(bool canSpin)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;
        if ((w20 & (1UL << 0)) == 0) goto B10;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B13;

    B10:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:

    B13:
        if (x19 == 0) goto B15;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool CanSpin(int requiredJewel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        _ = UserDataManager.CurrentTotalJewel;
        // cmp w0, w19
        return Result();

    B4:
        UnresolvedCall();
    }

    private void ChangeUserJewelTextColor(bool canSpin)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        ColorUtility.GetExchangeTextColor(/* … */);
        if (x19 == 0) goto B6;

    B3:
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        ColorUtility.GetExchangeTextColor(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void Refresh(int requireJewel, string message, string positiveButtonText, Action onPositive, Action onLackJwel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if (x24 == 0) goto B24;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        _ = UserDataManager.CurrentTotalJewel;
        System.Int32.ToString(/* … */);
        if (x24 == 0) goto B24;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        System.Int32.ToString(/* … */);
        if (x24 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        _ = UserDataManager.CurrentTotalJewel;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B13:
        // cmp w23, w25
        ColorUtility.GetExchangeTextColor(/* … */);
        if (x24 != 0) goto B17;
        goto B24;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B16:
        UnresolvedCall();
        // cmp w23, w25
        ColorUtility.GetExchangeTextColor(/* … */);
        if (x24 == 0) goto B24;

    B17:
        CallIndirect(x9);
        // cmp w23, w25
        if (ArmCondition.GE) goto B21;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        WordingManager.Get(/* … */);

    B21:
        if (x24 == 0) goto B24;
        CallIndirect(x9);
        // cmp w23, w25
        UnresolvedCall();
        if (x0 == 0) goto B24;
        // cmp w23, w25
        UnityEngine.GameObject.SetActive(/* … */);
        UseJewelConfirmDialog.AdjustSize(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

}
