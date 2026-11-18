using UnityEngine;

[RequireComponent(typeof(Camera))]
public class Cam : MonoBehaviour
{
    [SerializeField] private Transform player;

    private Camera cameraComponent;
    private Vector2 limiteMinimo;
    private Vector2 limiteMaximo;

    void Awake()
    {
        cameraComponent = GetComponent<Camera>();

        Bounds limitesDoMapa = GameObject.Find("Map").GetComponent<Collider2D>().bounds;
        limiteMinimo = limitesDoMapa.min;
        limiteMaximo = limitesDoMapa.max;
    }

    void LateUpdate()
    {
        float metadeAltura = cameraComponent.orthographicSize;
        float metadeLargura = metadeAltura * cameraComponent.aspect;

        float x = Mathf.Clamp(player.position.x, limiteMinimo.x + metadeLargura, limiteMaximo.x - metadeLargura);
        float y = Mathf.Clamp(player.position.y, limiteMinimo.y + metadeAltura, limiteMaximo.y - metadeAltura);

        transform.position = new Vector3(x, y, transform.position.z);
    }
}
