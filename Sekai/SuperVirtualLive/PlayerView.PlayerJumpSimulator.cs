// Sekai.SuperVirtualLive.PlayerView.PlayerJumpSimulator
namespace Sekai.SuperVirtualLive;

class PlayerView.PlayerJumpSimulator
{
    public PlayerJumpSimulator()
    {
        TailCall(System.Object..ctor);
    }

    public void Activate(float maxHeight, float powerMin, float powerMax, float gravity, bool isInfinite, bool isShared)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B4;
        goto B5;

    B4:

    B5:
        return;
    }

    private float GetJumpPower(float power)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B7;
        if ((w9 & (1UL << 0)) != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        if (w8 == 0) goto B9;
        goto B10;

    B7:
        if ((w9 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B9:

    B10:
        // fcmp s8, s1
        // fcmp s8, #0.0
        return Result();
    }

    public void Inactivate()
    {
        return;
    }

    public bool Jump(float power, bool isForce = false)
    {
        if (w8 == 0) goto B10;
        if (w8 == 0) goto B9;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        if (w8 == 0) goto B13;
        goto B14;

    B9:
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B2;

    B10:
        return Result();

    B11:
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B13:

    B14:
        // fcmp s8, s1
        // fcmp s8, #0.0
        return Result();
    }

    public void SetOnGround(Action onGround)
    {
        TailCall(Unresolved);
    }

    public float UpdateJump()
    {
        _ = UnityEngine.Time.deltaTime;
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        goto B5;

    B4:

    B5:
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 == 0) goto B22;
        // fcmp s8, s0
        if (ArmCondition.LT) goto B11;

    B10:

    B11:
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 == 0) goto B16;
        goto B17;

    B16:

    B17:
        // fcmp s8, s0
        // fcmp s8, #0.0
        // fcmp s1, #0.0
        if (ArmCondition.NE) goto B21;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        if (x20 == 0) goto B21;
        CallIndirect(x8);

    B21:
        return Result();

    B22:
        // fcmp s8, s0
        if (ArmCondition.GE) goto B10;
        goto B11;
    }

    private float get_Gravity()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        return Result();

    B4:
        return Result();
    }

    public bool get_IsGround()
    {
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B2;
        // fcmp s0, #0.0
        return Result();

    B2:
        return Result();
    }

    private float get_MaxHeight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        return Result();

    B4:
        return Result();
    }

    private float get_PowerMax()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        return Result();

    B4:
        return Result();
    }

    private float get_PowerMin()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        return Result();

    B4:
        return Result();
    }

}
