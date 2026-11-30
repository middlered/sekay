// Sekai.MusicDialogUtility
namespace Sekai;

class MusicDialogUtility
{
    public static UniTask ReceiveMusicFromPresentBox(int musicId, Action onReceived)
    {
        // Async MoveNext: 2108 bytes, 101 blocks, 34 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Service.PresentDataService..ctor x1
        // Async call: Sekai.Service.PresentDataService.Receive x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: Sekai.UserDataManager.GetUnreadTopics x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Generated implementations: 4, 2248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void ShowLinkOriginDialog(int musicId, Action onClickCancel)
    {
        // Generated implementations: 1, 184 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
