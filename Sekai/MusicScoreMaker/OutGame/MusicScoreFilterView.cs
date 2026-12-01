// Sekai.MusicScoreMaker.OutGame.MusicScoreFilterView
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreFilterView
{
    public MusicScoreFilterView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnMaxFullComboRateEndEdit(string value)
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        System.Int32.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x22 == 0) goto B4;
        CallIndirect(x8);

    B4:
        return;

    B5:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B7;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnMinFullComboRateEndEdit(string value)
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        System.Int32.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x22 == 0) goto B4;
        CallIndirect(x8);

    B4:
        return;

    B5:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B7;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnReviewCountEndEdit(string value)
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        System.Int32.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x22 == 0) goto B4;
        CallIndirect(x8);

    B4:
        return;

    B5:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B7;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void RefreshFullComboRateInputs(int minValue, int maxValue)
    {
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B3;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B3;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public void RefreshPlayLevelDropdowns(int minIndex, int maxIndex)
    {
        if (x0 == 0) goto B3;
        TMPro.TMP_Dropdown.SetValueWithoutNotify(/* … */);
        if (x0 == 0) goto B3;
        TailCall(TMPro.TMP_Dropdown.SetValueWithoutNotify);

    B3:
        UnresolvedCall();
    }

    public void RefreshReviewCountInput(int value)
    {
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B2;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void SetupClearStatus(int selectedIndex, Action<int> onChanged)
    {
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify);

    B3:
        UnresolvedCall();
    }

    public void SetupDerivative(int selectedIndex, Action<int> onChanged)
    {
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify);

    B3:
        UnresolvedCall();
    }

    public void SetupFullComboRate(int selectedIndex, Action<int> onTypeChanged, Action<string> onMinEnd, Action<string> onMaxEnd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x0 == 0) goto B17;
        TMPro.TMP_InputField.set_contentType(/* … */);
        if (x0 == 0) goto B17;
        TMPro.TMP_InputField.set_contentType(/* … */);
        if (x0 == 0) goto B17;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        if (x0 == 0) goto B17;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B17:
        UnresolvedCall();
    }

    public void SetupPlayLevelDropdowns(List<int> playLevelList, int minIndex, int maxIndex, Action<int> onMinChanged, Action<int> onMaxChanged)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x25 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        UI.CustomDropdown.Setup(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.CustomDropdown.Setup);

    B11:
        UnresolvedCall();
    }

    public void SetupReviewCount(int selectedIndex, int value, Action<int> onTypeChanged, Action<string> onValueEnd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x0 == 0) goto B12;
        TMPro.TMP_InputField.set_contentType(/* … */);
        if (x0 == 0) goto B12;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B12;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void ValidateAndRestoreIntValue(string value, ref int currentValue, CustomInputFieldTextMesh inputField, Action<string> onValidValueEnd)
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        System.Int32.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x21 == 0) goto B4;
        CallIndirect(x8);

    B4:
        return;

    B5:
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B7;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

}
