// Sekai.Mysekai.HouseView
namespace Sekai.Mysekai;

class HouseView
{
    static HouseView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        return Result();
    }

    public HouseView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddIgnoreSe(string seName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B7:
        UnresolvedCall();
    }

    public void AttachComponents(Transform insideDoorTransform, Transform outsideDoorTransform, Animator animator)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private static float CalculateDistance(Vector3 p, Vector3 min, Vector3 max)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s13, s12
        if (ArmCondition.LS) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        goto B7;

    B6:

    B7:
        return Result();
    }

    private bool CanPlayHouseDoorSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B9;
        if (w8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B8;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #0xd
        if (ArmCondition.NE) goto B8;

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public void ClearIgnoreSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear);

    B4:
        return;
    }

    public Vector3 GetBoxCollider2DCenter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        goto B16;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B18;

    B8:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Transform.position;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Transform.position;
        goto B16;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B15:

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public Vector2 GetBoxCollider2DSize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public void OnPlayHouseSE(string seName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B14;
        if (w8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B13;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #0xd
        if (ArmCondition.NE) goto B13;

    B9:
        if (x0 == 0) goto B11;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.PlaySEOneShot(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B25;

    B15:
        UnresolvedCall();
        goto B25;
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TailCall(CP.LogUtility.LogException);

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask PlayAnimationAsync(string stateName, CancellationToken ct)
    {
        // Async MoveNext: 1700 bytes, 104 blocks, 39 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Animator.GetCurrentAnimatorStateInfo x1
        // Async call: UnityEngine.Animator.Play x1
        // Async call: UnityEngine.AnimatorStateInfo.get_length x2
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 1712 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static float Remap(float x, float a, float b, float c, float d)
    {
        return Result();
    }

    public void RemoveIgnoreSe(string seName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public UniTask ResetAnimation()
    {
        // Async MoveNext: 748 bytes, 42 blocks, 15 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Extensions.AnimatorExtensions.Skip x1
        // Async call: UnityEngine.Animator.Update x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 760 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ResetHouseDither()
    {
        _ = Mysekai.HouseView.Materials;
        if (x0 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;

    B3:
        Mysekai.MysekaiMaterialExtension.SetDitherAlpha(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B3;

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void SetAnimationTrigger(string trigger)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Animator.SetTrigger);

    B5:
        UnresolvedCall();
    }

    private void SetHouseDither(float fadeValue)
    {
        _ = Mysekai.HouseView.Materials;
        if (x0 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;

    B3:
        Mysekai.MysekaiMaterialExtension.SetDitherAlpha(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B3;

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void UpdateDitherAlpha(Camera cam)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;
        if (w8 == 0) goto B11;

    B6:
        if (w8 == 0) goto B12;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B8:
        if (x0 != 0) goto B16;
        goto B29;

    B10:
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B13:
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B16:
        _ = UnityEngine.Renderer.localBounds;
        if (x21 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.worldToLocalMatrix;
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        Mysekai.HouseView.CalculateDistance(/* … */);
        if (x8 == 0) goto B29;
        // fcmp s2, s3
        // fcmp s0, #0.0
        _ = Mysekai.HouseView.Materials;
        if (x0 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;

    B27:
        Mysekai.MysekaiMaterialExtension.SetDitherAlpha(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B27;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public Transform get_InsideDoorActionPoint()
    {
        return Result();
    }

    public Material[] get_Materials()
    {
        // Generated implementations: 2, 132 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (x8 == 0) goto B23;

    B21:
        return Result();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B21;

    B23:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        if (x21 != 0) goto B24;
        goto B15;

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public Transform get_OutsideDoorActionPoint()
    {
        return Result();
    }

    public void set_InsideDoorActionPoint(Transform value)
    {
        TailCall(Unresolved);
    }

    public void set_OutsideDoorActionPoint(Transform value)
    {
        TailCall(Unresolved);
    }

}
