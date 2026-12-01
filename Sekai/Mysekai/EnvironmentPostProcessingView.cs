// Sekai.Mysekai.EnvironmentPostProcessingView
namespace Sekai.Mysekai;

class EnvironmentPostProcessingView
{
    public EnvironmentPostProcessingView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Clear()
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public bool GetOrAddComponent<T>(out T component)
    {
        if (x8 != 0) goto B14;
        UnresolvedCall();
        if (x8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = Mysekai.EnvironmentPostProcessingView.Profile;
        if (w9 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B5:
        return Result();

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B7:
        _ = Mysekai.EnvironmentPostProcessingView.Profile;
        if (x0 == 0) goto B13;
        UnityEngine.Rendering.VolumeProfile.Has<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        _ = Mysekai.EnvironmentPostProcessingView.Profile;
        if (x0 == 0) goto B13;
        UnityEngine.Rendering.VolumeProfile.Add<object>(/* … */);

    B11:
        _ = Mysekai.EnvironmentPostProcessingView.Profile;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Rendering.VolumeProfile.TryGet<object>);

    B13:
        UnresolvedCall();
    }

    public void SetProfile(VolumeProfile profile)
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
        TailCall(CP.LogUtility.LogError);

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
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B15:
        if (x0 != 0) goto B19;
        goto B24;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        TailCall(Unresolved);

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
    }

    private VolumeProfile get_Profile()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void set_Profile(VolumeProfile value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
