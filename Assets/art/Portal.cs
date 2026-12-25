using UnityEngine;

public class Portal : MonoBehaviour
{
    public Transform exitPortal; // PortalOut �� transform
    public float exitSpeedMultiplier = 1.0f; // ���ͺ���ٶȱ���

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;

        if (rb != null)
        {
            // ����ԭʼ�ٶȵĴ�С�����Է���
            float speed = rb.linearVelocity.magnitude;

            // �����µķ��򣺳��� portal �� forward ����
            Vector3 newDirection = exitPortal.forward;

            // ���������λ�ú���ת��������ײ���ţ�
            rb.position = exitPortal.position + newDirection * 1.0f; // ���ʵ�ƫ�Ʊ��⿨ס
            rb.linearVelocity = newDirection * speed * exitSpeedMultiplier;

            // ��ѡ����ת���峯��
            rb.transform.forward = newDirection;
        }
    }
}
