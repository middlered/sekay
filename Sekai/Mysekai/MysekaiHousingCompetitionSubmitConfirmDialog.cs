// Sekai.Mysekai.MysekaiHousingCompetitionSubmitConfirmDialog
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionSubmitConfirmDialog
{
    public MysekaiHousingCompetitionSubmitConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        if (x0 == 0) goto B2;
        Mysekai.MysekaiHousingCompetition.ConfirmSubmitViewDataModel.Dispose(/* … */);
        UnresolvedCall();
        TailCall(Sekai.DialogBase.Close);

    B2:
        UnresolvedCall();
    }

    private SubmitRequestData CreateSubmitRequestData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.SubmitRequestData>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        Mysekai.MysekaiHousingCompetition.ConfirmSubmitViewDataModel.Dispose(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    protected override void OnClickCancel()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetitionSubmissionDiscardDialog.Show);

    B4:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.SubmitRequestData>(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B6:
        UnresolvedCall();
    }

    private void OnEndEditCommentError()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B3:
        UnresolvedCall();
    }

    private void OnEndEditCommentSuccess(string comment)
    {
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B2;
        NGWordChecker.ShowNGWordSubWindow(/* … */);
        goto B4;

    B2:
        if (x0 == 0) goto B9;
        Mysekai.MysekaiHousingCompetition.ConfirmSubmitViewDataModel.SetComment(/* … */);

    B4:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.MysekaiHousingCompetition.ConfirmSubmitViewDataModel.IsAllowedToSubmit(/* … */);
        if (x19 == 0) goto B9;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        UnresolvedCall();
    }

    private void OnEndEditTitleError()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B3:
        UnresolvedCall();
    }

    private void OnEndEditTitleSuccess(string submitTitle)
    {
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B2;
        NGWordChecker.ShowNGWordSubWindow(/* … */);
        goto B4;

    B2:
        if (x0 == 0) goto B9;
        Mysekai.MysekaiHousingCompetition.ConfirmSubmitViewDataModel.SetSubmitTitle(/* … */);

    B4:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.MysekaiHousingCompetition.ConfirmSubmitViewDataModel.IsAllowedToSubmit(/* … */);
        if (x19 == 0) goto B9;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        UnresolvedCall();
    }

    private void RefreshSubmitButton()
    {
        if (x0 == 0) goto B3;
        Mysekai.MysekaiHousingCompetition.ConfirmSubmitViewDataModel.IsAllowedToSubmit(/* … */);
        if (x19 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    private void RefreshSubmitCommentInputField()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B3:
        UnresolvedCall();
    }

    private void RefreshSubmitTitleInputField()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B3:
        UnresolvedCall();
    }

    private void Setup(ConfirmSubmitViewDataModel viewDataModel, Action<SubmitRequestData> onSubmitCallback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.MysekaiHousingCompetition.ConfirmSubmitViewDataModel.IsAllowedToSubmit(/* … */);
        if (x20 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B15;
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    public static void Show(ConfirmSubmitViewDataModel viewDataModel, Action<SubmitRequestData> onSubmitCallback, Action onCancelCallback)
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
        TailCall(Sekai.Mysekai.MysekaiHousingCompetitionSubmitConfirmDialog.Setup);

    B8:
        UnresolvedCall();
    }

}
