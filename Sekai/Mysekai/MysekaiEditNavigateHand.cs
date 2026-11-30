// Sekai.Mysekai.MysekaiEditNavigateHand
namespace Sekai.Mysekai;

class MysekaiEditNavigateHand
{
    public MysekaiEditNavigateHand()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.Transform.set_position);

    B9:
        UnresolvedCall();
    }

}
