// Sekai.CharacterModelRenderStudio
namespace Sekai;

class CharacterModelRenderStudio
{
    public CharacterModelRenderStudio()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeModel(LiveCharacterModelData modelData, Action onFinished, bool immediateAssetBundle = true)
    {
        if (x1 == 0) goto B6;
        LiveCharacterModelData.DeepCopy(/* … */);
        if (x1 == 0) goto B12;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B6:
        UnresolvedCall();
    }

    public IEnumerator ChangeModelCore(LiveCharacterModelData modelData, Action onFinished, bool immediateAssetBundle = true)
    {
        // Generated implementations: 7, 1708 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override IEnumerator Destroy()
    {
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B13;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void DisposeModelAssets()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        Core.CharacterModel.DisposeSpringManagers(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.Core.CharacterModel.UnloadAssetBundles);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void PlayMotion(MasterGameCharacterUnit character, Model3dMotionType motionType, bool resetSpringBone = false, bool forceUpdate = true)
    {
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    private IEnumerator PlayMotionCore(MasterGameCharacterUnit character, Model3dMotionType motionType, bool resetSpringBone = false, bool forceUpdate = true)
    {
        // Generated implementations: 7, 728 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PlaySystemVoice(string voiceFileName, Action onFinished)
    {
        if (x1 == 0) goto B10;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    private IEnumerator PlaySystemVoiceCore(string voiceFileName, Action onFinished)
    {
        // Generated implementations: 7, 460 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override IEnumerator UnloadModel()
    {
        // Generated implementations: 6, 424 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public float get_CameraOffsetPosition()
    {
        return Result();
    }

    public bool get_Hold()
    {
        return Result();
    }

    public void set_CameraOffsetPosition(float value)
    {
        return;
    }

    public void set_Hold(bool value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 2.
}
