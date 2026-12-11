// Sekai.StoryUnlockDialog
namespace Sekai;

class StoryUnlockDialog
{
    public StoryUnlockDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    private void OnDownloadFinish(AssetManager.BundleElement el)
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;

    B12:
        return;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B2:
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        if (x1 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;

    B6:
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public override void Open()
    {
        return;
    }

    public override void OpenFromChain()
    {
        TailCall(Sekai.DialogBase.Open);
    }

    public void Setup(EventStoryEpisode episode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B12;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetEventStoryEpisodeImageName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B13;
        AssetManager.LoadAssetBundleAndDownload(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B9:
        return;

    B10:
        UnresolvedCall();
        goto B29;

    B11:
        UnresolvedCall();
        goto B29;

    B12:
        UnresolvedCall();
        goto B29;

    B13:
        UnresolvedCall();
        goto B29;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogException(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B27:
        TailCall(Sekai.DialogBase.Open);

    B28:
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(EventStoryEpisode episode, DialogBase.OpenSE se)
    {
        TailCall(Sekai.StoryUnlockDialog.Setup);
    }

    public void Setup(MasterPairStoryEpisode episode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B12;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetEventStoryEpisodeImageName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B13;
        AssetManager.LoadAssetBundleAndDownload(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B9:
        return;

    B10:
        UnresolvedCall();
        goto B29;

    B11:
        UnresolvedCall();
        goto B29;

    B12:
        UnresolvedCall();
        goto B29;

    B13:
        UnresolvedCall();
        goto B29;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogException(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B27:
        TailCall(Sekai.DialogBase.Open);

    B28:
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(MasterPairStoryEpisode episode, DialogBase.OpenSE se)
    {
        TailCall(Sekai.StoryUnlockDialog.Setup);
    }

    public void Setup(MasterUnitStoryEpisode episode)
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B21;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterUnitStory(/* … */);
        if (x0 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B24;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetStoryEpisodeImageName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B27;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B54:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B55:
        DialogBase.Open(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B52;

    B20:
        UnresolvedCall();
        goto B52;

    B21:
        UnresolvedCall();
        goto B52;

    B22:
        UnresolvedCall();
        goto B52;

    B23:
        UnresolvedCall();
        goto B52;

    B24:
        UnresolvedCall();
        goto B52;

    B25:
        UnresolvedCall();
        goto B52;

    B26:
        UnresolvedCall();
        goto B52;

    B27:
        UnresolvedCall();
        goto B52;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        CP.LogUtility.LogException(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B55;
        goto B17;

    B51:
        UnresolvedCall();
        UnresolvedCall();

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(MasterUnitStoryEpisode episode, DialogBase.OpenSE se)
    {
        TailCall(Sekai.StoryUnlockDialog.Setup);
    }

    // Generated implementations without a unique parent method: 1.
}
