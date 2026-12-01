// Sekai.ScreenLayerAreaShop
namespace Sekai;

class ScreenLayerAreaShop
{
    public ScreenLayerAreaShop()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected void CloseContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.HideBackground(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.DisableBlur);

    B8:
        UnresolvedCall();
    }

    private void CreateItemList()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B40;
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

    B40:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x8 == 0) goto B52;
        if (x21 == 0) goto B52;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        goto B46;

    B44:
        UnresolvedCall();

    B45:
        // cmp w27, w8
        if (ArmCondition.GE) goto B30;

    B46:
        UnresolvedCall();
        CallConstructor<AreaShopCell.ViewData>(/* … */);
        if (x22 == 0) goto B52;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B52;
        if (x0 == 0) goto B52;
        MasterDataManager.GetMasterShopItem(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B52;
        if (w8 == 0) goto B56;
        TimeUtility.IsWithinTime(/* … */);
        if (w0 == 0) goto B45;
        goto B16;

    B56:
        UnresolvedCall();
        TimeUtility.IsWithinTime(/* … */);
        if (w0 == 0) goto B45;

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B52;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B45;
        if (x8 == 0) goto B52;
        if (w9 == 0) goto B37;
        if (x24 == 0) goto B52;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        MasterDataManager.GetMasterAreaItem(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B52;
        if (x9 == 0) goto B52;
        if (x0 == 0) goto B52;
        MasterDataManager.GetMasterAreaItemLevel(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B52;
        if (x9 == 0) goto B52;
        AreaItemUtility.GetMultiUnitEffectLevel(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B44;

    B52:
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        if (x1 != 0) goto B55;
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B55:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B37:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B5;
        UnityEngine.Transform.set_position(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        TailCall(Sekai.ScreenLayerAreaShopBase.OnExitStart);
    }

    protected override void OnExited()
    {
        return;
    }

    public void OnFinishPutAnimation()
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerAreaShop.ShowContent);

    B6:
        TailCall(Sekai.ScreenLayerAreaShop.ShowPurchaseResultDialog);
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    private void OnFinishedResult()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;

    B6:
        UserDataManager.GetShop(/* … */);
        UnresolvedCall();
        ScreenLayerAreaShop.CreateItemList(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B14;
        ScreenLayerInsertNoti.Execute(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UI.ListView.CreateViewItem(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B14:
        UnresolvedCall();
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerAreaShopBase.OnInitComponent(/* … */);
        if (x8 == 0) goto B19;
        ScreenLayerAreaShop.CreateItemList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UI.ListView.CreateViewItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterArea(/* … */);
        if (x0 == 0) goto B17;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B16;

    B19:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 == 0) goto B21;
        TailCall(UnityEngine.Debug.LogError);

    B14:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B16:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

    B17:
        return;

    B21:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.LogError);

    B18:
        UnresolvedCall();
    }

    private void OnInstantiateCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B5;
        goto B6;

    B5:
        // cmp x9, x8

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void OnPurchaseItem(AreaShopCell cell)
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
        if (x0 == 0) goto B12;
        UI.ListView.GetContentPosition(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x9 == 0) goto B12;
        if (x9 == 0) goto B12;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        goto B21;

    B19:

    B20:
        ScreenLayerAreaShop.CloseContent(/* … */);

    B21:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.PlaySEOneShot(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AdjustManager.TrackEvent(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        TailCall(Sekai.ScreenLayerAreaShopBase.OnScreenStart);
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        AreaShopCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnUpgradeItem(AreaShopCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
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

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B19;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B12;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        if (x0 == 0) goto B19;
        _ = AreaShopCell.ImageTexture;
        if (x20 == 0) goto B19;
        AreaShopResultSubWindowDialog.SetupAreaItem(/* … */);

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        SoundManager.PlaySEOneShot(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        TailCall(AdjustManager.TrackEvent);

    B19:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        return;
    }

    private void RefreshItemList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        UserDataManager.GetShop(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerAreaShop.CreateItemList);

    B4:
        UnresolvedCall();
    }

    public void Setup(int shopId, Vector3 spawnPosition, int areaId)
    {
        TailCall(Sekai.ScreenLayerAreaShopBase.Setup);
    }

    protected void ShowContent(Action onFinish)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.ShowBackground(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.EnableBlur);

    B9:
        UnresolvedCall();
    }

    private void ShowPurchaseResultDialog()
    {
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
        if (x22 == 0) goto B12;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B7:
        if (x0 == 0) goto B12;
        _ = AreaShopCell.ImageTexture;
        if (x20 == 0) goto B12;
        TailCall(Sekai.AreaShopResultSubWindowDialog.SetupAreaItem);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public Action<MasterAreaItem> get_OnStartAreaItemPutAnimation()
    {
        return Result();
    }

    public Func<MasterAreaItem, bool> get_PlaysAreaItemPutAnimation()
    {
        return Result();
    }

    public void set_OnStartAreaItemPutAnimation(Action<MasterAreaItem> value)
    {
        TailCall(Unresolved);
    }

    public void set_PlaysAreaItemPutAnimation(Func<MasterAreaItem, bool> value)
    {
        TailCall(Unresolved);
    }

}
