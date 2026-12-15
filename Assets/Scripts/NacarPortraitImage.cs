using UnityEngine;
using UnityEngine.UI;

// Crops a portrait to its frame while keeping the face near the center.
public sealed class NacarPortraitImage : RawImage
{
    public static Rect Crop(float imageAspect,float frameAspect)
    {
        if(imageAspect<=0f || frameAspect<=0f) return new Rect(0,0,1,1);
        if(imageAspect>frameAspect)
        {
            float width=frameAspect/imageAspect;
            return new Rect((1f-width)*.5f,0,width,1);
        }
        float height=imageAspect/frameAspect;
        float bottom=Mathf.Clamp(.72f-height*.5f,0f,1f-height);
        return new Rect(0,bottom,1,height);
    }

    public void SetPortrait(Texture texture)
    {
        this.texture=texture;
        UpdateCrop();
    }

    protected override void OnRectTransformDimensionsChange()
    {
        base.OnRectTransformDimensionsChange();
        UpdateCrop();
    }

    private void UpdateCrop()
    {
        if(texture==null || texture.width<=0 || texture.height<=0) return;
        Rect frame=rectTransform.rect;
        if(frame.width<=0 || frame.height<=0) return;
        uvRect=Crop(texture.width/(float)texture.height,frame.width/frame.height);
    }
}
