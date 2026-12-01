// Sekai.Mysekai.HarvestPresenter
namespace Sekai.Mysekai;

class HarvestPresenter
{
    public HarvestPresenter(int siteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        UnresolvedCall();
        _ = ClientConfig.Mysekai.StaminaUIAnimationAwaitTime;
        return Result();

    B4:
        UnresolvedCall();
    }

    private UniTask<bool> ApplyBulkHarvestResultAsync()
    {
        // Async MoveNext: 1560 bytes, 108 blocks, 46 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.HarvestSiteController.RespawnFixtures x1
        // Async call: Sekai.Mysekai.ObjectCollisionManager.TriggerOnEnterCollisions x1
        // Async call: Sekai.Mysekai.PlayerAvatarHarvestView.HideToolModel x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiHarvest.HideHarvestUI x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSiteId x2
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x3
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Array.Clear x1
        // Generated implementations: 2, 1652 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void AttachBulkHarvestToolItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        Mysekai.PlayerAvatarHarvestView.ShowBulkHarvestToolModel(/* … */);
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B10:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        Mysekai.PlayerAvatarHarvestView.HideToolModel(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.BulkHarvestToolTimelineView.BindFixtureAnimator(/* … */);
        if (x0 == 0) goto B18;
        TailCall(Sekai.Mysekai.BulkHarvestToolTimelineView.BindToolEffect);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private int CalculateBreakTimePointIncrease(StaminaData staminaCost, MysekaiSiteHarvestFixtureType fixtureType)
    {
        // Generated implementations: 1, 156 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        if (x22 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B64;
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        // cmp w21, #9
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B50;
        MasterDataManager.GetMasterEventBreakTimeMysekaiStaminas(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B63:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B48;
        // cmp w8, w23
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B49;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B51;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B12;

    B24:

    B64:
        return Result();

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        // cmp w20, #1
        if (ArmCondition.LT) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        // cmp w23, #1
        if (ArmCondition.GE) goto B36;
        goto B41;

    B33:
        // cmp w23, #1
        if (ArmCondition.GE) goto B36;
        goto B41;

    B35:
        // cmp w23, #1
        if (ArmCondition.LT) goto B41;

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();

    B66:
        if (x8 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w8, #0

    B40:

    B41:
        // cmp w19, #1
        if (ArmCondition.LT) goto B64;
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        if (x8 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w8, #0
        goto B47;

    B46:

    B47:
        goto B64;

    B48:
        UnresolvedCall();
        goto B52;

    B49:
        UnresolvedCall();
        goto B52;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();

    B52:
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool CanAttackRemainStamina(ToolDataModel selectTool, MasterMysekaiSiteHarvestFixture targetObjectMaster, HarvestObjectModel targetObjectModel)
    {
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.UserStaminaLocalData.GetStamina(/* … */);
        if (x21 == 0) goto B11;
        if (x19 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        // cmp w8, #0
        if (ArmCondition.LE) goto B11;

    B8:
        _ = Mysekai.StaminaData.SumStamina;
        if (x8 == 0) goto B15;
        // cmp w0, w8
        if (ArmCondition.GE) goto B14;
        _ = Mysekai.StaminaData.SumStamina;
        goto B17;

    B11:
        _ = Mysekai.StaminaData.SumStamina;
        if (x20 == 0) goto B15;

    B17:
        // cmp w0, w8
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private bool CanContinueAction()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B76;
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

    B76:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
        goto B75;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B75;

    B8:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B75;
        if (x0 == 0) goto B75;
        _ = Mysekai.HarvestActionButton.IsLongTap;
        if ((w0 & (1UL << 0)) != 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B58;

    B12:
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        Mysekai.HarvestPlayerPresenter.TargetHarvestObjectUid(/* … */);
        if (w8 == 0) goto B18;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;

    B16:

    B17:
        return Result();

    B18:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();

    B66:
        if (x0 != 0) goto B67;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B75;

    B67:
        Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter(/* … */);
        if (x0 == 0) goto B26;
        if (x20 != 0) goto B27;
        goto B75;

    B26:
        if (x20 == 0) goto B75;

    B27:
        UnresolvedCall();
        if (x8 == 0) goto B46;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B58;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        if ((w9 & (1UL << 0)) != 0) goto B58;
        if (x8 == 0) goto B75;
        if (x22 == 0) goto B58;
        // cmp w8, #1
        if (ArmCondition.LT) goto B58;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        MasterDataManager.GetMasterMysekaiSiteHarvestFixtures(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B59;
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();

    B70:
        // cmp w8, #1
        if (ArmCondition.NE) goto B42;
        Mysekai.HarvestPresenter.CanTutorialHarvest(/* … */);
        if (w0 == 0) goto B17;

    B42:
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        _ = Mysekai.HarvestPlayerPresenter.UserMysekaiStamina;
        _ = Mysekai.StaminaData.IsEmptyStamina;
        if ((w0 & (1UL << 0)) != 0) goto B58;
        Mysekai.HarvestPresenter.CanAttackRemainStamina(/* … */);
        return Result();

    B46:
        System.String.Format(/* … */);
        if (x8 == 0) goto B51;
        if ((w8 & (1UL << 0)) != 0) goto B52;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B53;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B48;

    B52:
        if (w8 == 0) goto B49;

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:

    B73:
        CP.LogUtility.LogError(/* … */);

    B58:
        return Result();

    B59:
        if (x8 == 0) goto B75;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        goto B73;

    B75:
        UnresolvedCall();
    }

    private bool CanTutorialHarvest(ToolDataModel selectTool, MasterMysekaiSiteHarvestFixture targetObjectMaster)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (x8 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B8;
        goto B24;

    B6:
        if (x19 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;

    B8:
        if (x19 == 0) goto B24;
        if (x0 == 0) goto B24;
        Mysekai.MysekaiTutorialStaminaLimited.CanHarvest(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetActiveDialog<object>(/* … */);
        if (w9 == 0) goto B30;
        UnityEngine.Object.op_Implicit(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B29:
        return Result();

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B24;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        return Result();

    B24:
        UnresolvedCall();
    }

    private void CancelBulkHarvestForSiteMove()
    {
        // cmp w8, #4
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
        goto B14;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B8:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.ScreenLayerMysekaiHarvest.CancelBulkHarvestLongPress(/* … */);

    B10:
        Mysekai.HarvestPresenter.StopBulkHarvestMotionImmediately(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.PlayerAvatarHarvestView.HideToolModel);

    B14:
        UnresolvedCall();
    }

    private void CancelBulkHarvestMotionForUnavailable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.HarvestPresenter.TryJumpBulkHarvestMotion(/* … */);
        if (w0 == 0) goto B4;
        goto B9;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 == 0) goto B10;
        TailCall(Sekai.Mysekai.MysekaiUtility.EnableGestureLayer);

    B9:
        return;

    B10:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.EnableGestureLayer);
    }

    private void ChangeStaminaAisac(StaminaData staminaData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.StaminaData.IsHasBoostStaminaOrEnhanceStamina;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w19 == 0) goto B5;
        if (x0 != 0) goto B6;

    B4:
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B4;

    B6:
        SoundManager.UpdateMysekaiAisacSE(/* … */);
        return;
    }

    private void ChangeTool(ToolDataModel toolDataModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
        goto B64;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B64;

    B8:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B64;
        if (x0 == 0) goto B64;
        Mysekai.ToolSelectorViewController.Hide(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B71;
        if (w8 == 0) goto B72;

    B69:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B73;
        goto B64;

    B71:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B69;

    B72:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B64;

    B73:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B64;
        Mysekai.ScreenLayerMysekaiHarvest.SetToolSelectorOpen(/* … */);
        if (x20 == 0) goto B19;
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        Mysekai.HarvestPlayerModel.SetSelectTool(/* … */);
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        Mysekai.HarvestPlayerPresenter.TargetHarvestObjectUid(/* … */);
        if (w8 == 0) goto B23;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        goto B37;

    B19:
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        TailCall(Sekai.Mysekai.PlayerAvatarHarvestView.HideToolModel);

    B23:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        if (x0 != 0) goto B66;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B64;

    B66:
        Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter(/* … */);
        if (x0 == 0) goto B37;
        if (x21 == 0) goto B37;
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        Mysekai.PlayerAvatarHarvestView.ShowToolModel(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B38;
        if (w8 == 0) goto B39;

    B35:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B40;
        goto B64;

    B37:
        return;

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B39:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B64;

    B40:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B64;
        if (x0 == 0) goto B64;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B64;
        // cmp w21, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B47;
        if (w8 == 0) goto B48;

    B45:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B49;
        goto B64;

    B47:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B45;

    B48:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B64;

    B49:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B64;
        if (x0 == 0) goto B64;
        Mysekai.SelectedToolView.UpdateContent(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B55;
        if (w8 == 0) goto B56;

    B53:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B57;
        goto B64;

    B55:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B53;

    B56:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B64;

    B57:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B64;
        if (x0 == 0) goto B64;
        Mysekai.ToolSelectorViewController.UpdateToolName(/* … */);
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        Mysekai.HarvestPlayerModel.GetUsedTools(/* … */);
        Mysekai.MysekaiLocalCacheData.LocalFromStorage(/* … */);
        if (x0 == 0) goto B64;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiLocalCacheData.SaveToStorage);

    B64:
        UnresolvedCall();
    }

    private bool CheckNeedHideTool(ToolDataModel selectTool)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        _ = Mysekai.ToolDataModel.ToolType;
        // cmn w0, #1
        if (ArmCondition.EQ) goto B7;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        if (x20 != 0) goto B12;
        goto B9;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        TailCall(System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>);
    }

    private void CleanupBulkHarvestCamera(bool inheritsCurrentPose)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        Mysekai.HarvestPresenter.DetachBulkHarvestCameraFromTimeline(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w19 == 0) goto B10;
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = Mysekai.FieldCamera.CurrentStateInstance;
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        Mysekai.BulkHarvestCameraState.InheritPoseOnExit(/* … */);

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x19 == 0) goto B17;
        _ = Mysekai.FieldCamera.CurrentState;
        // cmp w0, #0x15
        if (ArmCondition.NE) goto B16;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void CreateHarvestLogData(MysekaiEventDataBase obj)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B47;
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

    B47:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        Mysekai.HarvestPresenter.NoticeTool(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x0 != 0) goto B43;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B39;

    B43:
        Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter(/* … */);
        if (x0 == 0) goto B13;
        if (x20 != 0) goto B14;
        goto B39;

    B13:
        if (x20 == 0) goto B39;

    B14:
        UnresolvedCall();
        if (x23 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestStackData>(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B39;
        Mysekai.HarvestUserDataManager.EnqueueActionStack(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterMysekaiSiteHarvestFixtures(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        if (x0 == 0) goto B39;
        Mysekai.MysekaiTutorialStaminaLimited.AddLocalUsedStamina(/* … */);

    B25:
        if (x0 == 0) goto B39;
        Mysekai.HarvestObjectModel.SetDestroyedByLastAttack(/* … */);
        goto B5;

    B27:
        System.String.Format(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B29:
        if (w8 == 0) goto B37;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        TailCall(CP.LogUtility.LogError);

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B39:
        UnresolvedCall();
    }

    private UniTask DecreaseStaminaAnimation(float awaitTime)
    {
        // Async MoveNext: 2584 bytes, 185 blocks, 75 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.HarvestPlayerHeadUpDisplay.DecreaseStaminaAnimation x1
        // Async call: Sekai.Mysekai.StaminaData.get_Zero x1
        // Async call: Sekai.Mysekai.StaminaData.op_Addition x1
        // Async call: Sekai.Mysekai.UserStaminaLocalData.GetStamina x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 2596 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask DelayBulkHarvestEffectTimeAsync(float seconds, CancellationToken cancellationToken)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s8, #0.0
        if (w8 == 0) goto B5;
        System.TimeSpan.FromSeconds(/* … */);
        if (w9 == 0) goto B6;

    B4:
        TailCall(Cysharp.Threading.Tasks.UniTask.Delay);

    B5:
        UnresolvedCall();
        System.TimeSpan.FromSeconds(/* … */);
        if (w9 != 0) goto B4;

    B6:
        UnresolvedCall();
        goto B4;
    }

    private void DestroyBulkHarvestToolTimeline()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.PlayerAvatarView.ClearStepItemObject);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void DetachBulkHarvestCameraFromTimeline()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        Mysekai.BulkHarvestToolTimelineView.UnbindFieldCamera(/* … */);

    B5:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x19 == 0) goto B18;
        _ = Mysekai.FieldCameraManager.View;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        Extensions.GameObjectExtensions.RemoveComponentIfExists<object>(/* … */);
        goto B10;

    B9:
        if (x19 == 0) goto B18;

    B10:
        _ = Mysekai.FieldCameraManager.View;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.SetParent(/* … */);
        Mysekai.FieldCameraManager.ResetAll(/* … */);
        if (x0 == 0) goto B18;
        _ = Mysekai.FieldCamera.CurrentStateInstance;
        if (x0 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.LO) goto B16;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B17;

    B16:
        return;

    B17:
        TailCall(Sekai.Mysekai.BulkHarvestCameraState.HoldLastAppliedPose);

    B18:
        UnresolvedCall();
    }

    private void DetachBulkHarvestToolItem()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.PlayerAvatarHarvestView.HideBulkHarvestToolModel);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void DisableBulkHarvestGesture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiUtility.EnableGestureLayer);

    B6:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.EnableGestureLayer);
    }

    private void DisableBulkHarvestTapScreen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B9;
        goto B14;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B9:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.DisableTapScreen(/* … */);
        UnresolvedCall();

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
        goto B15;

    B21:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B8:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        Mysekai.HarvestPresenter.DisposeBulkHarvest(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B15:
        UnresolvedCall();
    }

    private void DisposeBulkHarvest()
    {
        Mysekai.HarvestPresenter.EnableBulkHarvestTapScreen(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B46;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B46;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B13;
        goto B46;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;

    B13:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B46;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B16:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B20;
        goto B46;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;

    B20:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B46;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B26;

    B23:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B27;
        goto B46;

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B26:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;

    B27:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B46;
        UnresolvedCall();
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        Mysekai.HarvestPresenter.RemoveBulkHarvestJoyStickCancelEvent(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        Mysekai.MysekaiUtility.EnableGestureLayer(/* … */);

    B34:
        Mysekai.HarvestPresenter.CleanupBulkHarvestCamera(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        if (x20 == 0) goto B46;
        _ = Mysekai.FieldCamera.CurrentState;
        // cmp w0, #0x15
        if (ArmCondition.NE) goto B40;
        Mysekai.FieldCamera.ChangeState(/* … */);

    B40:
        // cmp w8, #1
        if (ArmCondition.NE) goto B45;
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        Mysekai.PlayerAvatarHarvestView.HideBulkHarvestToolModel(/* … */);

    B45:
        Mysekai.HarvestPresenter.DestroyBulkHarvestToolTimeline(/* … */);
        return;

    B46:
        UnresolvedCall();
    }

    private void EnableBulkHarvestGesture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (w8 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiUtility.EnableGestureLayer);

    B5:
        return;

    B6:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.EnableGestureLayer);
    }

    private void EnableBulkHarvestTapScreen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.EnableTapScreen(/* … */);
        TailCall(Unresolved);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private UniTask FadeInBulkHarvestAsync(bool waitsFadeSignal, CancellationToken cancellationToken)
    {
        // Async MoveNext: 2000 bytes, 109 blocks, 40 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.Mysekai.BulkHarvestToolTimelineView.WaitForTimelineEnd x1
        // Async call: Sekai.ScreenManager.FadeIn x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 2060 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask FadeOutBulkHarvestAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1256 bytes, 68 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScreenManager.FadeIn x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private float GetHarvestTargetPriority(HarvestBaseView view)
    {
        if (x0 == 0) goto B14;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        if (x0 == 0) goto B14;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        if (x0 == 0) goto B14;
        _ = Mysekai.PlayerAvatarPresenter.Forward;
        if (x0 == 0) goto B14;
        _ = Mysekai.PlayerAvatarPresenter.Forward;
        if (x19 == 0) goto B14;
        _ = Mysekai.HarvestBaseView.Position;
        _ = Mysekai.HarvestBaseView.Position;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s2
        if (ArmCondition.MI) goto B13;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private int GetUsedStamina(ToolDataModel selectTool, MasterMysekaiSiteHarvestFixture targetObjectMaster)
    {
        if (x1 == 0) goto B3;
        if (x8 == 0) goto B5;
        return Result();

    B3:
        if (x2 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool HasStaminaAvailableForHarvest(HarvestObjectModel harvestObjectModel, StaminaData staminaData, ToolDataModel selectTool)
    {
        if (x1 == 0) goto B12;
        if (w8 != 0) goto B3;
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;

    B3:
        // cmp w8, #2
        if (ArmCondition.LO) goto B6;
        // cmn w8, #8
        if (ArmCondition.HS) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (x4 == 0) goto B9;
        if (x8 == 0) goto B12;
        goto B11;

    B9:
        return Result();

    B10:

    B11:
        _ = Mysekai.StaminaData.SumStamina;
        // cmp w19, w0
        return Result();

    B12:
        UnresolvedCall();
    }

    public void Initialize()
    {
        // Generated implementations: 3, 544 bytes total.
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

    B2:
        Mysekai.HarvestPresenter.SetupEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B81;
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        if (x22 == 0) goto B81;
        if (x0 == 0) goto B81;
        Mysekai.UserStaminaLocalData.UpdateStamina(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B81;
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        Mysekai.MysekaiPlayerRankUpData.InitializeData(/* … */);
        if (x8 == 0) goto B81;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B81;
        UnresolvedCall();
        if (x8 == 0) goto B81;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B81;
        UnresolvedCall();
        if (x8 == 0) goto B81;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B81;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w8 == 0) goto B22;

    B19:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B82;
        goto B81;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B22:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B81;

    B82:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B81;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (w8 == 0) goto B29;

    B26:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B83;
        goto B81;

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B29:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B81;

    B83:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B81;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B35;
        if (w8 == 0) goto B36;

    B33:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B84;
        goto B81;

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B36:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B81;

    B84:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B81;
        UnresolvedCall();
        Mysekai.HarvestPresenter.RefreshUserData(/* … */);
        Mysekai.HarvestPresenter.InitializeBulkHarvest(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B42;
        if (w8 == 0) goto B43;

    B40:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B44;
        goto B81;

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B40;

    B43:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B81;

    B44:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B81;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B81;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B50;
        if (w8 == 0) goto B51;

    B48:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B52;
        goto B81;

    B50:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B48;

    B51:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B81;

    B52:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B81;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B81;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B58;
        if (w8 == 0) goto B59;

    B56:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B60;
        goto B81;

    B58:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B56;

    B59:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B81;

    B60:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B81;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B81;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B66;
        if (w8 == 0) goto B67;

    B64:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B68;
        goto B81;

    B66:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B64;

    B67:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B81;

    B68:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B81;
        UnresolvedCall();
        if (x0 == 0) goto B81;
        Mysekai.HarvestPlayerHeadUpDisplay.Init(/* … */);
        CallConstructor<Mysekai.StaminaData>(/* … */);
        Mysekai.HarvestUtility.GetStaminaGageRate(/* … */);
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (x0 == 0) goto B81;
        // cmp w8, #0
        // cmp w9, #0
        Mysekai.HarvestPlayerHeadUpDisplay.UpdateStaminaDecreaseGage(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        if (x0 == 0) goto B81;
        Mysekai.UserStaminaLocalData.GetStamina(/* … */);
        if (x20 == 0) goto B81;
        Mysekai.HarvestPlayerHeadUpDisplay.SetupStaminaGage(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B81:
        UnresolvedCall();
    }

    private void InitializeBulkHarvest()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
        goto B46;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;

    B8:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B46;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B11:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B15;
        goto B46;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;

    B15:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B46;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B21;

    B18:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B22;
        goto B46;

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B21:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;

    B22:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B46;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if (w8 == 0) goto B28;

    B25:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B29;
        goto B46;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B28:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;

    B29:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B46;
        UnresolvedCall();
        if (w8 == 0) goto B35;
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B32:
        if (w8 == 0) goto B37;

    B33:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B38;
        goto B46;

    B35:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B37:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;

    B38:
        ScreenManager.GetLayerComponent<object>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        goto B43;

    B42:

    B43:
        if (x0 == 0) goto B46;
        Mysekai.ScreenLayerMysekaiHarvest.ShowBulkHarvestActionButton(/* … */);
        if (x0 == 0) goto B46;
        Mysekai.HarvestModel.LoadFromLocalSettings(/* … */);
        TailCall(Sekai.Mysekai.HarvestPresenter.RefreshBulkHarvestButtonAvailability);

    B46:
        UnresolvedCall();
    }

    private bool IsBulkHarvestRewardSEConfigured()
    {
        _ = ClientConfig.Mysekai.BulkHarvestRewardAcbFileName;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        _ = ClientConfig.Mysekai.BulkHarvestRewardCueFileName;
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    private bool IsDifferentTool(ToolDataModel currentTool)
    {
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B7;
        if (x1 == 0) goto B7;
        if (x10 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.NE) goto B6;
        // cmp w8, w9
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private void LoadBulkHarvestRewardSEBundleIfNeeded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = ClientConfig.Mysekai.BulkHarvestRewardAcbFileName;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        _ = ClientConfig.Mysekai.BulkHarvestRewardCueFileName;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ClientConfig.Mysekai.BulkHarvestRewardAcbFileName;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetMysekaiSEAssetBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B11:
        return;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        TailCall(Sekai.SoundManager.LoadSoundBundle);

    B14:
        UnresolvedCall();
    }

    private void LoadBulkHarvestToolTimelineView()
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

    B2:
        if (x8 == 0) goto B46;
        if (x9 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        AssetBundleNames.GetMysekaiPlayerMotionName(/* … */);
        if (x8 != 0) goto B10;
        goto B46;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        AssetBundleNames.GetMysekaiPlayerMotionName(/* … */);
        if (x8 == 0) goto B46;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B46;
        Mysekai.PlayerAvatarView.UpdateStepItemObject(/* … */);
        if (w9 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        goto B41;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;

    B17:
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B25;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B26;

    B20:
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B29;
        if (w8 == 0) goto B30;

    B23:
        AssetBundleNames.GetMysekaiPlayerMotionName(/* … */);
        if (x8 != 0) goto B31;
        goto B46;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B20;

    B26:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B46;
        Mysekai.BulkHarvestToolTimelineView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B46;
        Mysekai.BulkHarvestToolTimelineView.RegisterSignalReaction(/* … */);
        goto B41;

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B30:
        UnresolvedCall();
        AssetBundleNames.GetMysekaiPlayerMotionName(/* … */);
        if (x8 == 0) goto B46;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B35:
        if (w8 == 0) goto B44;

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        CP.LogUtility.LogError(/* … */);

    B41:
        return;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B46:
        UnresolvedCall();
    }

    private bool NeedsShowEventBreakTimeNotification(bool wasUnderMaxBeforeHarvest)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w19 == 0) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        TailCall(Sekai.EventBreakTimeUtility.IsBreakTimeOverMaxWithLocal);

    B3:
        return Result();
    }

    private void NoticeBulkHarvestTools(List<ToolDataModel> beforeTools)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = ClientConfig.Mysekai.ToolAlertRate;
        if (x20 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B4:
        if (w8 == 0) goto B25;

    B5:
        Mysekai.MysekaiUtility.NoticeBrokenTool(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B30;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x20 == 0) goto B31;
        if (x0 == 0) goto B29;
        Mysekai.HarvestPlayerModel.GetToolDataModel(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, w9
        if (ArmCondition.LT) goto B4;
        goto B21;

    B20:
        // cmp w8, w9
        if (ArmCondition.LT) goto B4;

    B21:
        // fcmp s1, s8
        if (ArmCondition.PL) goto B6;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        Mysekai.MysekaiUtility.NoticeWearOutTool(/* … */);
        goto B6;

    B25:
        UnresolvedCall();
        goto B5;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
        goto B32;

    B29:
        UnresolvedCall();
        goto B32;

    B30:
        UnresolvedCall();
        goto B32;

    B31:
        UnresolvedCall();

    B32:

    B33:
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void NoticeTool(CreateHarvestLogEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B28;
        if (x8 == 0) goto B14;
        _ = ClientConfig.Mysekai.ToolAlertRate;
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        Mysekai.HarvestPlayerModel.GetToolDataModel(/* … */);
        if (x0 == 0) goto B14;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        Mysekai.HarvestUserDataManager.GetToolDurability(/* … */);
        if (x0 == 0) goto B28;
        // fcmp s2, s8
        if (ArmCondition.MI) goto B32;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B18;

    B14:
        return;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        TailCall(Sekai.Mysekai.MysekaiUtility.NoticeWearOutTool);

    B18:
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B28;
        if (x10 == 0) goto B28;
        // cmp w9, w10
        if (ArmCondition.NE) goto B23;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B14;

    B23:
        // cmp w8, #1
        if (ArmCondition.GT) goto B35;
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B28;
        Mysekai.HarvestPlayerPresenter.TryChangeOtherTool(/* … */);

    B35:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        Mysekai.MysekaiUtility.NoticeBrokenTool(/* … */);
        TailCall(Unresolved);

    B28:
        UnresolvedCall();
    }

    private void OnAnimationEvent(MysekaiEventDataBase mysekaiEventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B52;
        if (x21 == 0) goto B52;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B52;
        if (w9 == 0) goto B78;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;

    B14:
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        Mysekai.UserStaminaLocalData.GetStamina(/* … */);
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        Mysekai.HarvestPlayerPresenter.TargetHarvestObjectUid(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();

    B75:
        if (x0 != 0) goto B76;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B52;

    B76:
        Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter(/* … */);
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B52;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B39;
        // cmp w8, #1
        if (ArmCondition.NE) goto B79;
        _ = Mysekai.StaminaData.IsHasBoostStaminaOrEnhanceStamina;
        Mysekai.HarvestPresenter.PlayDamageEffect(/* … */);
        goto B5;

    B78:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B34:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        if (x0 == 0) goto B52;
        TailJumpIndirect(x2);

    B39:
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        Mysekai.HarvestPlayerPresenter.TargetHarvestObjectUid(/* … */);
        _ = Mysekai.HarvestObjectDataManager.Instance;
        if (x0 == 0) goto B52;
        Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter(/* … */);
        if (x0 == 0) goto B52;
        TailCall(Sekai.Mysekai.HarvestObjectPresenter.PostStartAction);

    B79:
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        Mysekai.HarvestPresenter.OnReceiveHarvestAnimationEvent(/* … */);
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        _ = Mysekai.HarvestPlayerPresenter.UserMysekaiStamina;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        _ = Mysekai.HarvestPlayerPresenter.BeforeUserMysekaiStamina;
        Mysekai.StaminaData.op_Subtraction(/* … */);
        EventBreakTimeUtility.IsBreakTimeOverMaxWithLocal(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B52;
        Mysekai.HarvestUserDataManager.GetLocalBreakTimePointIncrease(/* … */);
        _ = Mysekai.HarvestObjectPresenter.MysekaiSiteHarvestFixtureType;
        Mysekai.HarvestPresenter.CalculateBreakTimePointIncrease(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B52;
        Mysekai.HarvestUserDataManager.GetServerBreakTimePoint(/* … */);
        EventBreakTimeUtility.CalculateUpdatedLocalIncrease(/* … */);
        // cmp w25, #1
        if (ArmCondition.LT) goto B58;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B52;
        Mysekai.HarvestUserDataManager.AddBreakTimeLocalIncreaseStack(/* … */);

    B58:
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B52;
        Mysekai.HarvestUserDataManager.GetLocalBreakTimePointIncrease(/* … */);
        EventBreakTimeUtility.CheckCrossedBorder(/* … */);
        if (w0 == 0) goto B64;
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        if (x0 == 0) goto B52;
        Mysekai.EventBreakTimeNotificationManager.ShowBorderNotification(/* … */);

    B64:
        Mysekai.HarvestPresenter.NeedsShowEventBreakTimeNotification(/* … */);
        if (w0 == 0) goto B71;
        if ((w8 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();

    B83:
        if (x0 == 0) goto B52;
        Mysekai.EventBreakTimeNotificationManager.ShowBreakTimeNotification(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        if (x0 == 0) goto B52;
        Mysekai.PlayerAvatarPresenter.ChangeState(/* … */);

    B71:
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        Mysekai.HarvestPlayerPresenter.AddActiveStamina(/* … */);
        if (x0 == 0) goto B52;
        _ = System.Threading.CancellationTokenSource.Token;
        Mysekai.HarvestPresenter.UpdateStaminaViewAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        Mysekai.HarvestPresenter.DecreaseStaminaAnimation(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B52:
        UnresolvedCall();
    }

    private void OnBulkHarvestAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnBulkHarvestFadeSignal()
    {
        return;
    }

    private void OnBulkHarvestLongPressCancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B10;
        Mysekai.HarvestPresenter.TryJumpBulkHarvestMotion(/* … */);
        if (w0 == 0) goto B5;
        goto B10;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (w8 == 0) goto B11;
        TailCall(Sekai.Mysekai.MysekaiUtility.EnableGestureLayer);

    B10:
        return;

    B11:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.EnableGestureLayer);
    }

    private void OnBulkHarvestLongPressStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B5;
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B6;

    B5:
        return;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #7
        if (ArmCondition.EQ) goto B5;
        if (w8 == 0) goto B13;
        Mysekai.MysekaiUtility.ForceResetJoyStick(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B18;

    B13:
        UnresolvedCall();
        Mysekai.MysekaiUtility.ForceResetJoyStick(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.MysekaiUtility.EnableGestureLayer(/* … */);

    B18:
        Mysekai.HarvestPresenter.RemoveBulkHarvestJoyStickCancelEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B22;
        Mysekai.EventDispatcher.Register(/* … */);
        Mysekai.HarvestPresenter.PlayBulkHarvestMotion(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    private void OnBulkHarvestTimelineStopped()
    {
        Mysekai.HarvestPresenter.RemoveBulkHarvestJoyStickCancelEvent(/* … */);
        // cmp w8, #4
        if (ArmCondition.EQ) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;

    B3:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B20;

    B4:
        // cmp w8, #4
        if (ArmCondition.NE) goto B21;

    B5:
        Mysekai.HarvestPresenter.DetachBulkHarvestCameraFromTimeline(/* … */);

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        Mysekai.PlayerAvatarHarvestView.HideBulkHarvestToolModel(/* … */);

    B11:
        // cmp w8, #4
        if (ArmCondition.NE) goto B14;
        Mysekai.HarvestPresenter.DestroyBulkHarvestToolTimeline(/* … */);
        // cmp w8, #4
        if (ArmCondition.NE) goto B15;

    B13:
        return;

    B14:
        Mysekai.HarvestPresenter.ReattachPlayerToolModel(/* … */);
        Mysekai.HarvestPresenter.DestroyBulkHarvestToolTimeline(/* … */);
        // cmp w8, #4
        if (ArmCondition.EQ) goto B13;

    B15:
        return;

    B16:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        Mysekai.MysekaiUtility.EnableGestureLayer(/* … */);
        // cmp w8, #3
        if (ArmCondition.NE) goto B4;

    B20:
        Mysekai.HarvestPresenter.CleanupBulkHarvestCamera(/* … */);
        goto B6;

    B21:
        Mysekai.HarvestPresenter.ReturnBulkHarvestCameraSmoothly(/* … */);
        goto B6;

    B22:
        UnresolvedCall();
    }

    private void OnChangeBulkHarvestTargetSetting(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.LO) goto B8;
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B8;
        Mysekai.HarvestModel.LoadFromLocalSettings(/* … */);
        TailCall(Sekai.Mysekai.HarvestPresenter.RefreshBulkHarvestButtonAvailability);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnChangeGameState(MysekaiEventDataBase obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B33:
        if (x20 == 0) goto B34;
        // cmp w11, w10
        if (ArmCondition.LO) goto B34;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B34:
        return;

    B6:
        // cmp w8, #6
        if (ArmCondition.NE) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B34;
        if (x8 == 0) goto B24;
        Mysekai.SiteEnvironmentUtility.ExecuteReleaseAPI(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x21 == 0) goto B24;
        MasterDataManager.GetMysekaiPhenomena(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B39:
        // cmp w8, #0xa
        if (ArmCondition.NE) goto B34;
        Mysekai.HarvestPresenter.CancelBulkHarvestForSiteMove(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private void OnChangeTargetHarvestObject(HarvestBaseView harvestView)
    {
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        Mysekai.HarvestPlayerPresenter.OnChangeTargetHarvestObject(/* … */);
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (x21 == 0) goto B18;

    B8:
        if (x8 != 0) goto B12;
        goto B17;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B8;

    B18:
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B12:
        if (x0 == 0) goto B17;
        Mysekai.HarvestPlayerPresenter.TargetHarvestObjectUid(/* … */);
        if (x21 == 0) goto B17;
        Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter(/* … */);
        if (x0 == 0) goto B16;
        Mysekai.HarvestPresenter.ChangeTool(/* … */);
        TailCall(Sekai.Mysekai.HarvestPresenter.UpdateHarvestUI);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void OnClickBulkHarvestActionCannotButton()
    {
        if (x8 == 0) goto B4;
        if (w8 == 0) goto B3;
        Mysekai.HarvestPresenter.ShowBulkHarvestCannotBalloonAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnCollisionEnter(ICollisionObject collisionObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B7:
        return;

    B8:
        if (x0 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    private void OnCollisionExit(ICollisionObject collisionObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B9:
        if (x8 == 0) goto B27;
        if (w8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        TailCall(Sekai.Mysekai.ObjectCollisionManager.TriggerOnEnterCollisions);

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B15:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B19;
        goto B27;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;

    B19:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B27;
        Mysekai.ScreenLayerMysekaiHarvest.HideHarvestUI(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B27;
        TailCall(Sekai.Mysekai.PlayerAvatarHarvestView.HideToolModel);

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    private UniTask OnHarvestAction(HarvestToolState harvestToolState = (HarvestToolState)3)
    {
        // Async MoveNext: 1036 bytes, 53 blocks, 21 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 1048 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask OnHarvestActionCannot()
    {
        // Async MoveNext: 2496 bytes, 162 blocks, 60 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x2
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x4
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: Sekai.TweenAwaiter.GetAwaiter x2
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x2
        // Async call: Sekai.UIPartsBalloon.set_Enable x2
        // Async call: Sekai.UIPartsBalloon.set_MessageText x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x2
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 2508 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnOpenToolSelector()
    {
        // Generated implementations: 2, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B46;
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

    B46:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B41;
        Mysekai.HarvestPlayerModel.GetTargetTools(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #2
        if (ArmCondition.GE) goto B12;
        return;

    B11:

    B12:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x1 != 0) goto B45;
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        CP.IEnumerableExtensions.Distinct<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        if (x20 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (w8 == 0) goto B29;

    B26:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B30;
        goto B41;

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B29:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B41;

    B30:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B41;
        if (x0 == 0) goto B41;
        Mysekai.ToolSelectorViewController.Show(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B36;
        if (w8 == 0) goto B37;

    B34:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B38;
        goto B41;

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B37:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B41;

    B38:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B41;
        if (x0 == 0) goto B41;
        Mysekai.SelectedToolView.Hide(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B51;
        if (w8 == 0) goto B52;

    B49:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B53;
        goto B41;

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B49;

    B52:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B41;

    B53:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B41;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHarvest.SetToolSelectorOpen);

    B41:
        UnresolvedCall();
    }

    private void OnReceiveHarvestAnimationEvent(StaminaData currentStamina, HarvestObjectPresenter targetObjectPresenter)
    {
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x21 == 0) goto B8;
        if (x8 == 0) goto B14;
        _ = Mysekai.StaminaData.IsHasBoostStaminaOrEnhanceStamina;
        if (x19 != 0) goto B9;
        goto B14;

    B8:
        _ = Mysekai.StaminaData.IsHasBoostStaminaOrEnhanceStamina;
        if (x19 == 0) goto B14;

    B9:
        Mysekai.HarvestObjectPresenter.OnDamage(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Mysekai.HarvestPlayerPresenter.OnHarvestPlayerActionHit(/* … */);
        Mysekai.HarvestPresenter.UpdateHarvestUI(/* … */);
        if (x21 == 0) goto B13;
        Mysekai.HarvestPresenter.ShakeHarvestCamera(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnReceiveJoyStickDuringBulkHarvest(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;

    B6:
        return;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B13;
        goto B15;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B13:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.ScreenLayerMysekaiHarvest.CancelBulkHarvestLongPress(/* … */);
        TailCall(Sekai.Mysekai.HarvestPresenter.StopBulkHarvestMotionImmediately);

    B15:
        UnresolvedCall();
    }

    private void OnRefreshBulkHarvestAvailability(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.LO) goto B8;
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B10;
        // cmp w9, w8
        if (ArmCondition.NE) goto B8;
        // cmp w8, #4
        if (ArmCondition.NE) goto B9;

    B8:
        return;

    B9:
        TailCall(Sekai.Mysekai.HarvestPresenter.RefreshBulkHarvestButtonAvailability);

    B10:
        UnresolvedCall();
    }

    private void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B26;
        if (x9 == 0) goto B12;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B26;
        if (w9 == 0) goto B32;
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        if (w0 != 0) goto B23;

    B11:
        return;

    B12:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B13:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B33;
        if (w9 != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        TailCall(Sekai.Mysekai.HarvestPresenter.OnChangeTargetHarvestObject);

    B32:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B23:
        Mysekai.HarvestPresenter.OnChangeTargetHarvestObject(/* … */);
        return;

    B33:
        if (w9 != 0) goto B31;
        goto B30;

    B26:
        UnresolvedCall();
    }

    private void OnUpdateHarvestObjectForBulkHarvest(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.LO) goto B8;
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.Mysekai.HarvestPresenter.RefreshBulkHarvestButtonAvailability);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnUpdateHarvestUserForBulkHarvest(MysekaiEventDataBase eventData)
    {
        // cmp w8, #4
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        TailCall(Sekai.Mysekai.HarvestPresenter.RefreshBulkHarvestButtonAvailability);
    }

    private UniTask PlayAnimationHarvestUI(ToolDataModel selectTool, HarvestToolState harvestToolState = (HarvestToolState)3)
    {
        // Async MoveNext: 1728 bytes, 129 blocks, 57 conditional branches.
        // Async call: Sekai.Mysekai.HarvestObjectDataManager..ctor x1
        // Async call: Sekai.Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.TargetHarvestObjectUid x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID.op_Equality x1
        // Async call: Sekai.Mysekai.PlayerAvatarHarvestView.HideToolModel x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiHarvest.ClickHarvestButton x1
        // Async call: Sekai.Mysekai.UserStaminaLocalData.GetStamina x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1740 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayBulkHarvestCompleteEffectAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 2192 bytes, 124 blocks, 46 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.AssetBundleNames.GetSiteMoveEffectAssetName x1
        // Async call: Sekai.AssetBundleUtility.LoadAsset<object> x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_Position x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.Destroy x1
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.ParticleSystem.Play x1
        // Generated implementations: 3, 2464 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayBulkHarvestMotion()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        Mysekai.HarvestPresenter.LoadBulkHarvestToolTimelineView(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        Mysekai.HarvestPresenter.SetupBulkHarvestCamera(/* … */);
        Mysekai.HarvestPresenter.AttachBulkHarvestToolItem(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.BulkHarvestToolTimelineView.ResetForPlay(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.BulkHarvestToolTimelineView.Play);

    B13:
        UnresolvedCall();
    }

    private UniTask PlayBulkHarvestRewardSEAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1076 bytes, 67 blocks, 27 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.ClientConfig.Mysekai.get_BulkHarvestRewardAcbFileName x1
        // Async call: Sekai.ClientConfig.Mysekai.get_BulkHarvestRewardCueFileName x2
        // Async call: Sekai.ClientConfig.Mysekai.get_PlayBulkHarvestRewardSETime x1
        // Async call: Sekai.Mysekai.HarvestPresenter.DelayBulkHarvestEffectTimeAsync x1
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: System.String.IsNullOrEmpty x2
        // Generated implementations: 2, 1088 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayDamageEffect(bool isUseBoostStaminaOrEnhanceStamina)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        Mysekai.HarvestPlayerPresenter.TargetHarvestObjectUid(/* … */);
        if (w8 == 0) goto B7;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B20;

    B7:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x0 != 0) goto B24;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B22;

    B24:
        Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter(/* … */);
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x20 == 0) goto B21;
        if (x8 == 0) goto B22;
        Mysekai.HarvestObjectPresenter.PlayDamageEffectForIndefinite(/* … */);
        TailCall(Sekai.Mysekai.HarvestPresenter.ShakeHarvestCamera);

    B20:
        return;

    B21:
        TailCall(Sekai.Mysekai.HarvestObjectPresenter.PlayDamageEffectForIndefinite);

    B22:
        UnresolvedCall();
    }

    private UniTask PlayHarvestAction()
    {
        // Async MoveNext: 9024 bytes, 722 blocks, 277 conditional branches.
        // Async call: CP.LogUtility.LogError x5
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x9
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSiteHarvestFixtures x1
        // Async call: Sekai.Mysekai.EffectManager.Emit x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x1
        // Async call: Sekai.Mysekai.HarvestObjectDataManager..ctor x3
        // Async call: Sekai.Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter x3
        // Async call: Sekai.Mysekai.HarvestObjectPresenter.OnPlayerActionStart x1
        // Async call: Sekai.Mysekai.HarvestObjectPresenter.get_MysekaiSiteHarvestFixtureType x1
        // Async call: Sekai.Mysekai.HarvestPlayerHeadUpDisplay.LackOfStamina x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.ChangeCameraModeFromFixtureType x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.GetAnimationSpeed x2
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.PlayHarvestEndMotion x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.PlayHarvestMotion x2
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.PrePlayerHarvestMotion x2
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.SelectToolDataModel x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.TargetHarvestObjectUid x3
        // Async call: Sekai.Mysekai.HarvestPresenter.CanAttackRemainStamina x1
        // Async call: Sekai.Mysekai.HarvestPresenter.CanContinueAction x1
        // Async call: Sekai.Mysekai.HarvestPresenter.CanTutorialHarvest x1
        // Async call: Sekai.Mysekai.HarvestPresenter.ChangeStaminaAisac x1
        // Async call: Sekai.Mysekai.HarvestPresenter.ChangeTool x2
        // Async call: Sekai.Mysekai.HarvestPresenter.UpdateHarvestUI x1
        // Async call: Sekai.Mysekai.HarvestPresenter.get_ScreenLayerMysekaiHarvest x2
        // Async call: Sekai.Mysekai.HarvestUtility.IsSustainableTool x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID.op_Equality x1
        // Async call: Sekai.Mysekai.ObjectCollisionManager.TriggerOnEnterCollisions x1
        // Async call: Sekai.Mysekai.PlayerAvatarHarvestView.SetAnimationSpeed x2
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_Position x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x2
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiHarvest.EnableMysekaiHarvestButton x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiHarvest.HideHarvestUI x1
        // Async call: Sekai.Mysekai.StaminaData.get_IsEmptyStamina x1
        // Async call: Sekai.Mysekai.StaminaData.get_IsHasBoostStaminaOrEnhanceStamina x1
        // Async call: Sekai.Mysekai.ToolSelectorViewController.GetCurrentTool x1
        // Async call: Sekai.Mysekai.UserStaminaLocalData.GetStamina x2
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: System.Array.Clear x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x3
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 3, 9092 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayLearnEnvironment(MasterMysekaiPhenomena phenomena)
    {
        // Async MoveNext: 1168 bytes, 63 blocks, 26 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x1
        // Async call: Sekai.Mysekai.HarvestPresenter.TryShowBulkHarvestRuleSlide x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 2, 1180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PostStartPlayerActionToObject(HarvestObjectPresenter targetObjectPresenter)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.Mysekai.HarvestObjectPresenter.PostStartAction);

    B2:
        UnresolvedCall();
    }

    private void ReattachPlayerToolModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x20 == 0) goto B21;
        Mysekai.HarvestPlayerPresenter.TargetHarvestObjectUid(/* … */);
        if (w8 == 0) goto B10;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B21;

    B10:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x0 != 0) goto B15;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B22;

    B15:
        Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter(/* … */);
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x9 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x0 == 0) goto B22;
        TailCall(Sekai.Mysekai.PlayerAvatarHarvestView.ShowToolModel);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public void Refresh()
    {
        Mysekai.HarvestPresenter.RefreshUserData(/* … */);
        Mysekai.HarvestPresenter.RefreshHarvestView(/* … */);
        TailCall(Sekai.Mysekai.HarvestPresenter.RefreshBulkHarvestButtonAvailability);
    }

    private void RefreshBulkHarvestButtonAvailability()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (w8 == 0) goto B6;
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 == 0) goto B7;

    B5:
        goto B8;

    B6:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 != 0) goto B5;

    B7:

    B8:
        if (x0 == 0) goto B39;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        Mysekai.UserStaminaLocalData.GetStamina(/* … */);
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x20 == 0) goto B39;
        Mysekai.HarvestModel.JudgeBulkHarvestUnavailableReason(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B21;

    B18:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B22;
        goto B39;

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B21:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;

    B22:
        ScreenManager.GetLayerComponent<object>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        goto B27;

    B26:

    B27:
        if (x0 == 0) goto B39;
        Mysekai.ScreenLayerMysekaiHarvest.ShowBulkHarvestActionButton(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B32;
        if (w8 == 0) goto B33;

    B30:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B34;
        goto B39;

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B33:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;

    B34:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        // cmp w8, #0
        Mysekai.ScreenLayerMysekaiHarvest.SetBulkHarvestActionButtonExecutable(/* … */);
        if (w21 == 0) goto B38;
        TailCall(Sekai.Mysekai.HarvestPresenter.TryShowBulkHarvestRuleSlide);

    B38:
        return;

    B39:
        UnresolvedCall();
    }

    private void RefreshHarvestView()
    {
        // Generated implementations: 1, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x9 == 0) goto B18;
        if (x9 == 0) goto B22;
        if (w9 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B12:
        Mysekai.HarvestPresenter.OnChangeTargetHarvestObject(/* … */);

    B13:
        return;

    B22:
        if (w9 != 0) goto B21;
        goto B20;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B18:
        UnresolvedCall();
    }

    private void RefreshUserData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiLocalCacheData.LocalFromStorage(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMysekaiTools(/* … */);
        if (x22 == 0) goto B18;
        if (x0 == 0) goto B18;
        Mysekai.HarvestPlayerModel.RefreshUsedTool(/* … */);
        if (x8 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMysekaiTools(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B18;
        Mysekai.HarvestUserDataManager.GetUnSynchronizedStaminaData(/* … */);
        if (x21 == 0) goto B18;
        if (x21 == 0) goto B18;
        if (x22 == 0) goto B18;
        if (x8 == 0) goto B18;
        Mysekai.UserStaminaLocalData.UpdateStamina(/* … */);
        TailCall(Sekai.Mysekai.HarvestPlayerModel.RefreshToolList);

    B18:
        UnresolvedCall();
    }

    private void RemoveBulkHarvestJoyStickCancelEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B4:
        UnresolvedCall();
    }

    private void ReturnBulkHarvestCameraSmoothly()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        Mysekai.HarvestPresenter.DetachBulkHarvestCameraFromTimeline(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = Mysekai.FieldCamera.CurrentStateInstance;
        if (x0 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.LO) goto B8;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x19 == 0) goto B16;
        _ = Mysekai.FieldCamera.CurrentState;
        // cmp w0, #0x15
        if (ArmCondition.NE) goto B14;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B14:
        return;

    B15:
        TailCall(Sekai.Mysekai.BulkHarvestCameraState.StartReturnBlend);

    B16:
        UnresolvedCall();
    }

    private void ReturnCameraToNormalIfBulkHarvestState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x19 == 0) goto B7;
        _ = Mysekai.FieldCamera.CurrentState;
        // cmp w0, #0x15
        if (ArmCondition.NE) goto B6;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void SetupBulkHarvestCamera()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B18;
        _ = Mysekai.BulkHarvestToolTimelineView.HasFieldCameraWork;
        if (w0 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = Mysekai.FieldCameraManager.View;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.SetParent(/* … */);
        _ = Mysekai.FieldCameraManager.View;
        if (x21 == 0) goto B18;
        Mysekai.BulkHarvestToolTimelineView.BindFieldCamera(/* … */);
        if (x0 == 0) goto B18;
        _ = Mysekai.FieldCamera.CurrentState;
        // cmp w8, #0x15
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B18;
        Mysekai.FieldCamera.ForceChangeState(/* … */);

    B15:
        return;

    B16:
        if (x0 == 0) goto B18;
        Mysekai.FieldCamera.ChangeState(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void SetupEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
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

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B8:
        UnresolvedCall();
    }

    private void ShakeHarvestCamera(ToolDataModel selectTool)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x8 == 0) goto B7;
        Mysekai.HarvestUtility.IsSustainableTool(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        // cmp w19, #0
        TailCall(Sekai.Mysekai.FieldCamera.ShakeCamera);

    B7:
        UnresolvedCall();
    }

    private UniTask ShowBulkHarvestCannotBalloonAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        // cmp w8, #5
        if (ArmCondition.HI) goto B10;
        if ((w9 & (1UL << 0)) == 0) goto B10;
        if (x19 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B8:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B15;
        goto B19;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        return Result();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B14:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;

    B15:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B19;
        Mysekai.ScreenLayerMysekaiHarvest.ShowBulkHarvestCannotBalloonAsync(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    private UniTask ShowBulkHarvestConsumedStaminaAsync(StaminaData beforeStamina)
    {
        // Async MoveNext: 1360 bytes, 86 blocks, 33 conditional branches.
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.HarvestPlayerHeadUpDisplay.DecreaseStaminaAnimationOverGages x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.get_UserMysekaiStamina x1
        // Async call: Sekai.Mysekai.HarvestPresenter.get__harvestPlayerPresenter x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1372 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ShowBulkHarvestPassExpiredDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowSimpleMessageDialog);
    }

    private UniTask ShowBulkHarvestResultPopAsync(UserMysekaiSiteBulkHarvestResponse response, bool isStaminaShortage, bool isToolShortage, CancellationToken cancellationToken)
    {
        // Async MoveNext: 3744 bytes, 221 blocks, 82 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x5
        // Async call: Sekai.ChainDialogPlayer.Chain1ButtonDialog<object> x1
        // Async call: Sekai.ChainDialogPlayer.Play x1
        // Async call: Sekai.ClientConfig.Mysekai.get_ShowBulkHarvestRewardDialogTime x1
        // Async call: Sekai.Mysekai.HarvestPresenter.DelayBulkHarvestEffectTimeAsync x1
        // Async call: Sekai.Mysekai.HarvestPresenter.<>c__DisplayClass66_0..ctor x1
        // Async call: Sekai.Mysekai.MysekaiBulkHarvestRewardDialog.Setup x1
        // Async call: Sekai.Mysekai.MysekaiItemModel..ctor x1
        // Async call: Sekai.ScreenManager.CreateChainDialogPlayer x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UIUtility.ShowMysekaiGetResourceSubWindowDialog x4
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x5
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.op_Equality x3
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 4, 3776 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ShowBulkHarvestUnavailableNotice()
    {
        if (x8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowSimpleMessageDialog);

    B7:
        Mysekai.HarvestPresenter.ShowBulkHarvestCannotBalloonAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B8:
        UnresolvedCall();
    }

    private List<ToolDataModel> SnapshotBulkHarvestToolStates()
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
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B52;
        if (x20 == 0) goto B52;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);

    B19:
        if (x20 == 0) goto B47;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x20 == 0) goto B48;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if (x0 == 0) goto B50;
        UnresolvedCall();
        CallConstructor<Mysekai.ToolDataModel>(/* … */);
        if (x19 == 0) goto B49;
        UnresolvedCall();
        goto B19;

    B37:
        if (x21 == 0) goto B45;

    B38:
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);

    B45:
        if (x20 != 0) goto B53;
        return Result();

    B47:
        UnresolvedCall();
        goto B51;

    B48:
        UnresolvedCall();
        goto B51;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B38;
        goto B45;

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask StartBulkHarvestAsync()
    {
        // Async MoveNext: 8688 bytes, 575 blocks, 285 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.AttachExternalCancellation x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x3
        // Async call: Sekai.Api.PostUserMysekaiBulkHarvestApi..ctor x1
        // Async call: Sekai.Mysekai.BulkHarvestExecuteResult.get_IsPassInvalid x1
        // Async call: Sekai.Mysekai.BulkHarvestExecuteResult.get_IsSuccess x1
        // Async call: Sekai.Mysekai.BulkHarvestService..ctor x1
        // Async call: Sekai.Mysekai.BulkHarvestService.Execute x1
        // Async call: Sekai.Mysekai.HarvestModel.CalculateOrderedTargets x1
        // Async call: Sekai.Mysekai.HarvestModel.CreateBulkHarvestRequest x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.get_UserMysekaiStamina x1
        // Async call: Sekai.Mysekai.HarvestPresenter.ApplyBulkHarvestResultAsync x1
        // Async call: Sekai.Mysekai.HarvestPresenter.CancelBulkHarvestMotionForUnavailable x2
        // Async call: Sekai.Mysekai.HarvestPresenter.DisableBulkHarvestTapScreen x1
        // Async call: Sekai.Mysekai.HarvestPresenter.FadeInBulkHarvestAsync x1
        // Async call: Sekai.Mysekai.HarvestPresenter.FadeOutBulkHarvestAsync x2
        // Async call: Sekai.Mysekai.HarvestPresenter.LoadBulkHarvestRewardSEBundleIfNeeded x1
        // Async call: Sekai.Mysekai.HarvestPresenter.NoticeBulkHarvestTools x1
        // Async call: Sekai.Mysekai.HarvestPresenter.PlayBulkHarvestCompleteEffectAsync x1
        // Async call: Sekai.Mysekai.HarvestPresenter.PlayBulkHarvestRewardSEAsync x1
        // Async call: Sekai.Mysekai.HarvestPresenter.ReattachPlayerToolModel x1
        // Async call: Sekai.Mysekai.HarvestPresenter.RefreshBulkHarvestButtonAvailability x3
        // Async call: Sekai.Mysekai.HarvestPresenter.RemoveBulkHarvestJoyStickCancelEvent x1
        // Async call: Sekai.Mysekai.HarvestPresenter.ShowBulkHarvestConsumedStaminaAsync x1
        // Async call: Sekai.Mysekai.HarvestPresenter.ShowBulkHarvestPassExpiredDialog x1
        // Async call: Sekai.Mysekai.HarvestPresenter.ShowBulkHarvestResultPopAsync x1
        // Async call: Sekai.Mysekai.HarvestPresenter.ShowBulkHarvestUnavailableNotice x1
        // Async call: Sekai.Mysekai.HarvestPresenter.SnapshotBulkHarvestToolStates x1
        // Async call: Sekai.Mysekai.HarvestPresenter.StopBulkHarvestMotion x2
        // Async call: Sekai.Mysekai.HarvestPresenter.TryJumpBulkHarvestMotion x1
        // Async call: Sekai.Mysekai.HarvestPresenter.get__harvestPlayerPresenter x2
        // Async call: Sekai.Mysekai.HarvestUserDataManager..ctor x1
        // Async call: Sekai.Mysekai.MysekaiUtility.EnableJoyStick x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ForceResetJoyStick x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ShowSimpleMessageDialog x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_Position x1
        // Async call: System.Action..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 3, 8892 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void StopBulkHarvestMotion()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.BulkHarvestToolTimelineView.Stop);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void StopBulkHarvestMotionImmediately()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B9;
        Mysekai.BulkHarvestToolTimelineView.Stop(/* … */);

    B8:
        Mysekai.HarvestPresenter.CleanupBulkHarvestCamera(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private bool TryJumpBulkHarvestMotion(string jumpName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x0 == 0) goto B11;
        _ = Mysekai.BulkHarvestToolTimelineView.IsPlaying;
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B11;
        Mysekai.BulkHarvestToolTimelineView.JumpTo(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private bool TryPromoteBulkHarvestButtonVisibleByColorfulPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B4:
        return Result();

    B5:
        if (w8 == 0) goto B8;
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 == 0) goto B4;
        goto B9;

    B8:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 == 0) goto B4;

    B9:
        return Result();
    }

    public void TryShowBulkHarvestRuleSlide()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B6:
        if (w8 == 0) goto B9;
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 == 0) goto B10;

    B8:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

    B9:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 != 0) goto B8;

    B10:
        return;
    }

    private UniTask UpdateBulkHarvestChargeGaugeAsync()
    {
        // Async MoveNext: 1464 bytes, 104 blocks, 42 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.HarvestPlayerHeadUpDisplay.HideBulkHarvestChargeGauge x1
        // Async call: Sekai.Mysekai.HarvestPlayerHeadUpDisplay.ShowBulkHarvestChargeGauge x1
        // Async call: Sekai.Mysekai.HarvestPlayerHeadUpDisplay.UpdateBulkHarvestChargeGauge x1
        // Async call: Sekai.Mysekai.HarvestPresenter.get_ScreenLayerMysekaiHarvest x2
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiHarvest.get_BulkHarvestLongPressProgress x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiHarvest.get_IsBulkHarvestLongPressing x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1476 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateHarvestObjectData(MysekaiEventDataBase mysekaiEventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x0 != 0) goto B14;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B12;

    B14:
        Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.HarvestObjectPresenter.SynchronizedTargetBeforeDropItems);

    B12:
        UnresolvedCall();
    }

    private void UpdateHarvestUI(HarvestObjectModel targetObjectModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B65;
        if (x8 == 0) goto B65;
        if (x0 == 0) goto B65;
        if (x8 == 0) goto B65;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B65;
        Mysekai.HarvestPlayerModel.GetTargetTools(/* … */);
        if (x0 == 0) goto B11;
        if (x8 != 0) goto B12;
        goto B65;

    B11:
        if (x8 == 0) goto B65;

    B12:
        if (x8 == 0) goto B65;
        if (x8 == 0) goto B65;
        if (x8 == 0) goto B65;
        if (x19 == 0) goto B65;
        // cmp w10, #2
        if (ArmCondition.NE) goto B21;
        if ((w9 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B26;

    B19:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B27;
        goto B65;

    B21:
        if ((w9 & (1UL << 0)) == 0) goto B29;
        if (w8 == 0) goto B30;

    B23:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B31;
        goto B65;

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B26:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B65;

    B27:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B65;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHarvest.HideHarvestUI);

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B30:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B65;

    B31:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B65;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x23 == 0) goto B65;
        Mysekai.ScreenLayerMysekaiHarvest.ShowHarvestUI(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B65;
        if (x8 == 0) goto B65;
        if (x8 == 0) goto B65;
        if (x0 == 0) goto B65;
        Mysekai.UserStaminaLocalData.GetStamina(/* … */);
        _ = Mysekai.StaminaData.IsEmptyStamina;
        if (w0 == 0) goto B40;
        if (x0 == 0) goto B65;
        CallIndirect(x9);

    B40:
        Mysekai.HarvestUtility.HasToolRequiredForHarvest(/* … */);
        Mysekai.HarvestPresenter.HasStaminaAvailableForHarvest(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B44;
        if (w8 == 0) goto B45;

    B42:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B46;
        goto B65;

    B44:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B45:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B65;

    B46:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B65;
        if (x0 == 0) goto B65;
        Mysekai.HarvestActionButton.SetActionButtonEnable(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B52;
        if (w8 == 0) goto B53;

    B50:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B54;
        goto B65;

    B52:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B50;

    B53:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B65;

    B54:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B65;
        if (x0 == 0) goto B65;
        Mysekai.HarvestActionButton.SetCover(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B60;
        if (w8 == 0) goto B61;

    B58:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B62;
        goto B65;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B58;

    B61:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B65;

    B62:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B65;
        if (x0 == 0) goto B65;
        UI.CustomButton.SetActive(/* … */);
        return;

    B65:
        UnresolvedCall();
    }

    private void UpdateHarvestUserData(MysekaiEventDataBase mysekaiEventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMysekaiTools(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B12;
        Mysekai.HarvestUserDataManager.GetUnSynchronizedStaminaData(/* … */);
        if (x21 == 0) goto B12;
        if (x21 == 0) goto B12;
        if (x22 == 0) goto B12;
        if (x8 == 0) goto B12;
        Mysekai.UserStaminaLocalData.UpdateStamina(/* … */);
        TailCall(Sekai.Mysekai.HarvestPlayerModel.RefreshToolList);

    B12:
        UnresolvedCall();
    }

    private UniTask UpdateStaminaViewAnimation(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1068 bytes, 68 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.HarvestPlayerHeadUpDisplay.StaminaViewAnimation x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.get_BeforeUserMysekaiStamina x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.get_UserMysekaiStamina x1
        // Async call: Sekai.Mysekai.HarvestPresenter.get__harvestPlayerPresenter x2
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool get_IsBulkHarvestButtonVisible()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        return Result();

    B4:
        return Result();
    }

    private ScreenLayerMysekaiHUD get_ScreenLayerMysekaiHUD()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.GetLayerComponent<object>);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private ScreenLayerMysekaiHarvest get_ScreenLayerMysekaiHarvest()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.GetLayerComponent<object>);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private HarvestPlayerPresenter get__harvestPlayerPresenter()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
