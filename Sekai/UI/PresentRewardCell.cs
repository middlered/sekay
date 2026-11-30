// Sekai.UI.PresentRewardCell
namespace Sekai.UI;

class PresentRewardCell
{
    public PresentRewardCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public virtual void Initialize()
    {
        return;
    }

    public void Setup(UserPresentData userPresent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B11;
        UIPartsThumbnail.Stretch(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LE) goto B8;
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B9;

    B8:

    B9:
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        System.String.Concat(/* … */);
        if (x0 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public bool get_Enable()
    {
        return Result();
    }

    private void set_Enable(bool value)
    {
        return;
    }

}
