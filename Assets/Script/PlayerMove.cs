using UnityEngine;

public class PlayerMover : MonoBehaviour
{
    public float moveSpeed = 3f;

    private enum MoveDirection { None, Left, Right }
    private MoveDirection moveDir = MoveDirection.None;

    public Rigidbody2D rb;
    public PreDead pd;

    public LayerMask wallLayer; // InspectorでWallレイヤーを指定

    void Update()
    {
        transform.rotation = Quaternion.identity; // Playerの回転を毎フレームリセット

        if (pd.IsDead)
        {
            moveDir = MoveDirection.None;
            return;
        }

        if (Input.GetKeyDown(KeyCode.A)) moveDir = MoveDirection.Left;
        if (Input.GetKeyDown(KeyCode.D)) moveDir = MoveDirection.Right;
        if (Input.GetKeyDown(KeyCode.Space)) moveDir = MoveDirection.None;
    }

    void FixedUpdate()
    {
        if (moveDir == MoveDirection.None) return;

        Vector2 dir = (moveDir == MoveDirection.Left ? Vector2.left : Vector2.right);
        float moveDist = moveSpeed * Time.fixedDeltaTime;

        // Raycastで壁チェック
        RaycastHit2D hit = Physics2D.Raycast(rb.position, dir, moveDist, wallLayer);
        if (hit.collider != null)
        {
            // 壁に到達したら停止
            moveDir = MoveDirection.None;
        }
        else
        {
            rb.MovePosition(rb.position + dir * moveDist);
        }
    }
}