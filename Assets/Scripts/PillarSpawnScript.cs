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

    [SerializeField] private float timer = 2f;
    public GameObject prefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixUpdate()
    {
        timer -= Time.deltaTime;
        SpawnPillar();
        if (timer < 0f)
        {
            timer = 2f;
            Debug.Log("Timer is good");
        }
    }

    void SpawnPillar()
    {

        Instantiate(prefab, new Vector3(0f, 0f, 0f), Quaternion.identity);
    }
}
