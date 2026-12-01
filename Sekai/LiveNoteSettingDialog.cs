// Sekai.LiveNoteSettingDialog
namespace Sekai;

class LiveNoteSettingDialog
{
    public LiveNoteSettingDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void LateUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.LiveNoteSettingDialog.UpdateNote);

    B2:
        return;
    }

    protected void LiveStart(string soundAssetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.PlayIngameBGM(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.ResumeIngame);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w20 != 0) goto B4;

    B10:
        return;

    B3:
        UnresolvedCall();
        if (w20 == 0) goto B10;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        return;
    }

    protected override void OnClickCancel()
    {
        Common2ButtonDialog.OnClickOK(/* … */);
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B12;
        _ = UIPartsNumericSelector.Value;
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UIPartsNumericSelector.Value;
        if (x0 == 0) goto B12;
        _ = UIPartsNumericSelector.Value;
        LiveSettingData.SetNoteShowRate(/* … */);
        LiveSettingData.SaveToStorage(/* … */);
        if (x0 == 0) goto B12;
        _ = UIPartsNumericSelector.Value;
        if (x0 == 0) goto B12;
        _ = UIPartsNumericSelector.Value;
        if (x0 == 0) goto B12;
        _ = UIPartsNumericSelector.Value;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        Common2ButtonDialog.OnClickOK(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        SoundManager.StopBGM(/* … */);

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        SoundManager.Resume(/* … */);
        if (x0 == 0) goto B8;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B14;
        CallIndirect(x9);
        if (w8 == 0) goto B13;
        TailCall(Sekai.NativeInput.Disable);

    B13:
        UnresolvedCall();
        TailCall(Sekai.NativeInput.Disable);

    B14:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.NativeInput.Enable);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.NativeInput.Enable);
    }

    protected override void OnFinishOpenAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        DialogBase.OnFinishOpenAnimation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void OnUpdateNoteShowRateValue()
    {
        if (x0 == 0) goto B3;
        _ = UIPartsNumericSelector.Value;
        LiveSettingData.CalculateNoteShowRate(/* … */);
        if (x19 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    private void OnUpdateSpeedValue()
    {
        if (x0 == 0) goto B3;
        _ = UIPartsNumericSelector.Value;
        if (x19 == 0) goto B3;
        TailCall(Sekai.LiveNotesSettingPreview.set_NoteSpeed);

    B3:
        UnresolvedCall();
    }

    private void OnUpdateTimingValue()
    {
        if (x0 == 0) goto B3;
        _ = UIPartsNumericSelector.Value;
        if (x19 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void Setup(ValueTuple<float, float> setting, int noteSkinIndex)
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
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B15;
        _ = LiveSettingData.NoteShowRate;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B15;
        if (w9 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        UIPartsNumericSelector.Setup(/* … */);
        if (x8 == 0) goto B15;
        if (w9 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B15;
        UIPartsNumericSelector.Setup(/* … */);
        if (x8 == 0) goto B15;
        // cmp w9, #2
        if (ArmCondition.LS) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B15;
        UIPartsNumericSelector.Setup(/* … */);
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    private UniTask SetupCoroutine()
    {
        // Async MoveNext: 2136 bytes, 122 blocks, 39 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x3
        // Async call: DG.Tweening.ShortcutExtensions46.DOColor x1
        // Async call: DG.Tweening.TweenCallback..ctor x1
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: DG.Tweening.TweenSettingsExtensions.OnComplete<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetDelay<object> x1
        // Async call: Sekai.AssetBundleNames.GetLiveNoteSeAssetPathName x1
        // Async call: Sekai.LiveNoteSettingDialog.LiveStart x1
        // Async call: Sekai.LiveNotesSettingPreview.Setup x1
        // Async call: Sekai.SoundManager.LoadSoundBundle x1
        // Async call: Sekai.SoundManager.Pause x1
        // Async call: System.GC.Collect x1
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x2
        // Async call: UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.AddComponent<object> x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 3, 2196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateNote()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.GetAudioSyncedUnityTimer(/* … */);
        if (x0 == 0) goto B6;
        _ = UIPartsNumericSelector.Value;
        if (x19 == 0) goto B6;
        TailCall(Sekai.LiveNotesSettingPreview.UpdateNote);

    B6:
        UnresolvedCall();
    }

}
