// Sekai.CustomProfile.GenerateIconShapeData
namespace Sekai.CustomProfile;

class GenerateIconShapeData
{
    public GenerateIconShapeData()
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public GenerateIconShapeData(IconShapeContentView view)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B3;
        _ = CustomProfile.IconShapeContentView.MainAlpha;
        return Result();

    B3:
        UnresolvedCall();
    }

    public GenerateIconShapeData(IconShapeData data)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public GenerateIconShapeData(int id, int colorId, float alpha)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public bool Equals(GenerateIconShapeData other)
    {
        if (x1 == 0) goto B6;
        // cmp w8, w9
        if (ArmCondition.NE) goto B6;
        // cmp w8, w9
        if (ArmCondition.NE) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        return Result();

    B6:
        return Result();
    }

}
