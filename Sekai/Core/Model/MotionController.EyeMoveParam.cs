// Sekai.Core.Model.MotionController.EyeMoveParam
namespace Sekai.Core.Model;

class MotionController.EyeMoveParam
{
    public EyeMoveParam()
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public void CalcMoveLimit(in Vector2 src, out Vector2 dest)
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B11:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        goto B14;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B13:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;

    B6:
        // fcmp s1, s0
        if (ArmCondition.PL) goto B15;

    B14:
        goto B7;

    B15:

    B7:
        return;
    }

    public void ChangeFace(string name)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B5;
        goto B8;

    B5:
        // fcmp s0, s1
        if (ArmCondition.NE) goto B7;
        if (w8 == 0) goto B9;

    B7:

    B8:

    B9:
        return;
    }

    private void ChangeLimit(float value, float time)
    {
        return;
    }

    public void Update()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B3;
        goto B8;

    B3:

    B8:

    B9:
        return;
    }

    public bool get_EyeMoveLimitEnabled()
    {
        return Result();
    }

    public Dictionary<string, MotionController.EyeMoveParam.FacialSetting> get_FacialSettingList()
    {
        return Result();
    }

    public float get_LimitValue()
    {
        return Result();
    }

    public void set_EyeMoveLimitEnabled(bool value)
    {
        return;
    }

    public void set_FacialSettingList(Dictionary<string, MotionController.EyeMoveParam.FacialSetting> value)
    {
        TailCall(Unresolved);
    }

}
