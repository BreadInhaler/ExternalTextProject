using UnityEngine;

public class HorizontalLayout : ObjectLayout{
    protected override void Arrange(){
        int count = transform.childCount;

        Vector3 offset = GetAlignmentOffset(count, 1);
        for (int i = 0; i < transform.childCount; i++){
            Transform child = transform.GetChild(i);

            child.localPosition = new Vector3(
                i * spacing.x+offset.x,
                offset.y,
                0
            );
        }
    }
}