// Sekai.JacketContent
namespace Sekai;

class JacketContent
{
    public JacketContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void DecideMultiLiveMusicShuffle(MasterMusicAllModel all)
    {
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        TailCall(Sekai.JacketContent.SetMusicData);

    B5:
        UnresolvedCall();
    }

    public void HideShuffleView()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    public void InitializeLiveType(LiveType liveType)
    {
        return;
    }

    public void MoveToJacketPosition(JacketContent.PositionIndex positionIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        // cmp w9, w20
        if (ArmCondition.LS) goto B10;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.localPosition;
        if (x8 == 0) goto B9;
        // cmp w9, w20
        if (ArmCondition.LS) goto B10;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.localScale;
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void ReleaseContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B5;
        UIPartsBlurMusicJacket.Release(/* … */);
        TailCall(Sekai.LruAssetCacheHandle<__Il2CppFullySharedGenericType>.Dispose);

    B5:
        UnresolvedCall();
    }

    private void SetEnabledJacket(bool enabled)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B4:
        UnresolvedCall();
    }

    public void SetMusicData(MasterMusicAllModel musicAll)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    private UniTaskVoid SetMusicDataAsync(MasterMusicAllModel musicAll)
    {
        // Async MoveNext: 1748 bytes, 122 blocks, 42 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.JacketContent.SetupLinkOriginButton x1
        // Async call: Sekai.LruAssetCache<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHandle x1
        // Async call: Sekai.LruAssetCacheHandle<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: Sekai.LruAssetCacheHandle<__Il2CppFullySharedGenericType>.GetResultAsync x1
        // Async call: Sekai.MasterDataManager.GetMasterMusicCollaboration x1
        // Async call: Sekai.MasterMusicAllModel.get_Music x3
        // Async call: Sekai.MasterMusicModel.get_IsFullLength x1
        // Async call: Sekai.MasterMusicModel.get_MusicCollaborationId x2
        // Async call: Sekai.MusicUtility.GetJacketResourceInfo x1
        // Async call: Sekai.UIPartsBlurMusicJacket.Change x1
        // Async call: Sekai.UIPartsBlurMusicJacket.Initialize x1
        // Async call: UnityEngine.Behaviour.set_enabled x3
        // Async call: UnityEngine.GameObject.SetActive x3
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate x1
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 2, 1760 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void SetupEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B12;
        UIPartsBlurMusicJacket.Release(/* … */);
        LruAssetCacheHandle<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B12:
        UnresolvedCall();
    }

    private void SetupLinkOriginButton(MasterMusicAllModel musicAll)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = MasterMusicAllModel.Id;
        if (x21 == 0) goto B13;
        MasterDataManager.GetMasterMusicOriginalByMusicId(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #5
        if (ArmCondition.HI) goto B11;
        // tst w8, w9
        if (ArmCondition.EQ) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B11:
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B13:
        UnresolvedCall();
    }

    public void SetupMultiLiveMusicShuffle()
    {
        JacketContent.SetupEmpty(/* … */);
        if (x0 == 0) goto B2;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        TailCall(Sekai.JacketContent.MoveToJacketPosition);

    B2:
        UnresolvedCall();
    }

    public void SetupMusicSelect(MasterMusicAllModel musicAll, LiveType liveType = (LiveType)5)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B11;
        UIPartsBlurMusicJacket.Release(/* … */);
        LruAssetCacheHandle<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        JacketContent.SetMusicData(/* … */);
        // cmp w8, #1
        if (ArmCondition.HI) goto B10;
        JacketContent.MoveToJacketPosition(/* … */);

    B10:
        TailCall(Sekai.JacketContent.SetupLinkOriginButton);

    B11:
        UnresolvedCall();
    }

    public void ShowShuffleView()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    public void ShuffleDecideAnimation()
    {
        return;
    }

}
