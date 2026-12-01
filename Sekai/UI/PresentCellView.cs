// Sekai.UI.PresentCellView
namespace Sekai.UI;

class PresentCellView
{
    public PresentCellView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetCountText(string count)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
    }

    public void SetEnableAdIcon(bool enabled)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetEnableCount(bool enabled)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetExplanation(string explanation)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
    }

    public void SetName(UserResource userResource, string number)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B4:
        UnresolvedCall();
    }

    public void SetName(string name)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
    }

    public void SetReceiveDate(string receiveDate)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
    }

    public void SetThumbnail(UserResource userResource)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        TailCall(Sekai.UIPartsThumbnail.Stretch);

    B13:
        UnresolvedCall();
    }

    public void SetThumbnail(string assetBundleName, string fileName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        TailCall(Sekai.UIPartsThumbnail.Stretch);

    B13:
        UnresolvedCall();
    }

}
