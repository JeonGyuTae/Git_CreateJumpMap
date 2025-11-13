using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpPad : MonoBehaviour
{
    public float jumpPadForce = 0f;

    private string targetLayerName = "Player";      // Player를 감지하기 위한 Layer의 이름
    private int targetLayer;                        // Player의 Layer를 감지하기 위한 int 정보

    private void Awake()
    {
        targetLayer = LayerMask.NameToLayer(targetLayerName);   // Layer 이름을 숫자로 변환
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == targetLayer)  // Player의 Layer를 감지하기 위한 조건문
        {
            // Rigidbody 가져오기
            if (other.TryGetComponent(out Rigidbody _rigidbody))
            {
                // 현재 속도 초기화 후 위로 힘을 가함
                _rigidbody.velocity = new Vector3(_rigidbody.velocity.x, 0f, _rigidbody.velocity.z);
                _rigidbody.AddForce(Vector3.up * jumpPadForce, ForceMode.Impulse);
            }
        }
    }
}
