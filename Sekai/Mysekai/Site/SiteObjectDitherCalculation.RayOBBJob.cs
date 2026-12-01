// Sekai.Mysekai.Site.SiteObjectDitherCalculation.RayOBBJob
namespace Sekai.Mysekai.Site;

class SiteObjectDitherCalculation.RayOBBJob
{
    public void Execute(int index)
    {
        Mysekai.Site.SiteObjectDitherCalculation.RayOBBJob.IntersectRayOBB(/* … */);
        return;
    }

    private bool IntersectRayOBB(SiteObjectDitherCalculation.RayData ray, SiteObjectDitherCalculation.OBB obb)
    {
        // fcmp s6, #0.0
        // fcmp s18, s0
        // cmp w8, w11
        // cmp w8, #0
        // cmp w9, #0
        // cmp w10, w11
        // fcmp s3, s5
        // ccmp w8, w11, #2, le
        // cmp w8, w11
        // fcmp s2, s0
        // ccmp w8, w11, #2, pl
        // fcmp s0, s1
        return Result();
    }

}
