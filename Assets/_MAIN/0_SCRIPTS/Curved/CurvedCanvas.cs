using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CurvedCanvas : MonoBehaviour
{
    public float radius = 5f;
    public float arcAngle = 180f;

    void Start() => ArrangeChildren();

    [ContextMenu("Arrange Children")]
    public void ArrangeChildren()
    {
        RectTransform[] children = GetComponentsInChildren<RectTransform>()
            .Where(child => child != transform).ToArray();

        float anglePerChild = arcAngle / (children.Length - 1);
        float startAngle = -arcAngle / 2f;

        for (int i = 0; i < children.Length; i++)
        {
            float angle = startAngle + i * anglePerChild;
            Vector3 pos = new Vector3(
                Mathf.Sin(angle * Mathf.Deg2Rad) * radius,
                0,
                Mathf.Cos(angle * Mathf.Deg2Rad) * radius
            );
            children[i].localPosition = pos;
            children[i].LookAt(transform.position + Vector3.up * children[i].position.y);
            children[i].Rotate(0, 180, 0); // Разворот элементов к центру
        }
    }
}
