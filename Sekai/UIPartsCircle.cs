// Sekai.UIPartsCircle
namespace Sekai;

class UIPartsCircle
{
    public UIPartsCircle()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetUp(Color color)
    {
        if (x19 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Renderer.material;
        if (x0 == 0) goto B7;
        UnityEngine.Material.set_color(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s1, s0
        if (ArmCondition.NE) goto B4;

    B3:
        return;

    B4:
        if (x21 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B3;
        goto B17;

    B7:
        // cmp w22, w8
        if (ArmCondition.GE) goto B3;

    B17:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Renderer.materials;
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B12:
        if (x0 == 0) goto B15;
        UnityEngine.Material.SetColor(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B12;
        goto B7;

    B15:
        UnresolvedCall();
    }

}
