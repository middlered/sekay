// Sekai.CustomProfile.ShapeData
namespace Sekai.CustomProfile;

class ShapeData
{
    public ShapeData()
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

    public ShapeData(ColorShapeContentViewBase content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ObjectData>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

}
