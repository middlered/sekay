// Sekai.RankLive.Matching.ParticleColorController
namespace Sekai.RankLive.Matching;

class ParticleColorController
{
    public ParticleColorController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetColor(Color color)
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        _ = UnityEngine.ParticleSystem.main;
        UnityEngine.ParticleSystem.MinMaxGradient.op_Implicit(/* … */);
        UnityEngine.ParticleSystem.MainModule.set_startColor(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

}
