// Sekai.Mysekai.MysekaiPhotoSelectPresenter
namespace Sekai.Mysekai;

class MysekaiPhotoSelectPresenter
{
    public MysekaiPhotoSelectPresenter()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumView.Dispose);

    B2:
        UnresolvedCall();
    }

    private void OnClickReleaseButton()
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

    private void OnClickSettingButton()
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

    private void OnSelectedPhotoAlbumThumbnail(int photoSeq)
    {
        if (x0 == 0) goto B8;
        Mysekai.MysekaiPhotoAlbumView.RefreshSelectedPhoto(/* … */);
        // cmp w8, #0
        if (ArmCondition.LE) goto B5;
        if (x0 == 0) goto B8;
        // cmp w8, w9
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 != 0) goto B7;
        goto B8;

    B5:
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B8;

    B7:
        // cmp w9, w8
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    private UniTask PhotoSettingProcessAsync()
    {
        // Async MoveNext: 1068 bytes, 58 blocks, 23 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiInfoUtility.ExecuteSettingAPIAsync x1
        // Async call: Sekai.Mysekai.MysekaiInfoUtility.GetSettingPhotoSeq x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumView.RefreshSettingPhoto x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 1144 bytes, 65 blocks, 29 conditional branches.
        // Generated implementations: 2, 1156 bytes total.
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

    private void RefreshButton()
    {
        // cmp w8, #0
        if (ArmCondition.LE) goto B4;
        if (x0 == 0) goto B7;
        // cmp w8, w9
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 != 0) goto B6;
        goto B7;

    B4:
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;

    B6:
        // cmp w9, w8
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    private void RefreshReleaseButton()
    {
        // cmp w9, #0
        if (ArmCondition.LE) goto B3;
        if (x0 == 0) goto B5;
        // cmp w9, w8
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private void RefreshSelectedPhoto()
    {
        if (x8 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumView.RefreshSelectedPhoto);

    B2:
        UnresolvedCall();
    }

    private void RefreshSettingButton()
    {
        if (x0 == 0) goto B2;
        // cmp w8, w9
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    private void RefreshSettingPhoto()
    {
        Mysekai.MysekaiInfoUtility.GetSettingPhotoSeq(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumView.RefreshSettingPhoto);

    B2:
        UnresolvedCall();
    }

    private UniTask ReleaseSettingPhotoProcessAsync()
    {
        // Async MoveNext: 1048 bytes, 55 blocks, 22 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiInfoUtility.ExecuteReleaseAPIAsync x1
        // Async call: Sekai.Mysekai.MysekaiInfoUtility.GetSettingPhotoSeq x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumView.RefreshSettingPhoto x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Generated implementations: 2, 1060 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask SetupAsync()
    {
        // Async MoveNext: 1568 bytes, 94 blocks, 39 conditional branches.
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x2
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.MysekaiInfoUtility.GetSettingPhotoSeq x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumUtility.GetDefaultSelectedPhotoSeq x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumView.RefreshSelectedPhoto x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumView.RefreshSettingPhoto x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumView.SetupAsync x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Generated implementations: 2, 1580 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupReleaseButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetupSettingButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

}
