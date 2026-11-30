// Sekai.Mysekai.CharacterBand
namespace Sekai.Mysekai;

class CharacterBand
{
    public CharacterBand()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int[] characterUnitIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        // cmp w24, #1
        if (ArmCondition.LT) goto B9;

    B5:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.CharacterBandIcon.Setup(/* … */);
        // cmp x25, x8
        if (ArmCondition.LT) goto B5;

    B9:
        if (x0 == 0) goto B11;
        // cmp x8, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

}
