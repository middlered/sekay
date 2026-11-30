// Sekai.Core.CharacterSettings
namespace Sekai.Core;

class CharacterSettings
{
    public CharacterSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.CharacterSettings.BlendShapeData>(/* … */);
        if (x20 == 0) goto B19;
        if (x21 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B5:
        if (w8 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.CharacterSettings.BlendShapeData>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.CharacterSettings.BlendShapeData>(/* … */);
        if (x20 == 0) goto B19;
        if (x21 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B12:
        if (w8 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.CharacterSettings.BlendShapeData>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B15:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.ScriptableObject..ctor);

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public CharacterSettings.BlendShapeData[] get_LeftCloseEyeBlendShapeNames()
    {
        return Result();
    }

    public CharacterSettings.BlendShapeData[] get_RightCloseEyeBlendShapeNames()
    {
        return Result();
    }

}
