// Sekai.BaseStampCardContent
namespace Sekai;

class BaseStampCardContent
{
    public BaseStampCardContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(StampCardData data)
    {
        UnresolvedCall();
        TailJumpIndirect(x2);
    }

    public void SetupCardNumber()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterPanelMission(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomTextMesh.SetDefaultFontDB(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomTextMesh.SetDefaultFontDB(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public virtual void SetupContent()
    {
        return;
    }

    protected virtual void SetupCover()
    {
        return;
    }

}
