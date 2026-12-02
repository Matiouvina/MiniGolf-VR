using UnityEngine;

public class GirarObstaculo : MonoBehaviour
{
    public Vector3 velocidadGiro = new Vector3(0f, 100f, 0f);

    void Update()
    {
        transform.Rotate(velocidadGiro * Time.deltaTime);
    }
}
