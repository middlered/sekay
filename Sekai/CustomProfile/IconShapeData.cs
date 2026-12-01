// Sekai.CustomProfile.IconShapeData
namespace Sekai.CustomProfile;

class IconShapeData
{
    public IconShapeData()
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

    public IconShapeData(IconShapeContentView content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ObjectData>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        return Result();

    B5:
        UnresolvedCall();
    }

}
