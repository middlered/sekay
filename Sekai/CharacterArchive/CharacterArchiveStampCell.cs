// Sekai.CharacterArchive.CharacterArchiveStampCell
namespace Sekai.CharacterArchive;

class CharacterArchiveStampCell
{
    public CharacterArchiveStampCell()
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
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B18;
        if (x1 == 0) goto B10;
        // cmp x9, x8
        if (ArmCondition.NE) goto B19;

    B10:
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 == 0) goto B18;
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if (x20 == 0) goto B18;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public void Setup(CharacterArchiveStampCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B17;
        CallIndirect(x9);
        if (w8 != 0) goto B12;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        AssetManager.AbortDownload(/* … */);

    B12:
        if (x19 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        AssetManager.LoadAssetBundleAndDownload(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public CustomBookButton get_Button()
    {
        return Result();
    }

    public CharacterArchiveStampCell.ViewData get_Data()
    {
        return Result();
    }

    public bool get_LoadFinished()
    {
        return Result();
    }

    public void set_Data(CharacterArchiveStampCell.ViewData value)
    {
        TailCall(Unresolved);
    }

    private void set_LoadFinished(bool value)
    {
        return;
    }

}
