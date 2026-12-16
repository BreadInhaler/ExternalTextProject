using UnityEngine;

public class VerticalLayout : ObjectLayout{
    protected override void Arrange(){
        int count = transform.childCount;
        Vector3 offset = GetAlignmentOffset(1, count);
        for (int i = 0; i < transform.childCount; i++){
            Transform child = transform.GetChild(i);

            child.localPosition = new Vector3(
                offset.x,
                -i * spacing.y + offset.y,
                0
            );
        }
    }
}