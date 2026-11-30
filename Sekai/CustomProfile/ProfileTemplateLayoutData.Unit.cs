// Sekai.CustomProfile.ProfileTemplateLayoutData.Unit
namespace Sekai.CustomProfile;

class ProfileTemplateLayoutData.Unit
{
    public Unit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ProfileCardData>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public Unit(ProfileCardData card, string thumbnail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
