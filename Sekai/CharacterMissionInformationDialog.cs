// Sekai.CharacterMissionInformationDialog
namespace Sekai;

class CharacterMissionInformationDialog
{
    public CharacterMissionInformationDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    protected override void OnFinishOpenAnimation()
    {
        DialogBase.OnFinishOpenAnimation(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.CharacterMissionInformationWebPage.Setup);

    B2:
        UnresolvedCall();
    }

    private void OnSelectTopTab(int tabIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        System.Enum.IsDefined(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B6:
        if (x0 != 0) goto B12;
        goto B16;

    B8:
        UnresolvedCall();
        System.Enum.IsDefined(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B17:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Debug.LogError(/* … */);
        if (x0 == 0) goto B16;

    B12:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        // cmp w20, #1
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void Setup(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(Sekai.CharacterInformationExMissionRewardPage.Setup);

    B5:
        UnresolvedCall();
    }

}
