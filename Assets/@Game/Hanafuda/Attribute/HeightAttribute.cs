using UnityEngine;

public class HeightAttribute : PropertyAttribute
{
    public int Height { get; }

    public HeightAttribute(int height)// : base(applyToCollection: false)
    {
        Height = height;
    }
}
