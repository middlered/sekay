// Sekai.UserDeleteDialog
namespace Sekai;

class UserDeleteDialog
{
    public UserDeleteDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void CheckLinkPlatform()
    {
        // Generated implementations: 1, 228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Account.IOSAccountDeleteService>(/* … */);
        if (x19 == 0) goto B6;
        TailCall(Sekai.Account.AccountDeleteServiceBase.DeleteAccount);

    B6:
        return;
    }

    private AccountDeleteServiceBase CreateAccountDeleteService(Action onSucceeded, Action onFailed)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Account.IOSAccountDeleteService>(/* … */);
        return Result();
    }

    private void DeleteCache()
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
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.DeleteMasterCache(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        PersistentDataUtility.DeleteAllDataWithIgnore(/* … */);
        ApplicationLocalSettings.DeleteCache(/* … */);
        ACLocalCacheData.DeleteCache(/* … */);
        MultiLiveLocalCacheData.DeleteCache(/* … */);
        MusicSettingDataList.DeleteCache(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.DeleteCache(/* … */);
        ReadHistoryData.DeleteCache(/* … */);
        UsageHistoryData.DeleteCache(/* … */);
        StreamingLiveLocalCacheData.DeleteCache(/* … */);
        Mysekai.MysekaiRecordSettingDataList.DeleteCache(/* … */);
        UserMvDeckData.DeleteCache(/* … */);
        StampViewLocalSetting.DeleteCache(/* … */);
        MVOnlyDeckCacheData.DeleteCache(/* … */);
        StampMissionRuleSlideLocalCacheData.DeleteCache(/* … */);
        DeckCardOrderLocalSettings.DeleteCache(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.UserAccountManager.Delete);

    B10:
        UnresolvedCall();
    }

    public void Setup()
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x20 == 0) goto B20;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B20;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        System.Int64.ToString(/* … */);
        if (x19 == 0) goto B20;
        TailJumpIndirect(x3);

    B20:
        UnresolvedCall();
    }

    private void ShowFailedAccountDeleteDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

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
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
