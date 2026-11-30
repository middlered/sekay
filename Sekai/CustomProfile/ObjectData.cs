// Sekai.CustomProfile.ObjectData
namespace Sekai.CustomProfile;

class ObjectData
{
    public ObjectData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public ObjectData(ProfileContentViewBase content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.localPosition;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.localScale;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.rotation;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = CustomProfile.ProfileContentViewBase.Layer;
        _ = CustomProfile.ProfileContentViewBase.Visible;
        return Result();

    B7:
        UnresolvedCall();
    }

}
