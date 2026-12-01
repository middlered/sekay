// Sekai.ScreenLayerCollectionGachaResaleModel
namespace Sekai;

class ScreenLayerCollectionGachaResaleModel
{
    public ScreenLayerCollectionGachaResaleModel(int collectionGachaShopId, int initialTabIndex)
    {
        // Generated implementations: 3, 272 bytes total.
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

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterCustomProfileGachaShop(/* … */);
        if (x22 == 0) goto B41;
        UnresolvedCall();
        if (x8 == 0) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterCustomProfileGachaTabParents(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B45;
        if (x1 != 0) goto B49;
        goto B46;

    B10:
        if (x8 == 0) goto B41;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B13:
        if (w8 == 0) goto B39;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        CP.LogUtility.LogError(/* … */);
        goto B36;

    B45:
        UnresolvedCall();
        if (x1 != 0) goto B49;

    B46:
        if (w10 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B51;
        if (x1 != 0) goto B54;
        goto B52;

    B51:
        UnresolvedCall();
        if (x1 != 0) goto B54;

    B52:
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B54:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w20 & (1UL << 31)) != 0) goto B34;
        if (x0 == 0) goto B41;
        // cmp w8, w20
        if (ArmCondition.LE) goto B34;
        goto B35;

    B34:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);

    B35:
        UnresolvedCall();

    B36:
        return Result();

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B41:
        UnresolvedCall();
    }

    public void ChangeCurrentTabData(ScreenLayerCollectionGachaResaleModel.TabCellData tabData)
    {
        TailCall(Unresolved);
    }

    public int GetCurrentTabIndex()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex);

    B4:
        UnresolvedCall();
    }

    public ScreenLayerCollectionGachaResaleModel.TabCellData get_CurrentTabData()
    {
        return Result();
    }

    private void set_CurrentTabData(ScreenLayerCollectionGachaResaleModel.TabCellData value)
    {
        TailCall(Unresolved);
    }

}
