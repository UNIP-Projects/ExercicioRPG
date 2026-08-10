using UnityEngine;

namespace UnityRpg.Core
{
    // Controlador simples para Overworld (setas/WASD) e trigger de encontros
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        public float Speed = 4f;
        public BattleSystem BattleSystem;
        Rigidbody2D _rb;

        void Awake() => _rb = GetComponent<Rigidbody2D>();

        void Update()
        {
            var x = Input.GetAxisRaw("Horizontal");
            var y = Input.GetAxisRaw("Vertical");
            _rb.velocity = new Vector2(x, y).normalized * Speed;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var enemy = other.GetComponent<Enemy>();
            if (enemy != null && BattleSystem != null)
            {
                BattleSystem.StartBattle(enemy);
                // Aqui você pode carregar cena de batalha via SceneLoader
            }
        }
    }
}