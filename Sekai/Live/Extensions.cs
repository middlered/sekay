// Sekai.Live.Extensions
namespace Sekai.Live;

class Extensions
{
    public static Transform FindDeep(Transform self, string name, bool includeInactive = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B12;

    B8:
        UnityEngine.Transform.GetChild(/* … */);
        Live.Extensions.FindDeep(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        _ = UnityEngine.Transform.childCount;
        // cmp w22, w0
        if (ArmCondition.LT) goto B8;

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

}
