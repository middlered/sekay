// Sekai.UIPartsThumbnailDialogCell
namespace Sekai;

class UIPartsThumbnailDialogCell
{
    public UIPartsThumbnailDialogCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterResourceBox box, bool isDouble = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B28;
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B6;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        goto B9;

    B17:
        if (x8 == 0) goto B28;
        if (w9 == 0) goto B29;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (w21 == 0) goto B24;
        if (x8 == 0) goto B28;
        if (w9 == 0) goto B29;
        if (x8 == 0) goto B28;
        // cmp w8, #0x1a
        goto B25;

    B24:

    B25:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        TailCall(UnityEngine.GameObject.SetActive);

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    public void Setup(ResourceBoxDetail detail, bool isDouble = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x22 == 0) goto B9;
        CallIndirect(x9);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (w20 == 0) goto B6;
        if (x21 == 0) goto B9;
        _ = UserResource.ResourceType;
        // cmp w0, #0x1a

    B6:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    private void SetupDouble(bool isDouble)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
