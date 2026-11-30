// Sekai.CharacterArchiveStampLockSubWindowDialog
namespace Sekai;

class CharacterArchiveStampLockSubWindowDialog
{
    public CharacterArchiveStampLockSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private void OnDownloadFinish(AssetManager.BundleElement el)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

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

    public void Setup(CharacterArchiveStampCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        AssetManager.LoadAssetBundleAndDownload(/* … */);
        if (x0 == 0) goto B9;
        _ = MasterStampModel.Name;
        if (x21 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        _ = MasterStampModel.Description;
        if (x19 == 0) goto B9;
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

}
