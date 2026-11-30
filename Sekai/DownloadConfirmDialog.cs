// Sekai.DownloadConfirmDialog
namespace Sekai;

class DownloadConfirmDialog
{
    public DownloadConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void OnClickOK()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B8;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (w0 == 0) goto B5;
        if (x20 == 0) goto B8;
        ApplicationLocalSettings.SaveToStorage(/* … */);
        if (x8 != 0) goto B7;
        goto B8;

    B5:
        if (x20 == 0) goto B8;
        ApplicationLocalSettings.SaveToStorage(/* … */);
        if (x8 == 0) goto B8;

    B7:
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    public void OnSelectDLType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    public void Setup()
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        AssetBundleManager.InitCategoryDownloadInfo(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        _ = AssetBundleManager.TotalDownloadFileSize;
        // cmp x0, #0
        goto B8;

    B7:

    B8:
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        AssetBundleManager.InitCategoryDownloadInfo(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        _ = AssetBundleManager.TotalDownloadFileSize;
        // cmp x0, #0
        if (x20 != 0) goto B14;
        goto B21;

    B13:
        if (x20 == 0) goto B21;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Extensions.ColorExtensions.ToColorCode(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);
        if (x20 == 0) goto B21;
        WordingManager.Get(/* … */);
        Extensions.ColorExtensions.ToColorCode(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    public DownloadSizeType get_Selected()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B11;

    B6:
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.Enum.ToObject(/* … */);
        if (x0 == 0) goto B11;
        // cmp x8, x9
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

}
