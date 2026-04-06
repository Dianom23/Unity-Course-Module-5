using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float Speed = 1;
    public int Hp = 5;
    private Vector2 _moveDirection;
    private Rigidbody2D _rb;
    private Animator _animator;
    private SpriteRenderer _sr;
    private Base _base;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _sr = GetComponent<SpriteRenderer>();
        _base = FindFirstObjectByType<Base>();
    }

    // Update is called once per frame
    void Update()
    {
        _animator.SetFloat("X", _moveDirection.x);
        _animator.SetFloat("Y", _moveDirection.y);

        _sr.flipX = _moveDirection.x > 0 ? true : false;
    }

    private void FixedUpdate()
    {
        if (_base == null) return;

        _moveDirection = _base.transform.position - transform.position;
        _moveDirection.Normalize();
        Vector2 move = (Vector2)transform.position + _moveDirection * Speed * Time.fixedDeltaTime;
        _rb.MovePosition(move);
    }

    public void TakeDamage(int damage)
    {
        Hp -= damage;

        if (Hp >= 0)
        {
            Destroy(gameObject);   
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Base"))
        {
            _animator.SetTrigger("Attack");
            Destroy(gameObject, _animator.GetCurrentAnimatorStateInfo(0).length);
        }
    }

}
