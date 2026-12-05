using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.Rendering;

public class PillarSpawnScript : MonoBehaviour
{

    /*Créez une nouvelle méthode privée SpawnPillar() qui sert à créer une nouvelle
    instance de notre prefab(l’équivalent de l’ajouter nous-même en le glissant
    depuis la vue Assets vers la vue Scene). Pour cela, il faut utiliser la méthode
    Instanciate avec 3 paramètres : le premier est une référence vers le prefab des piliers,
    le deuxième est un Vector3 reprenant la position à laquelle créer l’objet et 
    le dernier est un autre Vector3 reprenant cette fois-ci la rotation de l’objet.
    Basez-vous sur la position et la rotation de l’élément dans un premier temps.*/
    
    /*11. Créez un décalage aléatoire par rapport à la position en Y de l’élément :  
    new Vector3(position.x, position.y, 0.0f);*/

    [SerializeField] private float timer = 2f;
    [SerializeField] private float location = 10f;
    public GameObject prefab;
    private GameObject positionRandomPillar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //prefab = GetComponent<GameObject>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        timer -= Time.deltaTime;
        
        if (timer <= 0f)
        {
            timer = Random.Range(0.8f,2f);
            SpawnPillar();
            //Debug.Log("Timer is good");
        }
    }

    void SpawnPillar()
    {
        Vector3 positionRandomPillar = new Vector3(location, Random.Range(-2.5f, 2.5f), 0f);
        //Debug.Log($"{positionRandomPillar}");
        Instantiate(prefab, positionRandomPillar, Quaternion.identity);
    }
}
