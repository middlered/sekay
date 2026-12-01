// Sekai.CustomProfile.GenerateShapeData
namespace Sekai.CustomProfile;

class GenerateShapeData
{
    public GenerateShapeData()
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public GenerateShapeData(ColorShapeContentViewBase view)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        _ = CustomProfile.ColorShapeContentViewBase.MainAlpha;
        _ = CustomProfile.ColorShapeContentViewBase.OutlineAlpha;
        _ = CustomProfile.ColorShapeContentViewBase.OutlineSize;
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
        if (x1 == 0) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s0, s1
        // fcmp s2, s0
        // fcmp s2, s1
        if (ArmCondition.PL) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s1, s2
        // fcmp s1, s0
        // fcmp s1, s0
        if (ArmCondition.PL) goto B9;
        TailCall(Unresolved);

    B9:
        return Result();
    }

}
