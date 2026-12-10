using NUnit.Framework;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.U2D.IK;

public class HouseRandomizer : MonoBehaviour
{
    public int subscribers;
    public int nonSubscribers;

    public Transform[] housePositions;
    public GameObject[] houses;

    int listSize;

    private void Start()
    {
        HousesRandomizer();
    }

    void HousesRandomizer()
    {
        GameObject obj;
        listSize = housePositions.Length;

        subscribers = 0;
        nonSubscribers = 0;

        int randomNumber;
        int indexPos = 0;

        int subscriberType = 0;
        
        foreach (Transform HousePos in housePositions)
        {
            randomNumber = Random.Range(0, 2);

            //0=subscriber
            //1=non subscriber

            if (randomNumber == 0)
            {
                if(subscribers < 5)
                {

                    subscribers++;
                    Debug.Log("subscriber house added");
                    subscriberType = 0;
                }
                else
                {
                    nonSubscribers++;

                    subscriberType = 1;
                    Debug.Log("Non subscriber house added");
                }
            }
            
            if( randomNumber == 1)
            {
                if(nonSubscribers < 5)
                {
                    nonSubscribers++;
                    subscriberType = 1;
                    Debug.Log("non subscriber house added");
                }
                else
                {
                    subscribers++;
                    subscriberType = 0;
                    Debug.Log("subscriber house added");
                }
            }

            //assign a random prefab at this position
            obj = Instantiate(houses[subscriberType], housePositions[indexPos].position, Quaternion.Euler(0, 0, 1.5f));
            indexPos++;
        }
    }
}