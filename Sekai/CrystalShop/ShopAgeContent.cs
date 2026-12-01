// Sekai.CrystalShop.ShopAgeContent
namespace Sekai.CrystalShop;

class ShopAgeContent
{
    public ShopAgeContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup()
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CrystalShop.ShopAgeContent.SetupYear(/* … */);
        CrystalShop.ShopAgeContent.SetupMonth(/* … */);
        CrystalShop.ShopAgeContent.SetupDay(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B21;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B21;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B17;
        if (x20 == 0) goto B18;

    B15:
        if (x19 == 0) goto B21;

    B16:
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B17:
        UnresolvedCall();
        if (x20 != 0) goto B15;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B16;

    B21:
        UnresolvedCall();
    }

    private void SetupDay(int maxDay)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B7;
        if (x21 == 0) goto B11;

    B6:
        System.Int32.ToString(/* … */);
        UnresolvedCall();
        // cmp w8, w20
        if (ArmCondition.LE) goto B6;

    B7:
        if (x0 == 0) goto B10;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        if (x0 == 0) goto B10;
        TMPro.TMP_Dropdown.set_value(/* … */);
        return;

    B10:
        UnresolvedCall();

    B11:
        System.Int32.ToString(/* … */);
        UnresolvedCall();
    }

    private void SetupMonth()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;

    B5:
        System.Int32.ToString(/* … */);
        UnresolvedCall();
        // cmp w8, #0xd
        if (ArmCondition.LT) goto B5;
        if (x0 == 0) goto B9;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        if (x0 == 0) goto B9;
        TMPro.TMP_Dropdown.set_value(/* … */);
        return;

    B9:
        UnresolvedCall();

    B10:
        System.Int32.ToString(/* … */);
        UnresolvedCall();
    }

    private void SetupYear()
    {
        // Generated implementations: 1, 88 bytes total.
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
        if (x0 == 0) goto B20;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B13;
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 == 0) goto B14;

    B5:
        _ = System.DateTime.Year;
        if (x19 == 0) goto B15;

    B6:

    B7:
        System.Int32.ToString(/* … */);
        UnresolvedCall();
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B20;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        if (w8 == 0) goto B16;
        if (x21 == 0) goto B17;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x20 == 0) goto B20;

    B12:
        TMPro.TMP_Dropdown.set_value(/* … */);
        return;

    B13:
        UnresolvedCall();
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B5;

    B14:
        UnresolvedCall();
        _ = System.DateTime.Year;
        if (x19 != 0) goto B6;

    B15:
        System.Int32.ToString(/* … */);
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x20 != 0) goto B12;

    B20:
        UnresolvedCall();
    }

    private void ValidateDateTime(int _)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.PlaySEOneShot(/* … */);
        _ = CrystalShop.ShopAgeContent.Year;
        _ = CrystalShop.ShopAgeContent.Month;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.GetMaxDay(/* … */);
        TailCall(Sekai.CrystalShop.ShopAgeContent.SetupDay);

    B6:
        UnresolvedCall();
    }

    public int get_Day()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = TMPro.TMP_Dropdown.options;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        if (w9 == 0) goto B12;
        System.Convert.ToInt32(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        System.Convert.ToInt32(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public int get_Month()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = TMPro.TMP_Dropdown.options;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        if (w9 == 0) goto B12;
        System.Convert.ToInt32(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        System.Convert.ToInt32(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public int get_Year()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = TMPro.TMP_Dropdown.options;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        if (w9 == 0) goto B12;
        System.Convert.ToInt32(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        System.Convert.ToInt32(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

}
