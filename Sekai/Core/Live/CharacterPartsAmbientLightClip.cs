// Sekai.Core.Live.CharacterPartsAmbientLightClip
namespace Sekai.Core.Live;

class CharacterPartsAmbientLightClip
{
    public CharacterPartsAmbientLightClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceColorBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public ReferenceColorBlend get_Color()
    {
        return Result();
    }

    public CharacterPartsAmbientLightClip.BlendMode get_Mode()
    {
        return Result();
    }

    public bool[] get_flags()
    {
        if (x0 == 0) goto B12;
        if (w9 == 0) goto B11;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B11;
        // cmp w9, #2
        if (ArmCondition.LS) goto B11;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B11;
        // cmp w9, #4
        if (ArmCondition.LS) goto B11;
        // cmp w9, #5
        if (ArmCondition.EQ) goto B11;
        // cmp w9, #6
        if (ArmCondition.LS) goto B11;
        // cmp w9, #7
        if (ArmCondition.EQ) goto B11;
        // cmp w9, #8
        if (ArmCondition.LS) goto B11;
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

}
