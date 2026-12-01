// Sekai.Mysekai.MysekaiHousingCompetitionSearchSubmitDialog
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionSearchSubmitDialog
{
    public MysekaiHousingCompetitionSearchSubmitDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        Mysekai.MysekaiHousingCompetitionSearchSubmitDialog.UnsubscribeTitleWatcher(/* … */);
        if (x0 == 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.DialogBase.Close);
    }

    public void Dispose()
    {
        Mysekai.MysekaiHousingCompetitionSearchSubmitDialog.UnsubscribeTitleWatcher(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    protected override void OnClickOK()
    {
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        CallIndirect(x10);

    B6:
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);
    }

    private void OnEndEditTitleSuccess(string submitId)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B2:
        UnresolvedCall();
    }

    private void OnTitleValueChanged(string value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x8 == 0) goto B17;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B15;

    B13:
        if (x20 == 0) goto B17;

    B15:
        if (x0 == 0) goto B17;
        // cmp w21, #0
        // ccmp w8, w21, #0, gt
        TailCall(UnityEngine.Behaviour.set_enabled);

    B17:
        UnresolvedCall();
    }

    private void RefreshSubmitIdInputField()
    {
        if (x0 == 0) goto B5;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B5:
        UnresolvedCall();
    }

    private void Setup(MysekaiHousingCompetitionSearchSubmitDialog.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetSearchIdLength(/* … */);
        if (x20 == 0) goto B5;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetitionSearchSubmitDialog.SubscribeTitleWatcher);

    B5:
        UnresolvedCall();
    }

    public static void Show(MysekaiHousingCompetitionSearchSubmitDialog.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetitionSearchSubmitDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void SubscribeTitleWatcher()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B10:
        if (x21 == 0) goto B18;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B18;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B18;
        Mysekai.MysekaiHousingCompetitionSearchSubmitDialog.OnTitleValueChanged(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void UnsubscribeTitleWatcher()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.RemoveListener(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

}
