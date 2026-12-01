// Sekai.DeckEditCardSelector
namespace Sekai;

class DeckEditCardSelector
{
    public DeckEditCardSelector()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void Close()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void CloseImmediate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        DialogBase.Destroy(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B5;
        TailCall(Sekai.UserDataManager.remove_OnUpdateUserCard);

    B5:
        UnresolvedCall();
    }

    public void Initialize()
    {
        return;
    }

    private void OnCloseSelectDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.UserDataManager.remove_OnUpdateUserCard);

    B4:
        UnresolvedCall();
    }

    private void OnUpdateUserCard()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B68;
        // cmp w8, #3
        if (ArmCondition.NE) goto B61;
        if (x20 == 0) goto B69;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        if (x0 == 0) goto B70;
        _ = CardViewDataBase.ExistsMasterCard;
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x20 == 0) goto B73;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B74;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CardUtility.GetUserCard(/* … */);
        if (x21 == 0) goto B75;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B76;
        CardViewDataBase.UpdateUserCard(/* … */);

    B32:
        if (x20 == 0) goto B62;
        goto B35;

    B34:
        if (x20 == 0) goto B62;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);
        if (x0 == 0) goto B63;
        // cmp w23, w8
        if (ArmCondition.GE) goto B58;
        if (x20 == 0) goto B65;
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);
        if (x0 == 0) goto B64;
        // cmp w23, w8
        if (ArmCondition.HS) goto B67;
        if (x20 == 0) goto B66;
        if (w8 == 0) goto B34;
        if (x21 == 0) goto B34;
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        CardUtility.GetUserCard(/* … */);
        CardViewDataBase.UpdateUserCard(/* … */);
        goto B34;

    B58:
        if (x8 == 0) goto B71;
        UnresolvedCall();
        if (x0 == 0) goto B72;
        DeckEditCardSelectDialog.Refresh(/* … */);

    B61:
        return;

    B62:
        UnresolvedCall();
        goto B110;

    B63:
        UnresolvedCall();
        goto B110;

    B64:
        UnresolvedCall();
        goto B110;

    B65:
        UnresolvedCall();
        goto B110;

    B66:
        UnresolvedCall();
        goto B110;

    B67:
        UnresolvedCall();
        goto B110;

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B110;

    B70:
        UnresolvedCall();
        goto B110;

    B71:
        UnresolvedCall();
        goto B110;

    B72:
        UnresolvedCall();
        goto B110;

    B73:
        UnresolvedCall();
        goto B110;

    B74:
        UnresolvedCall();
        goto B110;

    B75:
        UnresolvedCall();
        goto B110;

    B76:
        UnresolvedCall();
        goto B110;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;

    B107:
        // cmp w1, #1
        if (ArmCondition.NE) goto B109;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B103;
        UnresolvedCall();

    B103:
        TailCall(CP.LogUtility.LogException);

    B109:
        UnresolvedCall();

    B104:
        UnresolvedCall();
        UnresolvedCall();

    B110:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Open(IDeckEditCardSelectViewModel data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        if (x0 == 0) goto B12;
        DialogBase.Wakeup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B12;
        UserDataManager.add_OnUpdateUserCard(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B12;
        DeckEditCardSelectDialog.Setup(/* … */);
        return;

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.DeckEditCardSelectDialog.SetupContinue);

    B12:
        UnresolvedCall();
    }

    public bool get_IsInitialized()
    {
        return Result();
    }

    private void set_IsInitialized(bool value)
    {
        return;
    }

}
