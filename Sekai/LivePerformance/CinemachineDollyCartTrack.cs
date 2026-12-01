// Sekai.LivePerformance.CinemachineDollyCartTrack
namespace Sekai.LivePerformance;

class CinemachineDollyCartTrack
{
    public CinemachineDollyCartTrack()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);
    }

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Debug.Log(/* … */);
        UnityEngine.Timeline.TrackAsset.CreateTrackMixer(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B42;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Debug.Log(/* … */);
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        goto B34;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B15:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B25;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B42;
        UnresolvedCall();
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B42;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B45;
        // cmp w11, w9
        if (ArmCondition.HS) goto B39;
        // cmp w11, w9
        if (ArmCondition.LO) goto B52;

    B44:
        // cmp x9, x8
        UnresolvedCall();
        if (w9 != 0) goto B47;
        goto B46;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Debug.Log(/* … */);
        if (w8 != 0) goto B13;
        goto B12;

    B45:
        UnresolvedCall();
        if (w9 != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B35;
        if (w9 == 0) goto B51;

    B49:

    B34:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B35:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnityEngine.Debug.Log(/* … */);
        if (w9 != 0) goto B49;

    B51:
        UnresolvedCall();
        goto B49;

    B39:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B44;

    B52:
        UnresolvedCall();
        if (w9 != 0) goto B47;
        goto B46;

    B42:
        UnresolvedCall();
    }

    public void SetDollyCart(CinemachineDollyCart cinemachineDollyCart)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Playables.PlayableDirector.SetGenericBinding);

    B8:
        UnresolvedCall();
    }

    public void SetDollyCartName(string dollyCartName)
    {
        TailCall(Unresolved);
    }

    public CinemachineDollyCart get_CinemachineDollyCart()
    {
        return Result();
    }

    public string get_DollyCartName()
    {
        return Result();
    }

}
