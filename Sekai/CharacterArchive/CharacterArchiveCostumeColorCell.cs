// Sekai.CharacterArchive.CharacterArchiveCostumeColorCell
namespace Sekai.CharacterArchive;

class CharacterArchiveCostumeColorCell
{
    public CharacterArchiveCostumeColorCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask CreateThumbnail(UserResource ur)
    {
        // Async MoveNext: 412 bytes, 19 blocks, 8 conditional branches.
        // Async call: Sekai.UserResourceFactory.CreateThumbnail x1
        // Generated implementations: 2, 424 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnClick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void SetActiveThumbnail(bool flag)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Setup(CharacterArchiveCostumeColorCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B4:
        UnresolvedCall();
        if (x19 == 0) goto B27;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B7:
        if (x0 == 0) goto B24;
        _ = MasterCostume3DDataModel.Id;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B16;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleNames.GetCostumeThumbnailName(/* … */);
        AssetBundleNames.GetCostumeThumbnailFileName(/* … */);
        if (x21 == 0) goto B24;
        CallIndirect(x9);

    B16:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B24;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);

    B27:
        return;

    B24:
        UnresolvedCall();
    }

    public CustomBookButton get_Button()
    {
        return Result();
    }

    public CharacterArchiveCostumeColorCell.ViewData get_Data()
    {
        return Result();
    }

    public void set_Data(CharacterArchiveCostumeColorCell.ViewData value)
    {
        TailCall(Unresolved);
    }

}
