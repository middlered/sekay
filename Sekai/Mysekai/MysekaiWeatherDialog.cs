// Sekai.Mysekai.MysekaiWeatherDialog
namespace Sekai.Mysekai;

class MysekaiWeatherDialog
{
    public MysekaiWeatherDialog()
    {
        CallConstructor<System.TimeSpan>(/* … */);
        CallConstructor<Common1ButtonDialog>(/* … */);
        return Result();
    }

    private void SetTimeLabel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterMysekaiRefreshTimePeriods(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B39;
        goto B28;

    B6:
        if (x21 == 0) goto B41;
        CallIndirect(x9);
        if (x8 != 0) goto B28;
        goto B41;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B41;
        CallConstructor<System.TimeSpan>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B41;
        CallConstructor<System.TimeSpan>(/* … */);
        Mysekai.MysekaiWeatherUtility.IsInRefreshTime(/* … */);
        if (w0 == 0) goto B30;
        if (x8 == 0) goto B41;
        // cmp x21, x9
        if (ArmCondition.HS) goto B42;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        System.TimeSpan.ToString(/* … */);
        if (x22 == 0) goto B41;
        CallIndirect(x9);
        if (x8 == 0) goto B41;
        // cmp x21, x9
        if (ArmCondition.HS) goto B42;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x22 == 0) goto B41;
        CallIndirect(x9);
        if (x8 == 0) goto B41;
        // cmp x21, x9
        if (ArmCondition.HS) goto B42;
        if (x0 == 0) goto B41;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Transform.localPosition;
        if (x22 == 0) goto B41;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B41;

    B28:
        // cmp x21, x8
        if (ArmCondition.LT) goto B9;
        goto B40;

    B30:
        if (x8 == 0) goto B41;
        // cmp x21, x9
        if (ArmCondition.HS) goto B42;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        System.TimeSpan.ToString(/* … */);
        if (x22 == 0) goto B41;
        CallIndirect(x9);
        if (x8 == 0) goto B41;
        // cmp x21, x9
        if (ArmCondition.HS) goto B42;
        if (w8 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B39:
        // cmp w8, #0
        if (ArmCondition.GT) goto B41;

    B40:
        return;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
    }

    private void SetWeatherCellGreyOut()
    {
        if (x8 == 0) goto B11;
        if (w9 == 0) goto B12;
        if (x8 == 0) goto B11;
        // cmp w9, #1
        if (ArmCondition.LT) goto B10;
        if (x20 == 0) goto B11;

    B6:
        // cmp w21, w8
        if (ArmCondition.HS) goto B12;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void Setup()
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
        Mysekai.MysekaiWeatherUtility.GetOrderWeatherList(/* … */);
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.DateTime.ToString(/* … */);
        if (x21 == 0) goto B18;
        CallIndirect(x9);
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B19;

    B11:
        // cmp w22, w8
        if (ArmCondition.GE) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetRange(/* … */);
        if (x0 == 0) goto B18;
        if (w8 == 0) goto B21;
        if (x8 == 0) goto B18;
        // cmp w22, w9
        if (ArmCondition.HS) goto B33;
        if (x0 == 0) goto B18;
        Mysekai.MysekaiWeatherCellList.InitWeatherCell(/* … */);
        if (x8 != 0) goto B11;

    B18:
        UnresolvedCall();

    B19:
        // cmp w8, #0
        if (ArmCondition.GT) goto B18;

    B20:
        Mysekai.MysekaiWeatherDialog.SetTimeLabel(/* … */);
        Mysekai.MysekaiWeatherDialog.SetWeatherCellGreyOut(/* … */);
        return;

    B21:
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B23:
        if (w8 == 0) goto B31;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);
        return;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B33:
        UnresolvedCall();
    }

}
