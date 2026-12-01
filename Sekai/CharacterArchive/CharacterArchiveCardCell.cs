// Sekai.CharacterArchive.CharacterArchiveCardCell
namespace Sekai.CharacterArchive;

class CharacterArchiveCardCell
{
    public CharacterArchiveCardCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDownloadFinish(AssetManager.BundleElement el)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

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
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        if (x1 == 0) goto B10;
        // cmp x9, x8
        if (ArmCondition.NE) goto B15;

    B10:
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void Setup(CharacterArchiveCardCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B15;
        CallIndirect(x9);
        if (x19 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        AssetManager.AbortDownload(/* … */);

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B15;
        AssetManager.LoadAssetBundleAndDownload(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        // cmp w8, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public CustomBookButton get_Button()
    {
        return Result();
    }

    public bool get_LoadFinished()
    {
        return Result();
    }

    private void set_LoadFinished(bool value)
    {
        return;
    }

}
