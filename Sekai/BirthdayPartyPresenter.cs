// Sekai.BirthdayPartyPresenter
namespace Sekai;

class BirthdayPartyPresenter
{
    public BirthdayPartyPresenter()
    {
        TailCall(System.Object..ctor);
    }

    private void CacheBirthdayBgm()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.GetCurrentBGMName(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private UniTask ChangeUIForBirthday()
    {
        // Async MoveNext: 1660 bytes, 102 blocks, 39 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiMyRoom.SetOnClickEndBirthdayPartyButton x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiMyRoom.UpdateUI x1
        // Async call: Sekai.ScreenLayerMysekaiHome.SetOnClickEndBirthdayPartyButton x1
        // Async call: Sekai.ScreenLayerMysekaiHome.UpdateUI x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 5, 2148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void CreateBirthdayCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        Utility.AvatarUtility.CreateAndSetupNPCAvatarView(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x8 == 0) goto B10;
        Mysekai.AvatarFactory.CreateNPCAvatarForMulti(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.Show);

    B10:
        UnresolvedCall();
    }

    private void DeleteBirthdayCharacters()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.AvatarDataStore.DisposeNPCAll);

    B4:
        UnresolvedCall();
    }

    private void DestroyCharacters()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B12;
        if (x9 == 0) goto B14;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B6;

    B14:
        UnresolvedCall();
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;

    B11:
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.DestroySpawnedNpcImmediately);

    B15:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B11;

    B12:
        UnresolvedCall();
    }

    public void Dispose()
    {
        return;
    }

    private void DisposeBirthdayBgm()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.String.Concat(/* … */);
        if (x20 == 0) goto B7;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.String.Concat(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Sekai.SoundManager.UnloadSoundBundle);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private UniTask DownloadVoiceAsync()
    {
        // Async MoveNext: 1212 bytes, 63 blocks, 21 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsync x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiBirthdayCutSceneByExternalId x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void EnableStopWhenIdleState(bool state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetEnableStopWhenIdleState);

    B6:
        UnresolvedCall();
    }

    public UniTask ExecuteAsync(int masterBirthdayPartyId, FixtureController targetFixture)
    {
        // Async MoveNext: 17132 bytes, 1059 blocks, 526 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.Realtime.MultiplayCore<object>.get_IsConnected x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x18
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.BirthdayPartyPresenter.DisposeBirthdayBgm x1
        // Async call: Sekai.BirthdayPartyPresenter.EnableStopWhenIdleState x2
        // Async call: Sekai.BirthdayPartyPresenter.Initialize x1
        // Async call: Sekai.BirthdayPartyPresenter.PlayCutSceneAsync x1
        // Async call: Sekai.BirthdayPartyPresenter.PutAndLookPlayerBesideFixture x1
        // Async call: Sekai.BirthdayPartyPresenter.RegisterBackKeyProcess x1
        // Async call: Sekai.BirthdayPartyPresenter.SetCharacterWaitTalkObjective x1
        // Async call: Sekai.BirthdayPartyPresenter.ShowConfirmDialog x1
        // Async call: Sekai.CommonRewardSubWindowDialog.Setup x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterSystemFixtureByFixtureId x1
        // Async call: Sekai.Mysekai.AvatarDataStore.DisposeNPCAll x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.GameStateManager.AddContext x1
        // Async call: Sekai.Mysekai.GameStateManager.RemoveContext x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.OpenErrorDialog x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x4
        // Async call: Sekai.Mysekai.MysekaiBGMManager.PlayBGMAsync x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.HideAllOtherPlayers x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.HidePlayerInfo x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.ShowOtherPlayers x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ForceBirthdayPartyTalk x2
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x2
        // Async call: Sekai.Mysekai.MysekaiUtility.HideMysekaiMultiplayUI x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetTalkEnabled x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x2
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.GetSiteEnvironmentId x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: Sekai.Service.MysekaiSystemFixtureActionService..ctor x1
        // Async call: Sekai.Service.MysekaiSystemFixtureActionService.ExecuteAPI x1
        // Async call: Sekai.SoundManager.GetCurrentBGMName x1
        // Async call: Sekai.UserDataManager.IsActionedSystemFixture x1
        // Async call: System.Action..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Delegate.Remove x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Generated implementations: 2, 17144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask FadeInAsync(float fadeTime)
    {
        // Async MoveNext: 1280 bytes, 72 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.BirthdayPartyPresenter.<>c__DisplayClass43_0..ctor x1
        // Async call: Sekai.ScreenManager.FadeIn x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 4, 1312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask FadeOutAsync(float fadeTime)
    {
        // Async MoveNext: 1280 bytes, 72 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.BirthdayPartyPresenter.<>c__DisplayClass44_0..ctor x1
        // Async call: Sekai.ScreenManager.FadeOut x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 4, 1312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private float GetFixtureAngle()
    {
        if (x0 == 0) goto B3;
        _ = Mysekai.FixtureController.FixtureDirection;
        // cmp w0, #4
        if (ArmCondition.HS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void HideCharacterTalkIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetEnableTalkIcon);

    B6:
        UnresolvedCall();
    }

    private void Initialize(int masterBirthdayPartyId, FixtureController targetFixture)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterBirthdayParty(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B27:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B29:
        if (w8 == 0) goto B24;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        goto B37;

    B11:
        if (x8 == 0) goto B26;
        UnresolvedCall();
        goto B14;

    B13:
        UnresolvedCall();

    B14:
        System.String.Format(/* … */);
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B16:
        if (w8 == 0) goto B40;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:

    B37:
        CP.LogUtility.LogError(/* … */);
        return;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B26:
        UnresolvedCall();
    }

    private bool IsEnableClickBackKey()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #2
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool IsExecutable(MysekaiUniqueID fixtureUid, out MasterBirthdayParty masterBirthDayParty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        Mysekai.FixtureManager.GetFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B34;
        _ = Mysekai.FixtureController.FixtureId;
        if (x20 == 0) goto B34;
        MasterDataManager.GetMasterSystemFixtureByFixtureId(/* … */);
        if (x0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterBirthdayParty(/* … */);
        if (x0 == 0) goto B17;
        UnresolvedCall();
        return Result();

    B9:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B11:
        if (w8 == 0) goto B28;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        goto B25;

    B17:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B19:
        if (w8 == 0) goto B32;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:

    B25:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        return Result();

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B34:
        UnresolvedCall();
    }

    private void OnBackKeyForBirthday()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnCancel()
    {
        return;
    }

    private UniTask OnClickBackButton()
    {
        // Async MoveNext: 1424 bytes, 83 blocks, 33 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.BirthdayPartyPresenter.IsEnableClickBackKey x1
        // Async call: Sekai.BirthdayPartyPresenter.ShowCloseBirthdayConfirmDialog x1
        // Async call: Sekai.BirthdayPartyPresenter.UpdateUI x1
        // Async call: Sekai.Mysekai.GameStateManager.GetContext<object> x1
        // Async call: Sekai.Mysekai.MysekaiBirthdayPartyContext.SetAfterClosedStateType x1
        // Generated implementations: 2, 1436 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask OnEndFadeOutCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B26;
        Mysekai.NPCAvatarPresenter.Show(/* … */);
        BirthdayPartyPresenter.PutCharacterBesideFixture(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B10:
        if (w8 == 0) goto B16;

    B11:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B17;
        goto B26;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B14:
        if (x20 == 0) goto B26;
        ScreenLayerMysekaiHome.HideUI(/* … */);
        if (w8 != 0) goto B11;

    B16:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;

    B17:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B23;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B21:
        if (x20 == 0) goto B26;
        Mysekai.ScreenLayerMysekaiMyRoom.HideUI(/* … */);

    B23:
        BirthdayPartyPresenter.PutAndLookPlayerBesideFixture(/* … */);
        if (w8 == 0) goto B25;
        return Result();

    B25:
        UnresolvedCall();
        return Result();

    B26:
        UnresolvedCall();
    }

    private void OnErrorDisconnected()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.OpenErrorDialog);

    B4:
        UnresolvedCall();
    }

    private UniTask OnStartFadeInCallBack()
    {
        // Async MoveNext: 972 bytes, 61 blocks, 25 conditional branches.
        // Async call: Sekai.BirthdayPartyPresenter.CreateBirthdayCharacter x1
        // Async call: Sekai.BirthdayPartyPresenter.DestroyCharacters x1
        // Async call: Sekai.BirthdayPartyPresenter.DownloadVoiceAsync x1
        // Generated implementations: 2, 984 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayCutSceneAsync(Func<UniTask> onStartFadeInCallBack, Func<UniTask> onEndFadeOutCallback)
    {
        // Async MoveNext: 1308 bytes, 90 blocks, 34 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiBirthdayCutSceneByExternalId x1
        // Async call: Sekai.Mysekai.CutSceneExecutor.PlayAsync x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Generated implementations: 2, 1320 bytes total.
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

    private void PutAndLookPlayerBesideFixture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = Mysekai.FixtureController.GlobalPosition;
        BirthdayPartyPresenter.GetFixtureAngle(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B8;
        Mysekai.PlayerAvatarView.ForceSetPosition(/* … */);
        if (x0 == 0) goto B8;
        _ = Mysekai.FixtureController.GlobalPosition;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.LookAt);

    B8:
        UnresolvedCall();
    }

    private void PutCharacterBesideFixture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        _ = Mysekai.FixtureController.GlobalPosition;
        BirthdayPartyPresenter.GetFixtureAngle(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.NPCAvatarPresenter.ForceSetPosition(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B26;
        _ = Mysekai.NPCAvatarPresenter.CurrentSiteType;
        // cmp w21, w0
        if (ArmCondition.EQ) goto B10;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B26;
        Mysekai.NPCAvatarPresenter.UpdateCurrentSiteType(/* … */);

    B10:
        if (x0 == 0) goto B26;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Quaternion.LookRotation(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetLocalRotation);

    B14:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        TailCall(CP.LogUtility.LogError);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B26:
        UnresolvedCall();
    }

    private void RegisterBackKeyProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B14;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B14:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B10;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B12;

    B10:
        UnresolvedCall();

    B11:

    B12:
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    private UniTask RemoveCharactersActionButton()
    {
        // Async MoveNext: 1332 bytes, 88 blocks, 34 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.ObjectCollisionManager.RemoveCollisionObject x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 3, 1476 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ResetBackKeyProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B30;
        goto B29;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;

    B30:
        UnresolvedCall();
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B29;
        if (w8 == 0) goto B16;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B28;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;
        goto B28;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B23:
        if (x19 == 0) goto B29;
        TailCall(Sekai.ScreenLayerMysekaiHome.RegisterBackKeyProcess);

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B26:
        if (x19 == 0) goto B29;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiMyRoom.RegisterBackKeyProcess);

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    private UniTask RestoreCharacters()
    {
        // Async MoveNext: 2264 bytes, 138 blocks, 51 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.TimeoutController..ctor x1
        // Async call: Cysharp.Threading.Tasks.TimeoutController.Dispose x1
        // Async call: Cysharp.Threading.Tasks.TimeoutController.Timeout x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.OpenErrorDialog x1
        // Async call: Sekai.Mysekai.SceneMysekai.RestoreNpcAsync x1
        // Async call: Sekai.SceneManager.GetActiveSceneComponent<object> x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 2276 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetCharacterCantTalkState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetTalkEnabled);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void SetCharacterWaitTalkObjective(int seq)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterBirthdayScenario(/* … */);
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B19;
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B11:
        if (w8 == 0) goto B33;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.LogError(/* … */);

    B17:
        Mysekai.NPCAvatarPresenter.SetBirthdayLua(/* … */);
        Mysekai.NPCAvatarPresenter.ForceUpdateBirthdayWaitTalk(/* … */);
        Mysekai.NPCAvatarPresenter.SetImmediatelyExecuteNextObjective(/* … */);

    B18:
        return;

    B19:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B21:
        if (w8 == 0) goto B29;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        TailCall(CP.LogUtility.LogError);

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B35:
        UnresolvedCall();
    }

    private UniTask<bool> ShowAfterSecondTimeConfirmDialog()
    {
        // Async MoveNext: 1656 bytes, 82 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.BirthdayPartyPresenter.<>c__DisplayClass19_0..ctor x1
        // Async call: Sekai.Common2ButtonDialog.SetWordingText x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 5, 1780 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowCharacterEndMotion()
    {
        // Async MoveNext: 2156 bytes, 116 blocks, 46 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAssetAsync<object> x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeAnimation x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeEyePattern x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeLipSyncPattern x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 2216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ShowCharacterTalkIcon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B34;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B34;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (x20 == 0) goto B34;
        ScreenLayerMysekaiHome.GetCurrentActionButtonType(/* … */);
        // cmp w0, #1
        if (w8 != 0) goto B14;
        goto B13;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B12:
        if (w8 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B34;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;
        goto B21;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B19:
        if (x20 == 0) goto B34;
        Mysekai.ScreenLayerMysekaiMyRoom.GetCurrentActionButtonType(/* … */);
        // cmp w0, #1

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B33;
        Mysekai.NPCAvatarPresenter.SetEnableTalkIcon(/* … */);
        if (w23 == 0) goto B33;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B34;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B30:
        if (x20 == 0) goto B34;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.InvisibleTalkIcon);

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;

    B33:
        return;

    B34:
        UnresolvedCall();
    }

    private UniTask<bool> ShowCloseBirthdayConfirmDialog()
    {
        // Async MoveNext: 1444 bytes, 69 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.BirthdayPartyPresenter.<>c__DisplayClass31_0..ctor x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 5, 1568 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> ShowConfirmDialog(bool isActioned)
    {
        // Async MoveNext: 944 bytes, 46 blocks, 14 conditional branches.
        // Async call: Sekai.BirthdayPartyPresenter.ShowAfterSecondTimeConfirmDialog x1
        // Async call: Sekai.BirthdayPartyPresenter.ShowFirstConfirmDialog x1
        // Generated implementations: 2, 1036 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> ShowFirstConfirmDialog()
    {
        // Async MoveNext: 1656 bytes, 82 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.BirthdayPartyPresenter.<>c__DisplayClass20_0..ctor x1
        // Async call: Sekai.Common2ButtonDialog.SetWordingText x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 5, 1780 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask UpdateUI()
    {
        // Async MoveNext: 1508 bytes, 100 blocks, 39 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiMyRoom.UpdateUI x1
        // Async call: Sekai.ScreenLayerMysekaiHome.UpdateUI x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 3, 1652 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask WaitCharacterTalk()
    {
        // Async MoveNext: 1904 bytes, 116 blocks, 45 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.BirthdayPartyPresenter.HideCharacterTalkIcon x1
        // Async call: Sekai.BirthdayPartyPresenter.<>c__DisplayClass21_0..ctor x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 4, 2004 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask WaitEndBirthdayPartyAsync()
    {
        // Async MoveNext: 1092 bytes, 67 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 3, 1112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
