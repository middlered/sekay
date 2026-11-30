// Sekai.SpecialTrainingEffect
namespace Sekai;

class SpecialTrainingEffect
{
    public SpecialTrainingEffect()
    {
        TailCall(Sekai.PracticeResultEffectBase..ctor);
    }

    protected override string get_PlayStateName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
