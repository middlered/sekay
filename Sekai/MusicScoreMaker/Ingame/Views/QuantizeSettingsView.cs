// Sekai.MusicScoreMaker.Ingame.Views.QuantizeSettingsView
namespace Sekai.MusicScoreMaker.Ingame.Views;

class QuantizeSettingsView
{
    static QuantizeSettingsView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public QuantizeSettingsView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void DecrementQuantizeDivision(DecrementQuantizeDivisionEvent e)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x0 == 0) goto B10;
        if (ArmCondition.LT) goto B9;
        TailCall(TMPro.TMP_Dropdown.set_value);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.QuantizeSettingsView.DisposeEventDispatcher);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomDropdown.ClearItemClickCallbacks(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.QuantizeSettingsView.DisposeEventDispatcher);

    B10:
        UnresolvedCall();
    }

    private void DisposeEventDispatcher()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>);

    B5:
        UnresolvedCall();
    }

    private int GetDropdownIndexFromDivision(int division)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B21;
        // cmp w20, w10
        if (ArmCondition.GE) goto B12;
        if (w9 != 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B21;

    B8:
        // cmp w20, w9
        if (ArmCondition.HS) goto B22;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B17;
        if (w8 != 0) goto B4;
        goto B3;

    B12:
        if (w9 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B14:
        if (w8 == 0) goto B20;

    B15:
        if (x8 == 0) goto B21;

    B16:

    B17:
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B20:
        UnresolvedCall();
        if (x8 != 0) goto B16;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private static string GetPresetDivisionLabel(int division)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B5:
        if (w8 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.GetFormat(/* … */);
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void IncrementQuantizeDivision(IncrementQuantizeDivisionEvent e)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B6:
        if (x8 == 0) goto B19;
        if (w8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B9:
        if (w8 == 0) goto B14;

    B10:
        if (x8 != 0) goto B15;
        goto B19;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B19;

    B15:
        // cmp w20, w8
        if (ArmCondition.GE) goto B18;
        if (x0 == 0) goto B19;
        TailCall(TMPro.TMP_Dropdown.set_value);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void InitializeQuantizeDivisionDropdown()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w9 == 0) goto B5;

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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B41;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x21 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B41;
        // cmp x24, x9
        if (ArmCondition.GE) goto B24;
        if (w9 != 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B41;

    B17:
        // cmp x24, x9
        if (ArmCondition.HS) goto B43;
        MusicScoreMaker.Ingame.Views.QuantizeSettingsView.GetPresetDivisionLabel(/* … */);
        UnresolvedCall();
        CallConstructor<TMPro.TMP_Dropdown.OptionData>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;
        goto B12;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x8 == 0) goto B41;
        // cmp w9, #1
        if (ArmCondition.GE) goto B39;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<TMPro.TMP_Dropdown.OptionData>(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();
        if (x0 == 0) goto B41;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        if (w8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B30:
        if (w8 == 0) goto B35;

    B31:
        if (x8 != 0) goto B36;
        goto B41;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B35:
        UnresolvedCall();
        if (x8 == 0) goto B41;

    B36:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B41;
        UI.CustomDropdown.SetOnItemClick(/* … */);
        if (x0 == 0) goto B41;
        TailCall(TMPro.TMP_Dropdown.set_value);

    B39:
        if (w9 != 0) goto B42;
        UnresolvedCall();
        if (x8 != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        if (w9 != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        MusicScoreMaker.Ingame.Views.QuantizeSettingsView.GetPresetDivisionLabel(/* … */);
        UnresolvedCall();
        CallConstructor<TMPro.TMP_Dropdown.OptionData>(/* … */);
        UnresolvedCall();
    }

    private void OnCustomItemClicked()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B6;
        TMPro.TMP_Dropdown.Hide(/* … */);

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void OnCustomQuantizeDialogCancel()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.QuantizeSettingsView.UpdateUI);
    }

    private void OnCustomQuantizeDialogOK(MusicScoreMakerCustomQuantizeDialog dialog)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x20 == 0) goto B10;
        MusicScoreMaker.Ingame.MusicScoreMakerCustomQuantizeDialog.GetInputDivision(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.SetQuantizeDivisionEvent>(/* … */);
        if (x21 == 0) goto B10;
        if (x20 == 0) goto B10;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.QuantizeSettingsView.UpdateUI);

    B7:
        UnresolvedCall();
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

    private void OnDestroy()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.QuantizeSettingsView.Dispose);
    }

    private void OnQuantizeDivisionChanged(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x8 != 0) goto B10;
        goto B23;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B23;

    B10:
        if ((w20 & (1UL << 31)) != 0) goto B22;
        // cmp w9, w20
        if (ArmCondition.EQ) goto B22;
        if (w9 != 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B23;

    B14:
        // cmp w9, w20
        if (ArmCondition.LE) goto B22;
        if (w9 != 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B23;

    B17:
        // cmp w9, w20
        if (ArmCondition.LS) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        SoundManager.PlaySEOneShot(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.SetQuantizeDivisionEvent>(/* … */);
        if (x21 == 0) goto B23;
        if (x20 == 0) goto B23;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.QuantizeSettingsView.UpdateUI);

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    private void OpenCustomQuantizeDialog()
    {
        // Generated implementations: 2, 56 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B9;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetQuantizeDivisionEvent>(/* … */);
        if (x21 == 0) goto B9;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        MusicScoreMaker.Ingame.MusicScoreMakerCustomQuantizeDialog.Setup(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup()
    {
        MusicScoreMaker.Ingame.Views.QuantizeSettingsView.InitializeQuantizeDivisionDropdown(/* … */);
        MusicScoreMaker.Ingame.Views.QuantizeSettingsView.UpdateUI(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.QuantizeSettingsView.SetupEventDispatcher);
    }

    private void SetupEventDispatcher()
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
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B7:
        UnresolvedCall();
    }

    private void UpdateUI()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetQuantizeDivisionEvent>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        MusicScoreMaker.Ingame.Views.QuantizeSettingsView.GetDropdownIndexFromDivision(/* … */);
        if (w8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B9:
        if (w8 == 0) goto B14;

    B10:
        if (x8 != 0) goto B15;
        goto B20;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B20;

    B15:
        // cmp w20, w8
        if (ArmCondition.NE) goto B17;
        goto B18;

    B17:

    B18:
        if (x0 == 0) goto B20;
        TMPro.TMP_Dropdown.set_value(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private UniTaskVoid WaitForDropdownCloseAndOpenDialog()
    {
        // Async MoveNext: 880 bytes, 49 blocks, 19 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.QuantizeSettingsView.OpenCustomQuantizeDialog x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 932 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private static int get_CustomIndex()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
