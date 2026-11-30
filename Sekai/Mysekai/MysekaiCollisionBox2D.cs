// Sekai.Mysekai.MysekaiCollisionBox2D
namespace Sekai.Mysekai;

class MysekaiCollisionBox2D
{
    public MysekaiCollisionBox2D()
    {
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public MysekaiCollisionBox2D(Vector2 center, Vector2 halfExtend, float rotation)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public MysekaiCollisionBox2D(Vector3 center, Vector2 halfExtend, float rotation)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    private LineSegment2D GetOrientedRectangleEdge(Direction dir)
    {
        // cmp w1, #3
        if (ArmCondition.HI) goto B3;
        TailJumpIndirect(x10);
        goto B8;

    B3:
        goto B7;
        goto B8;
        goto B8;

    B7:

    B8:
        UnresolvedCall();
        return Result();
    }

    private ValueTuple<float, float> GetProjectSegment(LineSegment2D segment, Vector2 axis)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s0, s1
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    private Vector2 GetRotateVector(Vector2 vec)
    {
        UnresolvedCall();
        return Result();
    }

    public bool IsOrientedRectangleCollide(MysekaiCollisionBox2D other)
    {
        UnresolvedCall();
        Mysekai.MysekaiCollisionBox2D.IsSeparatingAxisForOrientedRectangle(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
        Mysekai.MysekaiCollisionBox2D.IsSeparatingAxisForOrientedRectangle(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        Mysekai.MysekaiCollisionBox2D.IsSeparatingAxisForOrientedRectangle(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
        Mysekai.MysekaiCollisionBox2D.IsSeparatingAxisForOrientedRectangle(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool IsOverlapping(ValueTuple<float, float> axisRange, ValueTuple<float, float> rProjection)
    {
        // fcmp s1, s2
        // fcmp s3, s0
        return Result();
    }

    private bool IsSeparatingAxisForOrientedRectangle(LineSegment2D axis, MysekaiCollisionBox2D collisionBox)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        // fcmp s0, s1
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp s12, s0
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s12
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // fcmp s10, s0
        // fcmp s13, s1
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // fcmp s2, s0
        // fcmp s1, s14
        return Result();

    B10:
        UnresolvedCall();
    }

    public void SetCenter(Vector3 center)
    {
        return;
    }

    public void SetRotation(float rotation)
    {
        return;
    }

    public void SetupHalfExtend(Vector2 halfExtend)
    {
        return;
    }

    public Vector2 get_Center()
    {
        return Result();
    }

    public Vector2 get_HalfExtend()
    {
        return Result();
    }

    public float get_Rotation()
    {
        return Result();
    }

    private void set_Center(Vector2 value)
    {
        return;
    }

    private void set_HalfExtend(Vector2 value)
    {
        return;
    }

    private void set_Rotation(float value)
    {
        return;
    }

}
