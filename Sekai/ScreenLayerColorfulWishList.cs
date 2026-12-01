// Sekai.ScreenLayerColorfulWishList
namespace Sekai;

class ScreenLayerColorfulWishList
{
    public ScreenLayerColorfulWishList()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ChangeCanSelectStatus()
    {
        // Generated implementations: 2, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B8;
        if (x22 == 0) goto B9;

    B6:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B12;
        goto B26;

    B8:
        UnresolvedCall();
        if (x22 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B26;

    B12:
        GachaColorfulWishList.SetCanSelectStatus(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B29;
        if (x1 == 0) goto B19;

    B28:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B22;
        goto B26;

    B29:
        UnresolvedCall();
        if (x1 != 0) goto B28;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B26;

    B22:
        GachaColorfulWishList.SetCanSelectStatus(/* … */);
        if (x0 == 0) goto B26;
        GachaColorfulWishListSelect.GetDetailCount(/* … */);
        if (x8 == 0) goto B26;
        if (x20 == 0) goto B26;
        // cmp w0, w8
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

    private void ExecuteAPI()
    {
        // Generated implementations: 1, 280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (w8 == 0) goto B12;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B5:
        UnresolvedCall();
        CallConstructor<UserCategorizedGachaWishRequest>(/* … */);
        if (x8 == 0) goto B14;
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        GachaColorfulWishListSelect.GetDetailIds(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        GachaColorfulWishListSelect.GetDetailIds(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        GachaColorfulWishListSelect.GetDetailIds(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PutUserCategorizedGachaWishAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B14;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B12:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B13:
        TailCall(Sekai.ScreenLayerColorfulWishList.ShowGachaExpiredDialog);

    B14:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B25;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;

    B6:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.GetBootData<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterGacha(/* … */);
        UnresolvedCall();

    B12:
        ScreenLayer.ScreenBootDone(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B25;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B25;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B25;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    public void OnClickConfirmButton()
    {
        // Generated implementations: 5, 688 bytes total.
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
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B37;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B37;
        ColorfulSelectNormalMemberConfirmDialog.Setup(/* … */);
        goto B36;

    B24:
        if (x0 == 0) goto B37;
        GachaColorfulWishListSelect.GetNoFixedDetailList(/* … */);
        if (w8 == 0) goto B40;
        if (x1 != 0) goto B43;
        goto B41;

    B40:
        UnresolvedCall();
        if (x1 != 0) goto B43;

    B41:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;
        ScreenLayerColorfulWishList.ShowColorfulSelectMemberDuplicateDialog(/* … */);
        goto B36;

    B35:
        ScreenLayerColorfulWishList.ShowColorfulSelectMemberConfirmDialog(/* … */);

    B36:
        return;

    B37:
        UnresolvedCall();
    }

    private void OnClickListItem(object item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B8;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B14;

    B7:
        TailCall(Sekai.ScreenLayerColorfulWishList.ChangeCanSelectStatus);

    B8:
        if (x8 == 0) goto B7;
        _ = GachaColorfulWishListCell.IsLocked;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (x0 == 0) goto B28;
        GachaColorfulWishListSelect.GetSelectedCardCellType(/* … */);
        // cmp w0, #8
        if (ArmCondition.NE) goto B23;
        return;

    B14:
        if (x8 == 0) goto B7;
        _ = GachaColorfulWishListSelectCell.IsLocked;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        GachaColorfulWishList.SetSelectedSymbol(/* … */);
        if (x0 == 0) goto B28;
        GachaColorfulWishListSelect.RemoveDetail(/* … */);
        TailCall(Sekai.ScreenLayerColorfulWishList.ChangeCanSelectStatus);

    B20:
        if (x0 == 0) goto B28;
        GachaColorfulWishListSelect.AddDetail(/* … */);
        if (w0 == 0) goto B7;
        goto B25;

    B23:
        if (x0 == 0) goto B28;
        GachaColorfulWishListSelect.RemoveDetail(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B25:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        GachaColorfulWishList.SetSelectedSymbol(/* … */);
        TailCall(Sekai.ScreenLayerColorfulWishList.ChangeCanSelectStatus);

    B28:
        UnresolvedCall();
    }

    public void OnClickRandom()
    {
        ScreenLayerColorfulWishList.RandomSelect(/* … */);
        ScreenLayerColorfulWishList.RandomSelect(/* … */);
        TailCall(Sekai.ScreenLayerColorfulWishList.ChangeCanSelectStatus);
    }

    public void OnClickReset()
    {
        if (x0 == 0) goto B3;
        GachaColorfulWishList.Reset(/* … */);
        if (x0 == 0) goto B3;
        GachaColorfulWishListSelect.Reset(/* … */);
        TailCall(Sekai.ScreenLayerColorfulWishList.ChangeCanSelectStatus);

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
        // Generated implementations: 3, 520 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B48;
        _ = MasterGacha.IsColorfulSelectGacha;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w20 == 0) goto B7;
        if (x0 != 0) goto B8;
        goto B48;

    B7:
        if (x0 == 0) goto B48;

    B8:
        SoundManager.SetValueToBGMAISAC(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        goto B74;

    B11:

    B74:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B77:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B78:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B77;
        if (x20 == 0) goto B45;
        UnresolvedCall();
        if (x28 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);

    B28:
        if (x8 == 0) goto B47;
        // cmp w8, #4
        if (ArmCondition.NE) goto B77;
        if (x8 == 0) goto B49;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B77;
        if (x8 == 0) goto B51;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B50;
        UnresolvedCall();
        goto B77;

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B36:
        if (x8 == 0) goto B48;
        CallConstructor<GachaColorfulWishListSelect.SelectCountData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B48;
        GachaColorfulWishListSelect.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B48;
        GachaColorfulWishList.Initialize(/* … */);
        ScreenLayerColorfulWishList.ChangeCanSelectStatus(/* … */);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B48;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B43:
        UnresolvedCall();
        goto B52;

    B44:
        UnresolvedCall();
        goto B52;

    B45:
        UnresolvedCall();
        goto B52;

    B46:
        UnresolvedCall();
        goto B52;

    B47:
        UnresolvedCall();
        goto B52;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B52;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;

    B83:
        goto B69;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;

    B84:

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B36;
        UnresolvedCall();

    B87:
        UnresolvedCall();
        UnresolvedCall();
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
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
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
        // Generated implementations: 3, 72 bytes total.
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
        ScreenLayer.ScreenWillExitDone(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        // cmp w10, w9
        // ccmp w8, #1, #8, lt
        if (ArmCondition.GE) goto B7;
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B7:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        TailCall(Sekai.ScreenManager.Show2ButtonDialog<object>);

    B11:
        UnresolvedCall();
    }

    private void RandomSelect(GachaDetailWishType wishType)
    {
        // Generated implementations: 7, 304 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x28 == 0) goto B127;
        if (x8 == 0) goto B127;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B134;
        if (x21 != 0) goto B11;
        goto B135;

    B134:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B135:
        if (w9 != 0) goto B136;
        UnresolvedCall();

    B136:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #2
        if (ArmCondition.NE) goto B29;
        if (x8 == 0) goto B127;
        if (w8 == 0) goto B16;
        if (x23 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x23 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B23;
        if (x23 != 0) goto B27;
        goto B24;

    B23:
        UnresolvedCall();
        if (x23 != 0) goto B27;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B29:
        if (w8 == 0) goto B32;
        if (x22 != 0) goto B36;
        goto B33;

    B32:
        UnresolvedCall();
        if (x22 != 0) goto B36;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B127;
        if (x0 == 0) goto B127;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B127;
        if (x9 == 0) goto B120;
        // cmp w8, #1
        if (ArmCondition.LT) goto B128;
        goto B44;

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B43:
        // cmp w24, w8
        if (ArmCondition.GE) goto B128;

    B44:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B127;
        if (x8 != 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B127;
        // cmp w8, w9
        if (ArmCondition.NE) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B49:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B137;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B137:
        if ((w9 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B49;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B83;
        GachaColorfulWishListSelect.AddDetail(/* … */);
        if (x8 == 0) goto B84;
        if (x8 == 0) goto B85;
        if (x0 == 0) goto B86;
        GachaColorfulWishList.SetSelectedSymbol(/* … */);
        goto B42;

    B63:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B64:
        if (x0 == 0) goto B127;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B66:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B138;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B71;
        goto B72;

    B138:
        if ((w9 & (1UL << 0)) != 0) goto B72;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        if (x8 == 0) goto B87;
        if (x0 == 0) goto B88;
        GachaColorfulWishListSelect.AddDetail(/* … */);
        if (x8 == 0) goto B89;
        if (x8 == 0) goto B90;
        if (x0 == 0) goto B91;
        GachaColorfulWishList.SetSelectedSymbol(/* … */);
        goto B42;

    B80:
        UnresolvedCall();
        goto B129;

    B81:
        UnresolvedCall();
        goto B129;

    B82:
        UnresolvedCall();
        goto B129;

    B83:
        UnresolvedCall();
        goto B129;

    B84:
        UnresolvedCall();
        goto B129;

    B85:
        UnresolvedCall();
        goto B129;

    B86:
        UnresolvedCall();
        goto B129;

    B87:
        UnresolvedCall();
        goto B129;

    B88:
        UnresolvedCall();
        goto B129;

    B89:
        UnresolvedCall();
        goto B129;

    B90:
        UnresolvedCall();
        goto B129;

    B91:
        UnresolvedCall();
        goto B129;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B112;
        goto B117;
        goto B112;
        goto B112;
        goto B112;
        goto B117;
        goto B117;
        goto B112;
        goto B112;
        goto B117;

    B112:
        // cmp w1, #1
        if (ArmCondition.NE) goto B131;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x25 == 0) goto B43;
        goto B119;
        goto B117;
        goto B117;

    B117:
        // cmp w1, #1
        if (ArmCondition.NE) goto B130;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x25 == 0) goto B64;

    B119:
        UnresolvedCall();

    B120:
        // cmp w8, #1
        if (ArmCondition.LT) goto B128;
        goto B123;

    B122:
        // cmp w19, w8
        if (ArmCondition.GE) goto B128;

    B123:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B127;
        if (x8 != 0) goto B122;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B127;
        // cmp w8, w9
        if (ArmCondition.NE) goto B122;

    B127:
        UnresolvedCall();

    B128:
        return;

    B129:

    B130:
        UnresolvedCall();
        goto B132;

    B131:
        UnresolvedCall();

    B132:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RegistrationOnFinishAPICallback(Action onFinish, GameObject obj)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void ShowColorfulSelectMemberConfirmDialog()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        GachaColorfulWishListSelect.GetAllDetailList(/* … */);
        if (x20 == 0) goto B15;
        TailCall(Sekai.ColorfulSelectMemberConfirmDialog.Setup);

    B15:
        UnresolvedCall();
    }

    private void ShowColorfulSelectMemberDuplicateDialog(List<MasterGachaDetail> duplicateDetailList)
    {
        // Generated implementations: 2, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B8;
        if (x22 == 0) goto B9;

    B6:
        if (x20 != 0) goto B12;
        goto B14;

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
        if (x20 == 0) goto B14;

    B12:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.ColorfulSelectMemberConfirmDialog.Setup);

    B14:
        UnresolvedCall();
    }

    private void ShowGachaExpiredDialog()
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
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x24 == 0) goto B9;

    B6:
        if (x20 != 0) goto B12;
        goto B19;

    B8:
        UnresolvedCall();
        if (x24 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B19;

    B12:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        if (x19 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B16:
        if (w8 == 0) goto B20;
        UnresolvedCall();
        if (x20 == 0) goto B19;
        TailCall(Sekai.Common1ButtonDialog.SetWordingText);

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

}
