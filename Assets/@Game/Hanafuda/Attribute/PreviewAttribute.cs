using UnityEngine;

public class PreviewAttribute : PropertyAttribute
{
    public int Height { get; }

    public PreviewAttribute(int height) : base(applyToCollection: true)
    {
        Height = height;
    }
}
