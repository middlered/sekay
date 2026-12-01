// Sekai.Mysekai.MysekaiSelectFrameView
namespace Sekai.Mysekai;

class MysekaiSelectFrameView
{
    public MysekaiSelectFrameView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x8 == 0) goto B2;
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

    public void InitToken()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate);
    }

    private void OnSavePhoto()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        Mysekai.MysekaiPhotoShotUtility.EncodePhotoTexture(/* … */);
        if (x8 == 0) goto B4;

    B3:
        CallIndirect(x9);

    B4:
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        Mysekai.MysekaiPhotoShotUtility.EncodePhotoTexture(/* … */);
        if (x8 != 0) goto B3;
        goto B4;
    }

    private void OnSelectedPhotoFrame(int photoFrameId)
    {
        Mysekai.MysekaiSelectFrameView.RefreshSelectedPhotoFrame(/* … */);
        if (x21 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        // cmp w8, w20
        UIPartsPhotoFrameThumbnail.ViewData.SetSelected(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B3;

    B5:
        TailCall(Sekai.Mysekai.MysekaiSelectFrameView.RefreshScroller);

    B6:
        UnresolvedCall();
    }

    private void OnSkipPhotoShotAnimation()
    {
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiPhotoShotAnimation.ShowPhotoFrame);

    B2:
        UnresolvedCall();
    }

    private void OnUpdateItem(int dataIndex, int itemIndex, GameObject instance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B7:
        if (x8 == 0) goto B11;
        // cmp w9, w19
        if (ArmCondition.LS) goto B12;
        if (x21 == 0) goto B11;
        UIPartsPhotoFrameThumbnail.Setup(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public UniTask PlayPhotoShotAnimation()
    {
        // Async MoveNext: 1324 bytes, 89 blocks, 35 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiPhotoShotAnimation.PlayAnimationAsync x1
        // Async call: Sekai.ScreenManager.FadeInLayer x1
        // Async call: Sekai.ScreenManager.FadeOutLayer x1
        // Async call: Sekai.ScreenManager.SetLayerCanvasGroup x2
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: Sekai.UI.CustomButton.SetActive x2
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiPhotoShotUtility.GetMysekaiPhotoDecorationsInPossession(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;

    B6:
        // cmp w9, #0
        Mysekai.MysekaiSelectFrameView.RefreshSelectedPhotoFrame(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.MysekaiPhotoShotUtility.CreatePhotoFrameThumbnailViewDataList(/* … */);
        UnresolvedCall();

    B9:
        Mysekai.MysekaiSelectFrameView.RefreshScroller(/* … */);
        return;
        goto B11;

    B11:
        // cmp w1, #1
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B9;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RefreshScroller()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B9:
        UnresolvedCall();
    }

    private void RefreshSelectedPhotoFrame()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B11;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B9:
        if (x0 == 0) goto B17;
        UIPartsPhotoFramePreview.RefreshFrame(/* … */);

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterMysekaiPhotoFilm(/* … */);
        if (x0 == 0) goto B14;
        if (x1 != 0) goto B15;

    B14:

    B15:
        if (x0 == 0) goto B17;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B17:
        UnresolvedCall();
    }

    public void SetPhotoTexture(Texture2D photoTexture)
    {
        TailCall(Unresolved);
    }

    public UniTask SetupAsync(AssetBundleLoader assetBundleLoader, Action<int, string> onSavePhoto)
    {
        // Async MoveNext: 1160 bytes, 66 blocks, 26 conditional branches.
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x2
        // Async call: Sekai.Mysekai.MysekaiPhotoShotAnimation.SetupAsync x1
        // Async call: Sekai.Mysekai.MysekaiSelectFrameView.InitToken x1
        // Async call: System.Action..ctor x2
        // Generated implementations: 2, 1172 bytes total.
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

    public void Show()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

}
