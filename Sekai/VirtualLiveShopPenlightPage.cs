// Sekai.VirtualLiveShopPenlightPage
namespace Sekai;

class VirtualLiveShopPenlightPage
{
    public VirtualLiveShopPenlightPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void CreateData()
    {
        // Generated implementations: 4, 296 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        goto B9;

    B8:

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (w8 == 0) goto B18;
        if (x23 == 0) goto B19;

    B12:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B22;

    B108:
        if (x9 == 0) goto B109;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B111;
        if (ArmCondition.NE) goto B15;

    B109:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B25;
        goto B83;

    B18:
        UnresolvedCall();
        if (x23 != 0) goto B12;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B108;

    B22:
        UnresolvedCall();

    B111:
        CallIndirect(x9);
        if (x0 == 0) goto B83;

    B25:
        goto B27;

    B26:
        if (x22 == 0) goto B83;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x22 == 0) goto B86;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B85;
        if (x0 == 0) goto B87;
        MasterDataManager.GetMasterVirtualShopItem(/* … */);
        if (x0 == 0) goto B84;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        TimeUtility.IsWithinTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        // cmp w8, #4
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        CallConstructor<VirtualLiveShopCell.PenlightViewData>(/* … */);
        if (x0 == 0) goto B88;
        UnresolvedCall();
        goto B26;

    B50:
        if (x22 == 0) goto B58;

    B51:
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);

    B58:
        if (x21 != 0) goto B90;
        // cmp w19, #5
        if (ArmCondition.EQ) goto B61;
        if (w19 != 0) goto B82;

    B61:
        if (w8 == 0) goto B114;
        if (x1 != 0) goto B116;
        goto B65;

    B114:
        UnresolvedCall();
        if (x1 != 0) goto B116;

    B65:
        if (w9 != 0) goto B115;
        UnresolvedCall();

    B115:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B116:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B118;
        UnresolvedCall();

    B118:
        if (x1 != 0) goto B122;
        if (w9 != 0) goto B121;
        UnresolvedCall();

    B121:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B122:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B125;
        if (x1 != 0) goto B127;
        goto B71;

    B125:
        UnresolvedCall();
        if (x1 != 0) goto B127;

    B71:
        if (w9 != 0) goto B126;
        UnresolvedCall();

    B126:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B127:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B82:
        return;

    B83:
        UnresolvedCall();
        goto B89;

    B84:
        UnresolvedCall();
        goto B89;

    B85:
        UnresolvedCall();
        goto B89;

    B86:
        UnresolvedCall();
        goto B89;

    B87:
        UnresolvedCall();
        goto B89;

    B88:
        UnresolvedCall();

    B89:

    B90:
        UnresolvedCall();
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;

    B128:
        // cmp w1, #1
        if (ArmCondition.NE) goto B130;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B51;
        goto B58;

    B130:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void RefreshList()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        ReadHistoryData.LoadFromStorage(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);

    B2:
        TailCall(Sekai.VirtualLiveShopPageBase.InitializeList);
    }

    public override void Setup()
    {
        TailJumpIndirect(x2);
    }

}
