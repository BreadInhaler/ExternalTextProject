using UnityEngine;

[ExecuteAlways]
public abstract class ObjectLayout : MonoBehaviour{
    public Vector2 spacing = new Vector2(1, 1);

    public ChildHorizontalAlignment horizontalAlignment =ChildHorizontalAlignment.Left;

    public ChildVerticalAlignment verticalAlignment =ChildVerticalAlignment.Top;

    public bool automaticUpdate = true;

    private int previousChildCount = -1;

    public void UpdateLayout(){
        Arrange();
        previousChildCount = transform.childCount;
    }

    protected abstract void Arrange();
    private void OnEnable(){
        previousChildCount=transform.childCount;
    }
    void Update(){
        if (!automaticUpdate)
            return;

        if (previousChildCount != transform.childCount)
        {
            UpdateLayout();
        }
    }
    protected Vector3 GetAlignmentOffset(int columns, int rows){
        float width = (columns - 1) * spacing.x;
        float height = (rows - 1) * spacing.y;

        float x = horizontalAlignment switch{
            ChildHorizontalAlignment.Left => 0,
            ChildHorizontalAlignment.Center => -width / 2,
            ChildHorizontalAlignment.Right => -width, _ => 0
        };

        float y = verticalAlignment switch
        {
            ChildVerticalAlignment.Top => 0,
            ChildVerticalAlignment.Center => height / 2,
            ChildVerticalAlignment.Bottom => height, _ => 0
        };

        return new Vector3(x, y, 0);
    }

    private void OnTransformChildrenChanged(){
        if (automaticUpdate) Arrange();
    }

    private void OnValidate(){
        if (automaticUpdate) Arrange();
    }
}
public enum ChildHorizontalAlignment{
    Left,
    Center,
    Right
}

public enum ChildVerticalAlignment{
    Top,
    Center,
    Bottom
}