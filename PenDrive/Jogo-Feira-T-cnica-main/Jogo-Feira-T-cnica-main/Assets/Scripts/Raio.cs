using UnityEngine;

public class Raio : MonoBehaviour
{
    public float delay = 0.5f;
    public float duration = 0.5f;
    public string enemyTag = "Enemy";

    private GameObject target;
    private LineRenderer line;
    private float timer;
    private bool active = false;

    public Transform raio;
    public Animator animacao;
    private Transform inimigo;

    void Start()
    {
        // Configura o LineRenderer
        line = gameObject.AddComponent<LineRenderer>();
        line.startWidth = 0.15f;
        line.endWidth = 0.05f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = Color.yellow;
        line.endColor = Color.white;
        line.positionCount = 2;
        line.enabled = true;

        // Inicia o ataque após o delay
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

        // Você pode usar diretamente o transform, ou um ponto específico (como um empty child chamado "HitPoint")
        inimigo = target.transform.GetChild(0).transform;

        // Coloca o raio no ponto inicial (você pode ajustar com offset se quiser)
        raio.position = inimigo.position;
        raio.SetParent(inimigo, true);

        // Inicia a animação agora
        if (animacao != null)
        {
            animacao.SetBool("começar", true);
        }

        // Ativa o raio visual (linha) e inicia o temporizador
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
            {
                animacao.SetBool("começar", false);
            }
            return;
        }

        // Define os pontos do LineRenderer
        Vector3 start = transform.position;
        Vector3 end = target.transform.position;

        line.SetPosition(0, start);
        line.SetPosition(1, end);

        // Temporizador do raio ativo
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            if (target != null)
            {
                Destroy(target);
            }
            Destroy(gameObject);
        }
    }
}
