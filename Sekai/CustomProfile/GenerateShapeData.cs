// Sekai.CustomProfile.GenerateShapeData
namespace Sekai.CustomProfile;

class GenerateShapeData
{
    public GenerateShapeData()
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public GenerateShapeData(ShapeContentView view)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public GenerateShapeData(ShapeData data)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public GenerateShapeData(int id, int colorId, int outlineColorId, float alpha, float outlineAlpha, float outlineSize)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public bool Equals(GenerateShapeData other)
    {
        if (x1 == 0) goto B10;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s0, s1
        // fcmp s2, s0
        // fcmp s2, s1
        if (ArmCondition.PL) goto B9;
        // fcmp s3, s4
        // fcmp s3, s0
        // fcmp s1, s3
        if (ArmCondition.PL) goto B9;
        // fcmp s3, s4
        // fcmp s3, s0
        // fcmp s1, s0
        return Result();

    B9:
        return Result();

    B10:
        return Result();
    }

}
