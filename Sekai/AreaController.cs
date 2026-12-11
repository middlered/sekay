// Sekai.AreaController
namespace Sekai;

class AreaController
{
    public AreaController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AreaInCameraFocus(AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        ScrollCameraBase.SetSizeWithAdjust(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B13;
        AreaFocusSelector.GetForcusCandidate(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Random.Range(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.SetUIBlurCaptureMode(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        AreaCamera.FocusTarget(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void AreaInCameraFocusShop(int shopId, Action onFinishFocus)
    {
        // Generated implementations: 2, 384 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B13;
        AreaCamera.ForceStopFocus(/* … */);
        if (x0 == 0) goto B13;
        ScrollCameraBase.SetSizeWithAdjust(/* … */);
        if (x0 == 0) goto B13;
        AreaFocusSelector.GetForcusShop(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (x21 == 0) goto B13;
        _ = UnityEngine.Transform.position;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B13;
        TailCall(Sekai.AreaCamera.FocusTarget);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B12:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B13:
        UnresolvedCall();
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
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

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;
        goto B16;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B14:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<GetUserAreaAPI>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<AreaMobEmitter>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<AreaMobResourceContainer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<AreaFocusSelector>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Core.Rendering.RenderConfig.ApplyURP(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public void BootInitialize(int bootAreaId, MonoBehaviour coroutineExecutor)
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
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B28;
        // cmp w26, #3
        if (ArmCondition.NE) goto B28;
        goto B29;

    B28:

    B29:
        if (x23 == 0) goto B20;
        ActionSetController.Init(/* … */);
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        AreaMobResourceContainer.Initialize(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        AreaController.InitClock(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public IEnumerator BootPostProcess()
    {
        // Generated implementations: 6, 556 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void BootSetupUserAreaList(UserAreaList areaList)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B7;

    B6:
        TailCall(Sekai.AreaController.CreateAreaResponseData);

    B7:
        UnresolvedCall();
    }

    public void ChangeArea(AreaTransitioner.TransitionType transitionType, int areaId, Vector3 wipePosition, bool changeBGM, AreaTimeType areaTimeType, Action callback, bool forceReloadResource = false, bool isActionSetFocus = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w25 != 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
        goto B17;

    B6:
        AreaController.DestroyResourceCache<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;

    B8:
        ScreenManager.DisableTapScreen(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<AreaController.<StartAreaChangeTransition>d__203>(/* … */);
        if (x25 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B17;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B17;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private IEnumerator ChangeAreaProcess(int areaId, Vector3 cameraPosition, bool changeBGM, AreaTimeType areaTimeType, bool isFirst = false, bool enableFadeIn = true)
    {
        // Generated implementations: 7, 2068 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public int ChooseActionSetAreaRandom(bool existCurrentAreaStay)
    {
        if (x0 == 0) goto B5;
        AreaFocusSelector.ExitsActionSet(/* … */);
        // cmp w0, #0
        // ccmp w20, #0, #4, ne
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B5;
        TailCall(Sekai.AreaFocusSelector.ChooseActionSetAreaRandom);

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public void CreateAreaResponseData(UserAreaList areaList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B9;
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        if (x2 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;

    B9:
        if (x0 == 0) goto B11;
        AreaItemController.CreatePutAreaItemDictionary(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public static void DestroyResourceCache<T>(Dictionary<int, T> map, int id)
    {
        if (x8 == 0) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B3;

    B2:
        UnresolvedCall();

    B3:
        if (x20 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();

    B8:
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        return;

    B10:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B2;
        goto B3;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public static APIErrorHandleActionAssign ErrorHandledAreaTalkAPI(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w8, #0x199
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B8:
        return Result();

    B7:
        UnresolvedCall();
    }

    public UniTask ExecuteHomeRefreshAPI(Action<APICore<UserHomeRefreshRequest, UserHomeRefreshResponse>> onFinish)
    {
        // Async MoveNext: 912 bytes, 42 blocks, 15 conditional branches.
        // Async call: Sekai.AreaController.OnFinishHomeRefreshAPI x1
        // Async call: Sekai.HomeUtility.GetHomeAPIRefreshableTypes x1
        // Async call: Sekai.HomeUtility.GetUserHomeRefreshRequestAsync x1
        // Generated implementations: 2, 924 bytes total.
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

    private bool ExistsAreaItemPutObject(MasterAreaItem master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x0 == 0) goto B11;
        AreaDataController.GetAreaItemSpawnObject(/* … */);
        if (w9 == 0) goto B10;
        TailCall(UnityEngine.Object.op_Inequality);

    B10:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);

    B11:
        UnresolvedCall();
    }

    private void FadeInCharacters(float duration = 0.125, float delay = 0.125)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        AreaObjectCharacter.ViewFadeInAll(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B17;
        AreaTalkBalloonController.ShowResume(/* … */);
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void FadeOutCharacters(float duration = 0.125, float delay = 0.125)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        AreaObjectCharacter.ViewFadeOutAll(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B18;
        AreaTalkBalloonController.HidePause(/* … */);
        if (x0 == 0) goto B18;
        TreeTalkBalloonController.HidePause(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private AreaTransitioner.TransitionType GetAreaChangeTransition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterArea(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterArea(/* … */);
        // cmp x20, #0
        // ccmp x0, #0, #4, ne
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B21;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B8:
        if (w8 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B15:
        _ = MasterArea.ViewType;
        if (w0 == 0) goto B19;
        // cmp w0, #1
        if (ArmCondition.NE) goto B20;
        _ = MasterArea.ViewType;
        // cmp w0, #2
        if (ArmCondition.HS) goto B20;
        return Result();

    B19:
        _ = MasterArea.ViewType;

    B20:
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o Sekai_AreaController__GetResourceCache___Il2CppFullySharedGenericType_ (System_Collections_Generic_Dictionary_int__T__o* map, int32_t id, const MethodInfo_475D4D0* method) // Native signature
    {
        if (x8 == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B3;

    B2:
        UnresolvedCall();

    B3:
        if (x20 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B11;

    B6:
        System.Activator.CreateInstance<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 31)) != 0) goto B10;

    B10:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B11:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        return Result();

    B13:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B2;
        goto B3;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o Sekai_AreaController__GetResourceCache___Il2CppFullySharedGenericType_ (System_Collections_Generic_Dictionary_string__T__o* map, System_String_o* id, const MethodInfo_475D6D0* method) // Native signature
    {
        if (x8 == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B3;

    B2:
        UnresolvedCall();

    B3:
        if (x22 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B11;

    B6:
        System.Activator.CreateInstance<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 31)) != 0) goto B10;

    B10:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B11:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        return Result();

    B13:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B2;
        goto B3;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public static GameObject GetTreeEffectLoadedAsset(WorldTreeType treeType, string fileName, TreeState state)
    {
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B24:
        if (x0 != 0) goto B6;
        goto B21;

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B26:
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        CallIndirect(x8);
        return Result();

    B9:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    public UserArea GetUserArea(int areaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void HideAreaCover()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B9:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B8:
        return;
    }

    public void HideCover(float delay, float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B15;
        _ = ColorFader.CurrentColor;
        // fcmp s3, #0.0
        if (ArmCondition.LE) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        TailCall(Sekai.ColorFader.Play);

    B11:
        return;

    B12:
        if (x20 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        UnresolvedCall();
    }

    public void HideMemoryEffect()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MemoryEffectController.Hide);

    B5:
        UnresolvedCall();
    }

    private void InitClock()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Random.Range(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B14;
        AreaClock.Init(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w25, #2
        if (ArmCondition.NE) goto B7;
        goto B8;

    B7:

    B8:
        AreaClock.AddTimeEvent(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w19, #2
        if (ArmCondition.NE) goto B11;
        goto B12;

    B11:

    B12:
        if (x20 == 0) goto B14;
        TailCall(Sekai.AreaClock.AddTimeEvent);

    B14:
        UnresolvedCall();
    }

    public void InitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        _ = ScreenManager.RenderCamera;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        AreaTalkBalloonController.Init(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TreeTalkBalloonController.Init(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.ColorFader.FindFadeTarget);

    B12:
        UnresolvedCall();
    }

    public void InitComponentPostProcess()
    {
        return;
    }

    public void InstantiateArea(int areaId, Vector3 cameraPosition, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B96;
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

    B96:
        if (w8 != 0) goto B98;
        UnresolvedCall();

    B98:
        AreaUtility.PruneAreaEvolvedSnapshot(/* … */);
        AreaController.GetResourceCache<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B92;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B5:
        UnresolvedCall();
        goto B14;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Rendering.AreaPostProcessRenderPass.Param.Reset(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B92;
        _ = UnityEngine.Object.name;
        if (x21 == 0) goto B92;
        UnityEngine.Object.set_name(/* … */);
        UnresolvedCall();
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B28;

    B13:
        UnresolvedCall();

    B14:
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B16:
        if (w8 == 0) goto B25;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B113:
        return;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B28:
        if (x0 == 0) goto B92;
        AreaDataController.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B92;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B92;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B92;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B92;
        UnresolvedCall();
        if (x8 == 0) goto B92;
        UnresolvedCall();
        AreaController.SeupAreaChangeIcons(/* … */);
        if (x0 == 0) goto B92;
        AreaItemController.Instantiate(/* … */);
        if (x0 == 0) goto B92;
        WorldTreeController.Instantiate(/* … */);
        if (x0 == 0) goto B92;
        AreaDecorationController.Instantiate(/* … */);
        if (x8 == 0) goto B92;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        AreaObjectCharacter.SetupEnvironment(/* … */);
        if (x0 == 0) goto B92;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B92;
        if (x0 == 0) goto B92;
        ActionSetController.PlayPlan(/* … */);
        if (x0 == 0) goto B92;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B44:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if ((w9 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B85:
        if ((w9 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        AreaController.GetResourceCache<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B93;
        AreaMobResourceContainer.AddPool(/* … */);
        goto B44;

    B52:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B53:
        if (x0 == 0) goto B92;
        AreaMobEmitter.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B92;
        UnresolvedCall();
        if (x6 == 0) goto B92;
        if (x0 == 0) goto B92;
        AreaMobEmitter.Setup(/* … */);
        if (x0 == 0) goto B92;
        _ = AreaDataController.DefaultCameraPosition;
        if (x8 == 0) goto B92;
        if (x22 == 0) goto B92;
        AreaCamera.Setup(/* … */);
        if (x8 == 0) goto B92;
        if (x0 == 0) goto B92;
        ScrollCameraBase.AddGestureHandlers(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();

    B91:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B66;
        if (x0 == 0) goto B92;
        ScrollCameraBase.SetPosition(/* … */);

    B66:
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        System.GC.Collect(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        AreaController.AreaInCameraFocus(/* … */);
        if (w8 == 0) goto B113;
        if (x8 == 0) goto B92;
        goto B113;

    B92:
        UnresolvedCall();

    B93:
        UnresolvedCall();
        goto B76;
        goto B76;
        goto B76;
        goto B76;

    B76:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B53;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public AreaObjectCharacter InstantiateCharacter(int character2dId, int costumeGroupId, AreaObjectCharacter.CharacterDirection initDirection)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.realtimeSinceStartup;
        SpineUtility.IsV2SpineModel(/* … */);
        // cmp w23, #1
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        if (x0 == 0) goto B69;
        MasterDataManager.GetMasterCostume2d(/* … */);
        if (x0 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        CharacterUtility.IsEnabledFlipDisplay(/* … */);
        // cmp w20, #4
        if (ArmCondition.NE) goto B10;
        if ((w0 & (1UL << 0)) != 0) goto B10;
        System.String.Concat(/* … */);

    B10:
        AreaController.GetResourceCache<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B69;
        if (w9 == 0) goto B78;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B31;

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B69;
        if (x23 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B71;

    B16:
        if (w8 == 0) goto B70;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        goto B43;

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B69;
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B71;

    B23:
        if (w8 == 0) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B71;

    B26:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B70;
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        goto B43;

    B78:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B31:
        if (x8 == 0) goto B69;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B69;
        _ = UnityEngine.Object.name;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B69;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B45;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B46;

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B69;
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B71;

    B39:
        if (w8 == 0) goto B70;
        UnresolvedCall();
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:

    B43:
        CP.LogUtility.LogError(/* … */);

    B44:
        return Result();

    B45:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B36;

    B46:
        // cmp w21, #0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        AssetManager.GetCacheGameObject(/* … */);
        if (w8 == 0) goto B53;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B54;

    B49:
        if (x20 == 0) goto B69;
        AreaObjectCharacter.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.gameObject;
        if (x22 == 0) goto B69;
        AssetManager.AddCacheGameObject(/* … */);
        goto B57;

    B53:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B49;

    B54:
        if (x23 == 0) goto B69;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B69;
        AreaObjectCharacter.DuplicateSetup(/* … */);
        if (w8 == 0) goto B44;

    B57:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B69;
        if (x0 == 0) goto B62;
        UnresolvedCall();
        if (x0 == 0) goto B71;

    B62:
        if (w8 == 0) goto B70;
        UnresolvedCall();
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        CP.LogUtility.LogError(/* … */);
        goto B68;

    B66:
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B68:
        goto B44;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator LoadActionSetAndCharacters(Action onError)
    {
        // Generated implementations: 6, 408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator LoadActionSetAndCharactersAsync(Action onError)
    {
        // Generated implementations: 6, 408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public IEnumerator LoadAreaAssets(int areaId, Action onError, AreaTimeType areaTimeType)
    {
        // Generated implementations: 6, 1828 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public IEnumerator LoadAreaAssetsAync(int areaId, Action onError, AreaTimeType areaTimeType)
    {
        // Generated implementations: 8, 2344 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator LoadAreaDecorationAsync(int areaId, Action onError)
    {
        // Generated implementations: 6, 596 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<AreaController.<LoadAreaDecorationAsync>d__168>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    private IEnumerator LoadAreaItemAsync(int areaId, Action onError)
    {
        // Generated implementations: 6, 992 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<AreaController.<LoadAreaItemAsync>d__165>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    private IEnumerator LoadBaseModel(Action onError, string assetBundleName, string cacheModelName)
    {
        // Generated implementations: 6, 988 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<AreaController.<LoadBaseModel>d__161>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    private IEnumerator LoadMobModel(int areaId, Action onError)
    {
        // Generated implementations: 8, 3980 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<AreaController.<LoadMobModel>d__162>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    private IEnumerator LoadWorldTreeAsync(int areaId, Action onError)
    {
        // Generated implementations: 7, 1516 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<AreaController.<LoadWorldTreeAsync>d__166>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    private void LoadWorldTreeEffect(WorldTreeType treeType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B17:
        if (x0 != 0) goto B6;
        goto B15;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetWorldTreeEffectAssetBundleName(/* … */);
        if (x20 == 0) goto B15;
        AssetManager.LoadAssetBundle(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B12;
        if (w20 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B12;
        if (x0 == 0) goto B16;
        WorldTreeController.DestroyOneShotEffect(/* … */);
        if (x8 == 0) goto B16;

    B12:
        return;

    B13:
        if (w8 == 0) goto B12;
        if (x8 == 0) goto B16;
        return;

    B16:
        UnresolvedCall();
    }

    private void OnChangeArea(IAreaObjectAreaChange areaChangeObj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;
        ScreenManager.DisableTapScreen(/* … */);
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B15;
        goto B40;

    B14:
        CallIndirect(x8);
        if (x8 == 0) goto B40;

    B15:
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B22;
        goto B40;

    B21:
        CallIndirect(x8);
        if (x21 == 0) goto B40;

    B22:
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B40;
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B40;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        AreaController.GetAreaChangeTransition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<AreaController.<StartAreaChangeTransition>d__203>(/* … */);
        if (x25 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B40;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B35;
        goto B40;

    B34:
        CallIndirect(x8);
        if (x21 == 0) goto B40;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B40;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B40:
        UnresolvedCall();
    }

    public void OnClickCharacter(AreaObjectCharacter character)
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
        if (x0 == 0) goto B67;
        AreaObjectCharacter.Select(/* … */);
        if (x20 == 0) goto B67;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B67;
        // cmp w9, #2
        if (ArmCondition.NE) goto B12;
        System.Int32.TryParse(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B67;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B67;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B67;
        _ = UnityEngine.Transform.position;
        AreaController.OpenShop(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B27;

    B18:
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B20:
        if (w8 == 0) goto B46;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        TailCall(CP.LogUtility.LogError);

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B18;

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        MasterDataManager.GetMasterActionSet(/* … */);
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        ActionSetController.GetPlayer(/* … */);
        if (x22 == 0) goto B67;
        if (x21 == 0) goto B67;
        ScreenLayerScenario.SetupAreaScenario(/* … */);
        ScreenLayerScenario.ClearStoryEndLogCallback(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;
        ScreenManager.FadeOutLayer(/* … */);
        AreaController.FadeOutCharacters(/* … */);
        if (x0 == 0) goto B67;
        AreaDataController.HideIconObjects(/* … */);
        if (x0 == 0) goto B67;
        AreaTalkBalloonController.HidePause(/* … */);
        if (x0 == 0) goto B67;
        TreeTalkBalloonController.HidePause(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B48;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B49;

    B42:
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
        goto B54;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B42;

    B49:
        if (x21 == 0) goto B67;
        ScreenLayerHeader.HideScreen(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B54;

    B51:
        if (x0 == 0) goto B67;
        WorldTreeController.DestroyOneShotEffect(/* … */);
        if (x8 == 0) goto B67;

    B54:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B67;
        SoundManager.PlaySEOneShot(/* … */);
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        ActionSetController.GetReadScenarioStatus(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B63;
        if (x21 == 0) goto B67;

    B63:
        if (x8 == 0) goto B67;
        UnresolvedCall();
        CallConstructor<PutUserActionSetAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B67;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        if (x20 == 0) goto B67;
        TailCall(Sekai.APICoreParam.set_ErrorHandlingMessageChange);

    B67:
        UnresolvedCall();
    }

    public void OnClickShop(IAreaObjectShop shopAreaObj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B14;

    B8:
        _ = UnityEngine.Transform.position;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B16;

    B13:
        CallIndirect(x8);
        if (x0 != 0) goto B8;

    B14:
        UnresolvedCall();

    B15:

    B16:
        CallIndirect(x8);
        TailCall(Sekai.AreaController.OpenShop);
    }

    public void OnClickWorldTree(IAreaObject treeObj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B18;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B10;
        goto B18;

    B9:
        CallIndirect(x8);
        if (x21 == 0) goto B18;

    B10:
        MasterDataManager.GetMasterAreaSpiritWorldTree(/* … */);
        WorldTreeUtility.GetRandomLottery(/* … */);
        AreaController.ShowTreeBalloon(/* … */);
        if (x21 == 0) goto B18;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B18;
        WorldTreeController.PlayTreeEffect(/* … */);

    B14:
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void OnCoverOFFCompleted()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;

    B3:
        return;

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
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B37:
        if (x0 == 0) goto B30;
        UnityEngine.RenderTexture.Release(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        goto B11;

    B24:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B42;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnEmitMob(AreaMobEmitter.EmitElement element)
    {
        return;
    }

    private void OnFinishAreaInCameraFocus()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.SetUIBlurCaptureMode(/* … */);
        if (x19 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (x0 == 0) goto B11;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        TailCall(Sekai.ScrollCameraBase.set_EnabledScroll);

    B11:
        UnresolvedCall();
    }

    private void OnFinishAreaItemPutFocus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        AreaDataController.GetAreaItemSpawnObject(/* … */);
        if (x22 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        AreaItemController.PlaySpawnAnimation(/* … */);
        if (x21 == 0) goto B9;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B9:
        UnresolvedCall();
    }

    private void OnFinishHomeRefreshAPI(APICore<UserHomeRefreshRequest, UserHomeRefreshResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B18;
        if (x8 == 0) goto B18;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        CallConstructor<UserAreaList>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B18;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B18;

    B11:
        TailCall(Sekai.AreaController.CreateAreaResponseData);

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        AreaController.CreateAreaResponseData(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        if (x0 == 0) goto B18;
        WorldTreeController.DestroyOneShotEffect(/* … */);
        if (x8 == 0) goto B18;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void OnFinishStartAreaTalk()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B67;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;

    B6:
        ScreenManager.FadeInLayer(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B29;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B10:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B67;
        AreaObjectCharacter.ReleaseSelect(/* … */);
        if (x0 == 0) goto B67;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B67;
        ActionSetController.AlreadyReadScenario(/* … */);
        if (x0 == 0) goto B45;

    B16:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B37;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterActionSet(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B42;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B44;
        ScreenLayerAreaExpAnimation.Setup(/* … */);
        ScreenLayerAreaExpAnimation.DequeueAndPlay(/* … */);

    B29:
        AreaController.FadeInCharacters(/* … */);
        if (x0 == 0) goto B67;

    B76:
        AreaDataController.ShowIconObjects(/* … */);
        if (x0 == 0) goto B67;
        AreaTalkBalloonController.ShowResume(/* … */);
        if (w8 == 0) goto B34;
        if (x8 == 0) goto B67;

    B34:
        return;

    B35:
        UnresolvedCall();
        goto B69;

    B36:
        UnresolvedCall();
        goto B69;

    B37:
        UnresolvedCall();
        goto B69;

    B38:
        UnresolvedCall();
        goto B69;

    B39:
        UnresolvedCall();
        goto B69;

    B40:
        UnresolvedCall();
        goto B69;

    B41:
        UnresolvedCall();
        goto B69;

    B42:
        UnresolvedCall();
        goto B69;

    B43:
        UnresolvedCall();
        goto B69;

    B44:
        UnresolvedCall();
        goto B69;

    B45:
        UnresolvedCall();
        goto B69;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        CP.LogUtility.LogException(/* … */);
        AreaController.FadeInCharacters(/* … */);
        if (x0 != 0) goto B76;

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        UnresolvedCall();

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishedAreaChangeFadeOut()
    {
        return;
    }

    private void OnFinishedAreaTalk()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B8:
        if (w8 == 0) goto B14;

    B9:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B15;
        goto B17;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B12:
        if (x19 == 0) goto B17;
        ScreenLayerHeader.ShowScreen(/* … */);
        if (w8 != 0) goto B9;

    B14:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;

    B15:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B17;
        TailCall(Sekai.ScreenLayerInsertNoti.Execute);

    B17:
        UnresolvedCall();
    }

    private void OnFinishedPutAnimation()
    {
        // Generated implementations: 1, 704 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.AreaCamera.FocusBackup);

    B4:
        UnresolvedCall();
    }

    private void OnFinishedPutUserActionSetAPI(APICore<EmptyRequest, UserActionSetResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void OnStartAreaItemPutAnimation(MasterAreaItem master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B38;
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

    B38:
        AreaController.ExistsAreaItemPutObject(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (x19 == 0) goto B28;
        if (x0 == 0) goto B28;
        AreaDataController.GetAreaItemSpawnObject(/* … */);
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x21 == 0) goto B28;
        _ = AreaObjectAreaItem.WorldPosition;
        _ = AreaObjectAreaItem.WorldPosition;
        _ = AreaObjectAreaItem.WorldPosition;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B28;
        AreaCamera.FocusTarget(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.DisableTapScreen(/* … */);
        if (x0 == 0) goto B28;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B27;
        goto B15;

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B53;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B52;
        goto B54;

    B50:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        if (x0 == 0) goto B28;
        AreaItemController.LoadAreaItemOneAsync(/* … */);
        if (x21 == 0) goto B28;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B52:
        return;

    B53:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B52;

    B54:
        if (x19 == 0) goto B28;
        TailCall(Sekai.ScreenLayerAreaShop.OnFinishPutAnimation);

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OpenShop(Vector3 worldPosition, int shopId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B60;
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

    B60:
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        MasterDataManager.GetMasterShop(/* … */);
        if (x0 == 0) goto B18;
        if (w8 == 0) goto B68;
        AreaUtility.IsShopReleased(/* … */);
        if (w0 != 0) goto B5;
        goto B26;

    B18:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B20:
        if (w8 == 0) goto B43;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B65:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        CP.LogUtility.LogError(/* … */);
        goto B26;

    B68:
        UnresolvedCall();
        AreaUtility.IsShopReleased(/* … */);
        if (w0 == 0) goto B26;

    B5:
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B59;
        ScreenManager.GetUICamera(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B59;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B59;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B59;
        ScreenLayerAreaShop.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B57;

    B26:
        return;

    B27:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B59;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B59;

    B33:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B59;
        CallIndirect(x9);
        goto B57;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B65;
        goto B23;

    B35:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B59;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B59;
        ScreenManager.GetLayerComponent<object>(/* … */);
        goto B57;

    B45:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B59;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B59;
        goto B33;

    B51:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B59;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B59;
        goto B33;

    B57:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B59:
        UnresolvedCall();
    }

    public bool PauseWorld()
    {
        // cmp w20, #1
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B5;
        WorldTreeController.DestroyOneShotEffect(/* … */);
        if (x8 == 0) goto B5;

    B4:
        // cmp w20, #1
        return Result();

    B5:
        UnresolvedCall();
    }

    private UniTask PlayTreeTalkBalloon(IAreaObjectWorldTree tree, MasterAreaSpiritWorldTreeReactionLottery lottery, CancellationToken token)
    {
        // Async MoveNext: 1368 bytes, 93 blocks, 37 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.TreeTalkBalloonController.HidePause x1
        // Async call: Sekai.TreeTalkBalloonController.Show x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1380 bytes total.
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

    private void PrepareAreaLoadState(int areaId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B12;

    B10:
        AreaUtility.CaptureAreaEvolvedSnapshot(/* … */);
        if (x0 == 0) goto B6;

    B11:
        TailCall(Sekai.AreaDecorationController.InvalidateReleasedDecorations);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B12:
        UnresolvedCall();
        AreaUtility.CaptureAreaEvolvedSnapshot(/* … */);
        if (x0 != 0) goto B11;

    B6:
        UnresolvedCall();
    }

    public APICoreParam RefreshActionSet(Action<bool> onFinish, APICoreParam.AfterErrorDetectionType errorDetectionType, APICoreParam.AfterInterruptionType errorAfter)
    {
        // Generated implementations: 1, 292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B5;
        // cmp w20, #2
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public void RefreshArea(Action callback, AreaTransitioner.TransitionType transitionType = (AreaTransitioner.TransitionType)0)
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Transform.set_localPosition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.DisableTapScreen(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<AreaController.<StartAreaChangeTransition>d__203>(/* … */);
        if (x23 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B19;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B19;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B19:
        UnresolvedCall();
    }

    public void RefreshAreaResponseData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AreaController.CreateAreaResponseData);

    B4:
        UnresolvedCall();
    }

    public void RefreshMemoryEffect()
    {
        if (x0 == 0) goto B3;
        MemoryEffectController.Hide(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.MemoryEffectController.UpdateEffect);

    B3:
        UnresolvedCall();
    }

    public void RefreshMemoryEffect(AreaTimeType areaTimeType)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MemoryEffectController.UpdateEffect);

    B5:
        UnresolvedCall();
    }

    private void ResetCover()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B12;
        ColorFader.Set(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public bool ResumeWorld()
    {
        if (w8 == 0) goto B6;
        if (x9 == 0) goto B7;

    B6:
        // cmp w8, #0
        return Result();

    B7:
        UnresolvedCall();
    }

    public void SetActive(bool isActive)
    {
        if ((w1 & (1UL << 0)) == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B5;
        if (x8 == 0) goto B8;

    B5:
        return;

    B6:
        AreaController.Sleep(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    public void SetAreaDataController(AreaDataController areaDataController)
    {
        TailCall(Unresolved);
    }

    public void SetAreaMobEmitter(AreaMobEmitter areaMobEmitter)
    {
        TailCall(Unresolved);
    }

    public void SetInvalidAreaId()
    {
        return;
    }

    public void SetupActionSetPlans(int areaId, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        ActionSetController.CleanPlans(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B10;
        ActionSetController.AddPlans(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetupBootArea(AreaTimeType areaTImeType)
    {
        // Async MoveNext: 656 bytes, 33 blocks, 11 conditional branches.
        // Async call: Sekai.AreaFocusSelector.GetBootArea x1
        // Generated implementations: 2, 668 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void SeupAreaChangeIcons(AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x8 == 0) goto B10;
        if (x22 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;
        goto B6;

    B26:
        // cmp w23, w8
        if (ArmCondition.GE) goto B29;

    B6:
        if (x20 == 0) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AreaUtility.CanExistArea(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        AreaIconAreaChange.set_Enabled(/* … */);
        goto B26;

    B29:
        return;

    B9:
        UnresolvedCall();
        goto B18;

    B10:
        UnresolvedCall();
        goto B12;
        goto B12;
        goto B12;

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        TailCall(CP.LogUtility.LogException);

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ShowAreaCover(string sortingLayerName = "AreaIcon")
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B13;

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Renderer.set_sortingLayerName(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void ShowAreaCoverForTutorial(string sortingLayerName = "AreaIcon")
    {
        AreaController.ShowAreaCover(/* … */);
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void ShowCover(float delay, float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        ColorFader.FindFadeTarget(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x19 == 0) goto B9;
        TailCall(Sekai.ColorFader.Play);

    B9:
        UnresolvedCall();
    }

    public void ShowTreeBalloon(IAreaObjectWorldTree tree, MasterAreaSpiritWorldTreeReactionLottery lottery)
    {
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B10;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B10;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B7:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        _ = System.Threading.CancellationTokenSource.Token;
        AreaController.PlayTreeTalkBalloon(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.AsTask(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;
        TailCall(System.Threading.Tasks.Task.ContinueWith);

    B10:
        UnresolvedCall();
    }

    private void Sleep()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AreaController.StopBalloon(/* … */);
        if (x0 == 0) goto B21;
        WorldTreeController.DestroyOneShotEffect(/* … */);
        if (x0 == 0) goto B21;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        AreaObjectCharacter.ForceColorFadeComplete(/* … */);
        goto B6;

    B14:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B19;
        if (x0 == 0) goto B21;
        WorldTreeController.DestroyOneShotEffect(/* … */);
        if (x8 == 0) goto B21;

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SleepCharacters(float duration, float delay)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AreaController.FadeOutCharacters(/* … */);
        if (x0 == 0) goto B18;
        AreaMobEmitter.FadeOutAllMob(/* … */);
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        AreaObjectCharacter.PauseAnimation(/* … */);
        goto B6;

    B14:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x0 == 0) goto B18;
        AreaMobEmitter.PauseAllMob(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator StartAreaChangeTransition(AreaTransitioner.TransitionType transitionType, Action onFinished, Vector3 uiLocalPosition)
    {
        // Generated implementations: 6, 428 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<AreaController.<StartAreaChangeTransition>d__203>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    public void StartWorld()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void StopBalloon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B5:
        if (x0 == 0) goto B13;
        TailCall(Sekai.TreeTalkBalloonController.Stop);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B13;
        AreaTalkBalloonController.Stop(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void TimeEvent10_00_0(int mapClockHour, int mapClockMinute)
    {
        return;
    }

    private void TimeEvent15_00_0(int mapClockHour, int mapClockMinute)
    {
        return;
    }

    private void TimeEventHourly()
    {
        return;
    }

    private IEnumerator TransitionTextureZoom(Vector3 uiLocalPosition, Action onFinished)
    {
        // Generated implementations: 6, 476 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<AreaController.<TransitionTextureZoom>d__205>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    private void TransitionWithLoadAsset(Vector3 uiLocalPosition, Action onFinished)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetOutOfRingAreaTransitionAnimationBundleName(/* … */);
        if (x21 == 0) goto B9;
        AssetManager.LoadAssetBundle<object>(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        AreaTransitioner.FadeOut(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.AreaTransitioner.SetTexture);

    B9:
        UnresolvedCall();
    }

    public void TutorialProcessMusicAreaTalk()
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
        AreaController.HideCover(/* … */);
        AreaController.ShowAreaCover(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B7:
        AreaObjectCharacter.TutorialLowlight(/* … */);

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B28;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        AreaObjectCharacter.TutorialHighlight(/* … */);
        goto B8;

    B19:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B31;
        ScrollCameraBase.set_EnabledInputEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        TutorialManager.DestroyTutorialCursor(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        AssetBundleNames.GetTutorialSlideName(/* … */);
        TutorialUtility.ShowTutorialSlide(/* … */);
        return;

    B27:
        UnresolvedCall();
        goto B30;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void TutorialProcessMusicShopSelet()
    {
        // Generated implementations: 1, 116 bytes total.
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
        AreaController.HideCover(/* … */);
        AreaController.ShowAreaCover(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B46;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B7:
        AreaObjectCharacter.TutorialLowlight(/* … */);

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        if ((w9 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B63:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B48;
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B47;
        // cmp w9, #2
        if (ArmCondition.NE) goto B7;
        System.Int32.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        AreaObjectCharacter.TutorialHighlight(/* … */);
        goto B8;

    B64:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B46;
        if (w8 == 0) goto B51;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B51;
        UnresolvedCall();
        // cmp w9, #1
        if (ArmCondition.LT) goto B44;
        goto B31;

    B65:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B66:
        CP.GameObjectUtility.ExecuteProcessRecursion<object>(/* … */);

    B30:
        // cmp w8, w9
        if (ArmCondition.GE) goto B44;

    B31:
        // cmp w8, w9
        if (ArmCondition.HS) goto B51;
        if (x0 == 0) goto B46;
        AreaDataController.GetViewObject(/* … */);
        if (w8 == 0) goto B36;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        goto B67;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B67:
        if (x22 == 0) goto B46;
        _ = UnityEngine.GameObject.transform;
        if (w8 == 0) goto B69;
        if (x1 != 0) goto B66;
        goto B70;

    B69:
        UnresolvedCall();
        if (x1 != 0) goto B66;

    B70:
        if (w9 != 0) goto B65;
        UnresolvedCall();
        goto B65;

    B44:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        TutorialManager.DestroyTutorialCursor(/* … */);
        return;

    B46:
        UnresolvedCall();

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
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;

    B71:
        // cmp w1, #1
        if (ArmCondition.NE) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UnloadAll()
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
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B76;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B76;

    B6:
        if (x0 == 0) goto B50;
        CallIndirect(x9);

    B76:
        if (x20 == 0) goto B50;
        ActionSetController.CleanPlans(/* … */);
        ActionSetController.DestroyCurrentPlayer(/* … */);
        if (x0 == 0) goto B23;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B50;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B47;
        AreaCacheData.Destroy(/* … */);
        goto B12;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (x0 == 0) goto B50;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B37;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B50;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B26:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B67:
        if ((w9 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B48;
        CharacterCacheData.Destroy(/* … */);
        goto B26;

    B34:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        if (x0 == 0) goto B50;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();

    B37:
        if (x0 == 0) goto B50;
        AreaItemController.Unload(/* … */);
        if (x0 == 0) goto B50;
        AreaDecorationController.Unload(/* … */);
        AreaController.UnloadSpawnCharacters(/* … */);
        if (x0 == 0) goto B50;
        AreaMobResourceContainer.DestroyPoolAll(/* … */);
        if (w8 == 0) goto B42;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B68;
        goto B46;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;

    B68:
        if (w9 != 0) goto B70;
        UnresolvedCall();

    B70:
        UnityEngine.Object.Destroy(/* … */);

    B46:
        return;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
        UnresolvedCall();
        goto B54;
        goto B59;
        goto B54;
        goto B59;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B35;
        goto B61;

    B58:
        UnresolvedCall();
        goto B63;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B21;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UnloadSpawnCharacters()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        AreaObjectCharacter.Unload(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UnloadSpineModel()
    {
        AreaController.UnloadSpawnCharacters(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.AreaMobResourceContainer.DestroyPoolAll);

    B2:
        UnresolvedCall();
    }

    private void Update()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 == 0) goto B3;

    B7:
        return;

    B3:
        if (x0 == 0) goto B9;
        TailCall(Sekai.AreaMobEmitter.UpdateParam);

    B9:
        UnresolvedCall();
    }

    private void WakeUp()
    {
        if (w8 == 0) goto B6;
        if (x8 == 0) goto B7;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void WakeUpCharacters(float duration, float delay)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AreaController.FadeInCharacters(/* … */);
        if (x0 == 0) goto B18;
        AreaMobEmitter.FadeInAllMob(/* … */);
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        AreaObjectCharacter.ResumeAnimation(/* … */);
        goto B6;

    B14:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x0 == 0) goto B18;
        AreaMobEmitter.ResumeAllMob(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public AreaCamera get_AreaCamera()
    {
        return Result();
    }

    public float get_AreaChangeSleepTime()
    {
        return Result();
    }

    public Transform get_AreaIconHUDParent()
    {
        return Result();
    }

    public static long get_AreaServerTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public AreaTransitioner get_AreaTransitioner()
    {
        return Result();
    }

    public AreaViewType get_AreaViewType()
    {
        return Result();
    }

    public Dictionary<string, CharacterCacheData> get_CharacterCacheMap()
    {
        return Result();
    }

    public AreaController.AreaChangeStatus get_CurrentAreaChangeStatus()
    {
        return Result();
    }

    public AreaDataController get_CurrentAreaDataContoller()
    {
        return Result();
    }

    public int get_CurrentAreaId()
    {
        return Result();
    }

    public AreaController.WorldState get_CurrentWorldState()
    {
        return Result();
    }

    public bool get_IsChangingArea()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_IsInstantiatedArea()
    {
        return Result();
    }

    public bool get_IsRenderArea()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B3:
        UnresolvedCall();
    }

    public MemoryEffectController get_MemoryEffectController()
    {
        return Result();
    }

    public int get_NextAreaId()
    {
        return Result();
    }

    public Action get_OnAreaResourceLoadError()
    {
        return Result();
    }

    public Action get_OnChangeAreaStart()
    {
        return Result();
    }

    public Action get_OnInstantiateArea()
    {
        return Result();
    }

    public int get_PrevAreaId()
    {
        return Result();
    }

    public Dictionary<int, AreaObjectCharacter> get_SpawnCharacters()
    {
        return Result();
    }

    public AreaObjectWorldTree get_SpawnTree()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B8;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public AreaTalkBalloonController get_TalkBalloonController()
    {
        return Result();
    }

    public TreeTalkBalloonController get_TreeTalkBalloonController()
    {
        return Result();
    }

    public Camera get_UIScreenCamera()
    {
        return Result();
    }

    public Dictionary<int, UserArea> get_UserAreaMap()
    {
        return Result();
    }

    public GameObject get_VRButtonObject()
    {
        return Result();
    }

    public static Dictionary<WorldTreeType, AssetLoader> get_WorldTreeEffectLoaderCacheDic()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public void set_AreaChangeSleepTime(float value)
    {
        return;
    }

    public static void set_AreaServerTime(long value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    private void set_CurrentAreaChangeStatus(AreaController.AreaChangeStatus value)
    {
        return;
    }

    public void set_CurrentWorldState(AreaController.WorldState value)
    {
        return;
    }

    private void set_IsInstantiatedArea(bool value)
    {
        return;
    }

    public void set_IsRenderArea(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B12;
        if (w9 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B7:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void set_OnAreaResourceLoadError(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnChangeAreaStart(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnInstantiateArea(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_VRButtonObject(GameObject value)
    {
        TailCall(Unresolved);
    }

    public static void set_WorldTreeEffectLoaderCacheDic(Dictionary<WorldTreeType, AssetLoader> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

}
