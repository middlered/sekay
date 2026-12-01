// Sekai.HonorRaritySelectDialog
namespace Sekai;

class HonorRaritySelectDialog
{
    public HonorRaritySelectDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void OnSelectHonor(HonorSettingCell cell)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (x22 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x22 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        if (x21 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x19 == 0) goto B13;
        HonorSettingCell.set_IsSelected(/* … */);
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
        goto B25;

    B13:
        UnresolvedCall();
        goto B25;
        goto B19;
        goto B19;
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TailCall(CP.LogUtility.LogException);

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(HonorUtility.HonorGroupData data)
    {
        // Generated implementations: 3, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B124;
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
        UnresolvedCall();

    B124:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x25 == 0) goto B66;
        if (w8 == 0) goto B20;
        if (x22 != 0) goto B10;
        goto B21;

    B20:
        UnresolvedCall();
        if (x22 != 0) goto B10;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B127;
        if (x22 != 0) goto B17;
        goto B128;

    B127:
        UnresolvedCall();
        if (x22 != 0) goto B17;

    B128:
        if (w9 != 0) goto B130;
        UnresolvedCall();

    B130:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B133;
        if (x21 != 0) goto B137;
        goto B134;

    B133:
        UnresolvedCall();
        if (x21 != 0) goto B137;

    B134:
        if (w9 != 0) goto B136;
        UnresolvedCall();

    B136:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B137:
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 != 0) goto B41;
        _ = HonorUtility.HonorGroupData.MainViewData;

    B41:
        if (x22 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B139;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B33;
        goto B140;

    B139:
        if ((w9 & (1UL << 0)) != 0) goto B140;

    B33:
        UnresolvedCall();

    B140:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B60;
        if (x8 == 0) goto B61;
        System.Int32.ToString(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B58;
        HonorSettingCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.HI) goto B39;

    B39:
        if (x8 == 0) goto B59;
        if (x8 == 0) goto B57;
        if (x21 == 0) goto B62;
        if (x9 == 0) goto B63;
        // cmp w8, w9
        if (ArmCondition.NE) goto B142;
        HonorSettingCell.set_IsSelected(/* … */);
        UnresolvedCall();

    B142:
        if (x0 == 0) goto B64;
        UnresolvedCall();
        goto B28;

    B47:

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B68;
        // cmp w20, #0xa
        if (ArmCondition.EQ) goto B143;
        if (w20 != 0) goto B56;

    B143:
        if (x8 == 0) goto B69;
        // tst w8, #1
        if (x0 == 0) goto B70;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B65;
        // cmp x9, x8
        if (ArmCondition.NE) goto B65;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);

    B56:
        return;

    B57:
        UnresolvedCall();
        goto B122;

    B58:
        UnresolvedCall();
        goto B122;

    B59:
        UnresolvedCall();
        goto B122;

    B60:
        UnresolvedCall();
        goto B122;

    B61:
        UnresolvedCall();
        goto B122;

    B62:
        UnresolvedCall();
        goto B122;

    B63:
        UnresolvedCall();
        goto B122;

    B64:
        UnresolvedCall();
        goto B122;

    B65:
        UnresolvedCall();
        goto B122;

    B66:
        UnresolvedCall();
        goto B122;

    B67:
        UnresolvedCall();
        goto B122;

    B68:
        UnresolvedCall();
        goto B122;

    B69:
        UnresolvedCall();
        goto B122;

    B70:
        UnresolvedCall();
        goto B122;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;

    B95:
        goto B116;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;

    B112:
        // cmp w21, #1
        if (ArmCondition.NE) goto B115;
        UnresolvedCall();
        UnresolvedCall();
        goto B48;

    B115:
        UnresolvedCall();

    B116:
        // cmp w21, #1
        if (ArmCondition.NE) goto B123;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B121;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B120;
        UnresolvedCall();

    B120:
        CP.LogUtility.LogException(/* … */);
        goto B56;

    B121:
        UnresolvedCall();
        UnresolvedCall();

    B122:
        UnresolvedCall();

    B123:
        UnresolvedCall();
        UnresolvedCall();
    }

    public HonorSettingCell get_SelectCell()
    {
        return Result();
    }

    private void set_SelectCell(HonorSettingCell value)
    {
        TailCall(Unresolved);
    }

}
