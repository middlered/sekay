// Sekai.Mysekai.MysekaiBGMSelectListCellBase<__Il2CppFullySharedGenericType>
namespace Sekai.Mysekai;

class MysekaiBGMSelectListCellBase<__Il2CppFullySharedGenericType>
{
    protected MysekaiBGMSelectListCellBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        LruAssetCacheHandle<__Il2CppFullySharedGenericType>.IsValid(/* … */);
        if (w0 == 0) goto B9;
        if (x19 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.LruAssetCacheHandle.InternalHandle<__Il2CppFullySharedGenericType>.Dispose);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private UniTask LoadJacket(MysekaiMusicTrackType musicTrackType, string assetBundleName, string fileName)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask LoadMusicJacket(string assetBundleName, string fileName)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask LoadMusicSoundTrackJacket(string assetBundleName, string fileName)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListCellBase<__Il2CppFullySharedGenericType>.Dispose);
    }

    private void OnDisable()
    {
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListCellBase<__Il2CppFullySharedGenericType>.Dispose);
    }

    public virtual void Setup(T cellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        goto B5;

    B4:

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        goto B8;

    B7:

    B8:
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        Mysekai.MysekaiBGMSelectListCellBase<__Il2CppFullySharedGenericType>.SetupJacket(/* … */);
        UnresolvedCall();
        if ((w10 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        // cmp w8, #0
        UnresolvedCall();
        if (x0 == 0) goto B28;
        _ = Mysekai.MysekaiBGMSelectListCellCommonData.ShowsInSetting;
        if (x26 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if ((w10 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        // cmp w8, #0
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x23 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B28;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B29;
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    public virtual void SetupEmpty()
    {
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        UnresolvedCall();
    }

    private void SetupJacket()
    {
        if ((w9 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        goto B3;

    B2:

    B3:
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        goto B6;

    B5:

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if (w9 == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B30;

    B26:
        return;

    B27:
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp x9, x8
        if (ArmCondition.EQ) goto B26;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

}
