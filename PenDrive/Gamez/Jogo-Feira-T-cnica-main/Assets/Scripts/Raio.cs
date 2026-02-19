using UnityEngine;

public class Raio : MonoBehaviour
{
    public float delay = 0.5f;
    public float duration = 0.5f;
    public string enemyTag = "Enemy";
    public int dano = 25; // <<< Novo campo de dano

    private GameObject target;
    private LineRenderer line;
    private float timer;
    private bool active = false;

    public Transform raio;
    public Animator animacao;
    private Transform inimigo;

    void Start()
    {
        line = gameObject.AddComponent<LineRenderer>();
        line.startWidth = 0.15f;
        line.endWidth = 0.05f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = Color.yellow;
        line.endColor = Color.white;
        line.positionCount = 2;
        line.enabled = true;

        Invoke("Strike", delay);
    }

    void Strike()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
        if (enemies.Length == 0)
        {
            Destroy(gameObject);
            return;
        }

        int index = Random.Range(0, enemies.Length);
        target = enemies[index];

        inimigo = target.transform.GetChild(0).transform;
        raio.position = inimigo.position;
        raio.SetParent(inimigo, true);

        if (animacao != null)
        {
            animacao.SetBool("começar", true);
        }

        line.enabled = false;
        active = true;
        timer = duration;
    }

    void Update()
    {
        if (!active) return;

        if (target == null)
        {
            if (animacao != null)
                animacao.SetBool("começar", false);
            return;
        }

        Vector3 start = transform.position;
        Vector3 end = target.transform.position;

        line.SetPosition(0, start);
        line.SetPosition(1, end);

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            // Aplica dano ao inimigo, se ele ainda existir
            if (target != null)
            {
                Enemy inimigo = target.GetComponent<Enemy>();
                if (inimigo != null)
                {
                    inimigo.TakeDamage(dano);
                }
            }

            Destroy(gameObject); // Destroi apenas o raio
        }
    }
}
