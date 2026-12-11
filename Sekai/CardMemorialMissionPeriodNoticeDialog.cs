// Sekai.CardMemorialMissionPeriodNoticeDialog
namespace Sekai;

class CardMemorialMissionPeriodNoticeDialog
{
    public CardMemorialMissionPeriodNoticeDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private List<UserResource> CreateCardResources(MasterCard[] cards)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        if (x20 == 0) goto B9;
        goto B7;

    B6:
        // cmp x24, w8, sxtw
        if (ArmCondition.GE) goto B14;

    B7:
        if (x9 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        goto B6;

    B9:
        if (x11 != 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B14;

    B12:
        if (x11 != 0) goto B15;
        // cmp w10, w8
        if (ArmCondition.LT) goto B12;

    B14:
        return Result();

    B15:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
    }

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B8;
        // cmp x8, x1
        if (ArmCondition.NE) goto B8;
        CardMemorialPeriodNoticeListCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void Setup(MasterCard[] cards, string messageKey)
    {
        CardMemorialMissionPeriodNoticeDialog.CreateCardResources(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x8 == 0) goto B7;
        // cmp w8, #5
        if (ArmCondition.LE) goto B6;
        TailCall(Sekai.CardMemorialMissionPeriodNoticeDialog.SetupListView);

    B6:
        TailCall(Sekai.CardMemorialMissionPeriodNoticeDialog.SetupGrid);

    B7:
        UnresolvedCall();
    }

    private void SetupContents()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x8 == 0) goto B7;
        // cmp w8, #5
        if (ArmCondition.LE) goto B6;
        TailCall(Sekai.CardMemorialMissionPeriodNoticeDialog.SetupListView);

    B6:
        TailCall(Sekai.CardMemorialMissionPeriodNoticeDialog.SetupGrid);

    B7:
        UnresolvedCall();
    }

    private void SetupGrid()
    {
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

    B2:
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B57;
        UI.ListView.Hide(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B8;

    B7:
        UnityEngine.Object.Destroy(/* … */);

    B8:
        if (x20 == 0) goto B51;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if (x20 == 0) goto B54;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if (x0 == 0) goto B55;
        // cmp w10, w9
        if (ArmCondition.LO) goto B50;
        // cmp x8, x1
        if (ArmCondition.NE) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B28:
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B29:
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x9);

    B36:
        if (x20 != 0) goto B58;
        if (x0 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B52;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B53;
        CardMemorialPeriodNoticeListCell.Setup(/* … */);
        goto B39;

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B49:
        return;

    B50:
        UnresolvedCall();
        goto B56;

    B51:
        UnresolvedCall();
        goto B56;

    B52:
        UnresolvedCall();
        goto B56;

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B73;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B73;
        goto B68;
        goto B73;
        goto B73;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B49;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        goto B77;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B29;
        goto B36;

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupListView()
    {
        // Generated implementations: 1, 280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UI.ListView.Show(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);

    B6:
        UnresolvedCall();
    }

}
