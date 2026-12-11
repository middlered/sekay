// Sekai.AnotherVocalArchiveLockSubWindowDialog
namespace Sekai;

class AnotherVocalArchiveLockSubWindowDialog
{
    public AnotherVocalArchiveLockSubWindowDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        SubWindowDialog.Close(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        SoundManager.UnloadSoundBundle(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        SoundManager.PopBGM(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B8;
        TailCall(Sekai.OutGameController.SetupBeatSync);

    B8:
        UnresolvedCall();
    }

    private void OnClickAnotherVocalButton()
    {
        // Generated implementations: 1, 88 bytes total.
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
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B14;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B14;
        if (w9 == 0) goto B20;
        if (x20 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x20 != 0) goto B24;

    B21:
        if (w10 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        AnotherVocalArchiveLockSubWindowDialog.SetTransitionTypeAreaShop(/* … */);
        CallIndirect(x9);
        return;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private void OnFinishedLoadBGM(bool isSuccess)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PushBGM);

    B4:
        UnresolvedCall();
    }

    private void SetTransitionTypeAreaShop(MenuScreenType type, int areaId, int shopId, object commonValue)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.ChangeUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Utility.ScreenUtility.RunWhenHomeActiveAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B9:
        UnresolvedCall();
    }

    public void Setup(int musicId, int vocalId)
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
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicVocalModel>(/* … */);
        UnresolvedCall();
        AnotherVocalArchiveLockSubWindowDialog.UpdateItemInfo(/* … */);
        if (x0 == 0) goto B19;
        _ = MasterMusicVocalModel.AssetBundleName;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        AssetBundleNames.GetMusicShortName(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = MasterMusicVocalModel.AssetBundleName;
        AssetBundleNames.GetMusicShortFileName(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B19;
        SoundManager.LoadSoundBundleAsync(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        MusicUtility.GetJacketVariableResourceInfo(/* … */);
        if (w9 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B18;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B16:
        if (x0 == 0) goto B19;
        UI.UITextureLoader.Load(/* … */);

    B18:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B19:
        UnresolvedCall();
    }

    private void UpdateItemInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        MusicUtility.GetVocalOrHyphenText(/* … */);
        if (x20 == 0) goto B9;
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

}
