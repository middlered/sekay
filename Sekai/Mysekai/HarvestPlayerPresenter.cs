// Sekai.Mysekai.HarvestPlayerPresenter
namespace Sekai.Mysekai;

class HarvestPlayerPresenter
{
    public HarvestPlayerPresenter(PlayerAvatarView playerAvatarView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestPlayerModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.PlayerAvatarHarvestView>(/* … */);
        TailCall(Unresolved);
    }

    public void AddActiveStamina(StaminaData staminaData)
    {
        if (x19 == 0) goto B2;
        Mysekai.StaminaData.op_Addition(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private UniTask AutoMoveForTargetPosition(PlayerAvatarPresenter player, Vector3 position, float destinationThreshold, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1636 bytes, 117 blocks, 43 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeStateAutoMove x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_CurrentState x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x4
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 3, 1692 bytes total.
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

    public void ChangeCameraMode(CameraStateType stateType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B5:
        UnresolvedCall();
    }

    public void ChangeCameraModeFromFixtureType(MysekaiSiteHarvestFixtureType harvestFixtureType)
    {
        // cmp w1, #9
        if (ArmCondition.HI) goto B13;
        // cmp w1, #6
        if (ArmCondition.EQ) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public StaminaData GetActiveStamina()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public float GetAnimationSpeed()
    {
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        Mysekai.UserStaminaLocalData.GetStamina(/* … */);
        // cmp w8, #0
        if (ArmCondition.GT) goto B6;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        Mysekai.UserStaminaLocalData.GetStamina(/* … */);
        // cmp w1, #1
        if (ArmCondition.LT) goto B7;

    B6:
        TailCall(Sekai.ClientConfig.Mysekai.get_BoostStaminaAnimationSpeed);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public GameObject GetBulkHarvestToolModelObject()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int GetTargetToolDamage(ToolDataModel toolDataModel)
    {
        if (x8 == 0) goto B5;
        if (x1 == 0) goto B4;
        if (x8 == 0) goto B5;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public List<ToolDataModel> GetTargetTools()
    {
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B6;
        TailCall(Sekai.Mysekai.HarvestPlayerModel.GetTargetTools);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public Dictionary<MysekaiToolType, int> GetUsedTool()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.HarvestPlayerModel.GetUsedTools);

    B5:
        UnresolvedCall();
    }

    public void HideBulkHarvestToolModel()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerAvatarHarvestView.HideBulkHarvestToolModel);

    B2:
        UnresolvedCall();
    }

    public void HidePlayerToolModel()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarHarvestView.HideToolModel);

    B5:
        UnresolvedCall();
    }

    public void OnChangeTargetHarvestObject(HarvestBaseView harvestView)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (x0 == 0) goto B15;

    B12:
        if (x20 != 0) goto B29;
        goto B26;

    B28:
        UnresolvedCall();
        if (x0 != 0) goto B12;

    B15:
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B26;

    B29:
        if (x0 == 0) goto B26;
        Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter(/* … */);
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        Mysekai.HarvestPlayerModel.SetAppropriateToolData(/* … */);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B26;
        if (x0 == 0) goto B26;
        TailCall(Sekai.Mysekai.PlayerAvatarHarvestView.ShowToolModel);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    public void OnCollisionEnter(ICollisionObject collisionObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        Mysekai.PlayerAvatarHarvestView.OnCollisionEnter(/* … */);
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        if (x8 == 0) goto B6;
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

    public void OnCollisionExit(ICollisionObject collisionObject)
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        Mysekai.PlayerAvatarHarvestView.OnCollisionExit(/* … */);
        if (x8 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnHarvestPlayerActionHit(ToolDataModel selectTool, int decreaseHp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B6:
        UnresolvedCall();

    B33:
        if (x0 != 0) goto B34;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B32;

    B34:
        Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        return;

    B11:
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        Mysekai.UserStaminaLocalData.GetStamina(/* … */);
        if (x25 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<Mysekai.UserStaminaLocalData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        Mysekai.UserStaminaLocalData.UpdateStamina(/* … */);
        if (x25 == 0) goto B32;
        Mysekai.HarvestPlayerModel.DecreaseHarvestObjectHp(/* … */);
        if (x0 == 0) goto B32;
        Mysekai.UserStaminaLocalData.DecreaseStamina(/* … */);
        if (x0 == 0) goto B32;
        Mysekai.HarvestPlayerModel.DecreaseToolDurability(/* … */);
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        Mysekai.UserStaminaLocalData.GetStamina(/* … */);
        Mysekai.StaminaData.op_Subtraction(/* … */);
        if (x21 == 0) goto B36;

    B36:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B32;
        if (x8 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<Mysekai.CreateHarvestLogEventData>(/* … */);
        if (x24 == 0) goto B32;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x0 == 0) goto B32;
        TailCall(Sekai.Mysekai.HarvestPlayerModel.DecreaseCountAndResetDurability);

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B33;

    B32:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public UniTask PlayHarvestEndMotion(HarvestObjectPresenter targetPresenter, ToolDataModel selectTool, HarvestToolState harvestToolState = (HarvestToolState)3, CancellationTokenSource cts)
    {
        // Async MoveNext: 1352 bytes, 81 blocks, 29 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.Mysekai.PlayerAvatarHarvestView.PlayAnimation x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 3, 1468 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayHarvestMotion(ToolDataModel selectTool, HarvestToolState harvestToolState = (HarvestToolState)3, CancellationTokenSource cts)
    {
        // Async MoveNext: 2068 bytes, 133 blocks, 53 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Cysharp.Threading.Tasks.UniTask<__Il2CppFullySharedGenericType>.op_Implicit x1
        // Async call: Sekai.Mysekai.HarvestObjectDataManager..ctor x1
        // Async call: Sekai.Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter x1
        // Async call: Sekai.Mysekai.PlayerAvatarHarvestView.PlayAnimation x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 4, 2284 bytes total.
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

    public UniTask PrePlayerHarvestMotion(HarvestObjectPresenter harvestObjectPresenter, MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1996 bytes, 119 blocks, 47 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.HarvestObjectDataManager..ctor x1
        // Async call: Sekai.Mysekai.HarvestObjectDataManager.GetHarvestObjectPresenter x1
        // Async call: Sekai.Mysekai.HarvestObjectPresenter.get_Position x3
        // Async call: Sekai.Mysekai.PlayerAvatarHarvestView.RotateTargetObject x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_Position x1
        // Async call: System.ArgumentOutOfRangeException..ctor x1
        // Generated implementations: 2, 2008 bytes total.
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

    public void RefreshUsedTool(Dictionary<MysekaiToolType, int> usedTools, UserMysekaiTool[] userMysekaiTools, MasterMysekaiTool[] masterMysekaiTools)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.HarvestPlayerModel.RefreshUsedTool);

    B5:
        UnresolvedCall();
    }

    public void RefreshUserDataFromServer(UserMysekaiStamina userMysekaiStamina, UserMysekaiTool[] toolList, MasterMysekaiTool[] masterMysekaiTools, StaminaData unSynchronizedStamina)
    {
        if (x21 == 0) goto B4;
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        Mysekai.UserStaminaLocalData.UpdateStamina(/* … */);
        TailCall(Sekai.Mysekai.HarvestPlayerModel.RefreshToolList);

    B4:
        UnresolvedCall();
    }

    public void ResetActiveStamina()
    {
        if (x19 == 0) goto B2;
        _ = Mysekai.StaminaData.Zero;
        return;

    B2:
        UnresolvedCall();
    }

    public ToolDataModel SelectToolDataModel()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public void SetAnimationSpeed(float animationSpeed)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarHarvestView.SetAnimationSpeed);

    B5:
        UnresolvedCall();
    }

    public void SetSelectToolDataModel(ToolDataModel selectToolDataModel)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.HarvestPlayerModel.SetSelectTool);

    B5:
        UnresolvedCall();
    }

    public void ShowBulkHarvestToolModel()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerAvatarHarvestView.ShowBulkHarvestToolModel);

    B2:
        UnresolvedCall();
    }

    public void ShowPlayerToolModel(ToolDataModel currentTool, MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarHarvestView.ShowToolModel);

    B5:
        UnresolvedCall();
    }

    public MysekaiUniqueID TargetHarvestObjectUid()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B4;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
        goto B15;

    B6:
        UnresolvedCall();
        goto B15;
        goto B8;

    B8:
        // cmp w1, #1
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B14;
        UnresolvedCall();
        if (x19 == 0) goto B16;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        UnresolvedCall();

    B15:

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void TryChangeOtherTool(ToolDataModel toolDataModel, Action<ToolDataModel> onChangeTool)
    {
        // Generated implementations: 3, 164 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B26;
        Mysekai.HarvestPlayerModel.GetTargetTools(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        if (x22 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LE) goto B21;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x1 != 0) goto B29;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        CP.IEnumerableExtensions.Distinct<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmp w8, w9
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x1 != 0) goto B22;
        goto B25;

    B19:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        goto B26;

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B25;

    B22:
        if (x8 == 0) goto B26;
        if (x19 == 0) goto B25;
        CallIndirect(x8);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    public void UpdateStamina(UserMysekaiStamina userMysekaiStamina)
    {
        if (x8 == 0) goto B4;
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.UserStaminaLocalData.UpdateStamina);

    B4:
        UnresolvedCall();
    }

    public StaminaData get_BeforeUserMysekaiStamina()
    {
        if (x8 == 0) goto B4;
        if (x0 != 0) goto B3;
        if (x0 == 0) goto B4;

    B3:
        Mysekai.UserStaminaLocalData.GetStamina(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public HarvestPlayerModel get_HarvestPlayerModel()
    {
        return Result();
    }

    public bool get_IsAutoChangedTool()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Action<ICollisionObject> get_OnCollisionEnterHarvestPresenter()
    {
        return Result();
    }

    public Action<ICollisionObject> get_OnCollisionExitHarvestPresenter()
    {
        return Result();
    }

    public Action get_OnUpdateHarvestPresenter()
    {
        return Result();
    }

    public StaminaData get_UserMysekaiStamina()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        Mysekai.UserStaminaLocalData.GetStamina(/* … */);
        return Result();

    B3:
        UnresolvedCall();
    }

    public void set_IsAutoChangedTool(bool value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void set_OnCollisionEnterHarvestPresenter(Action<ICollisionObject> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnCollisionExitHarvestPresenter(Action<ICollisionObject> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateHarvestPresenter(Action value)
    {
        TailCall(Unresolved);
    }

}
