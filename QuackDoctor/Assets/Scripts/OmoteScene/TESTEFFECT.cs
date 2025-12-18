using Leap;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TESTEFFECT : MonoBehaviour
{
    [SerializeField] private ParticleSystem particle;
    public LeapServiceProvider provider;
    public HandManager handManager;
    private void OnTriggerEnter(Collider other)
    {
        //if(other.gameObject.CompareTag("houtai"))
        //{
        //    particle.Play();
        //    Debug.Log("触ってエフェクトが出てます");
        //}
    }
}
