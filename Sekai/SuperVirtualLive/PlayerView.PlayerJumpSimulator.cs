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
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) == 0) goto B4;
        goto B14;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B4:
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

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
        if (w8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B2;
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B2;
        return Result();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B23;

    B19:
        return Result();

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B23:
        goto B14;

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
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B4:

    B5:
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B9;
        // fcmp s8, s0
        if (ArmCondition.GE) goto B10;
        goto B29;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B15:
        goto B17;

    B9:
        // fcmp s8, s0
        if (ArmCondition.LT) goto B29;

    B10:

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B15;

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
    }

    private float get_Gravity()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B4;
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
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        return Result();
    }

    private float get_PowerMax()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        return Result();
    }

    private float get_PowerMin()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        return Result();
    }

}
