// Sekai.Mysekai.MysekaiMagicaClothManager
namespace Sekai.Mysekai;

class MysekaiMagicaClothManager
{
    public MysekaiMagicaClothManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    public void RequestReset()
    {
        return;
    }

    public void RequestSuspend(int frame = 1)
    {
        return;
    }

    private void Update()
    {
        TailCall(Sekai.Mysekai.MysekaiMagicaClothManager.UpdateSuspend);
    }

    private void UpdateSuspend()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = MagicaCloth.CreateSingleton<object>.Instance;
        // cmp w20, #0
        if (ArmCondition.LE) goto B6;
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B8;

    B6:
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B8:

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
