// Sekai.MissionDetailCell
namespace Sekai;

class MissionDetailCell
{
    public MissionDetailCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(ResourceBoxDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    public void Setup(int resourceId, string resourceType, int quantity, bool isActiveInterText = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B6;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 == 0) goto B6;
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
    }

}
