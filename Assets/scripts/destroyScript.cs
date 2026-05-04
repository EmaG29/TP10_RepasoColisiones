using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class destroyScript : MonoBehaviour
{
    public TextMeshProUGUI txt_Destroy;
    
    void Start(){
        txt_Destroy.gameObject.SetActive(false);
    }

    void OnCollisionEnter(Collision col){
    if(col.gameObject.CompareTag("destruction")){
        Destroy(col.gameObject);

        txt_Destroy.gameObject.SetActive(true);
        txt_Destroy.text = "Objeto destruido";

    }}
   
    
  
}
