// Sekai.LivePerformance.SekaiAtomResolver
namespace Sekai.LivePerformance;

class SekaiAtomResolver
{
    public SekaiAtomResolver(SekaiAtomResolver.AtomSourceType type)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public CriAtomExAcb GetAcbForPreview(string fileName)
    {
        return Result();
    }

    public float GetBaseVolume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 != 0) goto B9;
        goto B11;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

}
