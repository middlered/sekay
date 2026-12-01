// Sekai.AnotherVocalArchiveDialog
namespace Sekai;

class AnotherVocalArchiveDialog
{
    public AnotherVocalArchiveDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public override void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        DialogBase.Close(/* … */);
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

    private UniTask RefreshLayoutGroup()
    {
        // Async MoveNext: 1024 bytes, 64 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 2, 1036 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(int musicId, int vocalId, bool isLockItem)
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
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicVocalModel>(/* … */);
        UnresolvedCall();
        AnotherVocalArchiveDialog.UpdateItemInfo(/* … */);
        if (x0 == 0) goto B23;
        _ = MasterMusicVocalModel.AssetBundleName;
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        AssetBundleNames.GetMusicShortName(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        _ = MasterMusicVocalModel.AssetBundleName;
        AssetBundleNames.GetMusicShortFileName(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B23;
        SoundManager.LoadSoundBundleAsync(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        MusicUtility.GetJacketVariableResourceInfo(/* … */);
        if (w9 == 0) goto B30;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B14:
        if (x21 != 0) goto B19;
        goto B20;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B17:
        if (x0 == 0) goto B23;
        UI.UITextureLoader.Load(/* … */);
        if (x21 == 0) goto B20;

    B19:
        _ = MasterMusicAll.ArtistName;
        if (x0 != 0) goto B21;

    B20:

    B21:
        if (x19 == 0) goto B23;
        TailJumpIndirect(x3);

    B23:
        UnresolvedCall();
    }

    private void UpdateItemInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        MusicUtility.GetVocalOrHyphenText(/* … */);
        if (x20 == 0) goto B11;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B11:
        UnresolvedCall();
    }

}
