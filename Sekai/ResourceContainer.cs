// Sekai.ResourceContainer
namespace Sekai;

class ResourceContainer
{
    public ResourceContainer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public Object GetResource(int index)
    {
        if ((w1 & (1UL << 31)) != 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w9, w1
        if (ArmCondition.GE) goto B4;
        return Result();

    B4:
        if (ArmCondition.LS) goto B7;

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public Object GetResource(string resourceName)
    {
        if (x21 == 0) goto B6;
        // cmp x8, #0
        // ccmp w8, #1, #8, ne
        if (ArmCondition.LT) goto B6;

    B3:
        if (x20 == 0) goto B8;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        // cmp w22, w8
        if (ArmCondition.LT) goto B3;

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void RemoveReferences()
    {
        TailCall(Unresolved);
    }

    public virtual void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B4;
        // cmp x8, #0
        // ccmp w8, #1, #8, ne
        if (ArmCondition.GE) goto B5;

    B4:
        TailCall(Unresolved);

    B5:
        goto B7;

    B6:
        // cmp x22, x8
        if (ArmCondition.GE) goto B4;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        UnityEngine.Resources.UnloadAsset(/* … */);
        goto B6;
        goto B13;
        goto B13;

    B13:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogException(/* … */);
        goto B4;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

}
