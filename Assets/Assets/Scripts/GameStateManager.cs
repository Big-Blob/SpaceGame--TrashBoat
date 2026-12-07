using UnityEngine;

public class GameStateManager : MonoBehaviour

{

    public GameObject prefab;

    public int howMany;



    // Use this for initialization 

    void Start()

    {

        GameObject tmpAsteroid;

        AsteroidMove am;



        for (int i = 0; i < howMany; i++)

        {

            tmpAsteroid = Instantiate(

                prefab,

                new Vector3(Random.Range(-8, 8), Random.Range(-4, 4), 0),

                prefab.transform.rotation

             );



            am = tmpAsteroid.GetComponent<AsteroidMove>();



            am.mx = Random.Range(-30, 30);

            am.my = Random.Range(-30, 30);

            am.rotz = Random.Range(-15, 15);

        }

    }



    // Update is called once per frame 

    void Update()

    {



    }

}
