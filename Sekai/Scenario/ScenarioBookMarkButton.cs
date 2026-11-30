// Sekai.Scenario.ScenarioBookMarkButton
namespace Sekai.Scenario;

class ScenarioBookMarkButton
{
    public ScenarioBookMarkButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetCallback(Action callback)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
    }

    public void Setup(bool enabledBookMark, bool canBookMark, bool isSettingBookMark)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B11;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

    B11:
        if (x19 == 0) goto B17;
        // cmp w12, #1
        if (ArmCondition.LT) goto B16;

    B14:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B14;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

}
