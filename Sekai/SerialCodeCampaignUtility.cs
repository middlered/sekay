// Sekai.SerialCodeCampaignUtility
namespace Sekai;

class SerialCodeCampaignUtility
{
    public static UniTask ShowActionSetReleaseDialog(ReleasedActionSets[] receivedActionSets, CancellationToken ct)
    {
        // Async MoveNext: 920 bytes, 53 blocks, 23 conditional branches.
        // Async call: Sekai.ActionSetReleaseSubWindowDialog.Show x1
        // Generated implementations: 2, 932 bytes total.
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

    public static UniTask ShowAreaReleaseDialog(CancellationToken ct)
    {
        // Async MoveNext: 1328 bytes, 69 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask ShowCostume3DRewardDialog(UserResource[] costume3DUserResourcesWithoutHairStyle, UserResource[] hairStyleUserResources, string rewardMessageKey, CancellationToken ct)
    {
        // Async MoveNext: 2204 bytes, 118 blocks, 46 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.CommonRewardSubWindowDialog.Setup x2
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 6, 2256 bytes total.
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

    public static UniTask ShowRewardDialog(MasterSerialCodeCampaignRewardModel[] rewards, string rewardMessageKey, CancellationToken ct)
    {
        // Async MoveNext: 2124 bytes, 105 blocks, 41 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 8, 2364 bytes total.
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

}
