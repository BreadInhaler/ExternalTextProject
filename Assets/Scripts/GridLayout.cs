using UnityEngine;

public class GridLayout : ObjectLayout{
    public int columns = 3;

    protected override void Arrange(){
        int count = transform.childCount;

        columns = Mathf.Max(1, columns);

        int rows = Mathf.CeilToInt((float)count / columns);

        Vector3 offset = GetAlignmentOffset(columns, rows);

        for (int i = 0; i < transform.childCount; i++){
            Transform child = transform.GetChild(i);

            int row = i / columns;
            int column = i % columns;

            child.localPosition = new Vector3(
                column * spacing.x + offset.x,
                -row * spacing.y + offset.y,
                0
            );
        }
    }
}