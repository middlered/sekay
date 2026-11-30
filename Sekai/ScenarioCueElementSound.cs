// Sekai.ScenarioCueElementSound
namespace Sekai;

class ScenarioCueElementSound
{
    public ScenarioCueElementSound()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
