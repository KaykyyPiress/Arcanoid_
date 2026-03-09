using UnityEngine;

public class playerControl : MonoBehaviour{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public KeyCode moveLeft = KeyCode.A;      // Move a raquete para cima
    public KeyCode moveRight = KeyCode.D;    // Move a raquete para baixo
    public float speed = 6.0f;             // Define a velocidade da raquete   
    private Rigidbody2D rb2d;      
    void Start(){
        rb2d = GetComponent<Rigidbody2D>();     // Inicializa a raquete   
    }

    // Update is called once per frame
    void Update(){

        var vel = rb2d.linearVelocity;                // Acessa a velocidade da raquete
        if (Input.GetKey(moveLeft)) {             // Velocidade da Raquete para ir para cima
            vel.x = -speed;
            
        }
        else if (Input.GetKey(moveRight)) {      // Velocidade da Raquete para ir para cima
            vel.x = speed;                    
        }
        else {
            vel.x = 0;                          // Velociade para manter a raquete parada
        }
        rb2d.linearVelocity = vel;                    // Atualizada a velocidade da raquete
        
        var pos = transform.position;           // Acessa a Posição da raquete
        if (pos.x > 3.95f) {                  
            pos.x = 3.95f;                     // Corrige a posicao da raquete caso ele ultrapasse o limite superior
        }
        else if (pos.x < -3.95f) {
            pos.x = -3.95f;                    // Corrige a posicao da raquete caso ele ultrapasse o limite inferior
        }
        transform.position = pos;
        print(pos.x);
    }
}
