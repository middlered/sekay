// Sekai.CustomProfile.SaveCardState
namespace Sekai.CustomProfile;

class SaveCardState
{
    public SaveCardState(ScreenLayerCustomProfileCardEditor owner)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private void OnCreatedTexture(Texture2D texture)
    {
        // Async MoveNext: 2024 bytes, 126 blocks, 45 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.DeleteThumbnailCache x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.EncodeCardTexture x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetCardGroupData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.SaveCardAPI x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.BuildCardData x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.ChangeStateTo x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.CompletedSaveNotice x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 4, 2216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.ProfileCardRectTransform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = CustomProfile.CustomProfileUtility.ThumbnailQuarity;
        if (x0 == 0) goto B12;
        CustomProfile.ScreenLayerCustomProfileCardEditor.CreateImageFactory(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        CustomProfile.ScreenLayerCustomProfileCardEditor.ScreenShotAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.ShowNetworkIndicatorScreen);

    B12:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.ReleaseNetworkIndicatorScreen(/* … */);
        if (x0 == 0) goto B9;
        CustomProfile.ScreenLayerCustomProfileCardEditor.DestroyImageFactory(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

}
