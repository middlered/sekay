// Sekai.CharaTicketExchangeTabPage
namespace Sekai;

class CharaTicketExchangeTabPage
{
    public CharaTicketExchangeTabPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateCardTicketItemList()
    {
        // Generated implementations: 2, 48 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterMaterialExchangeList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if ((w10 & (1UL << 0)) == 0) goto B63;
        if (w9 != 0) goto B59;
        UnresolvedCall();

    B59:
        if (x1 != 0) goto B10;
        if (w10 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B18;

    B63:
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        if (x1 != 0) goto B69;
        if (w10 != 0) goto B68;
        UnresolvedCall();

    B68:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B69:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B18:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B55;
        // cmp w8, #1
        if (ArmCondition.LT) goto B51;
        goto B25;

    B49:
        if (x20 == 0) goto B55;

    B23:
        UnresolvedCall();

    B24:
        // cmp w25, w8
        if (ArmCondition.GE) goto B51;

    B25:
        if (x22 == 0) goto B55;
        // cmp x23, #1
        if (ArmCondition.LT) goto B37;
        // cmp x24, #1
        if (ArmCondition.LT) goto B31;
        if (w8 == 0) goto B34;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        goto B37;

    B31:
        if (w8 == 0) goto B36;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B24;
        goto B37;

    B34:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        goto B37;

    B36:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B24;

    B37:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        UserDataManager.GetMaterialExchange(/* … */);
        CharaTicketExchangeTabPage.CreateViewData(/* … */);
        if (w8 == 0) goto B45;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B42;
        if (x24 == 0) goto B24;
        if (w8 == 0) goto B24;

    B42:
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B45;
        if (x24 == 0) goto B49;
        if (w8 == 0) goto B49;

    B45:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        UserDataManager.GetCard(/* … */);
        if (x0 != 0) goto B49;
        if (x0 == 0) goto B55;
        goto B23;

    B51:
        if (x0 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B55:
        UnresolvedCall();
    }

    private List<UserResource> CreateFreebies(MasterMaterialExchange masterMaterialExchange, MasterCard masterCard, bool hasCard)
    {
        // Generated implementations: 1, 84 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B52;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B52;
        if (x0 == 0) goto B52;
        MasterDataManager.GetMasterMaterialExchangeSummary(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 != 0) goto B9;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B9:
        _ = MaterialExchangeFreebieGroupJson.MaterialExchangeFreebieType;
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B52;
        _ = MaterialExchangeFreebieGroupJson.MaterialExchangeFreebieType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B13:
        if (w8 == 0) goto B27;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        CP.LogUtility.LogError(/* … */);
        goto B24;

    B19:
        if (w20 == 0) goto B24;
        if (x21 == 0) goto B52;
        if (x20 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B30;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B30;

    B24:
        return Result();

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B29:

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (w20 != 0) goto B45;
        if (x8 == 0) goto B52;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B39:
        if (w8 == 0) goto B50;

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        CP.LogUtility.LogError(/* … */);

    B45:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B7;
        Utility.ResourceBoxUtility.GetResources(/* … */);
        return Result();

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B40;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B52:
        UnresolvedCall();
    }

    protected override void CreateItemList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        TailCall(Sekai.CharaTicketExchangeTabPage.CreateCardTicketItemList);

    B8:
        UnresolvedCall();
    }

    private TicketExchangeCell.ViewData CreateViewData(MasterMaterialExchange masterMaterialExchange, UserMaterialExchange userMaterialExchange)
    {
        // Generated implementations: 1, 128 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B33;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterResourceBox(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (w9 == 0) goto B34;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterCard(/* … */);
        if (x8 == 0) goto B33;
        if (w9 == 0) goto B34;
        if (x8 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B33;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterCardCostume3DList(/* … */);
        if (x0 == 0) goto B17;
        // cmp w8, #0
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B35:
        goto B26;

    B17:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B18:
        if (w8 == 0) goto B37;
        if (x26 != 0) goto B25;
        goto B22;

    B37:
        UnresolvedCall();
        if (x26 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        UserDataManager.GetCard(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x8 == 0) goto B33;
        if (w9 == 0) goto B34;
        ExchangeTabPageBase.GetDisplayName(/* … */);
        goto B38;

    B31:

    B38:
        // cmp x26, #0
        CharaTicketExchangeTabPage.CreateFreebies(/* … */);
        UnresolvedCall();
        CallConstructor<TicketExchangeCell.ViewData>(/* … */);
        return Result();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
    }

    private UniTask ExecuteExchange(int id, int costGroupId)
    {
        // Async MoveNext: 1404 bytes, 86 blocks, 33 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Service.MaterialExchangeDataService.Exchange x1
        // Generated implementations: 2, 1416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool ExecuteFiltering(MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        CardUtility.IsFilteringTarget(/* … */);
        return Result();

    B11:
        return Result();

    B12:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        if (w8 == 0) goto B22;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B24:
        UnresolvedCall();
    }

    private bool FilterMasterMaterialExchange(MasterMaterialExchange masterMaterialExchange)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (x8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B13;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B14;
        if (w9 == 0) goto B15;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.CharaTicketExchangeTabPage.ExecuteFiltering);

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void OnClickCell(TicketExchangeCell cell)
    {
        // Async MoveNext: 1200 bytes, 74 blocks, 27 conditional branches.
        // Async call: Sekai.CharaTicketExchangeConfirmDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickConfirmDialogOk()
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B17;
        _ = TicketExchangeCell.ViewData.HasFreebie;
        if (w0 == 0) goto B10;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B17;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B23:
        return;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B14:
        if (x8 == 0) goto B17;
        if (x20 == 0) goto B17;
        TailCall(Sekai.SelectableRewardVerticalListDialog.Setup);

    B17:
        UnresolvedCall();
    }

    private void OnClickFilterButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B30;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B30;
        CharaTicketItemFilterDialog.SettingData.Copy(/* … */);
        if (x0 == 0) goto B30;
        CharaTicketItemFilterDialog.Setup(/* … */);
        return;

    B18:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B20:
        if (w8 == 0) goto B28;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CP.LogUtility.LogError(/* … */);
        return;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B30:
        UnresolvedCall();
    }

    private void OnClickFilterDialogOk()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B24;
        if (x9 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        ApplicationLocalSettings.SaveToStorage(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        ExchangeTabPageBase.ShowErrorDialog(/* … */);

    B11:
        CP.SystemUtility.SafeCallback(/* … */);
        return;

    B12:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        if (w8 == 0) goto B22;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B24:
        UnresolvedCall();
    }

    private void OnClickSortButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        ApplicationLocalSettings.SaveToStorage(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        ExchangeTabPageBase.ShowErrorDialog(/* … */);

    B11:
        CP.SystemUtility.SafeCallback(/* … */);
        return;

    B12:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        if (w8 == 0) goto B22;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B24:
        UnresolvedCall();
    }

    private UniTask OnConfirmExchangeOK()
    {
        // Async MoveNext: 1308 bytes, 84 blocks, 33 conditional branches.
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 2, 1320 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnExchangeSucceed()
    {
        // Async MoveNext: 1476 bytes, 94 blocks, 34 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.GachaUtility.TransitionSpinAnimationAsync x1
        // Async call: Sekai.MasterDataManager.GetMasterCardCostume3DList x1
        // Async call: Sekai.ScreenLayerHeader.ShowScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1568 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private UniTask OnFinishedShowRewardDialog(List<MasterCardCostume3D> costumes, CancellationToken ct)
    {
        // Async MoveNext: 3820 bytes, 236 blocks, 91 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: CP.SystemUtility.SafeCallback x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ActionSetReleaseSubWindowDialog.Show x1
        // Async call: Sekai.CostumeUtility.SortCostumeReward x1
        // Async call: Sekai.DialogUtility.ShowGetCostumeDialog x1
        // Async call: Sekai.ExchangeTabPageBase.ShowErrorDialog x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterCostume3D x1
        // Async call: Sekai.ReleasedActionSets.CreateReleasedActionSets x1
        // Async call: Sekai.TicketExchangeCell.ViewData.get_HasFreebie x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: Sekai.UserDataManager.GetUnreadTopics x1
        // Async call: Sekai.UserResource..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x3
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 3852 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void OnInitialized()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        MaterialExchangeUtility.TryGetMaterialExchangeSummaryWithInCurrentTime(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B14;
        _ = MasterMaterialExchangeSummary.ExchangeCategoryType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B7;
        TutorialUtility.ShowTutorialSlideByType(/* … */);

    B7:
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B10;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B10:
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B12:
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        return;

    B14:
        UnresolvedCall();
    }

    public void OnInitializedExchangeHeader(HeaderExtensionBase extension)
    {
        // Generated implementations: 1, 276 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp w11, w9
        if (ArmCondition.HS) goto B17;
        // cmp w11, w9
        if (ArmCondition.LO) goto B18;

    B5:
        // cmp x9, x8
        UnresolvedCall();
        if (w8 != 0) goto B8;
        goto B19;

    B7:
        UnresolvedCall();
        if (w8 == 0) goto B19;

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B9:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B11:
        if (w8 == 0) goto B24;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B5;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B20:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B25;
        TailJumpIndirect(x2);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B24:
        UnresolvedCall();
        goto B12;

    B25:
        return;
    }

    protected override void OnSetupListViewCell(ListViewItem item, int index)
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

    B2:
        if (x21 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B15;

    B5:
        if (w8 == 0) goto B16;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B7:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B9:
        if (w8 == 0) goto B23;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B17:
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        if (x21 == 0) goto B24;
        TicketExchangeCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B23:
        UnresolvedCall();
        goto B10;

    B24:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void SetDataToListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B11;
        UI.ListView.SetContentPosition(/* … */);
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    protected override void SetupFilteringSettings()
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
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B31;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x8 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B30;
        if (x8 != 0) goto B8;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        UnresolvedCall();
        goto B8;

    B19:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        if (x8 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<CharaTicketItemFilterDialog.SettingData>(/* … */);
        if (x20 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B26:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B31;
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override bool UpdateEndAtInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B27;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B9:
        MaterialExchangeUtility.GetEndAtTime(/* … */);
        UnresolvedCall();
        Extensions.DateTimeExtenstions.ToDisplayString(/* … */);
        if (x22 == 0) goto B31;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B12:
        if (w8 == 0) goto B32;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        WordingManager.GetFormat(/* … */);
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        // cmp x8, #0
        if (ArmCondition.LE) goto B20;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B23;

    B20:
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, #0
        if (ArmCondition.LE) goto B28;

    B23:
        if (x20 == 0) goto B31;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x19 == 0) goto B31;

    B26:
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B27:
        return Result();

    B28:
        if (x20 == 0) goto B31;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x19 == 0) goto B31;
        goto B26;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    public int get_CostQuantity()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        TailCall(Sekai.MaterialExchangeUtility.GetHasUserCostFrom);

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public bool get_IsFiltered()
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

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        if (w9 == 0) goto B35;
        return Result();

    B10:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B12:
        if (w8 == 0) goto B29;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B54;

    B18:
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B20:
        if (w8 == 0) goto B33;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B54:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B35:
        if (w9 == 0) goto B37;
        return Result();

    B37:
        if (w9 == 0) goto B39;
        return Result();

    B39:
        if (x8 == 0) goto B41;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B52;
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        // cmp w19, w20
        return Result();

    B52:
        UnresolvedCall();
    }

    public bool get_IsSortOrder()
    {
        return Result();
    }

    private void set_IsSortOrder(bool value)
    {
        return;
    }

}
