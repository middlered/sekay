// Sekai.OptionNoteSetting
namespace Sekai;

class OptionNoteSetting
{
    public OptionNoteSetting()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask ElapsedStopSe(uint seId)
    {
        // Async MoveNext: 936 bytes, 45 blocks, 15 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.SoundManager.Stop x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 948 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnClickNotesKindDown()
    {
        if (ArmCondition.MI) goto B5;
        TailCall(Sekai.OptionNoteSetting.UpdateSkinSetting);

    B5:
        _ = ClientConfig.Live.CustomNoteSkinCount;
        TailCall(Sekai.OptionNoteSetting.UpdateSkinSetting);
    }

    private void OnClickNotesKindUp()
    {
        _ = ClientConfig.Live.CustomNoteSkinCount;
        // cmp w20, w0
        if (ArmCondition.LT) goto B2;

    B2:
        TailCall(Sekai.OptionNoteSetting.UpdateSkinSetting);
    }

    private void OnClickTapSeDown()
    {
        if (ArmCondition.MI) goto B5;
        TailCall(Sekai.OptionNoteSetting.UpdateTapSeSetting);

    B5:
        _ = ClientConfig.Live.CustomNoteSeCount;
        TailCall(Sekai.OptionNoteSetting.UpdateTapSeSetting);
    }

    private void OnClickTapSeUp()
    {
        _ = ClientConfig.Live.CustomNoteSeCount;
        // cmp w20, w0
        if (ArmCondition.LT) goto B2;

    B2:
        TailCall(Sekai.OptionNoteSetting.UpdateTapSeSetting);
    }

    private void PlayTestSe(string cueName, bool isElapsedStop = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        SoundManager.Stop(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        SoundManager.PlaySE(/* … */);
        if (w20 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(LiveSettingData settings)
    {
        // Generated implementations: 4, 448 bytes total.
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
        if (x20 == 0) goto B13;
        OptionNoteSetting.UpdateTapSeText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        OptionNoteSetting.SetupLongNoteAlpha(/* … */);
        OptionNoteSetting.SetupGuideAlpha(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetLiveNoteSeAssetPathName(/* … */);
        if (x20 == 0) goto B13;
        SoundManager.LoadSoundBundle(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x20 == 0) goto B13;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x20 == 0) goto B13;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        OptionNoteSetting.UpdateSkinSetting(/* … */);
        TailCall(Sekai.OptionNoteSetting.UpdateLineAlpha);

    B13:
        UnresolvedCall();
    }

    private void SetupGuideAlpha()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        LiveSettingData.GetGuideAlpha(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        // fcmp s0, s2
        TailCall(Sekai.UIPartsNumericSelector.Setup);

    B9:
        UnresolvedCall();
    }

    private void SetupLongNoteAlpha()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        LiveSettingData.GetNoteAlpha(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        // fcmp s0, s2
        TailCall(Sekai.UIPartsNumericSelector.Setup);

    B9:
        UnresolvedCall();
    }

    private void UpdateGuideAlphaAction()
    {
        OptionNoteSetting.UpdateGuideAlphaSetting(/* … */);
        TailCall(Sekai.OptionNoteSetting.UpdateLineAlpha);
    }

    private void UpdateGuideAlphaSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UIPartsNumericSelector.Value;
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B8;
        LiveSettingData.GetGuideAlpha(/* … */);
        if (w8 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
        return;

    B8:
        UnresolvedCall();
    }

    private void UpdateLineAlpha()
    {
        if (x0 == 0) goto B5;
        _ = UIPartsNumericSelector.Value;
        if (x20 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        _ = UIPartsNumericSelector.Value;
        if (x19 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    private void UpdateLongNoteAlphaAction()
    {
        OptionNoteSetting.UpdateSLongNoteAlphaSetting(/* … */);
        TailCall(Sekai.OptionNoteSetting.UpdateLineAlpha);
    }

    private void UpdateNoteEffectName()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Live.LiveConfig.SetNoteEffectName);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Live.LiveConfig.SetNoteEffectName);
    }

    private void UpdateNoteEffectSetting()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Live.LiveConfig.SetNoteEffectName);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Live.LiveConfig.SetNoteEffectName);
    }

    private void UpdateSLongNoteAlphaSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UIPartsNumericSelector.Value;
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B8;
        LiveSettingData.GetNoteAlpha(/* … */);
        if (w8 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
        return;

    B8:
        UnresolvedCall();
    }

    private void UpdateSkinSetting()
    {
        // Generated implementations: 1, 368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        Live.LiveConfig.SetNoteSkinAssetBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B9;
        AssetManager.LoadAssetBundleAsync(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B9;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x20 == 0) goto B9;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateTapSeSetting()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if (w8 == 0) goto B10;

    B3:
        AssetBundleNames.GetLiveNoteSeAssetPathName(/* … */);
        Live.LiveConfig.SetNoteSeName(/* … */);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x8 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        SoundManager.UnloadSoundBundle(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        AssetBundleNames.GetLiveNoteSeAssetPathName(/* … */);
        if (x19 == 0) goto B11;
        TailCall(Sekai.SoundManager.LoadSoundBundle);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B10:
        UnresolvedCall();
        goto B3;

    B11:
        UnresolvedCall();
    }

    private void UpdateTapSeText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Live.LiveConfig.SetNoteSeName(/* … */);
        if (x0 == 0) goto B7;
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();
    }

    public int get_NoteSkinIndex()
    {
        return Result();
    }

    private void set_NoteSkinIndex(int value)
    {
        return;
    }

}
