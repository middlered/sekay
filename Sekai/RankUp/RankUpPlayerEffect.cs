// Sekai.RankUp.RankUpPlayerEffect
namespace Sekai.RankUp;

class RankUpPlayerEffect
{
    public RankUpPlayerEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetUp(int before, int after)
    {
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void SetUp(int before, int after, int beforeBonus, int afterBonus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B7;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B7;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B7;
        // cmp x0, #0
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B7;
        // cmp x0, #0
        CallIndirect(x9);
        return;

    B7:
        UnresolvedCall();
    }

}
