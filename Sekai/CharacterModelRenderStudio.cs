// Sekai.CharacterModelRenderStudio
namespace Sekai;

class CharacterModelRenderStudio
{
    public CharacterModelRenderStudio()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B7:
        TailCall(Sekai.ModelRenderStudioBase..ctor);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(Sekai.ModelRenderStudioBase..ctor);
    }

    public void ChangeModel(LiveCharacterModelData modelData, Action onFinished, bool immediateAssetBundle = true)
    {
        if (x1 == 0) goto B6;
        LiveCharacterModelData.DeepCopy(/* … */);
        if (x1 == 0) goto B3;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        if (x1 == 0) goto B11;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B11:
        TailCall(Sekai.ModelRenderStudioBase.Destroy);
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
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<CharacterModelRenderStudio.<PlayMotionCore>d__19>(/* … */);
        if (x25 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B7:
        UnresolvedCall();
    }

    private IEnumerator PlayMotionCore(MasterGameCharacterUnit character, Model3dMotionType motionType, bool resetSpringBone = false, bool forceUpdate = true)
    {
        // Generated implementations: 7, 728 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<CharacterModelRenderStudio.<PlayMotionCore>d__19>(/* … */);
        if (x24 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void PlaySystemVoice(string voiceFileName, Action onFinished)
    {
        if (x8 == 0) goto B7;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B7:
        CharacterModelRenderStudio.PlaySystemVoiceCore(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    private IEnumerator PlaySystemVoiceCore(string voiceFileName, Action onFinished)
    {
        // Generated implementations: 7, 460 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<CharacterModelRenderStudio.<PlaySystemVoiceCore>d__22>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    protected override IEnumerator UnloadModel()
    {
        // Generated implementations: 6, 428 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<CharacterModelRenderStudio.<UnloadModel>d__17>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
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
