// Sekai.AreaReleasedWithThumbnailDialog
namespace Sekai;

class AreaReleasedWithThumbnailDialog
{
    public AreaReleasedWithThumbnailDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B5:
        UnresolvedCall();
    }

    protected override void OnClosed()
    {
        if (x0 == 0) goto B2;
        UI.UITextureLoader.Unload(/* … */);
        TailCall(Sekai.DialogBase.OnClosed);

    B2:
        UnresolvedCall();
    }

    private void Setup(int areaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetAreaReleasedThumbnailName(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B6;
        UI.UITextureLoader.Load(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public static void Show(int areaId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B23;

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
        if (x0 == 0) goto B23;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B8:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B10:
        if (w8 == 0) goto B21;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B17:
        if (x20 == 0) goto B23;
        TailCall(Sekai.AreaReleasedWithThumbnailDialog.Setup);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B23:
        UnresolvedCall();
    }

}
