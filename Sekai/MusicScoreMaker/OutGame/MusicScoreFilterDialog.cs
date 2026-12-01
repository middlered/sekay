// Sekai.MusicScoreMaker.OutGame.MusicScoreFilterDialog
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreFilterDialog
{
    public MusicScoreFilterDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void ApplyMaxPlayLevelByIndex(int index)
    {
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.MusicScoreFilterModel.ApplyMaxPlayLevelByIndex(/* … */);
        if (x8 == 0) goto B6;
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        TMPro.TMP_Dropdown.SetValueWithoutNotify(/* … */);
        if (x0 == 0) goto B6;
        TailCall(TMPro.TMP_Dropdown.SetValueWithoutNotify);

    B6:
        UnresolvedCall();
    }

    private void ApplyMinPlayLevelByIndex(int index)
    {
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.MusicScoreFilterModel.ApplyMinPlayLevelByIndex(/* … */);
        if (x8 == 0) goto B6;
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        TMPro.TMP_Dropdown.SetValueWithoutNotify(/* … */);
        if (x0 == 0) goto B6;
        TailCall(TMPro.TMP_Dropdown.SetValueWithoutNotify);

    B6:
        UnresolvedCall();
    }

    public override void Close()
    {
        UnresolvedCall();
        TailCall(Sekai.DialogBase.Close);
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

    private void OnClearStatusChanged(int index)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x20 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B6:
        UnresolvedCall();
    }

    private void OnDerivativeChanged(int index)
    {
        if (x8 == 0) goto B2;
        // cmp w1, #1
        return;

    B2:
        UnresolvedCall();
    }

    private void OnFullComboRateTypeChanged(int index)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void OnMaxFullComboRateInputEnd(string text)
    {
        if (x21 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        // cmp w8, w0
        if (ArmCondition.LE) goto B8;

    B8:
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B13;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B13;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void OnMinFullComboRateInputEnd(string text)
    {
        if (x21 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        // cmp w8, w0
        if (ArmCondition.GE) goto B8;

    B8:
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B13;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B13;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void OnReviewCountInputEnd(string text)
    {
        if (x21 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        System.Int32.TryParse(/* … */);
        if (w0 != 0) goto B6;

    B3:
        if (x8 != 0) goto B9;
        goto B12;

    B5:
        UnresolvedCall();
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.Math.Max(/* … */);
        if (x8 == 0) goto B12;

    B9:
        if (x9 == 0) goto B12;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B12;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void OnReviewCountTypeChanged(int index)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void Setup(MusicScoreFilterData musicScoreFilterData, MusicDifficulty difficulty, Action<MusicScoreFilterData> onDecide)
    {
        UnresolvedCall();
        if (x21 == 0) goto B3;
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.MusicScoreFilterModel.InitializeFromModel(/* … */);
        goto B5;

    B3:
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.MusicScoreFilterModel.Initialize(/* … */);

    B5:
        MusicScoreMaker.OutGame.MusicScoreFilterDialog.SetupClearStatus(/* … */);
        MusicScoreMaker.OutGame.MusicScoreFilterDialog.SetupPlayLevel(/* … */);
        MusicScoreMaker.OutGame.MusicScoreFilterDialog.SetupFullComboRate(/* … */);
        MusicScoreMaker.OutGame.MusicScoreFilterDialog.SetupReviewCount(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreFilterDialog.SetupDerivative);

    B6:
        UnresolvedCall();
    }

    private void SetupClearStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify);

    B7:
        UnresolvedCall();
    }

    private void SetupDerivative()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify);

    B7:
        UnresolvedCall();
    }

    private void SetupFullComboRate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        MusicScoreMaker.OutGame.MusicScoreFilterView.SetupFullComboRate(/* … */);
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B9;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B9;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B9;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void SetupPlayLevel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreFilterView.SetupPlayLevelDropdowns);

    B5:
        UnresolvedCall();
    }

    private void SetupReviewCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreFilterView.SetupReviewCount);

    B5:
        UnresolvedCall();
    }

    public static void Show(MusicScoreFilterData musicScoreFilterData, MusicDifficulty difficulty, Action<MusicScoreFilterData> onDecide, Action onCancel)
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
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreFilterDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void SyncPlayLevelDropdowns()
    {
        if (x8 == 0) goto B5;
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B5;
        TMPro.TMP_Dropdown.SetValueWithoutNotify(/* … */);
        if (x0 == 0) goto B5;
        TailCall(TMPro.TMP_Dropdown.SetValueWithoutNotify);

    B5:
        UnresolvedCall();
    }

}
