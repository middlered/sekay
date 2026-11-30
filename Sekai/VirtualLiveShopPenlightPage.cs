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
        // Generated implementations: 4, 308 bytes total.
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

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B24;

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
        if (x0 != 0) goto B13;

    B22:
        UnresolvedCall();

    B23:

    B24:
        CallIndirect(x8);
        if (x0 == 0) goto B83;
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
        if (x22 == 0) goto B87;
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
        if (x0 == 0) goto B86;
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
        if (w8 == 0) goto B64;
        if (x22 != 0) goto B68;
        goto B65;

    B64:
        UnresolvedCall();
        if (x22 != 0) goto B68;

    B65:
        if (w9 != 0) goto B67;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B68:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        if (x22 != 0) goto B74;
        if (w9 != 0) goto B73;
        UnresolvedCall();

    B73:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B74:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B77;
        if (x21 != 0) goto B81;
        goto B78;

    B77:
        UnresolvedCall();
        if (x21 != 0) goto B81;

    B78:
        if (w9 != 0) goto B80;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B81:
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
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;

    B103:
        // cmp w1, #1
        if (ArmCondition.NE) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B51;
        goto B58;

    B107:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void RefreshList()
    {
        if (w8 == 0) goto B2;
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
