// Sekai.Mysekai.HarvestPresenter
namespace Sekai.Mysekai;

class HarvestPresenter
{
    public HarvestPresenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        UnresolvedCall();
        _ = ClientConfig.Mysekai.StaminaUIAnimationAwaitTime;
        return Result();

    B4:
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
        goto B13;

    B11:
        _ = Mysekai.StaminaData.SumStamina;
        if (x20 == 0) goto B15;

    B13:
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
        if ((w8 & (1UL << 0)) != 0) goto B64;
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

    B64:
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestPresenter.<>c__DisplayClass42_0>(/* … */);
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
        // Generated implementations: 1, 40 bytes total.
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

    private void CreateHarvestLogData(MysekaiEventDataBase obj)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B41;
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

    B41:
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestPresenter.<>c__DisplayClass52_0>(/* … */);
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
        // Async MoveNext: 2516 bytes, 175 blocks, 68 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.HarvestPlayerHeadUpDisplay.DecreaseStaminaAnimation x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.GetActiveStamina x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.ResetActiveStamina x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.get_UserMysekaiStamina x1
        // Async call: Sekai.Mysekai.HarvestPresenter.get__harvestPlayerPresenter x3
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 2528 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
        goto B15;

    B5:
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
        Mysekai.HeadUpDisplayBase.Setup(/* … */);
        CallConstructor<Mysekai.StaminaData>(/* … */);
        Mysekai.HarvestUtility.GetStaminaGageRate(/* … */);
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        // cmp w0, #0
        // cmp w8, #0
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        if (x0 == 0) goto B81;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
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

    private void OnChangeGameState(MysekaiEventDataBase obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        // cmp w8, #6
        if (ArmCondition.NE) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B24;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B24;
        if (x9 == 0) goto B28;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B28:
        UnresolvedCall();
        goto B29;

    B17:

    B29:
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        Mysekai.SiteEnvironmentUtility.ExecuteReleaseAPI(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x19 == 0) goto B24;
        MasterDataManager.GetMysekaiPhenomena(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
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
        // Async MoveNext: 832 bytes, 45 blocks, 16 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Mysekai.HarvestPresenter.PlayHarvestAction x1
        // Async call: Sekai.Mysekai.HarvestPresenter.get_ScreenLayerMysekaiHarvest x1
        // Generated implementations: 2, 844 bytes total.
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
        // Async MoveNext: 2216 bytes, 142 blocks, 48 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x2
        // Async call: Sekai.Mysekai.HarvestPresenter.get_ScreenLayerMysekaiHarvest x4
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
        // Generated implementations: 2, 2228 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B42;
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

    B42:
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestPresenter.<>c__DisplayClass24_0>(/* … */);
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
        TailCall(Sekai.Mysekai.SelectedToolView.Hide);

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

    private UniTask PlayAnimationHarvestUI(ToolDataModel selectTool, HarvestToolState harvestToolState = (HarvestToolState)3)
    {
        // Async MoveNext: 1396 bytes, 103 blocks, 39 conditional branches.
        // Async call: Sekai.Mysekai.HarvestObjectDataManager.GetHarvestObjectModel x1
        // Async call: Sekai.Mysekai.HarvestObjectDataManager.get_Instance x1
        // Async call: Sekai.Mysekai.HarvestPlayerModel.get_ExistsTargetHarvestBase x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.HidePlayerToolModel x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.TargetHarvestObjectUid x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.get_UserMysekaiStamina x1
        // Async call: Sekai.Mysekai.HarvestPresenter.get_ScreenLayerMysekaiHarvest x1
        // Async call: Sekai.Mysekai.HarvestPresenter.get__harvestPlayerPresenter x4
        // Async call: Sekai.Mysekai.MysekaiUniqueID.op_Equality x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiHarvest.ClickHarvestButton x1
        // Generated implementations: 2, 1408 bytes total.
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
        // Async MoveNext: 7380 bytes, 549 blocks, 195 conditional branches.
        // Async call: CP.LogUtility.LogError x5
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x12
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSiteHarvestFixtures x1
        // Async call: Sekai.Mysekai.EffectManager.Emit x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x2
        // Async call: Sekai.Mysekai.HarvestObjectDataManager.GetHarvestObjectModel x2
        // Async call: Sekai.Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter x1
        // Async call: Sekai.Mysekai.HarvestObjectDataManager.get_Instance x3
        // Async call: Sekai.Mysekai.HarvestObjectPresenter.OnPlayerActionStart x1
        // Async call: Sekai.Mysekai.HarvestObjectPresenter.get_MysekaiSiteHarvestFixtureType x1
        // Async call: Sekai.Mysekai.HarvestPlayerHeadUpDisplay.LackOfStamina x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.ChangeCameraMode x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.ChangeCameraModeFromFixtureType x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.GetAnimationSpeed x2
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.HidePlayerToolModel x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.PlayHarvestEndMotion x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.PlayHarvestMotion x2
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.PrePlayerHarvestMotion x2
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.SelectToolDataModel x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.SetAnimationSpeed x3
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.TargetHarvestObjectUid x3
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.get_UserMysekaiStamina x1
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter.set_IsAutoChangedTool x1
        // Async call: Sekai.Mysekai.HarvestPresenter.CanAttackRemainStamina x1
        // Async call: Sekai.Mysekai.HarvestPresenter.CanContinueAction x1
        // Async call: Sekai.Mysekai.HarvestPresenter.CanTutorialHarvest x1
        // Async call: Sekai.Mysekai.HarvestPresenter.ChangeStaminaAisac x1
        // Async call: Sekai.Mysekai.HarvestPresenter.ChangeTool x2
        // Async call: Sekai.Mysekai.HarvestPresenter.CheckNeedHideTool x1
        // Async call: Sekai.Mysekai.HarvestPresenter.PlayAnimationHarvestUI x2
        // Async call: Sekai.Mysekai.HarvestPresenter.UpdateHarvestUI x1
        // Async call: Sekai.Mysekai.HarvestPresenter.get_ScreenLayerMysekaiHarvest x5
        // Async call: Sekai.Mysekai.HarvestPresenter.get__harvestPlayerPresenter x20
        // Async call: Sekai.Mysekai.HarvestUtility.IsSustainableTool x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID.op_Equality x1
        // Async call: Sekai.Mysekai.ObjectCollisionManager.TriggerOnEnterCollisions x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x2
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_Position x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x3
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiHarvest.EnableMysekaiHarvestButton x2
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiHarvest.HideHarvestUI x1
        // Async call: Sekai.Mysekai.ToolSelectorViewController.GetCurrentTool x1
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: System.Array.Clear x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x3
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 3, 7448 bytes total.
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
        // Async MoveNext: 1148 bytes, 60 blocks, 25 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 2, 1160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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

    public void Refresh()
    {
        Mysekai.HarvestPresenter.RefreshUserData(/* … */);
        TailCall(Sekai.Mysekai.HarvestPresenter.RefreshHarvestView);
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
