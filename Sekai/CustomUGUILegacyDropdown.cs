// Sekai.CustomUGUILegacyDropdown
namespace Sekai;

class CustomUGUILegacyDropdown
{
    public CustomUGUILegacyDropdown()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AddClickObservationEvent()
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B6:
        if (w8 == 0) goto B13;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B10:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (w8 != 0) goto B7;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B14:
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.EventTrigger.Entry>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B19;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x20 == 0) goto B19;
        _ = UnityEngine.EventSystems.EventTrigger.triggers;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        return;

    B19:
        UnresolvedCall();
    }

    public Dropdown.OptionData GetSelectedOption()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.UI.Dropdown.options;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private void OnDropdownClicked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public void SetCaptionText(string captionText)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    public void Setup(Action<int> onSelectedItem)
    {
        UnresolvedCall();
        TailCall(Sekai.CustomUGUILegacyDropdown.AddClickObservationEvent);
    }

    public void UpdateDropdownContents(List<Dropdown.OptionData> options, int selectIndex, string captionText = "")
    {
        if (x0 == 0) goto B7;
        UnityEngine.UI.Dropdown.set_options(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.UI.Dropdown.set_value(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();
    }

    private UniTask WaitSelectDropdownItem()
    {
        // Async MoveNext: 1164 bytes, 72 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Generated implementations: 3, 1356 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
