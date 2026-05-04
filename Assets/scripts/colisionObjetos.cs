using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class colisionObjetos : MonoBehaviour
{
    void OnCollisionEnter(Collision col){
        Debug.Log("Hubo una colisión");
    }

    
}
