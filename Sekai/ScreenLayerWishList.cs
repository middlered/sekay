// Sekai.ScreenLayerWishList
namespace Sekai;

class ScreenLayerWishList
{
    public ScreenLayerWishList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ApplyWishList()
    {
        // Generated implementations: 3, 124 bytes total.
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
        if (x0 == 0) goto B24;
        GachaWishListSelect.GetDetailList(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B18;
        if (x19 == 0) goto B19;

    B15:
        if (x21 != 0) goto B22;
        goto B24;

    B17:
        TailCall(Sekai.ScreenLayerWishList.ExecuteFinalConfirm);

    B18:
        UnresolvedCall();
        if (x19 != 0) goto B15;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B24;

    B22:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B24;
        TailCall(Sekai.ColorfulSelectMemberConfirmDialog.Setup);

    B24:
        UnresolvedCall();
    }

    private void ChangeCanSelectStatus()
    {
        if (x0 == 0) goto B7;
        GachaWishListSelect.GetDetailCount(/* … */);
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        // cmp w0, w8
        GachaWishList.SetCanSelectStatus(/* … */);
        if (x0 == 0) goto B7;
        GachaWishListSelect.GetDetailCount(/* … */);
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        // cmp w0, w8
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    private void CreateUserDetailList()
    {
        // Generated implementations: 2, 224 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B5;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        goto B6;

    B5:

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        UnresolvedCall();
        CallConstructor<ScreenLayerWishList.<>c__DisplayClass15_0>(/* … */);
        if (x22 == 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x20 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        goto B9;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
        goto B28;

    B25:
        UnresolvedCall();
        goto B28;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B23;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ExecuteAPI(bool doBackscreen = true)
    {
        // Generated implementations: 1, 336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<ScreenLayerWishList.<>c__DisplayClass28_0>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserGachaWishRequest>(/* … */);
        if (x0 == 0) goto B8;
        GachaWishListSelect.GetDetailIds(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<PutUserGachaWishAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B8;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void ExecuteFinalConfirm()
    {
        // Generated implementations: 2, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B8;
        if (x22 == 0) goto B9;

    B6:
        if (x20 != 0) goto B12;
        goto B15;

    B8:
        UnresolvedCall();
        if (x22 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B15;

    B12:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B15;
        GachaWishListSelect.GetDetailList(/* … */);
        if (x20 == 0) goto B15;
        TailCall(Sekai.ColorfulSelectMemberConfirmDialog.Setup);

    B15:
        UnresolvedCall();
    }

    private bool IsExitLock()
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<ScreenLayerWishList.<>c__DisplayClass26_0>(/* … */);
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B23;
        // cmp w8, w9
        if (ArmCondition.GE) goto B7;

    B6:
        return Result();

    B7:
        if (x0 == 0) goto B24;
        GachaWishListSelect.GetDetailList(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B26;
        // cmp w10, w9
        if (ArmCondition.NE) goto B20;

    B13:
        // cmp w9, w8
        if (ArmCondition.GE) goto B6;
        if (x22 != 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B48:
        if (x21 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if (x8 != 0) goto B13;
        UnresolvedCall();
        goto B43;

    B20:
        return Result();

    B21:
        UnresolvedCall();
        goto B43;

    B22:
        UnresolvedCall();
        goto B43;

    B23:
        UnresolvedCall();
        goto B43;

    B24:
        UnresolvedCall();
        goto B43;

    B25:
        UnresolvedCall();
        goto B43;

    B26:
        UnresolvedCall();
        goto B43;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B42:
        UnresolvedCall();
        UnresolvedCall();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B18;

    B17:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B18:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetBootData<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterGacha(/* … */);
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        ScreenLayer.ScreenBootDone(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void OnClickConfirmButton()
    {
        TailCall(Sekai.ScreenLayerWishList.ApplyWishList);
    }

    private void OnClickListItem(object item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();

    B25:
        if (x19 == 0) goto B26;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B8;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B26;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B13;

    B26:
        TailCall(Sekai.ScreenLayerWishList.ChangeCanSelectStatus);

    B8:
        if (x1 == 0) goto B26;
        if ((w9 & (1UL << 0)) == 0) goto B31;
        if (x8 == 0) goto B22;
        GachaWishListSelect.RemoveDetail(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B19;

    B13:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B22;
        GachaWishList.SetSelectedSymbol(/* … */);
        if (x0 == 0) goto B22;
        GachaWishListSelect.RemoveDetail(/* … */);
        TailCall(Sekai.ScreenLayerWishList.ChangeCanSelectStatus);

    B31:
        if (x8 == 0) goto B22;
        GachaWishListSelect.AddDetail(/* … */);
        if (w8 == 0) goto B26;

    B19:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        GachaWishList.SetSelectedSymbol(/* … */);
        TailCall(Sekai.ScreenLayerWishList.ChangeCanSelectStatus);

    B22:
        UnresolvedCall();
    }

    private void OnClickRandom()
    {
        // Generated implementations: 4, 228 bytes total.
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

    B2:
        if (x8 == 0) goto B109;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        if (x21 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B109;
        if (x9 == 0) goto B103;
        goto B21;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x8 == 0) goto B109;

    B21:
        if (x0 == 0) goto B109;
        // cmp w22, w8
        if (ArmCondition.GE) goto B110;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B109;
        if (x8 != 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        UnresolvedCall();
        CallConstructor<ScreenLayerWishList.<>c__DisplayClass18_0>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B116;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B116:
        if ((w9 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B59;
        UnresolvedCall();
        if (x8 == 0) goto B60;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B64;
        GachaWishListSelect.AddDetail(/* … */);
        if (x8 == 0) goto B65;
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B67;
        GachaWishList.SetSelectedSymbol(/* … */);
        goto B19;

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B42:
        if (x0 == 0) goto B109;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B44:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        UnresolvedCall();
        CallConstructor<ScreenLayerWishList.<>c__DisplayClass18_1>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B118;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B118:
        if ((w9 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B61;
        UnresolvedCall();
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        if (x8 == 0) goto B68;
        if (x0 == 0) goto B69;
        GachaWishListSelect.AddDetail(/* … */);
        if (x8 == 0) goto B70;
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B72;
        GachaWishList.SetSelectedSymbol(/* … */);
        goto B19;

    B59:
        UnresolvedCall();
        goto B111;

    B60:
        UnresolvedCall();
        goto B111;

    B61:
        UnresolvedCall();
        goto B111;

    B62:
        UnresolvedCall();
        goto B111;

    B63:
        UnresolvedCall();
        goto B111;

    B64:
        UnresolvedCall();
        goto B111;

    B65:
        UnresolvedCall();
        goto B111;

    B66:
        UnresolvedCall();
        goto B111;

    B67:
        UnresolvedCall();
        goto B111;

    B68:
        UnresolvedCall();
        goto B111;

    B69:
        UnresolvedCall();
        goto B111;

    B70:
        UnresolvedCall();
        goto B111;

    B71:
        UnresolvedCall();
        goto B111;

    B72:
        UnresolvedCall();
        goto B111;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B95;
        goto B100;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B100;
        goto B100;
        goto B100;
        goto B95;
        goto B95;
        goto B100;

    B95:
        // cmp w1, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B20;
        goto B102;
        goto B100;
        goto B100;

    B100:
        // cmp w1, #1
        if (ArmCondition.NE) goto B113;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B42;

    B102:
        UnresolvedCall();

    B103:

    B104:
        if (x0 == 0) goto B109;
        // cmp w20, w8
        if (ArmCondition.GE) goto B110;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B109;
        if (x8 == 0) goto B109;
        if (x8 != 0) goto B104;

    B109:
        UnresolvedCall();

    B110:
        ScreenLayerWishList.ChangeCanSelectStatus(/* … */);
        return;

    B111:

    B112:
        UnresolvedCall();
        goto B114;

    B113:
        UnresolvedCall();

    B114:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickReset()
    {
        if (x0 == 0) goto B3;
        GachaWishList.Reset(/* … */);
        if (x0 == 0) goto B3;
        GachaWishListSelect.Reset(/* … */);
        TailCall(Sekai.ScreenLayerWishList.ChangeCanSelectStatus);

    B3:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerWishList.CreateUserDetailList(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        GachaWishListSelect.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        GachaWishList.Initialize(/* … */);
        ScreenLayerWishList.ChangeCanSelectStatus(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void OnLongPressListItem(object item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B9;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B8;
        // cmp x8, x10
        if (ArmCondition.NE) goto B8;
        if (x19 != 0) goto B10;

    B8:
        return;

    B9:
        if (x19 == 0) goto B8;

    B10:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.GachaMemberDetailDialog.Setup);

    B15:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        // Generated implementations: 3, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.ScreenWillExitDone(/* … */);
        ScreenLayerWishList.IsExitLock(/* … */);
        if (w0 == 0) goto B8;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        TailCall(Sekai.WishListConfirmDialog.Setup);

    B8:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B9:
        UnresolvedCall();
    }

    public void RegistrationOnFinishAPICallback(Action onFinish, GameObject obj)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
