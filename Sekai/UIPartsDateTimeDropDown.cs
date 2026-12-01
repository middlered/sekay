// Sekai.UIPartsDateTimeDropDown
namespace Sekai;

class UIPartsDateTimeDropDown
{
    public UIPartsDateTimeDropDown()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void InitializeDayDropDown()
    {
        // Generated implementations: 2, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B9;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public void Setup(DateTime currentDateTime)
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UIPartsDateTimeDropDown.SetupYear(/* … */);
        UIPartsDateTimeDropDown.SetupMonth(/* … */);
        UIPartsDateTimeDropDown.SetupDay(/* … */);
        UIPartsDateTimeDropDown.SetupDateTime(/* … */);
        UIPartsDateTimeDropDown.InitializeDayDropDown(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B23;
        if (w8 == 0) goto B19;
        if (x20 == 0) goto B20;

    B17:
        if (x19 == 0) goto B23;

    B18:
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B19:
        UnresolvedCall();
        if (x20 != 0) goto B17;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B18;

    B23:
        UnresolvedCall();
    }

    private void SetupDateTime()
    {
        // Generated implementations: 2, 148 bytes total.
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
        if (x0 == 0) goto B14;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;

    B5:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        // cmp w8, #0x18
        if (ArmCondition.LT) goto B5;
        if (x0 == 0) goto B14;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B14;
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();

    B15:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
    }

    private void SetupDay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        _ = UIPartsDateTimeDropDown.Year;
        _ = UIPartsDateTimeDropDown.Month;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.GetMaxDay(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w21, #1
        if (ArmCondition.LT) goto B9;
        if (x20 == 0) goto B12;

    B8:
        System.Int32.ToString(/* … */);
        UnresolvedCall();
        // cmp w8, w21
        if (ArmCondition.LE) goto B8;

    B9:
        if (x0 == 0) goto B11;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        System.Int32.ToString(/* … */);
        UnresolvedCall();
    }

    private void SetupMonth()
    {
        // Generated implementations: 2, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;

    B5:
        System.Int32.ToString(/* … */);
        UnresolvedCall();
        // cmp w8, #0xd
        if (ArmCondition.LT) goto B5;
        if (x0 == 0) goto B14;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B14;
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();

    B15:
        System.Int32.ToString(/* … */);
        UnresolvedCall();
    }

    private void SetupYear(DateTime currentDateTime)
    {
        // Generated implementations: 2, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B6;
        _ = System.DateTime.Year;
        // cmp w0, #0x7e4
        if (ArmCondition.GE) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        _ = System.DateTime.Year;
        // cmp w0, #0x7e4
        if (ArmCondition.LT) goto B10;

    B7:
        if (x20 == 0) goto B19;

    B9:
        System.Int32.ToString(/* … */);
        UnresolvedCall();
        // cmp w8, #0x7e3
        if (ArmCondition.GT) goto B9;

    B10:
        if (x0 == 0) goto B18;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B18;
        UnresolvedCall();
        return;

    B18:
        UnresolvedCall();

    B19:
        System.Int32.ToString(/* … */);
        UnresolvedCall();
    }

    private void ValidateDateTime(int _)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.PlaySEOneShot(/* … */);
        TailCall(Sekai.UIPartsDateTimeDropDown.SetupDay);

    B4:
        UnresolvedCall();
    }

    public string get_DateTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UI.CustomDropdown.Contains(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        if (x0 == 0) goto B12;
        _ = TMPro.TMP_Dropdown.options;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        return Result();

    B12:
        UnresolvedCall();
    }

    public string get_DayString()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UI.CustomDropdown.Contains(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B7;

    B6:
        return Result();

    B7:
        if (x0 == 0) goto B12;
        _ = TMPro.TMP_Dropdown.options;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        System.Convert.ToInt32(/* … */);
        System.Int32.ToString(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    private int get_Month()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UI.CustomDropdown.Contains(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B12;
        _ = TMPro.TMP_Dropdown.options;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        System.Convert.ToInt32(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public string get_MonthString()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UI.CustomDropdown.Contains(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B7;

    B6:
        return Result();

    B7:
        if (x0 == 0) goto B12;
        _ = TMPro.TMP_Dropdown.options;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        System.Convert.ToInt32(/* … */);
        System.Int32.ToString(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    private int get_Year()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UI.CustomDropdown.Contains(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B12;
        _ = TMPro.TMP_Dropdown.options;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        System.Convert.ToInt32(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public string get_YearString()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UI.CustomDropdown.Contains(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B7;

    B6:
        return Result();

    B7:
        if (x0 == 0) goto B12;
        _ = TMPro.TMP_Dropdown.options;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        System.Convert.ToInt32(/* … */);
        System.Int32.ToString(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

}
