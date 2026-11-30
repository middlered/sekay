// Sekai.CustomProfile.ScreenFilterData
namespace Sekai.CustomProfile;

class ScreenFilterData
{
    public ScreenFilterData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ObjectData>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public ScreenFilterData(EffectContentView content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ObjectData>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

}
