// Sekai.Mysekai.DoorSeView
namespace Sekai.Mysekai;

class DoorSeView
{
    public DoorSeView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private bool CanPlayDoorSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B17;
        _ = Mysekai.Site.SiteManager.IsExistInstance;
        if (w0 == 0) goto B17;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B21;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x20 == 0) goto B21;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x20 == 0) goto B21;
        if (x8 == 0) goto B17;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B17:
        return Result();

    B18:
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x19 == 0) goto B21;
        TailCall(UnityEngine.Transform.IsChildOf);

    B21:
        UnresolvedCall();
    }

    private bool ConsumeOpenSeDeclaration()
    {
        return Result();
    }

    private static bool IsSoundBundlePath(string seName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        TailCall(System.String.Contains);

    B6:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.DoorSeView.UnloadSe);
    }

    public void PlayDoorCloseSe(string seName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.DoorSeView.PlayDoorSe);
    }

    public void PlayDoorOpenSe(string seName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.Mysekai.DoorSeView.PlayDoorSe);

    B4:
        return;
    }

    private void PlayDoorSe(string seName, string fallbackCueName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.DoorSeView.CanPlayDoorSe(/* … */);
        if (w0 == 0) goto B4;
        Mysekai.DoorSeView.ResolveDoorCueName(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B7:
        UnresolvedCall();
    }

    private void PreloadDoorSeBundleIfNeeded(AnimationEvent animationEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        _ = UnityEngine.AnimationEvent.stringParameter;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B11;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B4;

    B10:
        System.String.Replace(/* … */);
        TailCall(Sekai.Mysekai.DoorSeView.TryLoadDoorSeBundle);

    B11:
        UnresolvedCall();
    }

    public void PreloadDoorSeBundles()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B36;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B36;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;

    B7:
        if (x20 == 0) goto B37;
        _ = UnityEngine.Animator.runtimeAnimatorController;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B36;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;

    B12:
        if (x20 == 0) goto B37;
        _ = UnityEngine.RuntimeAnimatorController.animationClips;
        if (x0 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        goto B17;

    B16:
        // cmp w26, w8
        if (ArmCondition.GE) goto B36;

    B17:
        if (x0 == 0) goto B37;
        _ = UnityEngine.AnimationClip.events;
        if (x0 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B23;

    B21:
        System.String.Replace(/* … */);
        Mysekai.DoorSeView.TryLoadDoorSeBundle(/* … */);

    B22:
        // cmp w22, w8
        if (ArmCondition.GE) goto B16;

    B23:
        if (x25 == 0) goto B37;
        _ = UnityEngine.AnimationEvent.functionName;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = UnityEngine.AnimationEvent.stringParameter;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();

    B30:
        if (x25 == 0) goto B37;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        System.String.Contains(/* … */);
        if (w0 != 0) goto B21;
        goto B22;

    B34:
        _ = UnityEngine.AnimationEvent.functionName;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B22;
        Mysekai.DoorSeView.PreloadDoorSeBundleIfNeeded(/* … */);
        goto B22;

    B36:
        return;

    B37:
        UnresolvedCall();
    }

    private string ResolveDoorCueName(string seName, string fallbackCueName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B15;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B14;

    B8:
        System.String.Replace(/* … */);
        Mysekai.DoorSeView.TryLoadDoorSeBundle(/* … */);
        if (w0 == 0) goto B13;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.IO.Path.GetFileName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        // cmp w0, #0

    B13:
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public void SetOpenSeEnabled(bool isEnabled)
    {
        return;
    }

    private bool TryLoadDoorSeBundle(string soundBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (x0 == 0) goto B15;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.LoadSoundBundleRefCount(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x0 != 0) goto B14;
        goto B15;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.UnloadSoundBundleRefCount(/* … */);
        if (x0 == 0) goto B15;

    B14:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    private void UnloadSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B17;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.UnloadSoundBundleRefCount(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B17;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B21;
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
