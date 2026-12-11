// Sekai.Menu.Transition.Common
namespace Sekai.Menu.Transition;

class Common
{
    public Common()
    {
        TailCall(System.Object..ctor);
    }

    private bool IsCheckActiveScreen(MenuScreenType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.IsActiveScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void OnClickPlayStoryButton(ValueTuple<int, int> result)
    {
        // Generated implementations: 1, 32 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B17;
        ScreenLayerHeader.RefreshUnreadNewsNoti(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetPublishingMasterSpecialStoryEpisode(/* … */);
        if (x21 == 0) goto B13;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B17;
        TailCall(Sekai.ScreenManager.ShowConfirmPlayLoginStoryDialog);

    B13:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B17;
        TailCall(Sekai.ScreenManager.ShowOutOfPeriodPlayLoginStoryDialog);

    B17:
        UnresolvedCall();
    }

    private void OnFinishDialog()
    {
        return;
    }

    private void ShowNewsDialog(int startNewsId)
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        _ = NewsUtility.ValidateData;
        if (x21 == 0) goto B7;
        NewsDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public UniTask Transtion(Object ownerObject, MenuSettingData.MenuTransitionType type, MenuSettingData.Setting.Argument argument)
    {
        // Async MoveNext: 3224 bytes, 235 blocks, 85 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.InheritTopDialog.Setup x1
        // Async call: Sekai.Menu.Transition.Common.IsCheckActiveScreen x11
        // Async call: Sekai.Menu.Transition.Common.ShowNewsDialog x1
        // Async call: Sekai.NewsUtility.UpdateAsync x1
        // Async call: Sekai.OptionDialog.Setup x1
        // Async call: Sekai.SceneManager.RequestScene x1
        // Async call: Sekai.ScreenManager.ChangeUIScreen x1
        // Async call: Sekai.ScreenManager.IsActiveScreen x1
        // Async call: Sekai.ScreenManager.PushUIScreen x10
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x4
        // Async call: Sekai.ScreenManager.get_Instance x16
        // Async call: Sekai.SupportDialog.Setup x1
        // Async call: System.Action..ctor x4
        // Generated implementations: 2, 3236 bytes total.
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

}
