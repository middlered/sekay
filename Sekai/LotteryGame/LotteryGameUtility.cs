// Sekai.LotteryGame.LotteryGameUtility
namespace Sekai.LotteryGame;

class LotteryGameUtility
{
    public static List<MasterOmikujiCost> GetMasterCostsOf(int groupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterOmikujiCosts);

    B4:
        UnresolvedCall();
    }

    public static MasterOmikuji GetMasterOmikujOf(int omikujiId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterOmikuji);

    B4:
        UnresolvedCall();
    }

    public static MasterOmikujiGroup GetMasterOmikujiGroupOf(int groupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterOmikujiGroup);

    B4:
        UnresolvedCall();
    }

    public static List<MasterOmikujiReward> GetMasterRewardOf(int groupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.getMasterOmikujiRewards);

    B4:
        UnresolvedCall();
    }

    public static List<UserOmikuji> GetUserOmikujis(int groupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x22 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x20 == 0) goto B19;
        goto B8;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;

    B8:
        if (x8 == 0) goto B33;
        // cmp w22, w8
        if (ArmCondition.GE) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x8 == 0) goto B33;
        // cmp w22, w9
        if (ArmCondition.HS) goto B34;
        if (x8 == 0) goto B33;
        // cmp w8, w19
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x8 == 0) goto B33;
        // cmp w22, w9
        if (ArmCondition.HS) goto B34;
        UnresolvedCall();
        goto B7;

    B19:

    B20:
        if (x8 == 0) goto B33;
        // cmp w22, w8
        if (ArmCondition.GE) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x8 == 0) goto B33;
        // cmp w22, w9
        if (ArmCondition.HS) goto B34;
        if (x8 == 0) goto B33;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B30;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B20;
        goto B33;

    B29:
        return Result();

    B30:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x8 == 0) goto B33;
        // cmp w22, w8
        if (ArmCondition.HS) goto B34;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
    }

    public static UniTask RunGameAsync(MasterOmikujiGroup omikujiGroup, MasterOmikujiCost cost)
    {
        // Async MoveNext: 3260 bytes, 197 blocks, 79 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterOmikuji x1
        // Async call: Sekai.PutUserOmikujiAPI..ctor x1
        // Async call: Sekai.ScreenLayerLotteryGame.BootData..ctor x1
        // Async call: Sekai.ScreenManager.AddScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.VirtualLiveUtility.get_CurrentVirtualLiveId x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x1
        // Generated implementations: 6, 3428 bytes total.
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

    public static void ShowProvisionDialog(MasterOmikujiGroup group)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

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
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterOmikujiRates(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.OmikujiProvisionRateDialog.Setup);

    B10:
        UnresolvedCall();
    }

    public static float get_PlayShakeSEIntervalTimeSec()
    {
        return Result();
    }

    public static float get_PlayShakeSESpeed()
    {
        return Result();
    }

}
