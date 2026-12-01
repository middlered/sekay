// Sekai.HomeBannerList
namespace Sekai;

class HomeBannerList
{
    public HomeBannerList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateData(HomeBannerType homeBannerType)
    {
        // Generated implementations: 2, 84 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B40;
        if (x22 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B13;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w22 != 0) goto B10;
        goto B14;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w22 == 0) goto B14;

    B10:
        if (x0 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B29;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w22 != 0) goto B10;

    B14:
        if (x0 == 0) goto B40;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B23;

    B22:
        // cmp w25, w8
        if (ArmCondition.GE) goto B28;

    B23:
        if (x23 == 0) goto B40;
        _ = UserHomeBanner.IsValid;
        if (w0 == 0) goto B22;
        HomeBannerList.PublishedData(/* … */);
        if (w0 == 0) goto B22;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        goto B22;

    B28:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;

    B29:
        return;

    B30:
        if (w8 == 0) goto B33;
        if (x21 != 0) goto B37;
        goto B34;

    B33:
        UnresolvedCall();
        if (x21 != 0) goto B37;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B40:
        UnresolvedCall();
    }

    private bool IsVisibleUserRank(UserHomeBanner userData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x19 == 0) goto B16;
        if (w9 == 0) goto B11;
        // cmp w9, #1
        if (ArmCondition.LT) goto B13;
        if (w10 == 0) goto B14;
        // cmp w10, #1
        if (ArmCondition.LT) goto B13;
        Extensions.IntExtensions.IsBetWeen<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B11:
        if (w9 == 0) goto B15;
        // cmp w9, #0
        // ccmp w8, w9, #0, gt
        return Result();

    B13:
        return Result();

    B14:
        // cmp w8, w9
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    public void OnClickCell(UserHomeBanner data)
    {
        // Async MoveNext: 4448 bytes, 295 blocks, 98 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.EventUtility.TryPushTopScreenForEventInSession x1
        // Async call: Sekai.Mysekai.MysekaiUtility.JoinSelectMysekai x1
        // Async call: Sekai.NewsDialog.Setup x1
        // Async call: Sekai.NewsUtility.UpdateAsync x1
        // Async call: Sekai.NewsUtility.get_ValidateData x1
        // Async call: Sekai.ScreenLayerGachaSelect.BootArgs..ctor x1
        // Async call: Sekai.ScreenLayerVirtualLiveSelect.SetWaitAnimation x1
        // Async call: Sekai.ScreenManager.ChangeUIScreen x1
        // Async call: Sekai.ScreenManager.ClearScreenStack x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.PushScreenStack x2
        // Async call: Sekai.ScreenManager.PushUIScreen x8
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x24
        // Async call: Sekai.Service.HomeBannerService..ctor x1
        // Async call: Sekai.Service.HomeBannerService.Execute x1
        // Async call: Sekai.UserHomeBanner.get_TransitionDestinationType x1
        // Async call: Sekai.UserInformationModel.get_UserId x1
        // Async call: System.Action..ctor x3
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 5, 4944 bytes total.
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

    private void OnCreateCell(PageChangerCell cell, int dataIndex)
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
        HomeBannerCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnInstantiateCell(PageChangerCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void Pause()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.PageChanger.Pause);

    B5:
        UnresolvedCall();
    }

    private bool PublishedData(long currentAt, UserHomeBanner data)
    {
        // Generated implementations: 3, 220 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B69;
        UnresolvedCall();
        if (x8 == 0) goto B69;
        if (w8 == 0) goto B7;
        TimeUtility.IsWithinTime(/* … */);
        if (w0 != 0) goto B8;
        goto B43;

    B7:
        UnresolvedCall();
        TimeUtility.IsWithinTime(/* … */);
        if (w0 == 0) goto B43;

    B8:
        if (x0 == 0) goto B69;
        _ = UserHomeBanner.TransitionDestinationType;
        if (w0 == 0) goto B18;
        if (x0 == 0) goto B69;
        _ = UserHomeBanner.TransitionDestinationType;
        // cmp w0, #6
        if (ArmCondition.NE) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        MasterDataManager.GetMasterLiveMissionPeriodNow(/* … */);
        if (x0 == 0) goto B39;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        UserDataManager.GetLiveMission(/* … */);
        if (x0 == 0) goto B32;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;
        goto B32;

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        MasterDataManager.GetMasterGacha(/* … */);
        if (x0 == 0) goto B33;
        _ = MasterGacha.Type;
        // cmp w0, #2
        if (ArmCondition.NE) goto B40;
        GachaUtility.IsPublishedBeginnerGacha(/* … */);
        if (w0 == 0) goto B32;
        GachaUtility.IsBeginnerGachaExecuted(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        goto B51;

    B25:
        if (x0 == 0) goto B69;
        _ = UserHomeBanner.TransitionDestinationType;
        // cmp w0, #8
        if (ArmCondition.NE) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        MasterDataManager.GetMasterGachaTabParents(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B52;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        goto B68;

    B32:
        TailCall(Sekai.HomeBannerList.IsVisibleUserRank);

    B33:
        if (x8 == 0) goto B69;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B46;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B47;
        goto B48;

    B39:
        return Result();

    B40:
        HomeBannerList.IsVisibleUserRank(/* … */);
        if (w0 == 0) goto B43;
        GachaUtility.IsAvailable(/* … */);
        if (w0 == 0) goto B43;
        TailCall(Sekai.GachaUtility.IsNeedDisplayGacha);

    B43:
        return Result();

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B45:
        if (w8 == 0) goto B37;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:

    B72:
        CP.LogUtility.LogError(/* … */);

    B51:
        return Result();

    B52:
        if (x8 == 0) goto B69;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        goto B72;

    B55:
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        if (x1 != 0) goto B77;
        if (w9 != 0) goto B76;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B77:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        if (x1 != 0) goto B80;
        if (w9 != 0) goto B79;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B80:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);

    B68:
        HomeBannerList.IsVisibleUserRank(/* … */);
        return Result();

    B69:
        UnresolvedCall();
    }

    public void Resume()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.PageChanger.Resume);

    B5:
        UnresolvedCall();
    }

    public void Setup(HomeBannerType homeBannerType = (HomeBannerType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        HomeBannerList.CreateData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B10;
        CP.MathUtility.ClampMax(/* … */);
        if (x21 == 0) goto B10;
        UI.PageChanger.Setup(/* … */);
        // cmp w20, #2
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        // cmp w8, #1
        TailCall(Sekai.UI.PageChanger.PageCarouselSetActive);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void VisibleCover(bool visible)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B65:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B69;
        if (x20 == 0) goto B70;

    B5:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B67:
        if (x9 == 0) goto B68;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B68:
        UnresolvedCall();
        goto B72;

    B69:
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B70:
        if (w9 != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B67;

    B15:
        UnresolvedCall();

    B16:

    B72:
        CallIndirect(x9);

    B18:
        if (x20 == 0) goto B46;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x20 == 0) goto B48;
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
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B18;

    B36:
        if (x20 == 0) goto B44;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);

    B44:
        if (x19 != 0) goto B51;
        return;

    B46:
        UnresolvedCall();
        goto B50;

    B47:
        UnresolvedCall();
        goto B50;

    B48:
        UnresolvedCall();
        goto B50;

    B49:
        UnresolvedCall();

    B50:

    B51:
        UnresolvedCall();
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B37;
        goto B44;

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
