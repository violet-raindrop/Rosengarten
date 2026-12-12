using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;


// script from https://discussions.unity.com/t/how-do-i-mask-out-part-of-canvas-panel-how-can-i-mask-out-part-of-a-canvas-panel/237143/7
public class CutoutMaskUI : Image
{
    public override Material materialForRendering
    {
        get
        {
            Material material = new Material(base.materialForRendering);
            material.SetInt("_StencilComp", (int)CompareFunction.NotEqual);
            return material;
        }
    }
}