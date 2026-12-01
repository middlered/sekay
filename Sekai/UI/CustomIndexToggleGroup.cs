// Sekai.UI.CustomIndexToggleGroup
namespace Sekai.UI;

class CustomIndexToggleGroup
{
    public CustomIndexToggleGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.UI.ToggleGroup..ctor);
    }

    protected override void Awake()
    {
        TailCall(Sekai.UI.CustomIndexToggleGroup.CollectToggles);
    }

    public void CollectToggles(bool selectedOnAwake)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w19, #0
        if (w19 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B25;

    B10:
        // cmp w24, w8
        if (ArmCondition.GE) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        if (x0 != 0) goto B10;
        goto B25;

    B15:
        goto B18;

    B16:

    B17:
        // cmp w24, w21

    B18:
        if (x0 == 0) goto B25;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.UI.Toggle.set_group(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B25;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 != 0) goto B4;

    B25:
        UnresolvedCall();

    B26:
        return;
    }

    public void DisableToggle(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void EnableToggle(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void InitializeSelectIndex(int index, bool callSelectedEvent = true)
    {
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (w20 == 0) goto B13;
        if (x21 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B10;

    B6:
        // cmp w20, w8
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if (x0 != 0) goto B6;

    B10:
        UnresolvedCall();

    B11:

    B12:
        CallIndirect(x8);

    B13:
        return;
    }

    private void OnChanged(bool isOn)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B12;
        if (x0 == 0) goto B14;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if (x0 != 0) goto B5;

    B14:
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B14;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);

    B12:
        return;
    }

    public void SetSelectedIndexWithoutNotify(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 31)) != 0) goto B10;
        if (x0 == 0) goto B9;
        // cmp w8, w20
        if (ArmCondition.LE) goto B10;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B9;
        // cmp w21, w8
        UnityEngine.UI.Toggle.SetIsOnWithoutNotify(/* … */);
        if (x0 != 0) goto B6;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B12:
        if (w8 == 0) goto B21;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        goto B13;
    }

    public List<CustomToggle> get_IndexToggles()
    {
        return Result();
    }

    public Action<int> get_OnSelectedIndexChanged()
    {
        return Result();
    }

    public int get_SelectedIndex()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:

    B10:
        return Result();
    }

    public CustomToggle get_SelectedToggle()
    {
        return Result();
    }

    public void set_OnSelectedIndexChanged(Action<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_SelectedIndex(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B10;
        if (x0 == 0) goto B9;
        // cmp w8, w19
        if (ArmCondition.LE) goto B10;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B9;
        // cmp w19, w21
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 != 0) goto B6;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B12:
        if (w8 == 0) goto B21;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        goto B13;
    }

}
