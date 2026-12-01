// Sekai.ScreenLayerTutorialUnitSelect
namespace Sekai;

class ScreenLayerTutorialUnitSelect
{
    public ScreenLayerTutorialUnitSelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        ScreenLayer.ScreenBootDone(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void OnClickLeftArrow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        // cmp w8, #2
        if (ArmCondition.NE) goto B16;
        if (ArmCondition.MI) goto B7;
        if (x0 != 0) goto B9;
        goto B17;

    B7:
        if (x0 == 0) goto B17;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B17;
        TutorialUnitSelectSekaiInfo.Change(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleNames.GetUnitBackgroundAssetBundleName(/* … */);
        AssetBundleNames.GetUnitBackgroundFileName(/* … */);
        if (x20 == 0) goto B17;
        ScreenManager.ShowBackground(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void OnClickNextButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        // cmp w8, #2
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.TutorialUnitConfirmDialog.Setup);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void OnClickRightArrow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        TutorialUnitSelectSekaiInfo.Change(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetUnitBackgroundAssetBundleName(/* … */);
        AssetBundleNames.GetUnitBackgroundFileName(/* … */);
        if (x20 == 0) goto B13;
        ScreenManager.ShowBackground(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnDecideUnit()
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        SoundManager.PlaySEOneShot(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.DisableTapScreen(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B13:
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
        if (x0 == 0) goto B5;
        TailCall(Sekai.TutorialUnitSelectSekaiInfo.Destroy);

    B5:
        UnresolvedCall();
    }

    private void OnFinishOpening3()
    {
        // Generated implementations: 1, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        // cmp w8, #5
        TutorialManager.PlayScenario(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TutorialManager.ChangeSeq(/* … */);
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);

    B9:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    private void OnFinishUnitStory()
    {
        // Generated implementations: 2, 712 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp w8, #3
        if (ArmCondition.LE) goto B24;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #6
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #5
        if (ArmCondition.NE) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        goto B14;

    B24:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #3
        if (ArmCondition.NE) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        goto B14;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        goto B14;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        goto B14;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;

    B14:
        TutorialManager.ChangeStatus(/* … */);

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B19;
        AdjustManager.TrackEvent(/* … */);
        if (x20 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B19;
        TutorialManager.ShowDownloadDialog(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    public void OnFlick(PointerGestureData gestureData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        _ = PointerGestureData.IsFlickRight;
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.PlaySEOneShot(/* … */);
        TailCall(Sekai.ScreenLayerTutorialUnitSelect.OnClickLeftArrow);

    B6:
        _ = PointerGestureData.IsFlickLeft;
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.PlaySEOneShot(/* … */);
        TailCall(Sekai.ScreenLayerTutorialUnitSelect.OnClickRightArrow);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B13;

    B3:
        AssetBundleNames.GetUnitBackgroundAssetBundleName(/* … */);
        AssetBundleNames.GetUnitBackgroundFileName(/* … */);
        if (x20 == 0) goto B14;
        ScreenManager.ShowBackground(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        AssetManager.LoadAssetBundleAsync(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B14;
        TutorialUnitSelectSekaiInfo.Initialize(/* … */);
        if (x0 == 0) goto B14;
        TutorialUnitSelectSekaiInfo.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B3;

    B13:
        UnresolvedCall();
        goto B3;

    B14:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public void OnStartScreenCharacter()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.TutorialUnitSelectSekaiInfo.StartScreenCharacter);

    B5:
        UnresolvedCall();
    }

    public void OnStartScreenFinished()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B5:
        UnresolvedCall();
    }

    public void OnStartScreenSekaiInfo()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.TutorialUnitSelectSekaiInfo.StartScreenSekaiInfo);

    B5:
        UnresolvedCall();
    }

    public void OnStartScreenUnitInfo()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.TutorialUnitSelectSekaiInfo.StartScreenUnitInfo);

    B5:
        UnresolvedCall();
    }

    public void OnStartScreenVirtualSinger()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.TutorialUnitSelectSekaiInfo.StartScreenVirtualSinger);

    B5:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private UniTask PlayOpening3()
    {
        // Async MoveNext: 1984 bytes, 119 blocks, 44 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: CP.SystemUtility.DelayCall x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.AssetBundleNames.GetTutorialStoryVoiceBundleName x1
        // Async call: Sekai.ScreenLayerScenario.SetFirstCoverColor x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.GetLayerObject x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: Sekai.TutorialManager.ChangeSeq x1
        // Async call: Sekai.TutorialManager.PlayScenario x1
        // Async call: Sekai.TutorialUnitSelectSekaiInfo.StartExit x1
        // Async call: System.Action..ctor x3
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.ParticleSystem.Pause x1
        // Async call: UnityEngine.Transform.SetParent x1
        // Generated implementations: 3, 2176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Debug.Log(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void WaitStartScenario()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B6:
        ScreenManager.EnableTapScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B9:
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B13:
        if (x0 == 0) goto B20;
        UnityEngine.ParticleSystem.Play(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B13;

    B15:
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B20;
        TailCall(CP.DestroyAtTime.Setup);

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

}
