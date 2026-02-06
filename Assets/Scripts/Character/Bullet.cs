using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("�e��"), SerializeField]
    private float bulletSpeed = 10;

    [Header("������܂ł̎���"), SerializeField]
    private float bulletDestoyTime = 2.0f;

    [SerializeField]
    private Rigidbody rb;

    //���ł�������
    private Vector3 direction;

    private void Start()
    {
        transform.SetParent(null);
    }

    private void OnTriggerEnter(Collider other)
    {
        //�_���[�W��^����
        if (other.GetComponent<Collider>().gameObject.TryGetComponent<IDamegable>(out IDamegable damegable))
        {
            damegable.GetDamege(10);
        }
    }

    void Update()
    {
        Destroy(this.gameObject, bulletDestoyTime);
    }

    private void FixedUpdate()
    {
        MoveBullet();
    }

    private void MoveBullet()
    {
        rb.position += direction * bulletSpeed;
    }

    public void SetVectorDirection(Vector3 _direction)
    {
        direction = _direction;
    }
}
