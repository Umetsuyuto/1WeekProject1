using UnityEngine;

public class EnemyMover : MonoBehaviour
{
    public float targetY = 4f;  // 移動先Y
    public float speed = 2f;    // 移動速度
    [HideInInspector] public Enemy enemy;  // 前進中状態を制御する Enemy


    private void Start()
    {
       
    }
    void Update()
    {
        if (transform.position.y > targetY)
        {
            transform.position += Vector3.down * speed * Time.deltaTime;

            // 移動先を超えたら止める
            if (transform.position.y < targetY)
            {
                if (enemy != null) enemy.SetMoving(false);  // 前進完了
                transform.position = new Vector3(transform.position.x, targetY, transform.position.z);
            }
        }
    }
}