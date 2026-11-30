// Sekai.CharacterArchive.CharacterArchiveCostumeCell
namespace Sekai.CharacterArchive;

class CharacterArchiveCostumeCell
{
    public CharacterArchiveCostumeCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(CharacterArchiveCostumeCell.ViewData viewData)
    {
        // Generated implementations: 2, 644 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B5:
        return;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UIPartsThumbnail.set_Enabled(/* … */);
        if (x0 == 0) goto B24;
        UIPartsThumbnail.Unload(/* … */);
        if (x0 == 0) goto B24;
        UIPartsThumbnail.ClearTexture(/* … */);
        if (x8 == 0) goto B24;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x21 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        SRF.SRFGameObjectExtensions.SetLayerRecursive(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        AssetBundleNames.GetCostumeThumbnailName(/* … */);
        AssetBundleNames.GetCostumeThumbnailFileName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B24;
        TailJumpIndirect(x7);

    B24:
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
