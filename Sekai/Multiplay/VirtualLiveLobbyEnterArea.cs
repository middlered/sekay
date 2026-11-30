// Sekai.Multiplay.VirtualLiveLobbyEnterArea
namespace Sekai.Multiplay;

class VirtualLiveLobbyEnterArea
{
    public VirtualLiveLobbyEnterArea()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool JudgeEnterArea(Transform playerTransform)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B5:
        if (w8 == 0) goto B23;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);
        goto B20;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        if (x20 == 0) goto B26;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.position;
        if (w8 == 0) goto B24;
        if (w8 == 0) goto B25;

    B17:
        // fcmp s0, s1
        if (ArmCondition.LS) goto B19;
        goto B20;

    B19:
        // cmp w8, #0

    B20:
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B23:
        UnresolvedCall();
        goto B6;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B25:
        UnresolvedCall();
        goto B17;

    B26:
        UnresolvedCall();
    }

    public bool get_IsActive()
    {
        return Result();
    }

    public void set_IsActive(bool value)
    {
        return;
    }

}
